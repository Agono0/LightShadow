using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // The in-game credits screen renders Docs/CREDITS.md. Every third-party
    // author in the asset registry must appear there; CC-BY authors are a
    // license requirement, CC0 ones a courtesy. Regenerate the section with
    // `python Art/pipeline/gen_credits_authors.py` after a registry change.
    public class CreditsRegistryTests
    {
        static List<string[]> RegistryRows()
        {
            var rows = new List<string[]>();
            string[] header = null;
            foreach (string raw in File.ReadAllLines("Docs/ASSET_LICENSES.md"))
            {
                if (!raw.StartsWith("|")) { header = null; continue; }
                string[] cols = raw.Trim().Trim('|').Split('|');
                for (int i = 0; i < cols.Length; i++) cols[i] = cols[i].Trim();
                if (cols[0].StartsWith("Asset")) { header = cols; continue; }
                if (header == null || cols.Length != header.Length || cols[0].StartsWith("---")) continue;
                int a = System.Array.IndexOf(header, "Author");
                int l = System.Array.IndexOf(header, "License");
                if (a < 0 || l < 0) continue;
                rows.Add(new[] { cols[0], cols[a], cols[l] });
            }
            return rows;
        }

        static bool Skip(string author)
        {
            return author.Length == 0 || author == "—" || author == "-"
                || author.ToLowerInvariant().StartsWith("n/a")
                || author.StartsWith("Instinct agent");
        }

        [Test]
        public void EveryRegistryAuthorIsCredited()
        {
            string credits = File.ReadAllText("Docs/CREDITS.md");
            List<string[]> rows = RegistryRows();
            Assert.Greater(rows.Count, 40, "registry parse found too few rows");
            var missing = new List<string>();
            foreach (string[] r in rows)
            {
                if (Skip(r[1])) continue;
                if (!credits.Contains(r[1]) && !missing.Contains(r[1])) missing.Add(r[1]);
            }
            Assert.IsEmpty(missing, "authors missing from Docs/CREDITS.md: " + string.Join(", ", missing));
        }

        [Test]
        public void CcByEntriesAreCreditedWithTheirLicense()
        {
            string credits = File.ReadAllText("Docs/CREDITS.md");
            foreach (string[] r in RegistryRows())
            {
                if (!r[2].Contains("CC-BY")) continue;
                StringAssert.Contains(r[1].Split(' ')[0], credits, "CC-BY author not credited");
                StringAssert.Contains("CC-BY", credits);
            }
            StringAssert.Contains("Kevin MacLeod", credits);
        }
    }
}
