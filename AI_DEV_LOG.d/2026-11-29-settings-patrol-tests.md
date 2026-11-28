### 2026-11-29 — PatrolRoute and GameSettings store tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `PatrolRouteTests` (wrap-around, nearest waypoint, destroyed waypoints, ties) and `GameSettingsStoreTests` (clamps, wrap, toggles, PlayerPrefs persistence, Changed event). Test-only, uncompiled locally; CI is the compile signal.
- What I changed myself: nothing yet.
- Teach-back check: GameSettings setters that touch the render pipeline are left out of EditMode tests on purpose.
- Test result: pending CI. Not verified in the editor or on a device.
- Also added `QuestionBankQualityTests` (repeated text, act coverage per subject, answer-slot spread, explanations). Finding: of 132 questions, the correct answer is slot B in 56, C in 41, A in 27 and D in only 8, so the bank is guessable. Not changed here: the quiz passes option indices to recap and callbacks, and rotating the data needs a content pass that keeps "none of the above" style options last.
