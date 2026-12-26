# Skill dependencies

```
Neonyne decisions / gdd-canon / handoff docs   (project authority)
        ^ referenced by
eclipsia_game_dev ---- canon/specs/budgets ----> level_design (Eclipsia numbers)
        |                                        unity_android_game_builds (budgets)
        +---- domain acceptance ----> game_making_workflow (tickets/review/gates)
level_design -------- method -------> eclipsia_game_dev/isometric-merge, design-specs (deltas)
unity_android ------- packaging ----> eclipsia performance-and-packages, unity-6000.3-notes
game_making_workflow - process -----> all (dispatch, review, release gate)
```

Rules: full rule lives with its owner; others keep a one-line pointer + domain delta. No circular mandatory loads: entry files never require reading another skill's whole folder. Templates/scripts are loaded/run on demand only. External provenance: each skill's `THIRD_PARTY.md` (unity skill: none yet — gap recorded in audit).
