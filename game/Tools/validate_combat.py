"""Combat numbers validator: TTK + telegraph fairness (Framework V2 ticket B).

Numbers are working data in greybox.json, anchored to design-specs:
basic chain 3 hits (startup/active/recovery ms), melee 2.35u/120deg,
dash 3.2-4.2u in 0.32s, enemy windup 0.45-0.70s (min 0.38s; big hits
0.65-1.0s), recovery punish 0.45-0.90s (boss 0.7-1.3s), skill cooldowns
4-14s, caps <=6 live / <=3 simultaneous telegraphs / <=1 boss + <=4 adds.

Realised DPS model (explicit, data-driven):
  basic_dps  = chain damage / chain time * basic_uptime
  skill_dps  = sum(damage / cooldown * cast_efficiency) for the loadout
  first-area TTK uses the first_area loadout (Dawnbrand only, per canon
  unlock order); full loadout DPS is reported as a sanity figure.
Telegraph fairness: a player at the worst point (centre) must be able
to run out of the shape within windup - reaction allowance, without
needing dash. Escape distance: circle = radius, line = width/2
(side-step), cone = radius*sin(half-angle) capped at radius.
Boss arena: largest telegraph must leave >= min_safe_floor_fraction of
the arena floor safe (never 100% covered).

Canon guardrails checked as data: exactly 3 skills + 1 ultimate, fixed
elements, three separate resources, ultimate never drops Elyra below 1 HP.

Usage: python3 validate_combat.py [greybox.json]
"""
from __future__ import annotations

import math

from validator_common import Reporter, run_module


def realised_dps(combat: dict, loadout: str) -> float:
    elyra = combat["elyra"]
    chain_damage = sum(h["damage"] for h in elyra["basic_chain"])
    chain_time = sum(h["startup_ms"] + h["active_ms"] + h["recovery_ms"]
                     for h in elyra["basic_chain"]) / 1000.0
    dps = chain_damage / chain_time * elyra["basic_uptime"]
    skills = {s["id"]: s for s in elyra["skills"]}
    for skill_id in elyra["loadouts"][loadout]:
        s = skills[skill_id]
        dps += s["damage"] / s["cooldown_s"] * s["cast_efficiency"]
    return dps


def escape_distance_u(attack: dict) -> float:
    shape = attack["shape"]
    if shape == "circle":
        return attack["radius_u"]
    if shape == "line":
        return attack["width_u"] / 2
    if shape == "cone":
        return min(attack["radius_u"],
                   attack["radius_u"] * math.sin(math.radians(attack["angle_deg"] / 2)))
    raise ValueError(f"unknown telegraph shape {shape!r}")


def telegraph_area_u2(attack: dict) -> float:
    shape = attack["shape"]
    if shape == "circle":
        return math.pi * attack["radius_u"] ** 2
    if shape == "line":
        return attack["length_u"] * attack["width_u"]
    if shape == "cone":
        return 0.5 * math.radians(attack["angle_deg"]) * attack["radius_u"] ** 2
    raise ValueError(f"unknown telegraph shape {shape!r}")


