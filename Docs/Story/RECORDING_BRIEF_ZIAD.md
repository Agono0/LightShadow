# Recording brief for Ziad: LightShadow, Egyptian story pass

Thank you for doing the voice. Record **Arabic only, Egyptian colloquial (Cairo)**. English is not needed in this pass. There is **no TTS** in the game: until a line is recorded, the game just shows the subtitle.

The full line list (file name, exact Arabic text, English meaning, direction, order) is in `VO_RECORDING_SHEET.csv`. This file explains how to perform it. 65 lines in total, sorted by priority (P1 first).

## The story in 5 lines (so you know what you are saying)
Nour (19) sneaks into her late mother's school in Shubra the night before it is demolished, to take home her mother's memory box. Her mother, Abla Fatma, a teacher for 30 years, left a last treasure hunt: seven riddle cards hidden in the school. A presence called **المنسي (the Forgotten)** haunts the halls: it keeps the names nobody ever answered on the roll call. Nour restores the lights (fuses), finds the cards, and at the gate calls the roll for the Forgotten. The moral: *what you learn is a lamp; it only grows when you share it, and nobody is forgotten while someone says their name.* Horror here is sad and quiet, never gore.

## Voices
| Character | Who | Age / register | Tone and pacing |
|---|---|---|---|
| Nour | the player character, her inner voice | young woman, 19, Cairo colloquial, educated, natural | Intimate and close, mostly low volume, not theatrical. Dry humour when scared. Moderate pace, long pauses where there are "..." or full stops. Voice may crack on grief lines but never cry out loud. |
| Mama (Abla Fatma) | Nour's mother, a memory heard in her head | woman in her 50s, warm teacher, Cairo colloquial ("يا حبيبتي") | Warm, smiling, patient, proud. Slightly slower than Nour. Record dry; we add a distant echo. |
| المنسي (the Forgotten / the Shadow) | the haunting | no clear age or gender; an old, tired, polite voice | Whispered, breathy, hollow, never shouting. Slow, fragile, like many people speaking through one throat. When it says "حاضر" it should sound relieved. Record a close whisper take; we layer and process. |
| Narrator | the storyteller (short narration lines, ending lines) | calm adult, neutral Cairo accent | Low, steady, warm. No drama. Let silences breathe. |
| Amm Sayed (the caretaker) | only mentioned in text | | **No lines in this pass.** Nothing to record. If you want, tell us and we can give him a line later. |

## How to record
- Quiet room, soft furnishings (a closet full of clothes is perfect). No fan, no AC, no music, no reverb.
- Close mic, about a hand's width (10 to 15 cm) from the mouth, pop filter if you have one. Phone voice recorder is OK if the room is quiet; hold it steady.
- Whisper lines (the Forgotten, the quiet Nour lines) must still be clean: get close, lower the level, do not add noise reduction.
- Leave about 0.5 second of silence before and after each line. One line per file, no slates inside the file. If a take is bad, just record it again and send the best one.
- Do not read the English meaning. Read the Arabic exactly as written; if a word feels unnatural in your mouth, say it your way and tell us which line, we will change the text.
- Do not process the audio (no autotune, no compression). We handle volume and effects.

## Format and file names
- **WAV, 48 kHz, 16-bit, mono** (OGG or M4A also fine if WAV is hard; we convert).
- File name is exactly the `file_name` column of the sheet, for example `VO_SN_Act1_01.wav`. Do not rename, do not add spaces.
- Send in priority order: finish all **P1** first (opening, the seven cards, endings), then P2.

## Where to send
Zip the files and send them back to us through the Instinct chat (i2i). We import them into `Assets/_Project/Resources/VOEG/AR/` and the game picks them up by name. Tell us which lines are done so we can mark them in the CSV.

## What is NOT recorded
- Player choice buttons (the options the player taps) are text only.
- The old recordings in `Resources/VO` are now obsolete and are no longer played.

## Priority order
1. **P1**: opening scene (`VO_SN_Act1_01` to `VO_SN_Act1_05`), the 7 cards (`VO_Fragment_*`), the Act 3 promise and Mama's closing line (`VO_SN_Act3_08`, `VO_SN_Act3_09`), the four closing lines (`VO_END_*`), and the 14 ending cinematic lines (`VO_SN_Ending_01` to `14`).
2. **P2**: all the remaining story nodes (Shadow encounters, fuse reactions, dawn run).

