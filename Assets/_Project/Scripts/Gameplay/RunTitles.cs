using System;
using System.Collections.Generic;
using UnityEngine;

namespace LightShadow.Gameplay
{
    // Data-driven epithets for the recap ("The Ghost", "Never Alone"). Rules
    // are checked in order and the first one whose limits all hold wins. A limit
    // of -1 means "no limit". Resources/Titles/run_titles.json (same shape)
    // replaces the built-in rules.
    [Serializable]
    public class TitleRule
    {
        public string id = "";
        public string textEn = "";
        public string textAr = "";
        public int minPuzzles = -1, minHides = -1, minItems = -1, minFuses = -1, minChapters = -1;
        public int maxCaught = -1, maxHints = -1, maxAssists = -1;
    }

    [Serializable]
    public class TitleTable
    {
        public TitleRule[] rules = new TitleRule[0];
    }

    public static class RunTitles
    {
        public const string ResourcePath = "Titles/run_titles";

        // JsonUtility leaves absent ints at 0, so the shipped JSON spells every
        // limit out; Normalise cannot tell "absent" from 0 and keeps what it reads.
        public const string DefaultJson = @"{""rules"":[
 {""id"":""ghost"",""textEn"":""The Ghost"",""textAr"":""الشبح"",""minHides"":2,""minPuzzles"":0,""minItems"":0,""minFuses"":0,""minChapters"":0,""maxCaught"":0,""maxHints"":-1,""maxAssists"":0},
 {""id"":""scholar"",""textEn"":""The Scholar"",""textAr"":""الباحثة"",""minHides"":0,""minPuzzles"":4,""minItems"":0,""minFuses"":0,""minChapters"":0,""maxCaught"":-1,""maxHints"":0,""maxAssists"":-1},
 {""id"":""survivor"",""textEn"":""The Survivor"",""textAr"":""الناجية"",""minHides"":0,""minPuzzles"":0,""minItems"":0,""minFuses"":0,""minChapters"":0,""maxCaught"":-1,""maxHints"":-1,""maxAssists"":-1}
]}";

        public static TitleRule[] Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return new TitleRule[0];
            TitleTable t;
            try { t = JsonUtility.FromJson<TitleTable>(json); }
            catch (Exception) { return new TitleRule[0]; }
            if (t == null || t.rules == null) return new TitleRule[0];
            var good = new List<TitleRule>();
            foreach (TitleRule r in t.rules)
            {
                if (r == null || string.IsNullOrEmpty(r.id)) continue;
                if (string.IsNullOrEmpty(r.textEn) && string.IsNullOrEmpty(r.textAr)) continue;
                good.Add(r);
            }
            return good.ToArray();
        }

        public static bool Matches(TitleRule r, RunStatsData d)
        {
            if (r == null || d == null) return false;
            if (r.minPuzzles >= 0 && d.puzzles < r.minPuzzles) return false;
            if (r.minHides >= 0 && d.hides < r.minHides) return false;
            if (r.minItems >= 0 && d.items < r.minItems) return false;
            if (r.minFuses >= 0 && d.fuses < r.minFuses) return false;
            if (r.minChapters >= 0 && d.chapters < r.minChapters) return false;
            if (r.maxCaught >= 0 && d.caught > r.maxCaught) return false;
            if (r.maxHints >= 0 && d.hints > r.maxHints) return false;
            if (r.maxAssists >= 0 && d.assists > r.maxAssists) return false;
            return true;
        }

        // First matching rule, or null. An empty run (no counted moments) earns no title.
        public static TitleRule Pick(TitleRule[] rules, RunStats stats)
        {
            if (rules == null || stats == null || stats.Total == 0) return null;
            foreach (TitleRule r in rules)
                if (Matches(r, stats.Data)) return r;
            return null;
        }

        public static string TextFor(TitleRule r, bool arabic)
        {
            if (r == null) return "";
            if (arabic && !string.IsNullOrEmpty(r.textAr)) return r.textAr;
            return !string.IsNullOrEmpty(r.textEn) ? r.textEn : r.textAr;
        }

        public static string Current(bool arabic)
        {
            TextAsset a = Resources.Load<TextAsset>(ResourcePath);
            TitleRule[] rules = Parse(a != null ? a.text : DefaultJson);
            if (rules.Length == 0) rules = Parse(DefaultJson);
            return TextFor(Pick(rules, RunStatsDirector.Current), arabic);
        }
    }
}
