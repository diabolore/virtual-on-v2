using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using VirtualOnRevived.Core;
using VirtualOnRevived.Health;

namespace VirtualOnRevived.Tests.EditMode
{
    public class MechHealthTests
    {
        private List<GameObject> _spawnedObjects;

        [SetUp]
        public void SetUp()
        {
            _spawnedObjects = new List<GameObject>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_spawnedObjects != null)
            {
                for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
                {
                    if (_spawnedObjects[i] != null)
                    {
                        Object.DestroyImmediate(_spawnedObjects[i]);
                    }
                }

                _spawnedObjects.Clear();
            }
        }

        private MechHealth CreateMechHealth(float maxHealth)
        {
            GameObject go = new GameObject("TestMechHealth");
            _spawnedObjects.Add(go);
            go.SetActive(false);

            MechHealth health = go.AddComponent<MechHealth>();
            health.maxHealth = maxHealth;
            if (health.OnDamageTakenRatio == null)
            {
                health.OnDamageTakenRatio = new UnityEvent<float>();
            }

            go.SetActive(true);
            return health;
        }

        [Test]
        public void Awake_ImplementsIDamageableAndInitializesCurrentHealthToMaxHealth()
        {
            MechHealth health = CreateMechHealth(500f);
            IDamageable damageable = health as IDamageable;

            Assert.IsNotNull(damageable, "MechHealth must implement IDamageable.");
            Assert.AreEqual(500f, health.CurrentHealth);
            Assert.AreEqual(500f, damageable.CurrentHealth);
            Assert.IsFalse(health.IsDestroyed);
            Assert.IsFalse(damageable.IsDestroyed);
        }

        [TestCase(0f)]
        [TestCase(-25f)]
        [TestCase(float.NaN)]
        public void TakeDamage_NonPositiveAmount_IsNoOpAndDoesNotInvokeEvents(float invalidDamage)
        {
            MechHealth health = CreateMechHealth(200f);

            int healthChangedCount = 0;
            int unityEventCount = 0;
            int deathCount = 0;

            health.OnHealthChanged += _ => healthChangedCount++;
            health.OnDamageTakenRatio.AddListener(_ => unityEventCount++);
            health.OnDeath += () => deathCount++;

            health.TakeDamage(invalidDamage);

            Assert.AreEqual(200f, health.CurrentHealth);
            Assert.IsFalse(health.IsDestroyed);
            Assert.AreEqual(0, healthChangedCount, "OnHealthChanged must not fire for non-positive damage.");
            Assert.AreEqual(0, unityEventCount, "OnDamageTakenRatio must not fire for non-positive damage.");
            Assert.AreEqual(0, deathCount, "OnDeath must not fire for non-positive damage.");
        }

        [TestCase(0f)]
        [TestCase(-100f)]
        [TestCase(float.NaN)]
        public void Awake_NonPositiveMaxHealth_ClampsCurrentHealthToZeroAndNeverEmitsNaNOrInfinity(float invalidMaxHealth)
        {
            MechHealth health = CreateMechHealth(invalidMaxHealth);

            List<float> observedRatios = new List<float>();
            health.OnHealthChanged += ratio => observedRatios.Add(ratio);
            health.OnDamageTakenRatio.AddListener(ratio => observedRatios.Add(ratio));

            Assert.AreEqual(0f, health.CurrentHealth);
            Assert.IsTrue(health.IsDestroyed);

            health.TakeDamage(10f);

            Assert.AreEqual(0f, health.CurrentHealth);
            Assert.IsTrue(health.IsDestroyed);
            foreach (float ratio in observedRatios)
            {
                Assert.IsFalse(float.IsNaN(ratio), "Ratio must never be NaN.");
                Assert.IsFalse(float.IsInfinity(ratio), "Ratio must never be Infinity.");
            }
        }

        [Test]
        public void TakeDamage_PartialPositiveDamage_ReducesHealthAndEmitsRatio()
        {
            MechHealth health = CreateMechHealth(200f);

            float observedCodeRatio = -1f;
            float observedUnityRatio = -1f;
            int deathCount = 0;

            health.OnHealthChanged += ratio => observedCodeRatio = ratio;
            health.OnDamageTakenRatio.AddListener(ratio => observedUnityRatio = ratio);
            health.OnDeath += () => deathCount++;

            health.TakeDamage(50f);

            Assert.AreEqual(150f, health.CurrentHealth, 0.0001f);
            Assert.IsFalse(health.IsDestroyed);
            Assert.AreEqual(0.75f, observedCodeRatio, 0.0001f);
            Assert.AreEqual(0.75f, observedUnityRatio, 0.0001f);
            Assert.AreEqual(0, deathCount);
        }

        [Test]
        public void TakeDamage_FatalAndOverkillDamage_ClampsToZeroAndFiresOnDeathExactlyOnce()
        {
            MechHealth health = CreateMechHealth(100f);

            int healthChangedCount = 0;
            float lastRatio = -1f;
            int deathCount = 0;

            health.OnHealthChanged += ratio =>
            {
                healthChangedCount++;
                lastRatio = ratio;
            };
            health.OnDeath += () => deathCount++;

            health.TakeDamage(150f);

            Assert.AreEqual(0f, health.CurrentHealth);
            Assert.IsTrue(health.IsDestroyed);
            Assert.AreEqual(1, healthChangedCount);
            Assert.AreEqual(0f, lastRatio, 0.0001f);
            Assert.AreEqual(1, deathCount, "OnDeath must fire once on fatal damage.");

            health.TakeDamage(50f);

            Assert.AreEqual(0f, health.CurrentHealth);
            Assert.IsTrue(health.IsDestroyed);
            Assert.AreEqual(1, healthChangedCount, "Subsequent damage after destruction must be ignored.");
            Assert.AreEqual(1, deathCount, "OnDeath must not re-fire after destruction.");
        }
    }
}