def validate(data: dict) -> Reporter:
    r = Reporter("combat TTK / telegraph")
    combat, elyra, metrics = data["combat"], data["combat"]["elyra"], data["metrics"]

    r.check("loadout shape: exactly 3 skills + 1 ultimate, fixed elements",
            len(elyra["skills"]) == 3
            and all(s["element"] == "fixed" for s in elyra["skills"])
            and "ultimate" in elyra,
            f"skills={[s['id'] for s in elyra['skills']]}")
    r.check("resources separate; ultimate never below 1 HP",
            elyra["resources_separate"] == ["skill_cooldowns",
                                            "crystal_repair_energy",
                                            "ultimate_gauge"]
            and elyra["ultimate"]["min_hp_after"] == 1)
    bad_cd = [s["id"] for s in elyra["skills"] if not 4 <= s["cooldown_s"] <= 14]
    r.check("skill cooldowns within 4-14s", not bad_cd,
            f"cooldowns={[s['cooldown_s'] for s in elyra['skills']]}")

    dps_first = realised_dps(combat, "first_area")
    dps_full = realised_dps(combat, "full")
    r.check("realised DPS: full loadout > first-area loadout > 0",
            dps_full > dps_first > 0,
            f"first_area={dps_first:.1f} dps, full={dps_full:.1f} dps")

    for enemy in combat["enemies"]:
        ttk = enemy["hp"] / dps_first
        lo, hi = enemy["ttk_band_s"]
        r.check(f"TTK {enemy['id']} ({enemy['tier']}) in band",
                lo <= ttk <= hi,
                f"hp={enemy['hp']} ttk={ttk:.1f}s band=[{lo},{hi}]s @ {dps_first:.1f} dps")

    run = metrics["run_speed_u_s"]
    hero_r = metrics["hero_foot_radius_u"]
    reaction = metrics["reaction_allowance_s"]
    for enemy in combat["enemies"]:
        for atk in enemy["attacks"]:
            windup = atk["windup_s"]
            windup_ok = (0.65 <= windup <= 1.0) if atk["big"] else (0.38 <= windup <= 0.70)
            escape_time = (escape_distance_u(atk) + hero_r) / run
            fair = escape_time <= windup - reaction
            # Dash is a backup, never the only way out.
            dash_ok = metrics["dash_distance_min_u"] >= escape_distance_u(atk) + hero_r
            r.check(f"telegraph {enemy['id']}/{atk['id']} ({atk['shape']}) fair",
                    windup_ok and fair,
                    f"windup={windup}s escape={escape_distance_u(atk):.2f}u "
                    f"run-out={escape_time:.2f}s <= windup-reaction={windup - reaction:.2f}s; "
                    f"dash also escapes={dash_ok}")
            rec_lo, rec_hi = (0.7, 1.3) if enemy["tier"] == "boss" else (0.45, 0.90)
            r.check(f"recovery punish window {enemy['id']}/{atk['id']}",
                    rec_lo <= atk["recovery_s"] <= rec_hi,
                    f"recovery={atk['recovery_s']}s band=[{rec_lo},{rec_hi}]s")
            hits_survived = elyra["hp"] / atk["damage"]
            need = combat["min_hits_survived"][enemy["tier"]]
            r.check(f"hits survived vs {enemy['id']}/{atk['id']}",
                    hits_survived >= need,
                    f"{hits_survived:.1f} hits (hp {elyra['hp']} / dmg {atk['damage']}), need >={need}")

    arena = combat["arena"]["rect_u"]
    arena_area = (arena[2] - arena[0]) * (arena[3] - arena[1])
    boss = next(e for e in combat["enemies"] if e["tier"] == "boss")
    worst = max(telegraph_area_u2(a) for a in boss["attacks"])
    safe_fraction = 1 - worst / arena_area
    r.check("boss telegraph never covers arena: safe floor fraction",
            safe_fraction >= combat["arena"]["min_safe_floor_fraction"],
            f"arena={arena_area:.0f}u2 largest telegraph={worst:.1f}u2 "
            f"safe={safe_fraction:.0%} need >={combat['arena']['min_safe_floor_fraction']:.0%}")
    # Arena must fit dash + slam radius + 1 hero width of safe floor.
    slam_r = max(a.get("radius_u", 0) for a in boss["attacks"])
    arena_w = arena[2] - arena[0]
    r.check("boss arena width >= dash + slam radius + hero width",
            arena_w >= metrics["dash_distance_max_u"] + slam_r + metrics["hero_diameter_u"],
            f"arena width={arena_w}u need>={metrics['dash_distance_max_u'] + slam_r + metrics['hero_diameter_u']:.2f}u")

    caps = combat["caps"]
    cap_fail = []
    for enc in data["encounters"]:
        if enc["live_enemies"] > caps["max_live_normal"] and enc["id"] != "clearing_boss":
            cap_fail.append((enc["id"], "live"))
        if enc.get("boss_adds", 0) > caps["max_boss_adds"]:
            cap_fail.append((enc["id"], "adds"))
        if enc["simultaneous_telegraphs"] > caps["max_simultaneous_telegraphs"]:
            cap_fail.append((enc["id"], "telegraphs"))
        if enc["melee_tokens"] > caps["max_melee_tokens"]:
            cap_fail.append((enc["id"], "tokens"))
    r.check("encounter caps: <=6 live, <=3 telegraphs, <=4 boss adds, <=2 melee tokens",
            not cap_fail, f"failures={cap_fail}")
    return r


if __name__ == "__main__":
    raise SystemExit(run_module("combat TTK / telegraph", validate))
