### 2026-11-29 — Order overlay tests and a reopen fix — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `OrderOverlayTests` (13 tests) drive the real first-aid board: bad boards refused, labels follow the display order, correct taps lock and number, a wrong tap resets everything, locked taps are ignored, the busy success beat, hints, language switch, lock release.
- Bug found while writing them and fixed (1 line in `OrderUIController.Show`): reopening the board after closing mid-sequence kept last run's locked step buttons, so with the step counter back at 1 the player could face a dead first step until a wrong tap reset it. Show now re-enables every step button. Found by reading the code; not seen in the game.
- Test result: pending CI.
