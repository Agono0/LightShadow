### 2026-11-29 — Gamepad rumble — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `GamepadRumble` (pad motors with a linear fade on unscaled time, zeroed on disable/quit, weaker pulses never cut stronger ones). `HapticsService.Light/Heavy` now also rumble a connected pad, plus a new `HapticsService.Hit()` fired on a survived wraith strike (`PlayerHealth.ApplyHit`). 7 tests on the pure helpers and presets, and a no-pad no-op check.
- Agent design calls, flagged for the owner: the three presets (light 0/0.35/0.12s, hit 0.55/0.35/0.30s, heavy 0.9/0.7/0.6s), and that the existing Haptics setting also gates pad rumble. That settings row is hidden on desktop, so a desktop pad player cannot turn rumble off yet (default on).
- Not verified: needs a real pad; never run in an editor.
- Test result: pending CI.
