### 2026-11-29 — Wing puzzle contract tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `WingPuzzleContractTests` (21 tests) for all seven wing puzzles: answer data is reachable and well formed (chalk sums complete to the code, permutations, Arabic lists match English, no puzzle solved on sight), and Solve / RestoreSolved leave the world in the right state (drawer, tray, hatch, reward) with no events on restore.
- Not covered: the overlays (they need a Canvas). Nothing seen in the editor.
- Test result: pending CI.
