using System;
using System.Collections.Generic;
using UnityEngine;

namespace LightShadow.Audio
{
    // Data-driven audio cues: a rule maps a game trigger to one SFX id or one
    // voice line id. The default table below ships in code; a TextAsset at
    // Resources/AudioCues/audio_cues.json (same shape) overrides it without a
    // code change, so new generated Arabic/English voice files only need a
    // line id here and the clip at Resources/VOEG/<AR|EN>/<id>.ogg.
    //
    // Triggers (the string the router builds from a game event):
    //   puzzle_solved:<puzzleId> | puzzle_solved:*   puzzle_failed:*   hint_used:*
    //   enemy_state:<StateName>  menace_high   menace_calm   caught   dawn
    //   fuse_restored   gate_powered   hide_survived   item_added:<itemId>   assist_given:<level>
    //   (escape is reserved; nothing raises it yet)
    // Matching is exact first, then the "<prefix>:*" wildcard.
    [Serializable]
    public class CueRule
    {
        public string trigger = "";
        public string kind = "sfx";     // "sfx" or "voice"
        public string id = "";          // SFX id (family ids use count > 1) or voice line id
        public int count = 1;           // sfx variants: id_0..id_{count-1}; 1 = plain id
        public float volume = 1f;
        public float cooldown = 20f;    // seconds before this rule may fire again
        public float chance = 1f;       // 0-1 roll
    }

    [Serializable]
    public class CueTableData
    {
        public CueRule[] rules = new CueRule[0];
    }

    public static class AudioCueTable
    {
        public const string ResourcePath = "AudioCues/audio_cues";
        public const string KindSfx = "sfx";
        public const string KindVoice = "voice";

