### 2026-11-29 — Data-driven audio cue router (voice and SFX hooks) — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `AudioCueTable` (JSON rules, wildcard matching, cooldown/chance gate, menace hysteresis), `AudioCueRouter` (runtime object in the School scene that listens to puzzle, enemy, menace, caught, fuse, gate and dawn events), `VoiceoverPlayer.Has/IsSpeaking`, a doc with the 12 voice cue ids and draft EN/AR lines, and 23 tests.
- Agent design calls, flagged for the owner: the default rule set (which events speak, cooldowns, chances), the menace marks (70% up, 40% down), the draft cue wording, and "voice cues never interrupt a story line".
- Not verified: playback was never heard; no cue clips exist yet, so voice cues do nothing until files are added. Two SFX rules use existing ids.
- Test result: pending CI.
