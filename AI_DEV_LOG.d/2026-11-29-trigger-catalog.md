## 2026-11-29 - Trigger catalog + chapter_done cue (lightshadow execution)
- `TriggerCatalog` lists the triggers the game can raise; tests check that the default cue, toast and side-chapter tables only use known ones and have EN+AR text, so a JSON typo fails CI.
- `AudioCueRouter` raises `chapter_done:<id>` on ChapterCompleted; default voice cue `VO_Cue_ChapterDone` (plays only when the clip exists) and a gate_powered toast. Chapters can chain on `chapter_done:*`.
- Not editor-verified; CI is the only signal. Depends on the chapter-save PR (stacked).
