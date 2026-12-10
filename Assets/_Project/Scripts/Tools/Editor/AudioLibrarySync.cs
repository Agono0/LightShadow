using System.Collections.Generic;
using LightShadow.Audio;
using UnityEditor;
using UnityEngine;

namespace LightShadow.Tools
{
    // Keeps the AudioLibrary asset's clip references in sync with the audio
    // folders by naming convention, so a clip drop needs no serialized .asset
    // edits: SFX_<Family>_<n> files fill the matching array field,
    // SFX_<Single> fills a single field. Runs inside every batch build
    // (SceneBuilder.BuildAll, after AudioImportTool has placed the clips) and
    // from the menu for local checks.
    //
    // Mappings is the ONE source of truth for id -> field and family vs
    // single. It used to be a switch plus two hand-kept lists, and the lists
    // fell behind the switch: 29 library fields (doors, lockers, the school
    // bell, the puzzle cues, chalk, crank, flashlight buzz, UI paper taps ...)
    // had no row in either list, so the sync never filled them,
    // AudioLibraryBootstrap never registered those ids, and every one of those
    // sounds was silent in the build while the clip files sat in the repo
    // unused. AudioLibrarySyncTests.EveryLibraryField_IsMapped now fails when
    // a field has no row.
    public static class AudioLibrarySync
    {
        const string LibraryPath = "Assets/_Project/Audio/AudioLibrary.asset";
        const string SfxFolder = "Assets/_Project/Audio/SFX";
        const string AmbienceFolder = "Assets/_Project/Audio/Ambience";
        const string MusicFolder = "Assets/_Project/Audio/Music";

        // One row: the registry id, the AudioLibrary field it fills, and
        // whether the field is a numbered array (id_0 .. id_N) or one clip.
        public struct Mapping
        {
            public readonly string id;
            public readonly string field;
            public readonly bool family;

            public Mapping(string id, string field, bool family)
            {
                this.id = id;
                this.field = field;
                this.family = family;
            }
        }

        // Field names must match AudioLibrary exactly: the sync finds them
        // through SerializedObject.FindProperty.
        public static readonly Mapping[] Mappings =
        {
            // Interface / quiz
            new Mapping("SFX_QuizCorrect", "quizCorrect", false),
            new Mapping("SFX_QuizWrong", "quizWrong", false),
            new Mapping("SFX_Click", "click", false),
            new Mapping("SFX_Pickup", "pickup", false),
            new Mapping("SFX_Power", "power", false),
            new Mapping("SFX_DoorCreak", "doorCreak", false),

            // Footsteps (surface families)
            new Mapping("SFX_FootstepConcrete", "footstepConcrete", true),
            new Mapping("SFX_FootstepWood", "footstepWood", true),
            new Mapping("SFX_FootstepCarpet", "footstepCarpet", true),
            new Mapping("SFX_FootstepGrass", "footstepGrass", true),
            new Mapping("SFX_FootstepGravel", "footstepGravel", true),
            new Mapping("SFX_FootstepLeaves", "footstepLeaves", true),
            new Mapping("SFX_FootstepMud", "footstepMud", true),

            // Player voice
            new Mapping("SFX_Breath_Tired", "breathTired", false),

            // World interactions (finish-the-game audio map). These are the
            // rows that were missing: every door, locker, puzzle, bell, chalk,
            // crank, glass, power and UI cue below played nothing before.
            new Mapping("SFX_DoorOpen", "doorOpen", true),
            new Mapping("SFX_DoorClose", "doorClose", true),
            new Mapping("SFX_PaperRustle", "paperRustle", true),
            new Mapping("SFX_ClothRustle", "clothRustle", true),
            new Mapping("SFX_GlassShuffle", "glassShuffle", true),
            new Mapping("SFX_DoorSteelBang", "doorSteelBang", false),
            new Mapping("SFX_GateSlam", "gateSlam", false),
            new Mapping("SFX_LockerOpen", "lockerOpen", false),
            new Mapping("SFX_LockerClose", "lockerClose", false),
            new Mapping("SFX_FuseClunk", "fuseClunk", false),
            new Mapping("SFX_LockClick", "lockClick", false),
            new Mapping("SFX_PuzzleSuccess", "puzzleSuccess", false),
            new Mapping("SFX_PuzzleFail", "puzzleFail", false),
            new Mapping("SFX_PageFlutter", "pageFlutter", false),
            new Mapping("SFX_FlashlightClick", "flashlightClick", false),
            new Mapping("SFX_ChargeChime", "chargeChime", false),
            new Mapping("SFX_ChairFold", "chairFold", false),
            new Mapping("SFX_GlassCrack", "glassCrack", false),
            new Mapping("SFX_SchoolBell", "schoolBell", false),

            // The Shadow (CC0 moans, qubodup)
            new Mapping("SFX_ShadowMoan", "shadowMoans", true),

            // Ambience
            new Mapping("AMB_SchoolNight", "ambienceNight", false),
            new Mapping("AMB_SchoolyardNight", "ambienceYard", false),

            // Redesign SFX families
            new Mapping("SFX_KeyPickup", "keyPickup", true),
            new Mapping("SFX_DoorUnlock", "doorUnlock", true),
            new Mapping("SFX_DoorLockedRattle", "doorLockedRattle", true),
            new Mapping("SFX_MedkitUse", "medkitUse", true),
            new Mapping("SFX_HurtHit", "hurtHit", true),
            new Mapping("SFX_HurtHeavy", "hurtHeavy", true),
            new Mapping("SFX_Respawn", "respawn", true),
            new Mapping("SFX_ThrowWhoosh", "throwWhoosh", true),
            new Mapping("SFX_ThrowImpactSoft", "throwImpactSoft", true),
            new Mapping("SFX_ThrowImpactHard", "throwImpactHard", true),
            new Mapping("SFX_CrateScrape", "crateScrape", true),
            new Mapping("SFX_WraithRoam", "wraithRoam", true),
            new Mapping("SFX_WraithAmbushStinger", "wraithAmbushStinger", true),
            new Mapping("SFX_WraithBreathNear", "wraithBreathNear", true),
            new Mapping("SFX_ChalkWrite", "chalkWrite", true),
            new Mapping("SFX_Crank", "crank", true),
            new Mapping("SFX_FlashlightBuzz", "flashlightBuzz", true),
            new Mapping("SFX_GateCrank", "gateCrank", true),
            new Mapping("SFX_GlassShard", "glassShard", true),
            new Mapping("SFX_MirrorTurn", "mirrorTurn", true),
            new Mapping("SFX_PowerSurge", "powerSurge", true),
            new Mapping("SFX_ShadowHiss", "shadowHiss", true),
            new Mapping("SFX_UIPaperTap", "uiPaperTap", true),

            // Music and ambience placed straight into _Project (no pack copy).
            // AudioImportTool only configures their importers; the sync owns
            // the references so a missing file leaves the field alone.
            new Mapping("MUS_MemoryTheme", "memoryTheme", false),
            new Mapping("MUS_ChasePulse", "chasePulse", false),
            new Mapping("MUS_Ending_HopeAlt", "endingHopeAlt", false),
            new Mapping("MUS_Ending_HopeGold", "endingHopeGold", false),
            new Mapping("MUS_Ending_DawnlessGrey", "endingDawnlessGrey", false),
            new Mapping("MUS_Bed_LongNoteOne", "musicBedLongNoteOne", false),
            new Mapping("AMB_DawnBirds", "dawnBirds", false),
            new Mapping("AMB_SchoolDreadA", "schoolDreadA", false),
            new Mapping("AMB_SchoolDreadB", "schoolDreadB", false),
        };

