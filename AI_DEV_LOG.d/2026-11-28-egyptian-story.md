# 2026-11-28 Egyptian story rewrite (draft, peer-prepared, uncompiled)

- Rewrote all story node text (EN key + Egyptian Arabic) in `SceneBuilderStory.cs`, `Data/Story/SN_*.asset`, `StoryStrings.cs`; fragment texts and plaque in `SceneBuilderScenes.cs` + `Localization.cs`; the 14 ending cinematic lines. Node ids, flags, stats, fragment names (save ids) and quiz data untouched, so no validator changes.
- Voice: `VoiceoverPlayer.VoRoot = "VOEG"` (old `Resources/VO` clips voice old text and are ignored); `StoryTeller.TtsEnabled = false` (no TTS); fragments play `VO_<object name>`, endings `VO_END_<endingId>`.
- Docs: STORY_BIBLE (rewrite section), VO_RECORDING_SHEET.csv + RECORDING_BRIEF_ZIAD.md, VO_OBSOLETE.md.
- Unverified: nothing compiled or seen in Unity; scenes need BuildAllBatch to pick up the new fragment text (CI builds do).