        // The shipped defaults. Voice line ids use the VO_Cue_ prefix; a line
        // with no recording is skipped silently (VoiceoverPlayer.Has).
        public const string DefaultJson = @"{""rules"":[
 {""trigger"":""puzzle_solved:*"",""kind"":""voice"",""id"":""VO_Cue_PuzzleSolved"",""cooldown"":45,""chance"":0.6},
 {""trigger"":""puzzle_failed:*"",""kind"":""voice"",""id"":""VO_Cue_PuzzleFailed"",""cooldown"":60,""chance"":0.4},
 {""trigger"":""hint_used:*"",""kind"":""voice"",""id"":""VO_Cue_HintUsed"",""cooldown"":90,""chance"":0.5},
 {""trigger"":""enemy_state:Chase"",""kind"":""voice"",""id"":""VO_Cue_ChaseStart"",""cooldown"":40,""chance"":0.7},
 {""trigger"":""enemy_state:Search"",""kind"":""voice"",""id"":""VO_Cue_ShadowSearching"",""cooldown"":60,""chance"":0.5},
 {""trigger"":""enemy_state:Repelled"",""kind"":""voice"",""id"":""VO_Cue_ShadowRepelled"",""cooldown"":45,""chance"":0.8},
 {""trigger"":""menace_high"",""kind"":""voice"",""id"":""VO_Cue_MenaceHigh"",""cooldown"":120,""chance"":0.8},
 {""trigger"":""menace_calm"",""kind"":""voice"",""id"":""VO_Cue_MenaceCalm"",""cooldown"":120,""chance"":0.5},
 {""trigger"":""caught"",""kind"":""voice"",""id"":""VO_Cue_Caught"",""cooldown"":30,""chance"":1},
 {""trigger"":""fuse_restored"",""kind"":""voice"",""id"":""VO_Cue_FuseRestored"",""cooldown"":20,""chance"":1},
 {""trigger"":""gate_powered"",""kind"":""voice"",""id"":""VO_Cue_GatePowered"",""cooldown"":20,""chance"":1},
 {""trigger"":""dawn"",""kind"":""voice"",""id"":""VO_Cue_Dawn"",""cooldown"":20,""chance"":1},
 {""trigger"":""hide_survived"",""kind"":""voice"",""id"":""VO_Cue_HideSurvived"",""cooldown"":60,""chance"":1},
 {""trigger"":""assist_given:2"",""kind"":""voice"",""id"":""VO_Cue_AssistHelp"",""cooldown"":120,""chance"":1},
 {""trigger"":""item_added:medkit"",""kind"":""voice"",""id"":""VO_Cue_FoundMedkit"",""cooldown"":60,""chance"":1},
 {""trigger"":""item_added:master_key"",""kind"":""voice"",""id"":""VO_Cue_FoundMasterKey"",""cooldown"":60,""chance"":1},
 {""trigger"":""chapter_done:*"",""kind"":""voice"",""id"":""VO_Cue_ChapterDone"",""cooldown"":30,""chance"":1},
 {""trigger"":""menace_high"",""kind"":""sfx"",""id"":""SFX_BuildingCreak"",""volume"":0.8,""cooldown"":45,""chance"":0.7},
 {""trigger"":""puzzle_failed:*"",""kind"":""sfx"",""id"":""SFX_WindBrokenGlass"",""volume"":0.5,""cooldown"":30,""chance"":0.25}
]}";

        public static CueRule[] Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return new CueRule[0];
            CueTableData data;
            try { data = JsonUtility.FromJson<CueTableData>(json); }
            catch (Exception) { return new CueRule[0]; }
            if (data == null || data.rules == null) return new CueRule[0];
            var good = new List<CueRule>();
            foreach (CueRule r in data.rules)
            {
                if (IsValid(r)) good.Add(Normalise(r));
            }
            return good.ToArray();
        }

        public static bool IsValid(CueRule r)
        {
            if (r == null) return false;
            if (string.IsNullOrEmpty(r.trigger) || string.IsNullOrEmpty(r.id)) return false;
            return r.kind == KindSfx || r.kind == KindVoice;
        }

        // Clamps authoring mistakes instead of rejecting the rule.
        public static CueRule Normalise(CueRule r)
        {
            return new CueRule
            {
                trigger = r.trigger,
                kind = r.kind,
                id = r.id,
                count = Mathf.Max(1, r.count),
                // A missing or zero volume reads as 1 (JsonUtility leaves absent fields at 0).
                volume = (float.IsNaN(r.volume) || r.volume <= 0f) ? 1f : Mathf.Min(r.volume, 2f),
                cooldown = Mathf.Max(0f, float.IsNaN(r.cooldown) ? 0f : r.cooldown),
                chance = Mathf.Clamp01(float.IsNaN(r.chance) ? 1f : r.chance)
            };
        }

        // Every rule whose trigger equals `trigger`, or whose wildcard prefix
        // ("puzzle_solved:*") covers it. An exact rule and a wildcard rule for
        // the same trigger BOTH match; the router decides per kind.
        public static List<CueRule> Match(CueRule[] rules, string trigger)
        {
            var hits = new List<CueRule>();
            if (rules == null || string.IsNullOrEmpty(trigger)) return hits;
            string wildcard = WildcardOf(trigger);
            foreach (CueRule r in rules)
            {
                if (r == null) continue;
                if (r.trigger == trigger || (wildcard != null && r.trigger == wildcard)) hits.Add(r);
            }
            return hits;
        }

        // "puzzle_solved:lab_optics" -> "puzzle_solved:*"; no colon -> null.
        public static string WildcardOf(string trigger)
        {
            if (string.IsNullOrEmpty(trigger)) return null;
            int colon = trigger.IndexOf(':');
            if (colon <= 0) return null;
            return trigger.Substring(0, colon) + ":*";
        }

        public static string Key(CueRule r)
        {
            return r.trigger + "|" + r.kind + "|" + r.id;
        }

        // The id a rule actually plays: a family picks id_0..id_{count-1}.
        public static string ResolveId(CueRule r, float roll01)
        {
            if (r.count <= 1) return r.id;
            int index = Mathf.Min(r.count - 1, Mathf.FloorToInt(Mathf.Clamp01(roll01) * r.count));
            return r.id + "_" + index;
        }
    }

    // Per-rule cooldown and chance, injectable time so tests need no clock.
    public class CueGate
    {
        readonly Dictionary<string, float> lastFired = new Dictionary<string, float>();

        public bool TryFire(CueRule rule, float now, float roll01)
        {
            if (rule == null) return false;
            string key = AudioCueTable.Key(rule);
            float last;
            if (lastFired.TryGetValue(key, out last) && now - last < rule.cooldown) return false;
            if (roll01 >= rule.chance) return false; // a failed roll does not start the cooldown
            lastFired[key] = now;
            return true;
        }

        public void Reset() { lastFired.Clear(); }
    }

    // Hysteresis for the menace triggers: "high" fires once when the level
    // rises to the high mark, "calm" once when it falls back under the low
    // mark after having been high. No flapping around one threshold.
    public class MenaceCueTracker
    {
        public const float HighMark = 0.7f;
        public const float LowMark = 0.4f;
        bool high;

        public string Update(float level)
        {
            if (float.IsNaN(level)) return null;
            if (!high && level >= HighMark) { high = true; return "menace_high"; }
            if (high && level <= LowMark) { high = false; return "menace_calm"; }
            return null;
        }

        public bool IsHigh { get { return high; } }
        public void Reset() { high = false; }
    }
}