        // Every AudioLibrary field the sync owns (the coverage test walks the
        // library's serialized fields and requires each one to appear here).
        public static IEnumerable<string> MappedFields
        {
            get
            {
                for (int i = 0; i < Mappings.Length; i++) yield return Mappings[i].field;
            }
        }

        // Registry id -> AudioLibrary field name; null when the id is not part
        // of the library (the caller keeps its synthesised fallback).
        public static string FieldForId(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < Mappings.Length; i++)
            {
                if (Mappings[i].id == id) return Mappings[i].field;
            }
            return null;
        }

        public static bool IsFamily(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            for (int i = 0; i < Mappings.Length; i++)
            {
                if (Mappings[i].id == id) return Mappings[i].family;
            }
            return false;
        }

        [MenuItem("LightShadow/Sync Audio Library")]
        public static void SyncMenu()
        {
            Debug.Log("[LightShadow] " + Sync());
        }

        // Fills the mapped fields from the audio folders. Returns a one-line
        // summary; saves the asset only when a field actually changed. Ids
        // with no clip on disk are listed, so a silent sound is visible in the
        // build log instead of being discovered by playing the game.
        public static string Sync()
        {
            AudioLibrary library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(LibraryPath);
            if (library == null) return "AudioLibrary sync skipped: no asset at " + LibraryPath;

            SerializedObject so = new SerializedObject(library);
            int changed = 0;
            List<string> noClip = new List<string>();

            for (int i = 0; i < Mappings.Length; i++)
            {
                Mapping mapping = Mappings[i];
                int result = mapping.family
                    ? SyncArray(so, mapping.field, mapping.id, noClip)
                    : SyncSingle(so, mapping.field, mapping.id, noClip);
                changed += result;
            }

            if (changed > 0)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(library);
                AssetDatabase.SaveAssetIfDirty(library);
            }

            string summary = "AudioLibrary sync: " + changed + " field(s) updated, "
                + Mappings.Length + " id(s) mapped.";
            if (noClip.Count > 0)
            {
                summary += " No clip on disk yet (stays silent, fallback if any): " + string.Join(", ", noClip);
            }
            return summary;
        }

        static int SyncArray(SerializedObject so, string fieldName, string id, List<string> noClip)
        {
            SerializedProperty field = so.FindProperty(fieldName);
            if (field == null || !field.isArray) return 0;

            List<AudioClip> clips = new List<AudioClip>();
            for (int n = 0; ; n++)
            {
                AudioClip clip = LoadClip(id + "_" + n);
                if (clip == null) break;
                clips.Add(clip);
            }
            if (clips.Count == 0)
            {
                noClip.Add(id);
                return 0; // never wipe a field on an empty folder
            }

            if (field.arraySize == clips.Count)
            {
                bool same = true;
                for (int i = 0; i < clips.Count; i++)
                    if (field.GetArrayElementAtIndex(i).objectReferenceValue != clips[i]) { same = false; break; }
                if (same) return 0;
            }

            field.arraySize = clips.Count;
            for (int i = 0; i < clips.Count; i++)
                field.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
            return 1;
        }

        static int SyncSingle(SerializedObject so, string fieldName, string id, List<string> noClip)
        {
            SerializedProperty field = so.FindProperty(fieldName);
            if (field == null) return 0;
            AudioClip clip = LoadClip(id);
            if (clip == null)
            {
                noClip.Add(id);
                return 0;
            }
            if (field.objectReferenceValue == clip) return 0;
            field.objectReferenceValue = clip;
            return 1;
        }

        static AudioClip LoadClip(string name)
        {
            string[] guids = AssetDatabase.FindAssets(name + " t:AudioClip",
                new[] { SfxFolder, AmbienceFolder, MusicFolder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                    return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }
            return null;
        }
    }
}
