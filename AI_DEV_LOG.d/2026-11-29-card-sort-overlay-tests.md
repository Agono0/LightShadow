### 2026-11-29 — Card sort overlay tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `CardSortOverlayTests` (12 tests) drive the real library catalogue board: bad boards refused, first card and drawer labels, filing advances the card, a wrong drawer keeps the card and calls the wrong hook, the busy success beat, reopen reset, hints, close, language switch with English fallback, lock release. Read the code for the reopen bug found in the first-aid board: this overlay does not have it.
- Not covered: number-key entry and the solved callback. No production code changed.
- Test result: pending CI.
