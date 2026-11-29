### 2026-11-29 — Circuit overlay tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `CircuitOverlayTests` (14 tests) drive the real gate breaker board (the last step before the exit gate): bad boards refused, labels with key hints, terminal before feed is a prompt not a mistake, right pair locks both buttons, a wrong pair costs no progress and drops the held feed, locked buttons ignored, the busy success beat, reopen reset (locks, progress, held feed), hints, language switch, lock release. This overlay already resets its state on reopen; the tests pin that.
- Not covered: Q/W/E and number keys, and the solved callback. No production code changed.
- Test result: pending CI.
