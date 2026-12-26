"""Negative tests: each validator must FAIL on deliberately broken data.

Run: python3 -m unittest test_validators -v   (from this directory)
"""
from __future__ import annotations

import copy
import pathlib
import sys
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import validate_camera
import validate_collision_sorting
import validate_combat
import validate_greybox
from validator_common import csharp_balance, load_data


class ValidatorNegativeTests(unittest.TestCase):
    def setUp(self):
        self.data = load_data()

    def test_shipped_data_passes_everything(self):
        for module in (validate_greybox, validate_collision_sorting,
                       validate_camera, validate_combat):
            self.assertTrue(module.validate(copy.deepcopy(self.data)).ok,
                            module.__name__)

    def test_soft_lock_grant_behind_own_gate_fails(self):
        data = copy.deepcopy(self.data)
        # Move the Dawnbrand grant into the clearing, behind its own gate.
        for node in data["nodes"]:
            if node["id"] == "sanctuary":
                node["grants"] = []
            if node["id"] == "clearing":
                node["grants"] = ["dawnbrand_resonance"]
        self.assertFalse(validate_greybox.validate(data).ok)

    def test_walled_off_route_fails(self):
        data = copy.deepcopy(self.data)
        rows = [list(r) for r in data["grid"]["rows"]]
        for y in range(data["grid"]["height"]):  # wall across the south road
            rows[y][20] = "#"
        data["grid"]["rows"] = ["".join(r) for r in rows]
        self.assertFalse(validate_greybox.validate(data).ok)

    def test_blocker_on_critical_path_fails(self):
        data = copy.deepcopy(self.data)
        wagon = next(p for p in data["props"] if p["id"] == "wagon_south")
        wagon["at"] = [24.5, 28.5]  # parked on the path centreline
        self.assertFalse(validate_collision_sorting.validate(data).ok)

    def test_telegraph_band_below_floor_fails(self):
        data = copy.deepcopy(self.data)
        data["depth_bands"] = ["telegraph", "floor", "decal", "ysorted",
                               "vfx", "floating_text", "ui"]
        self.assertFalse(validate_collision_sorting.validate(data).ok)

    def test_oversized_half_view_fails_landmark_or_clamp(self):
        data = copy.deepcopy(self.data)
        # A view taller than the level can never satisfy clamp-inside.
        data["metrics"]["camera"]["half_view_u"] = [9.0, 40.0]
        self.assertFalse(validate_camera.validate(data).ok)

    def test_unfair_telegraph_fails(self):
        data = copy.deepcopy(self.data)
        boss = next(e for e in data["combat"]["enemies"] if e["tier"] == "boss")
        boss["attacks"][0]["windup_s"] = 0.40  # slam too fast to run out of
        boss["attacks"][0]["big"] = False
        self.assertFalse(validate_combat.validate(data).ok)

    def test_ttk_out_of_band_fails(self):
        data = copy.deepcopy(self.data)
        boss = next(e for e in data["combat"]["enemies"] if e["tier"] == "boss")
        boss["hp"] = 20000
        self.assertFalse(validate_combat.validate(data).ok)

    def test_encounter_cap_breach_fails(self):
        data = copy.deepcopy(self.data)
        data["encounters"][1]["simultaneous_telegraphs"] = 5
        self.assertFalse(validate_combat.validate(data).ok)


class CSharpBalanceTests(unittest.TestCase):
    """QC-09: braces in strings/comments/chars must not false-fail, and
    genuinely unbalanced code must still fail (mutation check)."""

    def test_braces_in_literals_and_comments_ignored(self):
        src = (
            'class A { string s = "}{("; char c = \'{\'; // caller\'s }\n'
            '  string url = "http://x/{y}"; /* } ( */ string v = @"a""}";\n'
            '  string i = $"hp {Hp} }}"; }'
        )
        self.assertEqual(csharp_balance(src), (0, 0, 0))

    def test_unbalanced_code_fails(self):
        self.assertNotEqual(csharp_balance("class A { void M() { }"), (0, 0, 0))
        self.assertNotEqual(csharp_balance("class A { int[] a = new int[2; }"),
                            (0, 0, 0))


if __name__ == "__main__":
    unittest.main()
