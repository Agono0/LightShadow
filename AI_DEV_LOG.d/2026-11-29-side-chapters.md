## 2026-11-29 - Data-driven side chapters (lightshadow execution)
- New `SideChapters.cs`: JSON-defined optional chapters (steps = cue-router trigger + count, any order), tracker, runtime director (School scene, no scene edit), HUD line, meter reward and message on completion. `Resources/Chapters/side_chapters.json` (same shape) can override the built-in defaults.
- `GameTriggerBus` re-publishes the audio cue router's triggers; `GameEvents.ChapterProgressed/Completed` added.
- Not seen in the editor or on a device. CI is the only signal. Progress is per run, not saved (owner call).
