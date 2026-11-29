### 2026-11-29 — Doc link guard — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `DocLinksTests` fails on any broken relative markdown link in README.md or Docs/*.md (checked by script first: 37 files, none broken today). Corrected the test count in `PROJECT_STATE.md` (CI ran 707 cases on 2026-11-29; it said about 360).
- Test result: pending CI.
