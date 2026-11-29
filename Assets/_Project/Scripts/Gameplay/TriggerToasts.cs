using System;
using System.Collections.Generic;
using LightShadow.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Data-driven HUD messages for game moments the HUD did not know about yet
    // (a hide-and-seek search survived, the assist stepping in, a side chapter
    // finishing). A rule maps a cue trigger (GameTriggerBus names, "prefix:*"
    // wildcard allowed) to an English and Arabic line with a cooldown and an
    // optional chance. Resources/Toasts/trigger_toasts.json (same shape)
    // replaces the built-in rules.
    [Serializable]
    public class ToastRule
    {
        public string trigger = "";
        public string textEn = "";
        public string textAr = "";
        public float seconds = 3f;
        public float cooldown = 20f;
        public float chance = 1f;
    }

    [Serializable]
    public class ToastTable
    {
        public ToastRule[] rules = new ToastRule[0];
    }

    public static class ToastRules
    {
        public const string ResourcePath = "Toasts/trigger_toasts";

        public const string DefaultJson = @"{""rules"":[
 {""trigger"":""hide_survived"",""textEn"":""It lost you. Stay quiet a moment longer."",""textAr"":""فقد أثرك. ابقي هادئة لحظة أخرى."",""seconds"":3.5,""cooldown"":30,""chance"":1},
 {""trigger"":""assist_given:*"",""textEn"":""A little help, just this once."",""textAr"":""مساعدة صغيرة، هذه المرة فقط."",""seconds"":3,""cooldown"":60,""chance"":1},
 {""trigger"":""item_added:medkit"",""textEn"":""A medkit. Carry only one."",""textAr"":""حقيبة إسعاف. احملي واحدة فقط."",""seconds"":3,""cooldown"":15,""chance"":1},
 {""trigger"":""gate_powered"",""textEn"":""The gate has power. Go."",""textAr"":""البوابة تعمل. اذهبي."",""seconds"":3.5,""cooldown"":60,""chance"":1}
]}";

        public static ToastRule[] Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return new ToastRule[0];
            ToastTable t;
            try { t = JsonUtility.FromJson<ToastTable>(json); }
            catch (Exception) { return new ToastRule[0]; }
            if (t == null || t.rules == null) return new ToastRule[0];
            var good = new List<ToastRule>();
            foreach (ToastRule r in t.rules)
            {
                if (r == null || string.IsNullOrEmpty(r.trigger)) continue;
                if (string.IsNullOrEmpty(r.textEn) && string.IsNullOrEmpty(r.textAr)) continue;
                good.Add(Normalise(r));
            }
            return good.ToArray();
        }

        public static ToastRule Normalise(ToastRule r)
        {
            return new ToastRule
            {
                trigger = r.trigger, textEn = r.textEn, textAr = r.textAr,
                seconds = (r.seconds <= 0f || float.IsNaN(r.seconds)) ? 3f : r.seconds,
                cooldown = (r.cooldown < 0f || float.IsNaN(r.cooldown)) ? 0f : r.cooldown,
                chance = float.IsNaN(r.chance) ? 1f : Mathf.Clamp01(r.chance <= 0f ? 1f : r.chance)
            };
        }

        public static ToastRule Find(ToastRule[] rules, string fired)
        {
            if (rules == null) return null;
            foreach (ToastRule r in rules)
                if (SideChapterData.Matches(r.trigger, fired)) return r;
            return null;
        }

        public static string TextFor(ToastRule r, bool arabic)
        {
            if (r == null) return "";
            if (arabic && !string.IsNullOrEmpty(r.textAr)) return r.textAr;
            return !string.IsNullOrEmpty(r.textEn) ? r.textEn : r.textAr;
        }
    }

    // Per-rule cooldown + chance gate, driven by a caller-supplied clock and roll.
    public class ToastGate
    {
        readonly Dictionary<string, float> lastShown = new Dictionary<string, float>();

        public bool TryShow(ToastRule r, float now, float roll)
        {
            if (r == null) return false;
            float last;
            if (lastShown.TryGetValue(r.trigger, out last) && now - last < r.cooldown) return false;
            if (roll > r.chance) return false;
            lastShown[r.trigger] = now;
            return true;
        }

        public void Clear() { lastShown.Clear(); }
    }

    public class TriggerToastDirector : MonoBehaviour
    {
        static TriggerToastDirector instance;
        ToastRule[] rules = new ToastRule[0];
        readonly ToastGate gate = new ToastGate();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            instance = new GameObject("TriggerToastDirector").AddComponent<TriggerToastDirector>();
        }

        void Awake()
        {
            TextAsset a = Resources.Load<TextAsset>(ToastRules.ResourcePath);
            rules = ToastRules.Parse(a != null ? a.text : ToastRules.DefaultJson);
            if (rules.Length == 0) rules = ToastRules.Parse(ToastRules.DefaultJson);
        }

        void OnEnable() { GameTriggerBus.Raised += OnTrigger; }
        void OnDisable() { GameTriggerBus.Raised -= OnTrigger; }
        void OnDestroy() { if (instance == this) instance = null; }

        void OnTrigger(string fired)
        {
            ToastRule r = ToastRules.Find(rules, fired);
            if (r == null || !gate.TryShow(r, Time.time, UnityEngine.Random.value)) return;
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            string text = ToastRules.TextFor(r, Localization.Current == GameLanguage.Arabic);
            if (!string.IsNullOrEmpty(text)) gm.ShowMessage(text, r.seconds);
        }
    }
}
