### 2026-11-29 — Audio snapshot routing and ending-cue tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `AudioSnapshotRoutingTests` covering the Shadow-state to snapshot map, blend times (chase attack versus release tail), the Hide > Dawn > FSM priority, and the ending-id to music-cue map checked against `StoryConfig` defaults. Test-only.
- What I changed myself: nothing yet.
- Teach-back check: the private routing helpers are reached by reflection so production visibility is unchanged.
- Test result: pending CI. Not heard in the editor or on a device.