## Line by line (summary, full text in the CSV)

**1. VO_SN_Act1_01** (Nour, P1). Gate has just slammed. Low, dry humour hiding fear. Pause after "طبعًا".

> البوابة اتقفلت ورايا. طبعًا. المدرسة دي مبتفتحش على آخرها غير في آخر ليلة ليها.

**2. VO_SN_Act1_01b** (Nour, P1). Gathering courage, practical, quiet. Last sentence like a promise to herself.

> تلات أجنحة، وتلات علب فيوزات، وآخر لعبة كنز عملتها: كروت فزاير مستخبية في كل ركن في المدرسة. اللوادر جاية مع الفجر. ماشي. أوضة أوضة.

**3. VO_SN_Act1_02** (Nour, P1). Reading Mama's card: first read it in Nour's voice, then the quoted card words softer, as if hearing Mama. Voice cracks slightly on "تعالي". Do not overact.

> على مكتبها: صندوق الذكريات الفاضي، وكارت بخط إيدها. "آخر لعبة كنز يا نور. حلّي فزايري وهاتيني البيت."

**4. VO_SN_Act1_02b** (Nour, P1). Determined, steady, a little proud.

> ستة كروت فزاير، وتلات علب فيوزات، وبوابة واحدة. عارفة شكل الليلة دي. كانت بتدرّبني عليها كل يونيو.

**5. VO_SN_Act1_03** (Mama (Abla Fatma), P1). Mama, warm and teasing, like explaining to a child. Smile.

> الأول نصلّح النور وبعدين نقرا يا حبيبتي. المدرسة زي الفزورة: حتة حتة، مش لقمة واحدة.

**6. VO_SN_Act1_03a** (Nour, P1). Soft, nostalgic, slow.

> نور دافي على ملايات بيضا. فصلها كان ريحته كده: طباشير وفل وشاي بلبن برد على المكتب.

**7. VO_SN_Act1_03b** (The Forgotten (Shadow), P1). Narration, creeping and polite-creepy. Slow down on "بأدب".

> واقف في آخر الطرقة زي اسم محدّش بيرد عليه في الغياب. الكشاف بيلمسه فيتزحلق بعيد. بأدب.

**8. VO_SN_Act1_04** (Nour, P1). Guilt and tenderness. "أنا متأخرة أربع سنين" quiet and low.

> الفاصل جوه كتاب مرجّعتوش للرف. بخط إيدها: "يترجّع يوم الخميس." اللي بتستلفه بترجّعه لما تعلّمه لحد تاني. أنا متأخرة أربع سنين.

**9. VO_SN_Act1_04b** (Mama (Abla Fatma), P1). Mama, short and proud, one calm breath.

> كارت المكتبة مفتاح عمره ما بيصدّي.

**10. VO_SN_Act1_05** (Nour, P1). Young woman, 19, tired and brave.

> ورقة امتحاني. قلم أحمر في أولها: "أنتِ بتشوفي أكتر من اللي فاكراه." صحّحت ستين ورقة في الأسبوع ده، وفضلت فاكرة ورقتي.

**11. VO_SN_Act3_08** (Nour, P1). Nour, solemn, about to promise aloud. Quiet and clear.

> المقبض بارد ومتلهّف. قبل ما أدوّره: وعد واحد بصوت عالي، لأن المدرسة سامعة، والمدارس بتسجّل.

**12. VO_SN_Act3_09** (Mama (Abla Fatma), P1). Mama, proud, warm, a little teary. The most important Mama line. Slow.

> يلا بقى. اللي بتتعلمه ده قنديل: كل ما تقسمه ينوّر أبعد.

**13. VO_END_Dawnless** (Narrator, P1). Hushed, final, almost a whisper.

> الليل خلص. والمدرسة محتفظة باللي معرفتش تشيله.

**14. VO_END_FullRecovery** (Narrator, P1). Warm, relieved, dawn light in the voice. Short, one breath.

> ست حاجات، وكل إجابة في مكانها. الصندوق مليان، والصبح سايبها تشيله.

**15. VO_END_HollowEscape** (Narrator, P1). Cold, flat, a little empty.

