using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // README/ROADMAP hygiene guard (Docs/TASKS.md P0): every relative
    // markdown link in README.md and Docs/*.md must point at a real file.
    public class DocLinksTests
    {
        [Test]
        public void RelativeMarkdownLinks_Resolve()
        {
            var files = new List<string> { "README.md" };
            files.AddRange(Directory.GetFiles("Docs", "*.md"));
            Assert.Greater(files.Count, 10, "docs not found; tests must run from the repo root");
            var broken = new List<string>();
            var link = new Regex(@"\]\(([^)\s#]+)(#[^)]*)?\)");
            foreach (string file in files)
            {
                string dir = Path.GetDirectoryName(file);
                foreach (Match m in link.Matches(File.ReadAllText(file)))
                {
                    string target = m.Groups[1].Value;
                    if (Regex.IsMatch(target, "^[a-zA-Z]+:")) continue;
                    string path = Path.Combine(dir, target);
                    if (!File.Exists(path) && !Directory.Exists(path)) broken.Add(file + " -> " + target);
                }
            }
            Assert.IsEmpty(broken, "broken relative links: " + string.Join("; ", broken));
        }
    }
}
