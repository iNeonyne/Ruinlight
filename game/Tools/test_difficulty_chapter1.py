"""Negative tests: broken presets/chain must FAIL the validator.

Run: python3 -m unittest test_difficulty_chapter1 -v   (from this directory)
"""
from __future__ import annotations

import copy
import pathlib
import sys
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import validate_difficulty_chapter1 as v


class DifficultyChapter1Tests(unittest.TestCase):
    def setUp(self):
        self.presets = v.parse_presets(
            v.DIFFICULTY_CS.read_text(encoding="utf-8"))
        self.caps = v.parse_caps(
            v.DIFFICULTY_CS.read_text(encoding="utf-8"))
        self.steps = v.parse_chain(
            v.CHAPTER1_CS.read_text(encoding="utf-8"))

    def test_shipped_data_passes(self):
        self.assertTrue(v.validate_presets(self.presets, self.caps).ok)
        self.assertTrue(v.validate_chain(self.steps).ok)

    def test_one_shot_cap_fails(self):
        caps = dict(self.caps, MaxSingleStrikePercent=1.20)
        presets = copy.deepcopy(self.presets)
        presets["Hard"]["DamageTaken"] = 4.0
        self.assertFalse(v.validate_presets(presets, caps).ok)

    def test_sub_floor_windup_multiplier_fails(self):
        presets = copy.deepcopy(self.presets)
        presets["Hard"]["Windup"] = 0.50
        self.assertFalse(v.validate_presets(presets, self.caps).ok)

    def test_hp_sponge_hard_fails(self):
        presets = copy.deepcopy(self.presets)
        presets["Hard"]["EnemyHp"] = 2.0
        self.assertFalse(v.validate_presets(presets, self.caps).ok)

    def test_boss_before_dawnbrand_fails(self):
        steps = copy.deepcopy(self.steps)
        steps[2], steps[4] = steps[4], steps[2]
        self.assertFalse(v.validate_chain(steps).ok)

    def test_drafted_dialogue_fails(self):
        steps = copy.deepcopy(self.steps)
        steps[0]["dialogue"] = "Elyra: where am I?"
        self.assertFalse(v.validate_chain(steps).ok)


if __name__ == "__main__":
    unittest.main()