> البوابة، والصبح، والطريق. والصندوق مش واخد من وزنها حاجة.

**16. VO_END_PartialMemory** (Narrator, P1). Bittersweet, steady, hopeful at the very end.

> أنقذت اللي قدرت تشيله. شوية من الصوت راح، مش كله.

**17. VO_Fragment_Bookmark** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 1، جوه كتاب من المكتبة: "اللي بتتعلمه قنديل." ماما كبست فلّة هنا في أسبوع دخولي المدرسة.

**18. VO_Fragment_Optics** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 2، مدبّس في دولاب البصريات: "متحطهوش في درج. النور بيمشي في خطوط مستقيمة، والحكايات كمان."

**19. VO_Fragment_Jasmine** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 3، ورا صورة الدكة دي: "اسقيه زي الفل." مقشة عم سيد ظاهرة في ركن الصورة.

**20. VO_Fragment_ExamPaper** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 4، بالقلم الأحمر على ورقة امتحاني القديمة: "أنتِ بتشوفي أكتر من اللي فاكراه. اقراه بصوت عالي، حتى لأوضة فاضية."

**21. VO_Fragment_Programme** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 5، على البرنامج جنب اسمها، التالت من تحت: "نادي كل اسم."

**22. VO_Fragment_HealthChart** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 6، تحت رسمة دراع مربوطة: "قسّمه ومش هيخلص. الأول الإيدين، دايمًا الإيدين."

**23. VO_Fragment_Mug** (Nour (reading the card), P1). Nour reads the card, then Mama's quoted line sounds in her head: say the quoted words softer and warmer, in Mama's cadence. About 6-10 seconds. Intimate.

> الكارت 7، متساب في المج على الحوض: "سيب النور منوّر للي جايين بعدك."

**24. VO_SN_Ending_01** (Narrator, P1). Calm storyteller, low and steady, neutral warm Cairo accent.

> البوابة بتتقفل وراها. صوت صغير: مزلاج، وبعدين جرس جوه بيرن مرة واحدة لوحده.

**25. VO_SN_Ending_02** (Nour, P1). Young woman, 19, tired and brave.

> ست قطع. خط إيدها. قلمها الأحمر. الكوب اللي فيه شرخ ومقدرتش ترميه.

**26. VO_SN_Ending_03** (Nour, P1). Young woman, 19, tired and brave.

> رجعت عشان ماما، والمدرسة حاولت تحتفظ بالدفتر.

**27. VO_SN_Ending_04** (Mama (Abla Fatma), P1). Mama, the moral line. Slow, clear, loving.

> اللي بتتعلمه قنديل. كل ما تقسمه ينوّر أبعد.

**28. VO_SN_Ending_05** (Narrator, P1). Calm storyteller, low and steady, neutral warm Cairo accent.

> على الرصيف بتفتح الصندوق وبتقرا الكروت بصوت عالي. مفيش حاجة جواه بتنوّر. ومفيش حاجة محتاجة.

**29. VO_SN_Ending_06** (The Forgotten (Shadow), P1). Shadow, small and sad, almost to itself.

> محدّش نادى اسمي أبدًا.

**30. VO_SN_Ending_07** (Nour, P1). Nour answers gently, not angry; she is offering, not fighting.

> يبقى أنا هنادي. عليكم كلكم. بصوت عالي لحد ما حد يرد.

**31. VO_SN_Ending_08** (Narrator, P1). Calm storyteller, low and steady, neutral warm Cairo accent.

> سما شبرا بتتحول من الأسود للرمادي لدهب رفيع ونضيف.

**32. VO_SN_Ending_09** (Mama (Abla Fatma), P1). Warm teacher in her 50s, memory-voice from a distance.

> يلا يا حبيبتي. الجرس مبيستناش البطيء، والصبح كمان.

**33. VO_SN_Ending_10** (Nour, P1). Young woman, 19, tired and brave.

> بوعد وعدي بصوت عالي، عشان المدرسة سامعة، والمدارس بتحتفظ بالدفاتر.

**34. VO_SN_Ending_11** (Nour, P1). Young woman, 19, tired and brave.

> هسيب النور والِّع. عشان اللي جايين بعديا.

**35. VO_SN_Ending_12** (The Forgotten (Shadow), P1). Shadow, hollow voice getting lighter, grateful, fading. Pauses at the dots.

