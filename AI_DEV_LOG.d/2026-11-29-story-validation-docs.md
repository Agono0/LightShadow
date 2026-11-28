## 2026-11-29 story validation tests, ending formula seam, docs refresh (feat/story-validation-docs)
- New StoryGraphValidationTests: unique ids, ids match asset names, every link resolves, every node reachable by trigger or link (ending nodes exempt), timed choices have a timeout, trigger ordinals in range, ending nodes name a known ending, every required flag is set somewhere, every line and choice has Arabic.
- StoryDirector.ChooseEnding: the D13 formula extracted as a pure static function (same logic and order), with StoryEndingAndStateTests for every threshold, plus state-blob round trip, accuracy and calm mapping.
- StoryDirector.DeserializeState no longer throws on a damaged blob; it logs a warning and starts the story fresh (test added).
- Docs: PROJECT_STATE rewritten to main 3f59142 (v0.1-playtest, story, voice, puzzles, saves, known issues, human-only list); TASKS credits and props items reconciled; ROADMAP pointer banner.
- Peer-style note: nothing here was run in the editor. CI is the only signal.
- Docs/PLAYTEST_CHECKLIST.md: controls table taken from the source plus a per-system checklist for people installing v0.1-playtest.
- MenaceDirector.RiseFor: the pressure rule as a pure function; MeterAndMenaceTests cover BrightIdeaMeter arithmetic and beam mapping plus the menace rule and gauge restore.
- FlashlightBatteryTests, NoiseAndLitZoneTests: battery state rules, noise bus, lit-zone clamp.
- Test helper UnityMessages: EditMode does not run Awake/OnEnable on script-added components, so lifecycle-dependent tests call them explicitly (the first CI run of the noise and lit-zone tests showed it).
