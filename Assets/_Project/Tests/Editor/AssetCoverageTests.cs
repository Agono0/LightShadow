using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using LightShadow.UI;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Cheap guards against silent audio failures: a mistyped SFX id or a VO
    // clip that exists in one language only plays nothing, with no error.
    public class AssetCoverageTests
    {
        const string Root = "Assets/_Project";

        static HashSet<string> Names(string dir)
        {
            var set = new HashSet<string>();
            foreach (string path in Directory.GetFiles(dir))
            {
                if (path.EndsWith(".meta")) continue;
                set.Add(Path.GetFileNameWithoutExtension(path));
            }
            return set;
        }

        // Egyptian story pass: recordings live in Resources/VOEG/AR only (English
        // is subtitle-only by product decision). Every line on the recording
        // sheet and every voiced story node must have its clip, or the line
        // plays silently.
        [Test]
        public void VoiceClips_ArabicCoversTheRecordingSheet()
        {
            HashSet<string> ar = Names(Root + "/Resources/VOEG/AR");
            string[] sheet = File.ReadAllLines("Docs/Story/VO_RECORDING_SHEET.csv");
            Assert.Greater(sheet.Length, 60, "sheet missing or empty");
            var missing = new List<string>();
            for (int i = 1; i < sheet.Length; i++)
            {
                Match m = Regex.Match(sheet[i], "(VO_[A-Za-z0-9_]+)\\.wav");
                if (m.Success && !ar.Contains(m.Groups[1].Value)) missing.Add(m.Groups[1].Value);
            }
            Assert.IsEmpty(missing, "no AR clip for: " + string.Join(", ", missing));
        }

        [Test]
        public void VoiceClips_EveryStoryNodeAssetIsVoiced()
        {
            HashSet<string> ar = Names(Root + "/Resources/VOEG/AR");
            var missing = new List<string>();
            foreach (string path in Directory.GetFiles(Root + "/Data/Story", "SN_*.asset"))
            {
                string id = Path.GetFileNameWithoutExtension(path);
                string clip = id.StartsWith("SN_End_") ? "VO_END_" + id.Substring("SN_End_".Length) : "VO_" + id;
                if (!ar.Contains(clip)) missing.Add(clip);
            }
            Assert.IsEmpty(missing, "story nodes without an AR clip: " + string.Join(", ", missing));
        }

        [Test]
        public void EndingLines_HaveArabicClips()
        {
            HashSet<string> ar = Names(Root + "/Resources/VOEG/AR");
            foreach (EndingCinematicController.EndingLine line in EndingCinematicController.Lines)
            {
                Assert.IsTrue(ar.Contains(line.clipId), "no AR clip for " + line.clipId);
            }
        }

        // Every literal id passed to Sfx.Play / Sfx.PlayAt / Sfx.Pick must
        // match a shipped file "<id>.<ext>" or a numbered family "<id>_0.<ext>".
        [Test]
        public void SfxCalls_ReferenceShippedClips()
        {
            HashSet<string> shipped = Names(Root + "/Audio/SFX");
            var call = new Regex("Sfx\\.(?:Play|PlayAt|Pick)\\(\\s*\"(SFX_[A-Za-z0-9_]+)\"");
            var missing = new List<string>();
            foreach (string file in Directory.GetFiles(Root + "/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                foreach (Match m in call.Matches(File.ReadAllText(file)))
                {
                    string id = m.Groups[1].Value;
                    if (!shipped.Contains(id) && !shipped.Contains(id + "_0"))
                        missing.Add(Path.GetFileName(file) + ": " + id);
                }
            }
            Assert.IsEmpty(missing, "SFX ids with no clip: " + string.Join("; ", missing));
        }
    }
}
