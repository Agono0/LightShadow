### 2026-11-29 — Coverage batch 2: scenes, dawn lights, hiding state — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `SceneNamesBuildSettingsTests` (names match Build Settings, bootstrap first, no raw-string scene loads), `DawnRiserTests` (light capture, glow lookup), `HidingSystemStateTests` (reset, no-player safety, breath fallbacks equal the GameConfig defaults). Test-only.
- What I changed myself: nothing yet.
- Teach-back check: fallbacks hard-coded in HidingSystem are pinned to GameConfig so one cannot drift from the other.
- Test result: pending CI. Not seen in the editor or on a device.
