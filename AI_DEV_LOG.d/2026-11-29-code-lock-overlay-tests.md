### 2026-11-29 — Code lock overlay tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `CodeLockOverlayTests` (10 tests) drive the real CodeLockUIController with a bare panel: invalid codes refused, +/- wrap, wrong code callback and open state, the busy success beat (close disabled, wheels frozen), close button, hints, reopen reset, language switch, lock release on destroy.
- Not covered: keyboard entry and the solved callback (legacy Input and a coroutine do not run in EditMode). No production code changed.
- Test result: pending CI.
