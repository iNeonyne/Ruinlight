#!/usr/bin/env python3
"""Validate Eclipsia Ink dialogue against the game dialogue-box format.

Stdlib only. Spec: ~/workspace/ruinlight-design/content/dialogue/GAME-FORMAT.md

Usage:
    python3 validate_dialogue.py [story.ink] [--inklecate PATH]
                                 [--no-compile] [--speakers a,b,c]
                                 [--no-expected-triggers]

Default story: ~/workspace/ruinlight-design/content/dialogue/chapter1.ink
Default compiler: ~/workspace/tools/bin/inklecate (MIT, see tools/APPS.md),
compiled to a temp file only -- the shipped .json is never touched.

Checks (fail = exit 1; warnings never fail):
  * inklecate compiles clean (exit 0, no ERROR/WARNING, valid JSON out)
  * every spoken/stage line has exactly one known #speaker: and one
    unique, well-formed #id:; no unknown tag keys (typo guard)
  * box fit: <=100 chars and <=18 words per line (warn >90 chars or
    >=17 words -- localisation headroom, see GAME-FORMAT.md)
  * choices: <=3 in a block, <=32 chars each (warn >24)
  * every knot reachable from the entry divert, every divert target
    exists, no dead-end knot, DONE/END reachable
  * exactly one #trigger:<event> per knot, unique across the file;
    for Chapter 1 the knot->trigger mapping must match EXPECTED_TRIGGERS

Trigger placement: on the knot's first dialogue line, e.g.
    === ch1_wake ===
    White light. #speaker:stage #id:ch1_wake_001 #trigger:game_start
(A tag-only line after the header is also accepted. Tags on the knot
header line itself are invalid Ink and fail compilation.)
Each knot is one triggered segment ending in -> DONE; gameplay enters
knots by trigger, so a triggered knot counts as reachable even though
no divert points at it.
"""
from __future__ import annotations

import argparse
import json
import pathlib
import re
import shutil
import subprocess
import sys
import tempfile
from collections import Counter, defaultdict, deque

# --- Format limits (justified in GAME-FORMAT.md) ---------------------------
MAX_CHARS = 100        # ~2 lines in the box; +30% localisation = 3rd line
WARN_CHARS = 90
MAX_WORDS = 18
WARN_WORDS = 17
MAX_CHOICES = 3        # simultaneous choice buttons
MAX_CHOICE_CHARS = 32
WARN_CHOICE_CHARS = 24
WARN_KNOT_LINES = 24   # soft cap: one uninterrupted box sequence

KNOWN_SPEAKERS = {"elyra", "nia", "maren", "alba", "stage"}

# Chapter 1 knot -> required trigger. Applied when any of these knots is
# present (i.e. this is the Ch.1 file); --no-expected-triggers skips it
# for other chapters, which still need one trigger per knot.
EXPECTED_TRIGGERS = {
    "ch1_wake": "game_start",
    "ch1_first_fight": "first_combat",
    "ch1_found": "meet_nia_maren",
    "ch1_sanctuary": "sanctuary_resonance",
    "ch1_naming": "name_accept",
    "ch1_boss_intro": "remnant_boss_intro",
    "ch1_boss_outro": "remnant_boss_outro",
    "ch1_briarford": "first_meal",
    "ch1_close": "chapter1_close",
}

ALLOWED_TAG_KEYS = {"speaker", "id", "trigger"}
ID_RE = re.compile(r"^[a-z][a-z0-9]*(?:_[a-z0-9]+)*_\d{3}$")
TRIGGER_RE = re.compile(r"^[a-z][a-z0-9_]*$")
KNOT_RE = re.compile(r"^===\s*([A-Za-z_][\w]*)\s*===\s*(.*?)\s*$")
STITCH_RE = re.compile(r"^=\s*([A-Za-z_][\w]*)\s*=?\s*$")
CHOICE_RE = re.compile(r"^(\s*)([*+])\s+(.*)$")
GATHER_RE = re.compile(r"^\s*-\s+(.*)$")
TAG_ONLY_RE = re.compile(r"^\s*(#\S+(?:\s+#\S+)*)\s*$")
TAG_RE = re.compile(r"#([A-Za-z_][\w-]*)(?::([^\s#]+))?")
DIVERT_RE = re.compile(r"->\s*([A-Za-z_][\w]*(?:\.\w+)?|DONE|END)\b")

