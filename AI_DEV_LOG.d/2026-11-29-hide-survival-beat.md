### 2026-11-29 — Hide-and-seek beat: survive a Shadow search — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `HideBeat` (pure rules) and `HideSurvivalBeat` (runtime object in the School scene). If Nour is hidden when the Shadow starts a Search, or slips into a spot during it, and she is still hidden when the Search ends without a chase, she gets a Bright Idea Meter reward and a message; leaving the spot, a chase or a catch gives nothing. The reward tapers (100%, 75%, 50%, then 25%) so hiding is not a farm. New `GameEvents.HideSurvived`, new `GameConfig.hideSurvivalMeterBonus` (default 12), 18 tests.
- Agent design calls, flagged for the owner: bonus 12 and the taper, the message wording (EN/AR), and that leaving the spot cancels the reward.
- Not done: no scene change, no audio cue yet (the cue router can hook `HideSurvived` later). Never played; the Shadow AI timing was not observed.
- Test result: pending CI.