> حاضر… احنا… كنا هنا. شكرًا إنك ناديتي.

**36. VO_SN_Ending_13** (Narrator, P1). Calm storyteller, low and steady, neutral warm Cairo accent.

> بتمشي في الصبح من غير ما تبص وراها. وراها مية صوت بيردوا على الغياب، والشبابيك بتسيب الضلمة تمشي.

**37. VO_SN_Ending_14** (Narrator, P1). Narrator, last line of the whole game. Quiet, warm, final.

> مدرسة النور حفظت دفترها. والليلة دي، نور كمان.

**38. VO_SN_Act1_02t** (Nour, P2). Almost silent, swallowed words.

> الكلمات واقفة ورا سناني. يمكن المرة الجاية.

**39. VO_SN_Act2_01** (Nour, P2). Whispered unease, rising. Low volume, close mic.

> الفيوز التاني بيطنّ. من شباك المعمل، على الأرض المنوّرة: ضلّين. ضلي، وواحد تاني ملطوط زي اسم اتمسح من كشف الغياب.

**40. VO_SN_Act2_01_anger** (The Forgotten (Shadow), P2). Shadow, distorted, angry whisper, folding in on itself. Fast hiss at the end.

> الهمس بيلفّ على نفسه: طباشير تحت باب، وتشويش بيعلى. في آخر الجناح، اسم على أفيش بيتمسح.

**41. VO_SN_Act2_01_calm** (The Forgotten (Shadow), P2). Shadow, painfully trying to say her name. Words slow and fragile, repeated like practising. Whisper.

> رد باسم. قريب من اسمي. الحروف مهترية زي سلم قديم. "...ن-ور. نور." بقاله سنين بيتمرن لوحده.

**42. VO_SN_Act2_01_pass** (Nour, P2). Young woman, 19, tired and brave.

> جناح العلوم صحي. فاضل علبة فيوزات واحدة، وأوضة المدرسين اللي كانت بتشرب فيها شايها.

**43. VO_SN_Act2_02** (Nour, P2). Young woman, 19, tired and brave.

> دكة الجنينة. فلّة مكبوسة في ديوان الشعر بتاعها، وصورة للدكة دي ومقشة عم سيد ظاهرة في ركن الصورة.

**44. VO_SN_Act2_02b** (Mama (Abla Fatma), P2). Warm teacher in her 50s, memory-voice from a distance.

> اسقي الفل يوم الخميس. كلميه. النباتات تلامذة عمرهم ما بيقاطعوكي.

**45. VO_SN_Act2_02t** (Nour, P2). Young woman, 19, tired and brave.

> آخد الصورة وأفضل واقفة. الوقفة أسهل.

**46. VO_SN_Act2_03** (Nour, P2). Young woman, 19, tired and brave.

> مدبّس جوه دولاب البصريات بصوتها وهي بتشرح: "متحطهوش في درج. النور بيمشي في خطوط مستقيمة، والحكايات كمان."

**47. VO_SN_Act2_03b** (Mama (Abla Fatma), P2). Warm teacher in her 50s, memory-voice from a distance.

> ...والحكايات كمان. احكي واحدة في الصف الأول توصل للصف الأخير. حتى من ورا الحيطان. خصوصًا من ورا الحيطان.

**48. VO_SN_Act2_04** (The Forgotten (Shadow), P2). Shadow reading the roll call. Flat, bureaucratic, worn out. End on "اسمي" with real fear.

> واقف في ممر قاعة الطابور ومعاه كشف الغياب في بوقه. أسامي معظمها اتمسح. الأسامي اللي محدّش رد عليها. واحد منها حافظه أوي: اسمي.

**49. VO_SN_Act2_04_line** (Nour, P2). Young woman, 19, tired and brave.

> بقولها زي أول الفصل. النور بيمشي في خطوط مستقيمة، والحكايات كمان. الضل بيرفّ لبقعة ويختفي في الممر المضلم.

**50. VO_SN_Act2_04_pass** (Nour, P2). Young woman, 19, tired and brave.

> طباشير بيتشوّش. كراسي مطوية. بيعدّي قريب لدرجة إني أقرا النظرة الغايبة على وشه الغايب. بثبت مكاني لحد ما المدرسة تنساني تاني.

