### 2026-11-29 — Adaptive assist after repeated strikes, plus more audio cue triggers — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `AssistRules`/`AssistDirector`: strikes are counted since the last checkpoint; the third strike shows a kind message, the fifth lifts the Bright Idea Meter to a floor (50%) and asks for a hint. Each step fires once per stretch, a checkpoint resets it, and 0 turns it off. New `GameEvents.AssistGiven`, `GameConfig.assistOfferStrikes/assistHelpStrikes/assistMeterFloor`. The audio cue router gets `hide_survived`, `item_added:<id>` (medkit, master key) and `assist_given:<level>` triggers, with 4 new voice cue ids in `Docs/AUDIO_CUE_ROUTER.md`. 10 tests (9 assist, 1 cue table).
- Agent design calls, flagged for the owner: 3 and 5 strikes (a single death is two strikes), the 50% floor, message wording (EN/AR), draft cue lines. The game stays at fixed medium difficulty; this only nudges after repeated failure and can be turned off with 0.
- Not done: never played; the timing against the catch fade was not observed (the assist waits 4 s).
- Test result: pending CI.