DEFAULT_INK = (pathlib.Path.home() / "workspace" / "ruinlight-design"
               / "content" / "dialogue" / "chapter1.ink")
DEFAULT_INKLECATE = (pathlib.Path.home() / "workspace" / "tools"
                     / "bin" / "inklecate")


class Report:
    def __init__(self, title: str):
        self.title = title
        self.checks: list[tuple[str, bool, str]] = []
        self.warnings: list[str] = []

    def check(self, name: str, ok: bool, detail: str = "") -> bool:
        self.checks.append((name, bool(ok), detail))
        return bool(ok)

    def warn(self, msg: str) -> None:
        self.warnings.append(msg)

    @property
    def ok(self) -> bool:
        return all(ok for _, ok, _ in self.checks)

    def render(self) -> str:
        lines = [f"== {self.title} =="]
        for name, ok, detail in self.checks:
            mark = "PASS" if ok else "FAIL"
            lines.append(f"[{mark}] {name}"
                         + (f" -- {detail}" if detail else ""))
        for w in self.warnings:
            lines.append(f"[WARN] {w}")
        passed = sum(ok for _, ok, _ in self.checks)
        lines.append(f"-- {self.title}: {passed}/{len(self.checks)} "
                     f"checks passed, {len(self.warnings)} warning(s)")
        lines.append(f"RESULT: {'PASS' if self.ok else 'FAIL'}")
        return "\n".join(lines)


def parse_tags(tag_text: str) -> list[tuple[str, str | None]]:
    return [(m.group(1), m.group(2)) for m in TAG_RE.finditer(tag_text)]


def display_text(raw: str) -> str:
    """Box text of a line: before the first tag or divert."""
    text = raw.split("#", 1)[0]
    text = text.split("->", 1)[0]
    return text.strip()


def choice_text(raw: str) -> str:
    text = display_text(raw)
    return text.replace("[", "").replace("]", "").strip()


def compile_ink(ink_path: pathlib.Path, inklecate: str | None,
                report: Report) -> str | None:
    """Compile to a temp JSON; return its text, or None on failure."""
    exe = inklecate
    if exe is None:
        exe = (str(DEFAULT_INKLECATE) if DEFAULT_INKLECATE.exists()
               else shutil.which("inklecate"))
    if not exe or not pathlib.Path(exe).exists():
        report.check("inklecate compile clean", False,
                     f"inklecate not found (looked for {DEFAULT_INKLECATE} "
                     "and PATH); pass --inklecate or --no-compile")
        return None
    with tempfile.TemporaryDirectory(prefix="eclipsia-dialogue-") as tmp:
        out = pathlib.Path(tmp) / "story.json"
        try:
            proc = subprocess.run([exe, "-o", str(out), str(ink_path)],
                                  capture_output=True, text=True, timeout=120)
        except (OSError, subprocess.TimeoutExpired) as exc:
            report.check("inklecate compile clean", False, f"{exe}: {exc}")
            return None
        noise = [ln for ln in (proc.stdout + proc.stderr).splitlines()
                 if re.search(r"\b(ERROR|WARNING)\b", ln)]
        if proc.returncode != 0 or noise or not out.exists():
            detail = "; ".join(noise) or (
                f"exit {proc.returncode}: "
                f"{(proc.stdout + proc.stderr).strip()[:300]}")
            report.check("inklecate compile clean", False, detail)
            return None
        text = out.read_text(encoding="utf-8")
        try:
            data = json.loads(text)
            shape_ok = "inkVersion" in data and "root" in data
        except json.JSONDecodeError:
            shape_ok = False
        report.check("inklecate compile clean", shape_ok,
                     f"{exe} -> temp JSON ({len(text)} bytes)"
                     if shape_ok else "compiled output is not valid Ink JSON")
        return text if shape_ok else None


