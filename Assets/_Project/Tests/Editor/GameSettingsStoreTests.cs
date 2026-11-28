using System;
using LightShadow.Core;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // GameSettings value setters: clamping, wrap-around, toggles, persistence
    // to PlayerPrefs and the Changed event. Only setters that do not touch the
    // render pipeline or the screen are exercised. Values are restored.
    public class GameSettingsStoreTests
    {
        float brightness, sensitivity;
        bool narrator, fps, debug;
        int controlSize;
        int changed;

        void OnChanged() { changed++; }

        [SetUp]
        public void SetUp()
        {
            brightness = GameSettings.Brightness;
            sensitivity = GameSettings.Sensitivity;
            narrator = GameSettings.NarratorEnabled;
            fps = GameSettings.ShowFps;
            debug = GameSettings.DebugMode;
            controlSize = GameSettings.ControlSizeIndex;
            changed = 0;
            GameSettings.Changed += OnChanged;
        }

        [TearDown]
        public void TearDown()
        {
            GameSettings.Changed -= OnChanged;
            GameSettings.SetBrightness(brightness);
            GameSettings.SetSensitivity(sensitivity);
            if (GameSettings.NarratorEnabled != narrator) GameSettings.ToggleNarrator();
            if (GameSettings.ShowFps != fps) GameSettings.ToggleFps();
            GameSettings.SetDebugMode(debug);
            GameSettings.SetControlSize(controlSize);
        }

        [Test]
        public void Brightness_IsClampedToZeroOne()
        {
            GameSettings.SetBrightness(3f);
            Assert.AreEqual(1f, GameSettings.Brightness, 0.0001f);
            GameSettings.SetBrightness(-2f);
            Assert.AreEqual(0f, GameSettings.Brightness, 0.0001f);
            GameSettings.SetBrightness(0.3f);
            Assert.AreEqual(0.3f, GameSettings.Brightness, 0.0001f);
        }

        [Test]
        public void Sensitivity_IsClampedToTheSupportedBand()
        {
            GameSettings.SetSensitivity(99f);
            Assert.AreEqual(2.5f, GameSettings.Sensitivity, 0.0001f);
            GameSettings.SetSensitivity(0f);
            Assert.AreEqual(0.4f, GameSettings.Sensitivity, 0.0001f);
        }

        [Test]
        public void Setters_PersistToPlayerPrefs()
        {
            GameSettings.SetBrightness(0.8f);
            GameSettings.SetSensitivity(1.7f);
            Assert.AreEqual(0.8f, PlayerPrefs.GetFloat("LS_Brightness", -1f), 0.0001f);
            Assert.AreEqual(1.7f, PlayerPrefs.GetFloat("LS_Sensitivity", -1f), 0.0001f);
        }

        [Test]
        public void Toggles_FlipAndPersist()
        {
            bool before = GameSettings.NarratorEnabled;
            GameSettings.ToggleNarrator();
            Assert.AreEqual(!before, GameSettings.NarratorEnabled);
            Assert.AreEqual(!before ? 1 : 0, PlayerPrefs.GetInt("LS_Narrator", -1));

            bool fpsBefore = GameSettings.ShowFps;
            GameSettings.ToggleFps();
            Assert.AreEqual(!fpsBefore, GameSettings.ShowFps);
            Assert.AreEqual(!fpsBefore ? 1 : 0, PlayerPrefs.GetInt(GameSettings.ShowFpsKey, -1));
        }

        [Test]
        public void DebugMode_PersistsUnderItsKey()
        {
            GameSettings.SetDebugMode(true);
            Assert.IsTrue(GameSettings.DebugMode);
            Assert.AreEqual(1, PlayerPrefs.GetInt(GameSettings.DebugModeKey, -1));
            GameSettings.SetDebugMode(false);
            Assert.AreEqual(0, PlayerPrefs.GetInt(GameSettings.DebugModeKey, -1));
        }

        [Test]
        public void ControlSize_WrapsAroundBothWays()
        {
            GameSettings.SetControlSize(4);
            Assert.AreEqual(0, GameSettings.ControlSizeIndex);
            GameSettings.SetControlSize(-1);
            Assert.AreEqual(3, GameSettings.ControlSizeIndex);
        }

        [Test]
        public void ControlSize_ScaleGrowsWithTheIndex()
        {
            float previous = 0f;
            for (int i = 0; i < 4; i++)
            {
                GameSettings.SetControlSize(i);
                Assert.Greater(GameSettings.ControlScale, previous, "control size " + i);
                previous = GameSettings.ControlScale;
            }
            GameSettings.SetControlSize(1);
            Assert.AreEqual("100%", GameSettings.ControlSizeLabel());
        }

        [Test]
        public void EverySetter_RaisesChangedOnce()
        {
            GameSettings.SetBrightness(0.4f);
            Assert.AreEqual(1, changed);
            GameSettings.SetSensitivity(1.2f);
            Assert.AreEqual(2, changed);
            GameSettings.ToggleNarrator();
            Assert.AreEqual(3, changed);
            GameSettings.SetControlSize(2);
            Assert.AreEqual(4, changed);
        }
    }
}
