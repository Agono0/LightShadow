using System.Reflection;
using LightShadow.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // DawnRiser.Capture runs on Awake: it snapshots every child light's
    // intensity (so the rise can scale back up to it), finds the glow plane by
    // name when it is not wired, and records the glow base color. The rise
    // coroutine itself needs play mode and is not run here.
    public class DawnRiserTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        GameObject root;
        Material material;

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
            if (material != null) Object.DestroyImmediate(material);
        }

        DawnRiser Make(params float[] intensities)
        {
            root = new GameObject("DawnRiserTest");
            DawnRiser riser = root.AddComponent<DawnRiser>();
            foreach (float intensity in intensities)
            {
                GameObject child = new GameObject("Lamp");
                child.transform.SetParent(root.transform);
                Light light = child.AddComponent<Light>();
                light.intensity = intensity;
            }
            return riser;
        }

        static float[] BaseIntensity(DawnRiser riser) =>
            (float[])typeof(DawnRiser).GetField("baseIntensity", Any).GetValue(riser);

        static Light[] Lights(DawnRiser riser) =>
            (Light[])typeof(DawnRiser).GetField("lights", Any).GetValue(riser);

        static void Capture(DawnRiser riser) => UnityMessages.Call(riser, "Awake");

        [Test]
        public void Capture_RecordsEachLightsIntensityInOrder()
        {
            DawnRiser riser = Make(1.5f, 3f, 0.25f);
            Capture(riser);
            Assert.AreEqual(3, Lights(riser).Length);
            float[] captured = BaseIntensity(riser);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(Lights(riser)[i].intensity, captured[i], 0.0001f, "light " + i);
            CollectionAssert.AreEquivalent(new[] { 1.5f, 3f, 0.25f }, captured);
        }

        [Test]
        public void Capture_IncludesInactiveChildLights()
        {
            DawnRiser riser = Make(2f);
            riser.transform.GetChild(0).gameObject.SetActive(false);
            Capture(riser);
            Assert.AreEqual(1, Lights(riser).Length, "the chase root starts inactive, so its lamps must still count");
            Assert.AreEqual(2f, BaseIntensity(riser)[0], 0.0001f);
        }

        [Test]
        public void Capture_WithNoLights_IsHarmless()
        {
            DawnRiser riser = Make();
            Assert.DoesNotThrow(() => Capture(riser));
            Assert.AreEqual(0, Lights(riser).Length);
        }

        [Test]
        public void Capture_FindsTheDawnPlaneByName()
        {
            DawnRiser riser = Make(1f);
            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plane.name = "DawnPlane";
            plane.transform.SetParent(root.transform);
            Capture(riser);
            Assert.IsNotNull(riser.glow);
            Assert.AreSame(plane.GetComponent<Renderer>(), riser.glow);
        }

        [Test]
        public void Capture_KeepsAWiredGlow_AndReadsItsBaseColor()
        {
            DawnRiser riser = Make(1f);
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.SetParent(root.transform);
            Renderer renderer = quad.GetComponent<Renderer>();
            material = new Material(Shader.Find("Sprites/Default"));
            material.color = new Color(0.9f, 0.6f, 0.2f, 1f);
            renderer.sharedMaterial = material;
            riser.glow = renderer;
            Capture(riser);

            Assert.AreSame(renderer, riser.glow, "a wired glow is never replaced");
            Color baseGlow = (Color)typeof(DawnRiser).GetField("baseGlow", Any).GetValue(riser);
            Assert.AreEqual(0.9f, baseGlow.r, 0.01f);
            Assert.AreEqual(0.6f, baseGlow.g, 0.01f);
        }

        [Test]
        public void DefaultDuration_IsASlowSunrise()
        {
            DawnRiser riser = Make();
            Assert.GreaterOrEqual(riser.duration, 1.5f);
            Assert.LessOrEqual(riser.duration, 5f);
        }
    }
}
