using System;
using UnityEngine;

namespace LightShadow.Core
{
    // The night is played in three chapters - the story's ACT I, II and III -
    // and every chapter ends with its own fuse box (see Docs/CHAPTERS.md):
    //
    //   1  LOCKED IN      the entrance, her classroom, the library fuse
    //   2  THE DARK WINGS the lab, the garden, the optics bench, the assembly
    //                     hall and the science fuse
    //   3  DAWN           the staff room, the main hall fuse, the crank, the gate
    //
    // The rules live here, in one table, so the runtime director, the HUD
    // objectives header, the save-slot label and the tests can never disagree
    // about which chapter a night is in.
    public static class ChapterFlow
    {
        public const int FirstChapter = 1;
        public const int LastChapter = 3;
        public const int ChapterCount = LastChapter - FirstChapter + 1;

        // Chapter N is over when the night's Nth fuse box comes back: chapter 1
        // owns the first fuse, chapter 2 the second, and the last chapter
        // carries the third fuse and the gate. Nothing restored is chapter 1,
        // and the count can never push past the last chapter.
        public static int ChapterForFuses(int fuses)
        {
            if (fuses <= 0) return FirstChapter;
            int chapter = fuses + 1;
            return chapter > LastChapter ? LastChapter : chapter;
        }

        public static int Clamp(int chapter)
        {
            if (chapter < FirstChapter) return FirstChapter;
            if (chapter > LastChapter) return LastChapter;
            return chapter;
        }

        public static bool IsFinal(int chapter)
        {
            return Clamp(chapter) >= LastChapter;
        }

        // Titles are English sentences because the English text IS the
        // localization key in this project; the Arabic lives in Localization's
        // table. The middle dot matches the storyboards the owner approved.
        public static string TitleKey(int chapter)
        {
            switch (Clamp(chapter))
            {
                case 1: return "CHAPTER 1 · LOCKED IN";
                case 2: return "CHAPTER 2 · THE DARK WINGS";
                default: return "CHAPTER 3 · DAWN";
            }
        }

        // What the chapter is for, in one line: the second line of the card the
        // player sees the moment the chapter starts.
        public static string BeginKey(int chapter)
        {
            switch (Clamp(chapter))
            {
                case 1: return "The gate is shut behind her. Bring the light back.";
                case 2: return "The wings are open. Two fuse boxes are still dark.";
                default: return "One fuse box left, then the gate.";
            }
        }

        // The chapter's exit: what ends it and starts the next one. Chapter 3's
        // exit is the main gate, and the gate already carries the run into the
        // ending - the chapters never replace that.
        public static string ExitKey(int chapter)
        {
            switch (Clamp(chapter))
            {
                case 1: return "Chapter 1 ends when the first fuse box comes back.";
                case 2: return "Chapter 2 ends when the second fuse box comes back.";
                default: return "Chapter 3 ends at the main gate: turn the crank and walk out.";
            }
        }

        // The card as raw source text (title, newline, purpose). Localize the
        // two halves separately: a newline is not part of a localization key.
        public static string CardText(int chapter)
        {
            return TitleKey(chapter) + "\n" + BeginKey(chapter);
        }

        // The same card for the active language. Safe without a HUD.
        public static string CardTextLocalized(int chapter)
        {
            return Localization.TrPresent(TitleKey(chapter)) + "\n"
                + Localization.TrPresent(BeginKey(chapter));
        }
    }

    // Chapter state for one night. It only ever moves forward, and it remembers
    // the highest chapter reached, so loading a save never rewinds the night
    // and a chapter card the player already saw is not replayed.
    //
    // The fuse count is the floor on restore: a save that says "chapter 1" but
    // already has two fuse boxes restored belongs to chapter 3, because the
    // fuses are the progression the rest of the game reads.
    [Serializable]
    public class ChapterProgress
    {
        public const string SaveKey = "chapter";

        [Serializable]
        public class Blob
        {
            public int chapter = ChapterFlow.FirstChapter;
            public int highest = ChapterFlow.FirstChapter;
        }

        int chapter = ChapterFlow.FirstChapter;
        int highest = ChapterFlow.FirstChapter;

        public int Chapter { get { return chapter; } }
        public int Highest { get { return highest; } }

        // Moves to `target` when it is ahead of the current chapter. Returns
        // true only when the chapter actually changed, so the caller shows one
        // card per boundary and never on a repeated fuse event.
        public bool Advance(int target, out int previous)
        {
            previous = chapter;
            int clamped = ChapterFlow.Clamp(target);
            if (clamped <= chapter) return false;
            chapter = clamped;
            if (chapter > highest) highest = chapter;
            return true;
        }

        // Applies a saved pair, held up by the fuse count the save carries.
        public void Restore(int savedChapter, int savedHighest, int fuses)
        {
            int floor = ChapterFlow.ChapterForFuses(fuses);
            chapter = ChapterFlow.Clamp(Mathf.Max(savedChapter, floor));
            highest = ChapterFlow.Clamp(Mathf.Max(Mathf.Max(savedHighest, chapter), floor));
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(new Blob { chapter = chapter, highest = highest });
        }

        // Tolerates a missing or damaged blob: the caller keeps its own state
        // and the fuse count still decides the chapter.
        public static bool TryParse(string json, out Blob blob)
        {
            blob = null;
            if (string.IsNullOrEmpty(json)) return false;
            try { blob = JsonUtility.FromJson<Blob>(json); }
            catch (Exception) { blob = null; }
            if (blob == null) return false;
            blob.chapter = ChapterFlow.Clamp(blob.chapter);
            blob.highest = ChapterFlow.Clamp(blob.highest);
            return true;
        }
    }
}
