### 2026-11-29 — Gamepad objectives button and dead-zone tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: Select/Back on a gamepad now toggles the objectives list (Tab and the touch TASKS button already did; pad players had no way to ask "what now?", which matches the Nov 28 "how to escape isn't clear" feedback). The dead zone became a pure static function with a clamp against divide-by-zero; `GamepadDeadZoneTests` (8 tests) cover it.
- Agent design call, flagged for the owner: Select/Back was chosen because Y is the focus beam, X the flashlight, B hide, Start pause. The how-to-play card was not changed (blind layout risk); it still lists Tab only.
- Test result: pending CI. The button path needs a real pad and was never run.
