### 2026-11-29 — Stuck-player nudge (how to escape) — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `StuckNudge` (pure schedule and next-step choice), `StuckNudgeRunner` (idle counter, created by `GameManager.Awake`), `StuckNudgeTests`. After 2.5 minutes with no progress the objectives panel peeks; later, every 4 minutes, a chalk line shows the next open step (reusing the translated objective lines); at most 6 nudges. It does not count during pause, story conversation, hiding or a chase.
- What I changed myself: nothing; the thresholds are an agent design call, flagged for the owner to override (`StuckNudge.FirstNudgeSeconds`).
- Teach-back check: the runner reuses `HUDController.ObjectiveLines`, so the nudge and the Tab list can never disagree.
- Test result: pending CI. The runtime path (Update, HUD peek, chalk message) is not seen in the editor or on a device.
