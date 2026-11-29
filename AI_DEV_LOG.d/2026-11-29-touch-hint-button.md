### 2026-11-29 — Touch HINT button — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `TouchButton.Kind.Hint` (appended last) calling `HintService.RequestHint()` like the H key, a HINT button in the mobile layout (SceneBuilderUI, second row left of CROUCH), and tests pinning the serialized Kind values.
- Agent design call, flagged for the owner: button position (-496, 168) and label. Layout was not seen on a device or in the editor; the position may need a nudge.
- Test result: pending CI.
