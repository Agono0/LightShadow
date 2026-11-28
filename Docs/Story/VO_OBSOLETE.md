# Obsolete voice-over (Egyptian story pass)

The story text was rewritten (Nour's night in a Shubra school, Abla Fatma's riddle cards, the Forgotten who keeps unanswered names). Every clip under `Assets/_Project/Resources/VO/EN` and `Assets/_Project/Resources/VO/AR` voices the **old** text and is obsolete: 91 EN and 91 AR `.ogg` files (`VO_SN_*`, including the `_C1/_C2/_C3` choice variants and the 14 `VO_SN_Ending_*` lines). The game no longer loads from `Resources/VO`; it loads `Resources/VOEG/<AR|EN>/VO_<id>.ogg` (see `VoiceoverPlayer.VoRoot`). The old files are kept in the repo for reference and the existing asset-coverage tests; delete them once the new recordings are in.

New recordings needed: see `Docs/Story/VO_RECORDING_SHEET.csv` (65 Arabic lines). TTS is off (`StoryTeller.TtsEnabled = false`), so unrecorded lines are subtitle-only.

Old files made obsolete: all of the above. The unchanged ids (`VO_SN_*`) keep the same names in the new folder.

## Update: generated voice (2026-11-28)
Ziad did not record. On the user's word (and his approval of the samples) the 65 Arabic lines were generated with the same synthetic Gemini TTS voices used for the first voice pass (Nour = Leda, Mama = Gacrux, the Forgotten = Enceladus, Narrator = Schedar), converted to mono ogg and shipped as `Resources/VOEG/AR/*.ogg`. Any credit or doc must say "synthetic voice". `StoryTeller.TtsEnabled` stays false. A human recording can replace any file later by name. Sheet: `VO_RECORDING_SHEET.csv`.
