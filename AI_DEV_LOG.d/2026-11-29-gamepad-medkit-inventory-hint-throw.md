### 2026-11-29 — Gamepad parity: medkit, inventory, hint, throw — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: four actions that existed only on keyboard or touch now work on a gamepad: D-pad up uses a medkit, D-pad right opens the inventory, D-pad down asks for a hint, left trigger throws the carried prop. The medkit logic moved into one `PlayerHealth.UseMedkitWithMessage()` shared by the M key and the pad (same behaviour and messages as before). `MedkitUseTests` (5 tests).
- Agent design call, flagged for the owner: the bindings. Free controls only (Y focus, X flashlight, B hide, A interact, Select objectives, Start pause, right trigger crank were already taken). The how-to-play card still lists keyboard keys only (blind layout risk).
- Not covered: the pad button polling itself needs a real pad; never run.
- Test result: pending CI.