def validate(ink_path: pathlib.Path, inklecate: str | None = None,
             compile_it: bool = True, extra_speakers=(),
             expected: bool = True) -> Report:
    report = Report(f"validate_dialogue {ink_path.name}")
    if not ink_path.exists():
        report.check("ink file exists", False, str(ink_path))
        return report
    source = ink_path.read_text(encoding="utf-8")
    raw_lines = source.splitlines()

    compiled = compile_ink(ink_path, inklecate, report) if compile_it else None
    if not compile_it:
        report.warn("compile check skipped (--no-compile)")

    speakers = KNOWN_SPEAKERS | {s.strip().lower() for s in extra_speakers if s.strip()}
    knots: list[str] = []                       # in file order
    knot_line: dict[str, int] = {}
    edges: dict[str, set[str]] = defaultdict(set)   # knot -> divert targets
    entry: str | None = None
    current: str | None = None
    box_lines = []          # (lineno, knot, text, tags)
    choices = []            # (lineno, knot, kind, text)
    triggers: dict[str, list[tuple[str, int]]] = defaultdict(list)
    structural_errors: list[str] = []
    in_block_comment = False
    prev_was_choice = False
    choice_block: list[int] = []    # linenos of current consecutive block
    choice_blocks: list[list[int]] = []

    def flush_choice_block():
        if choice_block:
            choice_blocks.append(list(choice_block))
            choice_block.clear()

    for lineno, raw in enumerate(raw_lines, 1):
        line = raw.strip()
        if in_block_comment:
            if "*/" in line:
                in_block_comment = False
            continue
        if line.startswith("/*"):
            in_block_comment = "*/" not in line[2:]
            continue
        if not line or line.startswith("//"):
            if not line:
                flush_choice_block()
                prev_was_choice = False
            continue

        knot_m = KNOT_RE.match(line)
        if knot_m:
            flush_choice_block()
            prev_was_choice = False
            current = knot_m.group(1)
            if current in knot_line:
                structural_errors.append(
                    f"line {lineno}: duplicate knot {current} "
                    f"(first at line {knot_line[current]})")
            else:
                knots.append(current)
                knot_line[current] = lineno
            if knot_m.group(2):
                structural_errors.append(
                    f"line {lineno}: trailing content after knot header "
                    f"{knot_m.group(2)!r} (invalid Ink; put #trigger: on "
                    "its own line after the header)")
            continue
        if STITCH_RE.match(line) and current is not None:
            flush_choice_block()
            prev_was_choice = False
            continue

        # Diverts anywhere on the line belong to the current knot
        # (or are the entry divert before the first knot).
        for target in DIVERT_RE.findall(line):
            if current is None:
                if entry is None and target not in ("DONE", "END"):
                    entry = target
            else:
                edges[current].add(target)

        choice_m = CHOICE_RE.match(raw)
        if choice_m:
            if not prev_was_choice:
                flush_choice_block()
            choice_block.append(lineno)
            prev_was_choice = True
            choices.append((lineno, current, choice_m.group(2),
                            choice_text(choice_m.group(3))))
            continue
        flush_choice_block()
        prev_was_choice = False

        if TAG_ONLY_RE.match(line):
            for key, value in parse_tags(line):
                if key == "trigger" and current is not None:
                    triggers[current].append((value or "", lineno))
                elif key == "trigger":
                    structural_errors.append(
                        f"line {lineno}: #trigger outside any knot")
                elif key in ("speaker", "id"):
                    structural_errors.append(
                        f"line {lineno}: #{key}: tag with no dialogue text")
                else:
                    structural_errors.append(
                        f"line {lineno}: unknown tag #{key}")
            continue

        if line.startswith("->"):
            continue  # pure divert, already recorded

        gather_m = GATHER_RE.match(raw)
        content = gather_m.group(1) if gather_m else line
        if content.startswith("->"):
            continue  # gather straight into a divert, no box text
        text = display_text(content)
        tag_part = content[content.index("#"):] if "#" in content else ""
        tags = parse_tags(tag_part)
        for key, value in tags:
            if key == "trigger" and current is not None:
                triggers[current].append((value or "", lineno))
        box_lines.append((lineno, current, text, tags))

    flush_choice_block()
    if entry is None and knots:
        entry = knots[0]

    report.check("structure (knots/tag placement)", not structural_errors,
                 "; ".join(structural_errors))
    report.check("knots found", bool(knots),
                 f"{len(knots)} knots: {', '.join(knots)}")

    # --- spoken/stage lines: speaker + id + box fit -----------------------
    speaker_counts: Counter = Counter()
    ids: dict[str, int] = {}
    speaker_errors, id_errors, length_errors = [], [], []
    longest = (0, 0, 0, "")
    lines_per_knot: Counter = Counter()
    for lineno, knot, text, tags in box_lines:
        lines_per_knot[knot] += 1
        by_key: dict[str, list[str | None]] = defaultdict(list)
        for key, value in tags:
            by_key[key].append(value)
            if key not in ALLOWED_TAG_KEYS:
                speaker_errors.append(f"line {lineno}: unknown tag #{key}")
        sp = by_key.get("speaker", [])
        if len(sp) != 1 or not sp[0]:
            speaker_errors.append(
                f"line {lineno}: expected exactly one #speaker:, got {len(sp)}")
        elif sp[0] not in speakers:
            speaker_errors.append(
                f"line {lineno}: unknown speaker {sp[0]!r} "
                f"(known: {', '.join(sorted(speakers))})")
        else:
            speaker_counts[sp[0]] += 1
        idv = by_key.get("id", [])
        if len(idv) != 1 or not idv[0]:
            id_errors.append(
                f"line {lineno}: expected exactly one #id:, got {len(idv)}")
        elif not ID_RE.match(idv[0]):
            id_errors.append(f"line {lineno}: malformed #id:{idv[0]}")
        elif idv[0] in ids:
            id_errors.append(
                f"line {lineno}: duplicate #id:{idv[0]} "
                f"(first at line {ids[idv[0]]})")
        else:
            ids[idv[0]] = lineno
        if knot is None:
            speaker_errors.append(f"line {lineno}: dialogue before first knot")
        if not text:
            length_errors.append(f"line {lineno}: empty dialogue text")
            continue
        chars, words = len(text), len(text.split())
        if chars > longest[0]:
            longest = (chars, words, lineno, text)
        if chars > MAX_CHARS or words > MAX_WORDS:
            length_errors.append(
                f"line {lineno}: {chars} chars/{words} words "
                f"(max {MAX_CHARS}/{MAX_WORDS}): {text!r}")
        elif chars > WARN_CHARS or words >= WARN_WORDS:
            report.warn(f"line {lineno}: {chars} chars/{words} words "
                        f"(warn >{WARN_CHARS} chars or >={WARN_WORDS} words; "
                        f"localisation headroom): {text!r}")
    report.check("every line has one known #speaker:", not speaker_errors,
                 "; ".join(speaker_errors) or
                 f"{len(box_lines)} box lines, speakers: " +
                 ", ".join(f"{k}={v}" for k, v in sorted(speaker_counts.items())))
    report.check("every line has one unique #id:", not id_errors,
                 "; ".join(id_errors) or f"{len(ids)} unique ids")
    report.check(f"box fit <={MAX_CHARS} chars / <={MAX_WORDS} words",
                 not length_errors,
                 "; ".join(length_errors) or
                 f"longest line {longest[0]} chars/{longest[1]} words "
                 f"(line {longest[2]}): {longest[3]!r}")
    for knot in knots:
        if lines_per_knot[knot] == 0:
            report.warn(f"knot {knot} has no dialogue lines")
        elif lines_per_knot[knot] > WARN_KNOT_LINES:
            report.warn(f"knot {knot} has {lines_per_knot[knot]} box lines "
                        f"(soft cap {WARN_KNOT_LINES} per uninterrupted sequence)")

    # --- choices ------------------------------------------------------------
    choice_errors = []
    for block in choice_blocks:
        if len(block) > MAX_CHOICES:
            choice_errors.append(
                f"lines {block[0]}-{block[-1]}: {len(block)} simultaneous "
                f"choices (max {MAX_CHOICES})")
    for lineno, knot, kind, text in choices:
        if not text:
            choice_errors.append(f"line {lineno}: empty choice text")
        elif len(text) > MAX_CHOICE_CHARS:
            choice_errors.append(
                f"line {lineno}: choice {text!r} is {len(text)} chars "
                f"(max {MAX_CHOICE_CHARS})")
        elif len(text) > WARN_CHOICE_CHARS:
            report.warn(f"line {lineno}: choice {text!r} is {len(text)} "
                        f"chars (warn >{WARN_CHOICE_CHARS})")
    report.check(f"choices <={MAX_CHOICES} per block, "
                 f"<={MAX_CHOICE_CHARS} chars", not choice_errors,
                 "; ".join(choice_errors) or
                 (f"{len(choices)} choice(s): " +
                  ", ".join(f"{'+' if k == '+' else '*'} [{t}] (line {n})"
                            for n, _, k, t in choices)
                  if choices else "no choices"))

    # --- flow: targets, reachability, dead ends, DONE ----------------------
    knot_set = set(knots)
    bad_targets = [f"{k} -> {t}" for k in knots for t in sorted(edges[k])
                   if t not in ("DONE", "END") and t.split(".")[0] not in knot_set]
    if entry and entry.split(".")[0] not in knot_set:
        bad_targets.append(f"entry -> {entry}")
    report.check("all divert targets exist", not bad_targets,
                 "; ".join(bad_targets) or
                 f"entry -> {entry}; " +
                 ", ".join(f"{k} -> {'/'.join(sorted(edges[k])) or '(none)'}"
                           for k in knots))

    # Reachable = entry divert, diverted to, or entered by the game via
    # its #trigger (one knot = one triggered segment ending in DONE).
    reached: set[str] = set()
    seeds = [k for k in knots if triggers.get(k)]
    if entry and entry.split(".")[0] in knot_set:
        seeds.append(entry.split(".")[0])
    if seeds:
        queue = deque(seeds)
        while queue:
            knot = queue.popleft()
            if knot in reached:
                continue
            reached.add(knot)
            for target in edges[knot]:
                base = target.split(".")[0]
                if base in knot_set and base not in reached:
                    queue.append(base)
    unreachable = [k for k in knots if k not in reached]
    report.check("every knot reachable (entry/trigger/divert)", not unreachable,
                 f"unreachable (no divert and no #trigger entry): "
                 f"{', '.join(unreachable)}" if unreachable
                 else f"{len(reached)}/{len(knots)} knots reachable "
                      f"(entry + trigger entries + diverts)")

    dead = [k for k in knots if not edges[k]]
    report.check("no dead-end knot (each diverts on or ends)", not dead,
                 f"dead end: {', '.join(dead)}" if dead else
                 "every knot has an outgoing divert")
    terminals = {t for k in reached for t in edges[k] if t in ("DONE", "END")}
    report.check("story ends with DONE/END", bool(terminals),
                 f"terminal(s) reached: {', '.join(sorted(terminals))}"
                 if terminals else "no DONE/END divert from any reachable knot")
    if expected and knot_set & set(EXPECTED_TRIGGERS):
        not_done = [k for k in EXPECTED_TRIGGERS if k in knot_set
                    and ("DONE" not in edges[k]
                         or any(t not in ("DONE", "END") for t in edges[k]))]
        report.check("Chapter 1 segments end DONE (no auto-play chain)",
                     not not_done,
                     f"not DONE-terminated: {', '.join(not_done)}"
                     if not_done else
                     "every Chapter 1 knot ends -> DONE; gameplay "
                     "enters the next knot by its trigger")
    if "END" in terminals and "DONE" not in terminals:
        report.warn("story ends with END, not DONE (GAME-FORMAT.md: use DONE)")

    # --- triggers ------------------------------------------------------------
    trigger_errors: list[str] = []
    seen_triggers: dict[str, str] = {}
    for knot in knots:
        found = triggers.get(knot, [])
        if not found:
            want = EXPECTED_TRIGGERS.get(knot)
            trigger_errors.append(
                f"knot {knot} (line {knot_line[knot]}): missing "
                f"#trigger:{want}" if want else
                f"knot {knot} (line {knot_line[knot]}): missing #trigger:<event>")
            continue
        if len(found) > 1:
            trigger_errors.append(
                f"knot {knot}: {len(found)} #trigger tags "
                f"({', '.join(v for v, _ in found)}), expected exactly one")
        value, tline = found[0]
        if not TRIGGER_RE.match(value):
            trigger_errors.append(
                f"line {tline}: malformed #trigger:{value!r} "
                "(lowercase snake_case)")
        elif value in seen_triggers:
            trigger_errors.append(
                f"line {tline}: #trigger:{value} already used by "
                f"{seen_triggers[value]}")
        else:
            seen_triggers[value] = knot
    if expected and knot_set & set(EXPECTED_TRIGGERS):
        for knot, want in EXPECTED_TRIGGERS.items():
            if knot not in knot_set:
                trigger_errors.append(
                    f"expected Chapter 1 knot {knot} "
                    f"(#trigger:{want}) not found")
            elif triggers.get(knot) and triggers[knot][0][0] != want:
                trigger_errors.append(
                    f"knot {knot}: #trigger:{triggers[knot][0][0]}, "
                    f"expected #trigger:{want}")
        # Legacy single-boss knot must not linger beside the split pair.
        if "ch1_boss" in knot_set:
            trigger_errors.append(
                "legacy knot ch1_boss present; split into ch1_boss_intro "
                "(#trigger:remnant_boss_intro) and ch1_boss_outro "
                "(#trigger:remnant_boss_outro)")
    report.check("exactly one #trigger per knot"
                 + (" (Chapter 1 mapping)" if expected
                    and knot_set & set(EXPECTED_TRIGGERS) else ""),
                 not trigger_errors,
                 "; ".join(trigger_errors) or
                 ", ".join(f"{k}={triggers[k][0][0]}" for k in knots))

    # --- compiled JSON carries the tags the runtime reads -------------------
    if compiled is not None:
        missing = [f"#id:{i}" for i in ids if f"id:{i}" not in compiled]
        missing += [f"#trigger:{v}" for v in seen_triggers
                    if f"trigger:{v}" not in compiled]
        missing += [f"#speaker:{s}" for s in speaker_counts
                    if f"speaker:{s}" not in compiled]
        report.check("compiled JSON carries speaker/id/trigger tags",
                     not missing,
                     f"missing in compiled JSON: {', '.join(missing)}"
                     if missing else
                     f"{len(ids)} ids, {len(speaker_counts)} speakers, "
                     f"{len(seen_triggers)} triggers present")
    return report


def main(argv=None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("ink", nargs="?", type=pathlib.Path, default=DEFAULT_INK,
                        help=f"Ink file (default {DEFAULT_INK})")
    parser.add_argument("--inklecate", help="path to inklecate binary")
    parser.add_argument("--no-compile", action="store_true",
                        help="skip the inklecate compile check")
    parser.add_argument("--speakers", default="",
                        help="extra known speaker ids, comma-separated")
    parser.add_argument("--no-expected-triggers", action="store_true",
                        help="do not enforce the Chapter 1 knot/trigger map")
    args = parser.parse_args(argv)
    report = validate(args.ink, inklecate=args.inklecate,
                      compile_it=not args.no_compile,
                      extra_speakers=args.speakers.split(","),
                      expected=not args.no_expected_triggers)
    print(report.render())
    return 0 if report.ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
