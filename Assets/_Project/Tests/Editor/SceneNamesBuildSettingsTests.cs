using System.IO;
using System.Linq;
using LightShadow.Core;
using NUnit.Framework;
using UnityEditor;

namespace LightShadow.Tests.Editor
{
    // SceneNames are the only way scenes are loaded, so they must match the
    // Build Settings list exactly (a mismatch fails silently on a device) and
    // the bootstrap scene must be first. Also scans the game scripts for raw
    // scene-name string loads that would bypass the constants.
    public class SceneNamesBuildSettingsTests
    {
        static readonly string[] Names =
        {
            SceneNames.Bootstrap, SceneNames.MainMenu, SceneNames.School, SceneNames.Ending,
        };

        [Test]
        public void SceneNames_AreDistinct()
        {
            Assert.AreEqual(Names.Length, Names.Distinct().Count());
        }

        [Test]
        public void EverySceneName_IsInBuildSettings_AndEnabled()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            foreach (string name in Names)
            {
                EditorBuildSettingsScene match = scenes.FirstOrDefault(s =>
                    Path.GetFileNameWithoutExtension(s.path) == name);
                Assert.IsNotNull(match, name + " is missing from Build Settings");
                Assert.IsTrue(match.enabled, name + " is disabled in Build Settings");
            }
        }

        [Test]
        public void BuildSettings_HasNoUnknownScenes()
        {
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes.Where(s => s.enabled))
                CollectionAssert.Contains(Names, Path.GetFileNameWithoutExtension(scene.path),
                    scene.path + " is built but has no SceneNames constant");
        }

        [Test]
        public void BootstrapIsTheFirstBuiltScene()
        {
            EditorBuildSettingsScene first = EditorBuildSettings.scenes.First(s => s.enabled);
            Assert.AreEqual(SceneNames.Bootstrap, Path.GetFileNameWithoutExtension(first.path));
        }

        [Test]
        public void EverySceneFile_Exists()
        {
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
                Assert.IsTrue(File.Exists(scene.path), scene.path + " does not exist");
        }

        [Test]
        public void GameScripts_NeverLoadAScenesByRawString()
        {
            string root = "Assets/_Project/Scripts";
            foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (file.Replace('\\', '/').Contains("/Contrib/")) continue;
                if (file.Replace('\\', '/').EndsWith("/SceneNames.cs")) continue;
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].TrimStart();
                    if (line.StartsWith("//")) continue;
                    bool loads = line.Contains("LoadScene(\"") || line.Contains("LoadSceneAsync(\"");
                    Assert.IsFalse(loads, file + ":" + (i + 1) + " loads a scene by raw string; use SceneNames");
                }
            }
        }
    }
}
