### 2026-11-29 — Optics overlay tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `OpticsOverlayTests` (12 tests) drive the real optics bench board: bad boards refused, quarter-turn wrap, the diagram line, a wrong alignment fizzles and calls the wrong hook every time, the busy success beat, reopen reset, hints, close, language switch with fallback, lock release. The reopen check found no bug here.
- Not covered: the stage lights (sequence) overlay, because it stays busy until a coroutine playback ends and EditMode does not run coroutines. Number and Enter keys, and the solved callback. No production code changed.
- Test result: pending CI.