**51. VO_SN_Act2_04_shaken** (The Forgotten (Shadow), P2). Not a monster scream.

> صوتي بيخبط فيه ويرجع غلط، ناقص نصه. الهمس بيحِدّ. لمبة بتخفت من غير ما حد يلمسها.

**52. VO_SN_Act2_04_stand** (The Forgotten (Shadow), P2). Shadow, almost tender; "حفظته" repeated like a stuck record, then Nour tells the part about the stairs in a whisper of discovery.

> "...حفظته. حفظته. حفظ-" بيطوي اسمي بحرص زي الورقة ويحطه بينّا. في آخر الممر: السلم الخلفي، الباب اللي عم سيد كان دايمًا يقول عليه "ده بتاع المقشة". عرفت الطريق دلوقتي.

**53. VO_SN_Act3_01** (Nour, P2). Young woman, 19, tired and brave.

> الفيوز التالت. أوضة المدرسين بتنوّر صف صف، وهناك مج الشاي بتاعها جنب الحوض، وورقة لزميلتها: "راجعة الخميس. خلّي شايي سخن."

**54. VO_SN_Act3_01b** (Mama (Abla Fatma), P2). Warm teacher in her 50s, memory-voice from a distance.

> سيبي النور منوّر للي جايين بعدك.

**55. VO_SN_Act3_02** (Narrator, P2). Calm storyteller, low and steady, neutral warm Cairo accent.

> مقبض البوابة اشتغل. الطرقة لحد الباب الأمامي بقت مدرج منوّر. والضل عارف كده كمان.

**56. VO_SN_Act3_03** (The Forgotten (Shadow), P2). Shadow, bigger, many voices layered on one, calm but huge. We will layer, you record one clean pass.

> بيني وبين البوابة بطّل يتصنّع إنه دخان. هو نسيان المدرسة كله واقف: أفيشات فاضية، وأسامي محدّش رد عليها، وقصيدة اتمسح نصها.

**57. VO_SN_Act3_03_bold** (Nour, P2). Young woman, 19, tired and brave.

> النور خط مستقيم وأنا الخط. بيتفتّت زي تراب الطباشير، والتراب بيختفي قبل ما يقع.

**58. VO_SN_Act3_03_forgave** (The Forgotten (Shadow), P2). Shadow breaking into relief. "حاضر" at the end: record it three times, from distant to close (we layer them into a crowd of small voices).

> "...احنا حفظنا كل حاجة. حفظ-" بيحافظ على شكله لحظة كمان، زي فصل بيحبس نفسه قبل الجرس. وبعدين مية صوت صغير مرة واحدة: "حاضر." وبيسيب الصبح يعدّي.

**59. VO_SN_Act3_03_pass** (Nour, P2). Young woman, 19, tired and brave.

> بيوسّع من قدامي زي الأثاث في مدرسة مبقتش بتروحها. ببقى في النور. مبجريش. لسه.

**60. VO_SN_Act3_03_shaken** (The Forgotten (Shadow), P2). Not a monster scream.

> الأسامي بتطلع وفيها ثقوب. الضل بيقرّب بأدب وبرعب، وياخد الثقوب أجرته.

**61. VO_SN_Act3_04** (Nour, P2). Young woman, 19, tired and brave.

> الشبابيك بتبقى رمادي. البوابة على بعد مدرج منوّر واحد، ورجليا رجلين طالبة: حافظين كل طرقة في المدرسة دي.

**62. VO_SN_Act3_04t** (Nour, P2). Young woman, 19, tired and brave.

> قرّري برجليكي.

**63. VO_SN_Act3_05** (Narrator, P2). Calm storyteller, low and steady, neutral warm Cairo accent.

> أنوار الطرقة بتولّع قدامي واحد ورا التاني، زي نداء الغياب.

**64. VO_SN_Act3_06** (Mama (Abla Fatma), P2). Mama urgent but loving. Push the pace.

> يلا يا حبيبتي. الجرس مبيستناش البطيء، والصبح كمان.

**65. VO_SN_Act3_07** (Nour, P2). Young woman, 19, tired and brave.

> السلم الخلفي بياخد الضلمة نطّ: تلات أدوار، وباب بقفل ضغط، والبهو الأمامي بيزمجر عليا.
