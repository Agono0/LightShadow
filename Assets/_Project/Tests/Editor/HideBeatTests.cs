using LightShadow.Enemy;
using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Rules of the hide-and-seek beat (HideBeat). The runtime wrapper needs a
    // scene; CI is the first run of any of this.
    public class HideBeatTests
    {
        const int Patrol = (int)EnemyBehaviour.State.Patrol;
        const int Stalk = (int)EnemyBehaviour.State.Stalk;
        const int Chase = (int)EnemyBehaviour.State.Chase;
        const int Search = (int)EnemyBehaviour.State.Search;
        const int Investigate = (int)EnemyBehaviour.State.Investigate;

        [Test]
        public void HiddenThroughSearch_ThenPatrol_Survives()
        {
            var b = new HideBeat();
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Search, true));
            Assert.IsTrue(b.Armed);
            Assert.AreEqual(HideBeat.Outcome.Survived, b.OnEnemyState(Patrol, true));
            Assert.AreEqual(1, b.Survivals);
            Assert.IsFalse(b.InSearch);
            Assert.IsFalse(b.Armed);
        }

        [Test]
        public void NotHiddenWhenSearchStarts_NoRewardEvenIfSheHidesLaterWithoutArming()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, false);
            Assert.IsFalse(b.Armed);
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Patrol, false));
            Assert.AreEqual(0, b.Survivals);
        }

        [Test]
        public void SlippingIntoASpotDuringSearch_Arms()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, false);
            b.OnHiddenChanged(true);
            Assert.IsTrue(b.Armed);
            Assert.AreEqual(HideBeat.Outcome.Survived, b.OnEnemyState(Patrol, true));
        }

        [Test]
        public void LeavingTheSpot_Disarms_NoReward()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            b.OnHiddenChanged(false);
            Assert.IsFalse(b.Armed);
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Patrol, false));
            Assert.AreEqual(0, b.Survivals);
        }

        [Test]
        public void ArmedButNoLongerHiddenAtTheEnd_NoReward()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Patrol, false));
            Assert.AreEqual(0, b.Survivals);
        }

        [Test]
        public void SearchEndingInChase_WhileArmed_IsFailed()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            Assert.AreEqual(HideBeat.Outcome.Failed, b.OnEnemyState(Chase, true));
            Assert.AreEqual(0, b.Survivals);
            Assert.IsFalse(b.InSearch);
        }

        [Test]
        public void SearchEndingInChase_WhileNotArmed_IsNotCountedAsFailed()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, false);
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Chase, false));
        }

        [Test]
        public void Caught_Disarms_AndLaterPatrolPaysNothing()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            b.OnCaught();
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Patrol, true));
            Assert.AreEqual(0, b.Survivals);
        }

        [Test]
        public void StatesOutsideASearch_DoNothing()
        {
            var b = new HideBeat();
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Stalk, true));
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Investigate, true));
            Assert.AreEqual(HideBeat.Outcome.None, b.OnEnemyState(Patrol, true));
            Assert.AreEqual(0, b.Survivals);
        }

        [Test]
        public void HiddenFlagChangesOutsideASearch_AreIgnored()
        {
            var b = new HideBeat();
            b.OnHiddenChanged(true);
            Assert.IsFalse(b.Armed);
        }

        [Test]
        public void SurvivingTwice_CountsTwice()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            b.OnEnemyState(Patrol, true);
            b.OnEnemyState(Search, true);
            Assert.AreEqual(HideBeat.Outcome.Survived, b.OnEnemyState(Stalk, true));
            Assert.AreEqual(2, b.Survivals);
        }

        [Test]
        public void SearchRestart_RechecksTheHiddenFlag()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            b.OnEnemyState(Search, false);
            Assert.IsFalse(b.Armed);
            Assert.IsTrue(b.InSearch);
        }

        [Test]
        public void ResetRun_ClearsEverything()
        {
            var b = new HideBeat();
            b.OnEnemyState(Search, true);
            b.OnEnemyState(Patrol, true);
            b.OnEnemyState(Search, true);
            b.ResetRun();
            Assert.AreEqual(0, b.Survivals);
            Assert.IsFalse(b.InSearch);
            Assert.IsFalse(b.Armed);
        }

        [Test]
        public void Reward_TapersAndNeverGoesNegative()
        {
            Assert.AreEqual(12f, HideBeat.Reward(12f, 1), 1e-5f);
            Assert.AreEqual(9f, HideBeat.Reward(12f, 2), 1e-5f);
            Assert.AreEqual(6f, HideBeat.Reward(12f, 3), 1e-5f);
            Assert.AreEqual(3f, HideBeat.Reward(12f, 4), 1e-5f);
            Assert.AreEqual(3f, HideBeat.Reward(12f, 40), 1e-5f);
            Assert.AreEqual(0f, HideBeat.Reward(12f, 0));
            Assert.AreEqual(0f, HideBeat.Reward(0f, 1));
            Assert.AreEqual(0f, HideBeat.Reward(-5f, 1));
            Assert.AreEqual(0f, HideBeat.Reward(float.NaN, 1));
        }

        [Test]
        public void Reward_IsMonotonicallyNonIncreasing()
        {
            float prev = float.MaxValue;
            for (int n = 1; n <= 8; n++)
            {
                float r = HideBeat.Reward(10f, n);
                Assert.LessOrEqual(r, prev);
                prev = r;
            }
        }

        [Test]
        public void StateConstants_MatchTheEnum()
        {
            Assert.AreEqual(2, Chase);
            Assert.AreEqual(6, Search);
        }

        [Test]
        public void Config_DefaultBonusIsTwelve()
        {
            var cfg = UnityEngine.ScriptableObject.CreateInstance<LightShadow.Core.GameConfig>();
            try { Assert.AreEqual(12f, cfg.hideSurvivalMeterBonus, 1e-5f); }
            finally { UnityEngine.Object.DestroyImmediate(cfg); }
        }

        [Test]
        public void GameEvents_HideSurvivedReachesSubscribers()
        {
            int got = -1;
            System.Action<int> h = n => got = n;
            LightShadow.Core.GameEvents.HideSurvived += h;
            try { LightShadow.Core.GameEvents.RaiseHideSurvived(3); }
            finally { LightShadow.Core.GameEvents.HideSurvived -= h; }
            Assert.AreEqual(3, got);
        }
    }
}
