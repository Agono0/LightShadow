using System.Collections.Generic;
using LightShadow.Core;

namespace LightShadow.Story
{
    // EN/AR string table for everything the story pass adds (dialogue, endings,
    // save slots, loading screen, accessibility rows, volume rows). Keys are the
    // English sentences themselves - the same convention Core/Localization uses -
    // so English display needs no lookup and Arabic is shaped through the shared
    // path (Localization.Present -> ArabicSupport) with Localization.CurrentFont.
    //
    // Deviation, documented: Localization has no runtime registration API and
    // Core is outside this agent's file scope, so the story keeps its own table
    // here and falls back to Localization.Get for anything it does not carry.
    public static class StoryStrings
    {
        // Display names per speaker enum (also localized).
        public static string SpeakerName(StorySpeaker speaker)
        {
            switch (speaker)
            {
                case StorySpeaker.Nour: return Get("NOUR");
                case StorySpeaker.Mother: return Get("MOTHER");
                case StorySpeaker.Shadow: return Get("THE SHADOW");
                default: return Get("MEMORY");
            }
        }

        // English in, localized text out. Arabic passes through the same shaping
        // path every other string uses (call Localization.Present at display time).
        public static string Get(string english)
        {
            if (string.IsNullOrEmpty(english)) return english ?? "";
            if (Localization.Current != GameLanguage.Arabic) return english;
            return Story.TryGetValue(english, out string arabic) ? arabic : Localization.Get(english);
        }

        // Convenience for UI code: translate, shape, and hand back display text.
        public static string Tr(string english)
        {
            return Localization.Present(Get(english));
        }

