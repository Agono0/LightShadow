## 2026-11-29 - Data-driven trigger toasts (lightshadow execution)
- `TriggerToasts.cs`: JSON rules map cue triggers (GameTriggerBus) to EN/AR HUD messages with cooldown and chance; pure parser and gate, runtime director in the School scene. `Resources/Toasts/trigger_toasts.json` overrides the defaults.
- Not editor-verified; CI is the only signal. Depends on #165 (GameTriggerBus, SideChapterData.Matches).
