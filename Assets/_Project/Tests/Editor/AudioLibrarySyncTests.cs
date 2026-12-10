using System.Collections.Generic;
using System.Reflection;
using LightShadow.Audio;
using LightShadow.Tools;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Guards the audio naming convention map: registry id -> AudioLibrary
    // field. A typo here silently drops a clip from builds; a MISSING row
    // drops the sound entirely (the bug this suite was extended for: 29 fields
    // had no row, so doors, lockers, the bell, the puzzle cues, chalk, crank,
    // flashlight buzz and the UI paper taps never registered and played
    // nothing while the clip files sat in the repo).
    public class AudioLibrarySyncTests
    {
        [Test]
        public void FootstepFamilies_MapToTheirArrays()
        {
            Assert.AreEqual("footstepConcrete", AudioLibrarySync.FieldForId("SFX_FootstepConcrete"));
            Assert.AreEqual("footstepWood", AudioLibrarySync.FieldForId("SFX_FootstepWood"));
            Assert.AreEqual("footstepCarpet", AudioLibrarySync.FieldForId("SFX_FootstepCarpet"));
            Assert.AreEqual("footstepGrass", AudioLibrarySync.FieldForId("SFX_FootstepGrass"));
            Assert.AreEqual("footstepGravel", AudioLibrarySync.FieldForId("SFX_FootstepGravel"));
            Assert.AreEqual("footstepLeaves", AudioLibrarySync.FieldForId("SFX_FootstepLeaves"));
            Assert.AreEqual("footstepMud", AudioLibrarySync.FieldForId("SFX_FootstepMud"));
        }

        [Test]
        public void BreathSingle_MapsToItsField()
        {
            Assert.AreEqual("breathTired", AudioLibrarySync.FieldForId("SFX_Breath_Tired"));
        }

        [Test]
        public void RedesignFamilies_MapToTheirFields()
        {
            Assert.AreEqual("keyPickup", AudioLibrarySync.FieldForId("SFX_KeyPickup"));
            Assert.AreEqual("doorUnlock", AudioLibrarySync.FieldForId("SFX_DoorUnlock"));
            Assert.AreEqual("doorLockedRattle", AudioLibrarySync.FieldForId("SFX_DoorLockedRattle"));
            Assert.AreEqual("medkitUse", AudioLibrarySync.FieldForId("SFX_MedkitUse"));
            Assert.AreEqual("hurtHit", AudioLibrarySync.FieldForId("SFX_HurtHit"));
            Assert.AreEqual("hurtHeavy", AudioLibrarySync.FieldForId("SFX_HurtHeavy"));
            Assert.AreEqual("respawn", AudioLibrarySync.FieldForId("SFX_Respawn"));
            Assert.AreEqual("throwWhoosh", AudioLibrarySync.FieldForId("SFX_ThrowWhoosh"));
            Assert.AreEqual("gateCrank", AudioLibrarySync.FieldForId("SFX_GateCrank"));
            Assert.AreEqual("uiPaperTap", AudioLibrarySync.FieldForId("SFX_UIPaperTap"));
            Assert.AreEqual("throwImpactSoft", AudioLibrarySync.FieldForId("SFX_ThrowImpactSoft"));
            Assert.AreEqual("throwImpactHard", AudioLibrarySync.FieldForId("SFX_ThrowImpactHard"));
            Assert.AreEqual("crateScrape", AudioLibrarySync.FieldForId("SFX_CrateScrape"));
            Assert.AreEqual("wraithRoam", AudioLibrarySync.FieldForId("SFX_WraithRoam"));
            Assert.AreEqual("wraithAmbushStinger", AudioLibrarySync.FieldForId("SFX_WraithAmbushStinger"));
            Assert.AreEqual("wraithBreathNear", AudioLibrarySync.FieldForId("SFX_WraithBreathNear"));
            Assert.AreEqual("ambienceYard", AudioLibrarySync.FieldForId("AMB_SchoolyardNight"));
        }

        // The world-interaction cues that had no row at all (the silent set).
        [Test]
        public void WorldInteractionCues_MapToTheirFields()
        {
            Assert.AreEqual("doorOpen", AudioLibrarySync.FieldForId("SFX_DoorOpen"));
            Assert.AreEqual("doorClose", AudioLibrarySync.FieldForId("SFX_DoorClose"));
            Assert.AreEqual("doorSteelBang", AudioLibrarySync.FieldForId("SFX_DoorSteelBang"));
            Assert.AreEqual("gateSlam", AudioLibrarySync.FieldForId("SFX_GateSlam"));
            Assert.AreEqual("lockerOpen", AudioLibrarySync.FieldForId("SFX_LockerOpen"));
            Assert.AreEqual("lockerClose", AudioLibrarySync.FieldForId("SFX_LockerClose"));
            Assert.AreEqual("fuseClunk", AudioLibrarySync.FieldForId("SFX_FuseClunk"));
            Assert.AreEqual("lockClick", AudioLibrarySync.FieldForId("SFX_LockClick"));
            Assert.AreEqual("puzzleSuccess", AudioLibrarySync.FieldForId("SFX_PuzzleSuccess"));
            Assert.AreEqual("puzzleFail", AudioLibrarySync.FieldForId("SFX_PuzzleFail"));
            Assert.AreEqual("pageFlutter", AudioLibrarySync.FieldForId("SFX_PageFlutter"));
            Assert.AreEqual("flashlightClick", AudioLibrarySync.FieldForId("SFX_FlashlightClick"));
            Assert.AreEqual("chargeChime", AudioLibrarySync.FieldForId("SFX_ChargeChime"));
            Assert.AreEqual("chairFold", AudioLibrarySync.FieldForId("SFX_ChairFold"));
            Assert.AreEqual("glassCrack", AudioLibrarySync.FieldForId("SFX_GlassCrack"));
            Assert.AreEqual("schoolBell", AudioLibrarySync.FieldForId("SFX_SchoolBell"));
            Assert.AreEqual("paperRustle", AudioLibrarySync.FieldForId("SFX_PaperRustle"));
            Assert.AreEqual("clothRustle", AudioLibrarySync.FieldForId("SFX_ClothRustle"));
            Assert.AreEqual("glassShuffle", AudioLibrarySync.FieldForId("SFX_GlassShuffle"));
            Assert.AreEqual("chalkWrite", AudioLibrarySync.FieldForId("SFX_ChalkWrite"));
            Assert.AreEqual("crank", AudioLibrarySync.FieldForId("SFX_Crank"));
            Assert.AreEqual("flashlightBuzz", AudioLibrarySync.FieldForId("SFX_FlashlightBuzz"));
            Assert.AreEqual("glassShard", AudioLibrarySync.FieldForId("SFX_GlassShard"));
            Assert.AreEqual("mirrorTurn", AudioLibrarySync.FieldForId("SFX_MirrorTurn"));
            Assert.AreEqual("powerSurge", AudioLibrarySync.FieldForId("SFX_PowerSurge"));
            Assert.AreEqual("shadowHiss", AudioLibrarySync.FieldForId("SFX_ShadowHiss"));
            Assert.AreEqual("shadowMoans", AudioLibrarySync.FieldForId("SFX_ShadowMoan"));
        }

        [Test]
        public void UnknownIds_MapToNull()
        {
            Assert.IsNull(AudioLibrarySync.FieldForId("SFX_FootstepCloud"));
            Assert.IsNull(AudioLibrarySync.FieldForId(""));
            Assert.IsNull(AudioLibrarySync.FieldForId(null));
        }

        // The regression guard: every serialized clip field of the library must
        // have a row, so a new field cannot ship un-synced and silent.
        [Test]
        public void EveryLibraryField_IsMapped()
        {
            HashSet<string> mapped = new HashSet<string>(AudioLibrarySync.MappedFields);
            List<string> unmapped = new List<string>();
            FieldInfo[] fields = typeof(AudioLibrary).GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i].FieldType != typeof(AudioClip) && fields[i].FieldType != typeof(AudioClip[])) continue;
                if (!mapped.Contains(fields[i].Name)) unmapped.Add(fields[i].Name);
            }
            Assert.IsEmpty(unmapped, "AudioLibrary fields with no sync row: " + string.Join(", ", unmapped));
        }

        [Test]
        public void Mappings_AreUnique()
        {
            HashSet<string> ids = new HashSet<string>();
            HashSet<string> fields = new HashSet<string>();
            for (int i = 0; i < AudioLibrarySync.Mappings.Length; i++)
            {
                AudioLibrarySync.Mapping mapping = AudioLibrarySync.Mappings[i];
                Assert.IsFalse(string.IsNullOrEmpty(mapping.id), "Mapping " + i + " has no id.");
                Assert.IsFalse(string.IsNullOrEmpty(mapping.field), "Mapping " + i + " has no field.");
                Assert.IsTrue(ids.Add(mapping.id), "Duplicate id in the sync table: " + mapping.id);
                Assert.IsTrue(fields.Add(mapping.field), "Two ids map to the same field: " + mapping.field);
            }
        }

        // A single mapped onto an array field (or the other way round) would
        // make the sync write the wrong property type and leave the field empty.
        [Test]
        public void FamilyFlag_MatchesTheLibraryFieldType()
        {
            Dictionary<string, FieldInfo> byName = new Dictionary<string, FieldInfo>();
            FieldInfo[] fields = typeof(AudioLibrary).GetFields(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < fields.Length; i++) byName[fields[i].Name] = fields[i];

            for (int i = 0; i < AudioLibrarySync.Mappings.Length; i++)
            {
                AudioLibrarySync.Mapping mapping = AudioLibrarySync.Mappings[i];
                FieldInfo field;
                Assert.IsTrue(byName.TryGetValue(mapping.field, out field),
                    "Mapping names a field AudioLibrary does not have: " + mapping.field);
                Assert.AreEqual(field.FieldType == typeof(AudioClip[]), mapping.family,
                    mapping.field + ": family flag does not match the field type.");
            }
        }
    }
}