        static readonly Dictionary<string, string> Story = new Dictionary<string, string>
        {
            // ---- speaker tags ------------------------------------------------
            { "NOUR", "نور" },
            { "MOTHER", "ماما" },
            { "THE SHADOW", "المنسي" },
            { "MEMORY", "ذاكرة" },

            // ---- dialogue UI chrome ------------------------------------------
            { "HOLD TO SKIP", "اضغط مطولًا للتخطي" },
            { "AUTO-ADVANCE", "تقدم تلقائي" },
            { "Choose", "اختر" },

            // ---- save slots --------------------------------------------------
            { "SAVE SLOTS", "خانات الحفظ" },
            { "CONTINUE", "متابعة" },
            { "NEW GAME", "لعبة جديدة" },
            { "LOAD", "تحميل" },
            { "DELETE", "حذف" },
            { "CONFIRM", "تأكيد" },
            { "CANCEL", "إلغاء" },
            { "EMPTY", "فارغة" },
            { "SLOT {0}", "خانة {0}" },
            { "CHAPTER {0}", "الفصل {0}" },
            { "Fragments: {0}/6", "الشذرات: {0}/6" },
            { "Saved {0}", "محفوظ في {0}" },
            { "Overwrite this slot?", "الكتابة فوق هذه الخانة؟" },
            { "Delete this save?", "حذف هذا الحفظ؟" },
            { "That save could not be read. It was left untouched.", "تعذّرت قراءة هذا الحفظ. تُرك كما هو." }, // AI-drafted, not native-reviewed
            { "No saves yet. The night has not been written.", "لا حفظيات بعد. الليلة لم تُكتب بعد." },
            { "SAVES", "الحفظ" },

            // ---- loading screen ----------------------------------------------
            { "DEMOLITION AT DAWN", "الهدم عند الفجر" },
            { "Loading...", "جارٍ التحميل..." },

            // ---- settings page toggle -----------------------------------------
            { "MORE OPTIONS", "خيارات إضافية" },
            { "BASIC OPTIONS", "خيارات أساسية" },

            // ---- settings: accessibility rows --------------------------------
            { "Text speed", "سرعة النص" },
            { "Slow", "بطيئة" },
            { "Normal", "عادية" },
            { "Fast", "سريعة" },
            { "Instant", "فورية" },
            { "Subtitle size", "حجم الترجمة" },
            { "Small", "صغير" },
            { "Large", "كبير" },
            { "Colourblind palette", "لوحة آمنة لعمى الألوان" },
            { "Standard", "قياسية" },
            { "Blue-Orange", "أزرق-برتقالي" },
            { "High contrast", "تباين عالٍ" },
            { "Auto-advance", "تقدم تلقائي" },
            { "Skip hold time", "مدة الضغط للتخطي" },
            { "Quality tier", "مستوى الجودة" },
            { "Auto", "تلقائي" },
            { "Low", "منخفضة" },
            { "Medium", "متوسطة" },
            { "High", "عالية" },
            { "Ultra", "فائقة" },

            // ---- settings: volume rows ---------------------------------------
            { "Master volume", "الصوت العام" },
            { "Music volume", "الموسيقى" },
            { "Ambience volume", "الصوت المحيط" },
            { "SFX volume", "المؤثرات" },
            { "UI volume", "أصوات الواجهة" },
            { "Voice volume", "صوت الراوي" },   // AI-drafted, not native-reviewed
            { "Shadow volume", "صوت الظل" },     // AI-drafted, not native-reviewed

            // ---- ending + recap ----------------------------------------------
            { "ENDING", "النهاية" },
            { "REPLAY THE NIGHT", "أعد الليلة" },
            { "FULL RECOVERY", "استعادة كاملة" },
            { "PARTIAL MEMORY", "ذاكرة ناقصة" },
            { "HOLLOW ESCAPE", "نجاة جوفاء" },
            { "DAWNLESS", "بلا فجر" },
            { "Full Recovery", "استعادة كاملة" },
            { "Partial Memory", "ذاكرة ناقصة" },
            { "Hollow Escape", "نجاة جوفاء" },
            { "Dawnless", "بلا فجر" },

            { "The gate closes behind her. The sky over Shubra turns from black to grey to a thin, clean gold, and the first call to prayer rolls over the rooftops.\n\nOn the pavement she opens the box: bookmark, paper, jasmine, note, programme, mug. Six small true things. She lays the riddle cards in the order her mother hid them, and they read as one sentence: \"What you learn is a lamp. Don't keep it in a drawer. Water it like jasmine. Read it aloud. Say every name. Share it, and it never runs out. Keep the light on for the ones who come after.\"\n\nShe calls the roll of the school, every name she can remember, up at the empty windows. From a first-floor window, one voice answers: \"Present.\" Then another. Then the whole building, like a morning assembly.\n\nKnowledge is the only light that follows a person into the dark, and it only grows when it is given away. Tonight it followed Nour all the way out.",
              "البوابة بتتقفل وراها. سما شبرا بتتحول من الأسود للرمادي لدهب رفيع صافي، وأول أذان بيتدحرج على السطوح.\n\nعلى الرصيف بتفتح الصندوق: الفاصل، وورقة الامتحان، والفل، والورقة، والبرنامج، والمج. ستة حاجات صغيرة حقيقية. ترتّب كروت الفزاير بالترتيب اللي أمها خبّتها بيه، فتتقري جملة واحدة: \"اللي بتتعلمه قنديل. متحطهوش في درج. اسقيه زي الفل. اقراه بصوت عالي. نادي كل اسم. قسّمه ومش هيخلص. وسيب النور منوّر للي جايين بعدك.\"\n\nبتنادي كشف المدرسة، كل اسم فاكراه، على الشبابيك الفاضية. ومن شباك الدور الأول صوت واحد بيرد: \"حاضر.\" وبعده تاني. وبعدين المبنى كله، زي طابور الصبح.\n\nالعلم هو النور الوحيد اللي بيمشي مع الإنسان في الضلمة، ومبيكبرش غير لما تدّيه لغيرك. الليلة مشي مع نور لحد برّه." },
            { "Six pieces, every answer held. The box is full, and the morning lets her carry it.",
              "ست حاجات، وكل إجابة في مكانها. الصندوق مليان، والصبح سايبها تشيله." },

            { "The gate closes. The dawn is ordinary and enormous.\n\nThe box is not full. She can name the missing pieces, which is its own kind of remembering, and the pieces she has, she has read aloud, checked, and corrected, the way her mother taught her to study. The sentence on the cards has gaps, but she can guess the words between them.\n\nSome of the voice is gone. Not all of it. Never all of it.\n\nShe carries the box home the way you carry a lit lamp through wind: close, and careful. At the corner she calls two names, and two voices answer.",
              "البوابة بتتقفل. الفجر عادي وضخم.\n\nالصندوق مش مليان. تقدر تسمّي القطع الناقصة، وده نوع تاني من التذكّر، واللي معاها قرتّه بصوت عالي وراجعته وصحّحته زي ما أمها علمتها تذاكر. الجملة اللي على الكروت فيها فجوات، بس تقدر تخمّن الكلام اللي بينها.\n\nشوية من الصوت راح. مش كله. مش كله أبدًا.\n\nبتشيل الصندوق للبيت زي ما بتشيل لمبة منوّرة في هوا: قريبة من صدرها، وبحرص. عند الناصية بتنادي اسمين، فيرد عليها صوتين." },
            { "She saved what she could hold. Some of the voice is gone; not all of it.",
              "أنقذت اللي قدرت تشيله. شوية من الصوت راح، مش كله." },

            { "The gate closes behind her with a sound like a full stop.\n\nShe came for six pieces of a person and left with a handful, and she read none of it aloud. The box is light. Light boxes are easy to run with; that is the trouble. What stays in a drawer, stays in the dark.\n\nBehind her the building opens its arms to the bulldozers and gives up what it kept, and she will spend years half-remembering that there was something she meant to bring.\n\nThe morning is very bright and there is almost nothing in her hands.",
              "البوابة بتتقفل وراها بصوت زي النقطة في آخر الجملة.\n\nجت عشان ست حاجات من إنسانة وخرجت بحفنة، ومقرتش منها حاجة بصوت عالي. الصندوق خفيف. الصناديق الخفيفة سهل الجري بيها؛ دي المشكلة. اللي بيفضل في الدرج، بيفضل في الضلمة.\n\nوراها المبنى بيفتح دراعاته للوادر ويسلّم اللي كان حافظه، وهتقضي سنين فاكرة نص فكرة إن كان في حاجة نوت تجيبها.\n\nالصبح منوّر أوي ومفيش في إيديها غير حاجة بسيطة." },
            { "The gate, the morning, the road. The box barely weighs anything at all.",
              "البوابة، والصبح، والطريق. والصندوق مش واخد من وزنها حاجة." },

            { "The corridor ends at the gate and the gate does not open fast enough. The bulldozers turn the corner. The sky does its morning work.\n\nThe Shadow reaches her not as a hand but as a hush: names gone quiet, a night folded up like a finished exam.\n\nShe wakes on the pavement with the box still shut, and the school, patient, gentle, terrible, keeps her mother's memory the way a library keeps a book nobody borrowed.\n\nDawn comes. It simply comes without her.",
              "الطرقة بتنتهي عند البوابة والبوابة مبتفتحش بسرعة كفاية. اللوادر بتلف عند الناصية. والسما بتعمل شغل الصبح بتاعها.\n\nالضل بيوصلها مش كإيد، كسكوت: أسامي سكتت، وليلة اتطوت زي ورقة امتحان خلصت.\n\nبتصحى على الرصيف والصندوق لسه مقفول، والمدرسة، الصبورة الحنينة المرعبة، بتحتفظ بذكرى أمها زي ما المكتبة بتحتفظ بكتاب محدّش استلفه.\n\nالفجر بييجي. بييجي من غيرها." },
            { "The night ran out. The school keeps what she could not carry.",
              "الليل خلص. والمدرسة محتفظة باللي معرفتش تشيله." },

            // ---- Act I --------------------------------------------------------
            { "The gate slams behind me. Of course it does. Our school only opens all the way on its last night.",
              "البوابة اتقفلت ورايا. طبعًا. المدرسة دي مبتفتحش على آخرها غير في آخر ليلة ليها." },
            { "Breathe. Count the windows that still hold light: three.",
              "أخد نفس. أعدّ الشبابيك اللي لسه فيها نور: تلاتة." },
            { "Walk like I'm late for first period, not for a demolition.",
              "أمشي كأني متأخرة على أول حصة، مش على ليلة هدم." },
            { "Say bismillah, then sorry to the dark. Quietly, so it knows my hands are empty.",
              "أقول بسم الله، وأعتذر للضلمة بصوت واطي، عشان تعرف إن إيديا فاضية." },
            { "Three wings, three fuse boxes, and her last treasure hunt: riddle cards hidden all over the school. The bulldozers come at dawn. All right. One room at a time.",
              "تلات أجنحة، وتلات علب فيوزات، وآخر لعبة كنز عملتها: كروت فزاير مستخبية في كل ركن في المدرسة. اللوادر جاية مع الفجر. ماشي. أوضة أوضة." },
            { "First fix the light, then read, ya habibti. A school is like a riddle: one piece at a time, never in one bite.",
              "الأول نصلّح النور وبعدين نقرا يا حبيبتي. المدرسة زي الفزورة: حتة حتة، مش لقمة واحدة." },
            { "Stay in the light while it hums.", "أبقي في النور وهو يطن." },
            { "Step back into the corridor. Look at the dark properly.",
              "أرجع خطوة إلى الممر. أنظر إلى العتمة كما ينبغي." },
            { "Turn the flashlight off. Just to hear what the dark says.",
              "أطفئ المصباح. فقط لأسمع ما تقوله العتمة." },
            { "The crank wins. The light stays on.", "اللافاة تنتصر. يبقى النور مشتعلًا." },
            { "Warm light on white sheets. Her classroom smelled like this: chalk, jasmine, and tea with milk gone cold on the desk.",
              "نور دافي على ملايات بيضا. فصلها كان ريحته كده: طباشير وفل وشاي بلبن برد على المكتب." },
            { "It stands at the end of the corridor like a name nobody answers on the roll call. My beam touches it and it slides away. Politely.",
              "واقف في آخر الطرقة زي اسم محدّش بيرد عليه في الغياب. الكشاف بيلمسه فيتزحلق بعيد. بأدب." },
            { "On her desk: the empty memory box, and one card in her handwriting. \"Last treasure hunt, ya Nour. Solve my riddles and bring me home.\"",
              "على مكتبها: صندوق الذكريات الفاضي، وكارت بخط إيدها. \"آخر لعبة كنز يا نور. حلّي فزايري وهاتيني البيت.\"" },
            { "Slide the card into my pocket. First the clue, then the courage.", "أحط الكارت في جيبي. الأول الدليل، وبعدين الشجاعة." },
            { "Read it aloud. Like she's listening.", "أقرأها بصوت عالٍ. كأنها تسمع." },
            { "The words stay behind my teeth. Maybe next time.", "الكلمات واقفة ورا سناني. يمكن المرة الجاية." },
            { "Leave it on the desk. I'll take it when the box is full.", "أتركها على المكتب. آخذها حين يمتلئ الصندوق." },
            { "Six riddle cards, three fuse boxes, one gate. I know the shape of this night. She trained me for it every June.",
              "ستة كروت فزاير، وتلات علب فيوزات، وبوابة واحدة. عارفة شكل الليلة دي. كانت بتدرّبني عليها كل يونيو." },
            { "The bookmark, in a library book she never re-shelved. Her handwriting: \"Return by Thursday.\" What you borrow, you return by teaching it. I am four years late.",
              "الفاصل جوه كتاب مرجّعتوش للرف. بخط إيدها: \"يترجّع يوم الخميس.\" اللي بتستلفه بترجّعه لما تعلّمه لحد تاني. أنا متأخرة أربع سنين." },
            { "Press it between the lesson plans. Where it belongs.", "أضغطه بين خطط الدروس. حيث ينتمي." },
            { "Keep it in my hand a while.", "أبقيه في يدي قليلًا." },
            { "A library card is a key that never rusts.", "كارت المكتبة مفتاح عمره ما بيصدّي." },
            { "My exam paper. Red pen across the top: \"You see more than you think.\" She marked sixty papers that week. She remembered mine.",
              "ورقة امتحاني. قلم أحمر في أولها: \"أنتِ بتشوفي أكتر من اللي فاكراه.\" صحّحت ستين ورقة في الأسبوع ده، وفضلت فاكرة ورقتي." },

            // ---- Act II -------------------------------------------------------
            { "Fuse two hums awake. Through the lab window, on the lit floor: two shadows. Mine, and one more, smudged like a name rubbed off the attendance sheet.",
              "الفيوز التاني بيطنّ. من شباك المعمل، على الأرض المنوّرة: ضلّين. ضلي، وواحد تاني ملطوط زي اسم اتمسح من كشف الغياب." },
            { "Call her name into the wing.", "أنادي اسمها في الجناح." },
            { "The name stays where names are safe.", "يبقى الاسم حيث تظل الأسماء آمنة." },
            { "Count the fuse wires. Order is a kind of courage.", "أعدّ أسلاك المصهر. الترتيب نوع من الشجاعة." },
            { "Keep walking. Windows lie at this hour.", "أواصل المشي. النوافذ تكذب في مثل هذه الساعة." },
            { "It answers with a name. Almost mine. The vowels are worn like old stairs. \"...N-oor. Nour.\" It has been practicing for years, alone.",
              "رد باسم. قريب من اسمي. الحروف مهترية زي سلم قديم. \"...ن-ور. نور.\" بقاله سنين بيتمرن لوحده." },
            { "The whisper folds in on itself: chalk under a door, static rising. Down the wing, a name on a poster goes blank.",
              "الهمس بيلفّ على نفسه: طباشير تحت باب، وتشويش بيعلى. في آخر الجناح، اسم على أفيش بيتمسح." },
            { "The science wing is awake. One fuse box left, and the staff room where she drank her tea.",
              "جناح العلوم صحي. فاضل علبة فيوزات واحدة، وأوضة المدرسين اللي كانت بتشرب فيها شايها." },
            { "The garden bench. A jasmine pressed flat in her book of poems, and a photograph of this bench with Amm Sayed's broom caught in the corner of the frame.",
              "دكة الجنينة. فلّة مكبوسة في ديوان الشعر بتاعها، وصورة للدكة دي ومقشة عم سيد ظاهرة في ركن الصورة." },
            { "Sit for one minute. The Shadow slows near light; grief slows near benches.",
              "أجلس دقيقة واحدة. الظل يتباطأ قرب النور؛ والحزن يتباطأ قرب المقاعد." },
            { "I take the photograph and keep standing. Standing is easier.", "آخد الصورة وأفضل واقفة. الوقفة أسهل." },
            { "Take the photograph. Leave the jasmine where it grew.", "آخذ الصورة. وأترك الياسمين حيث نما." },
            { "Both in the box. This bench will not exist by Friday.", "كلاهما في الصندوق. لن يبقى هذا المقعد بعد الجمعة." },
            { "Water the jasmine on Thursdays. Talk to it. Plants are students that never interrupt.",
              "اسقي الفل يوم الخميس. كلميه. النباتات تلامذة عمرهم ما بيقاطعوكي." },
            { "Pinned inside the optics cabinet, in her lesson-plan voice: \"Don't keep it in a drawer. Light travels in straight lines, and so do stories.\"",
              "مدبّس جوه دولاب البصريات بصوتها وهي بتشرح: \"متحطهوش في درج. النور بيمشي في خطوط مستقيمة، والحكايات كمان.\"" },
            { "Read it aloud, exactly as written. Precision is a kind of prayer.", "أقراها بصوت عالي، زي ما هي مكتوبة بالظبط. الدقة نوع من الدعاء." },
            { "Copy it onto my hand. Ink is portable.", "أنسخها على يدي. الحبر قابل للحمل." },
            { "...and so do stories. Tell one in the first row and it reaches the last. Even through walls. Especially through walls.",
              "...والحكايات كمان. احكي واحدة في الصف الأول توصل للصف الأخير. حتى من ورا الحيطان. خصوصًا من ورا الحيطان." },
            { "It stands in the assembly hall aisle with the morning roll call in its mouth. Names, most of them worn past reading. The ones nobody ever answered. One it has kept too well: mine.",
              "واقف في ممر قاعة الطابور ومعاه كشف الغياب في بوقه. أسامي معظمها اتمسح. الأسامي اللي محدّش رد عليها. واحد منها حافظه أوي: اسمي." },
            { "Answer it like roll call. \"Present. That one's mine. You can't have it.\"", "أرد عليه زي الغياب. \"حاضرة. الاسم ده بتاعي. مش هتاخده.\"" },
            { "Too slow. The roll call moves on.", "بطيئة أكثر من اللازم. تمرّ الدفّة." },
            { "Recite her lesson line: \"Light travels in straight lines, and so do stories.\"", "أقول جملتها في الحصة: \"النور بيمشي في خطوط مستقيمة، والحكايات كمان.\"" },
            { "Hide behind the folded chairs. Let it pass.", "أختبئ خلف الكراسي المطوية. وأدعه يمر." },
            { "\"...kept. Kept it. Kept-\" It folds my name carefully, like paper, and sets it down between us. Down the aisle: the back stairs, the door Amm Sayed always called \"just for the broom\". I know the way now.",
              "\"...حفظته. حفظته. حفظ-\" بيطوي اسمي بحرص زي الورقة ويحطه بينّا. في آخر الممر: السلم الخلفي، الباب اللي عم سيد كان دايمًا يقول عليه \"ده بتاع المقشة\". عرفت الطريق دلوقتي." },
            { "My voice hits it and comes back wrong, missing its middle. The whisper sharpens. A lamp dims somewhere without being touched.",
              "صوتي بيخبط فيه ويرجع غلط، ناقص نصه. الهمس بيحِدّ. لمبة بتخفت من غير ما حد يلمسها." },
            { "I say it like the top of the class. Light travels in straight lines, and so do stories. The Shadow thins to a smudge and is gone down the dark aisle.",
              "بقولها زي أول الفصل. النور بيمشي في خطوط مستقيمة، والحكايات كمان. الضل بيرفّ لبقعة ويختفي في الممر المضلم." },
            { "Chalk static. Folded chairs. It passes close enough to read the absent look on its absent face. I hold still until the school forgets me again.",
              "طباشير بيتشوّش. كراسي مطوية. بيعدّي قريب لدرجة إني أقرا النظرة الغايبة على وشه الغايب. بثبت مكاني لحد ما المدرسة تنساني تاني." },

            // ---- Act III ------------------------------------------------------
            { "Fuse three. The staff room lights up row by row, and there is her mug beside the sink, and a note for a colleague: \"Back Thursday. Keep my tea warm.\"",
              "الفيوز التالت. أوضة المدرسين بتنوّر صف صف، وهناك مج الشاي بتاعها جنب الحوض، وورقة لزميلتها: \"راجعة الخميس. خلّي شايي سخن.\"" },
            { "Pour the cold tea out first. Then take the mug.", "أصبّ الشاي البارد أولًا. ثم آخذ الكوب." },
            { "Take the mug. The tea can be tomorrow's problem.", "آخذ الكوب. الشاي مشكلة الغد." },
            { "Leave everything. The room remembers her better with it here.", "أترك كل شيء. الغرفة تتذكرها أكثر بوجوده هنا." },
            { "Keep the light on for the ones who come after.", "سيبي النور منوّر للي جايين بعدك." },
            { "The gate crank is live. The corridor to the front doors is a lit runway. The Shadow knows it too.",
              "مقبض البوابة اشتغل. الطرقة لحد الباب الأمامي بقت مدرج منوّر. والضل عارف كده كمان." },
            { "Between me and the gate it has stopped pretending to be smoke. It is the school's whole forgetting, standing up: blank posters, unanswered names, a poem with its middle rubbed out.",
              "بيني وبين البوابة بطّل يتصنّع إنه دخان. هو نسيان المدرسة كله واقف: أفيشات فاضية، وأسامي محدّش رد عليها، وقصيدة اتمسح نصها." },
            { "Call its roll for it, gently, name by name. \"Is anyone here?\"", "أنادي كشف الغياب بتاعه بهدوء، اسم اسم. \"في حد هنا؟\"" },
            { "The name won't come. Feet, then. Use feet.", "الاسم لا يأتي. إذن القدمان. استعملي القدمان." },
            { "Erase it first. Swing the beam like an answer.", "أمحيه أنا أولًا. ألوّح بالشعاع كأنه إجابة." },
            { "Walk past. It cannot enter the lit corridor.", "أمرّ من جانبه. لا يمكنه دخول الممر المضيء." },
            { "\"...we kept everything. We kept-\" It holds its shape one moment longer, the way a class holds its breath before the bell. Then a hundred small voices, all at once: \"Present.\" It lets the morning go.",
              "\"...احنا حفظنا كل حاجة. حفظ-\" بيحافظ على شكله لحظة كمان، زي فصل بيحبس نفسه قبل الجرس. وبعدين مية صوت صغير مرة واحدة: \"حاضر.\" وبيسيب الصبح يعدّي." },
            { "The names come out with holes in them. The Shadow leans close, courteous and terrible, and takes the holes as its fee.",
              "الأسامي بتطلع وفيها ثقوب. الضل بيقرّب بأدب وبرعب، وياخد الثقوب أجرته." },
            { "Light is a straight line and I am the line. It comes apart like chalk dust, and the dust is gone before it lands.",
              "النور خط مستقيم وأنا الخط. بيتفتّت زي تراب الطباشير، والتراب بيختفي قبل ما يقع." },
            { "It stands aside the way furniture stands aside in a school you no longer attend. I keep to the light. I do not run. Not yet.",
              "بيوسّع من قدامي زي الأثاث في مدرسة مبقتش بتروحها. ببقى في النور. مبجريش. لسه." },
            { "The windows are turning grey. The gate is one lit runway away, and my legs are a student's legs: they remember every corridor of this school.",
              "الشبابيك بتبقى رمادي. البوابة على بعد مدرج منوّر واحد، ورجليا رجلين طالبة: حافظين كل طرقة في المدرسة دي." },
            { "Run the lit corridor. Straight lines only.", "أركض في الممر المضيء. خطوط مستقيمة فقط." },
            { "The back stairs I never used. Faster, darker. Mine.", "الدرج الخلفي الذي لم أستخدمه قط. أسرع، أظلم. ملكي." },
            { "Decide with your feet.", "قرّري برجليكي." },
            { "The corridor lights come on ahead of me, one by one, like roll call.",
              "أنوار الطرقة بتولّع قدامي واحد ورا التاني، زي نداء الغياب." },
            { "Yalla, habibti. The bell does not wait for the slow, and neither does the morning.",
              "يلا يا حبيبتي. الجرس مبيستناش البطيء، والصبح كمان." },
            { "The back stairs take the dark in jumps: three flights, a door with a push-bar, and the front hall roaring up to meet me.",
              "السلم الخلفي بياخد الضلمة نطّ: تلات أدوار، وباب بقفل ضغط، والبهو الأمامي بيزمجر عليا." },
            { "The crank is cold and eager. Before I turn it: one promise, out loud, because the school is listening, and schools keep registers.",
              "المقبض بارد ومتلهّف. قبل ما أدوّره: وعد واحد بصوت عالي، لأن المدرسة سامعة، والمدارس بتسجّل." },
            { "I'll keep the light on. For the ones who come after.", "هسيب النور منوّر. للي جايين بعدنا." },
            { "I'll come back with a key, not a fence to climb.", "سأعود بمفتاح، لا بسياج أتسلقه." },
            { "Say nothing. Some things should stay in the building.", "أصمت. بعض الأشياء ينبغي أن تبقى في المبنى." },
            { "Go on, then. What you learn is a lamp: the more you share it, the farther it lights.",
              "يلا بقى. اللي بتتعلمه ده قنديل: كل ما تقسمه ينوّر أبعد." },
        };
    }
}
