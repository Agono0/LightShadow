## 2026-11-29 - Side chapter progress in saves + third chapter (lightshadow execution)
- `ChapterTracker.ExportJson/ImportJson` store step counts per chapter id under the `side_chapters` contrib key (SaveCaptured/SaveApplied). Matched by id, clamped, bad JSON resets. Old saves have no key and start fresh.
- Third default chapter "Close Calls".
- Not editor-verified; CI is the only signal.
