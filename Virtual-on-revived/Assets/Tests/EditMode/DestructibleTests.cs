using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VirtualOnRevived.Core;
using VirtualOnRevived.Environment;

namespace VirtualOnRevived.Tests.EditMode
{
    public class DestructibleTests
    {
        private static readonly Vector3 IsolatedTestOrigin = new Vector3(12000f, 12000f, 12000f);

        private sealed class StubDamageableTarget : MonoBehaviour, IDamageable
        {
            private float _currentHealth = 100f;

            public float CurrentHealth => _currentHealth;
            public bool IsDestroyed => _currentHealth <= 0f;
            public float TotalDamageReceived { get; private set; }
            public int DamageCallCount { get; private set; }

            public void TakeDamage(float amount)
            {
                if (float.IsNaN(amount) || amount <= 0f || IsDestroyed)
                {
                    return;
                }

                TotalDamageReceived += amount;
                DamageCallCount++;
                _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            }
        }

        private List<GameObject> _spawnedObjects;
        private SimulationMode _originalSimulationMode;

        [SetUp]
        public void SetUp()
        {
            _spawnedObjects = new List<GameObject>();
            _originalSimulationMode = Physics.simulationMode;
        }

        [TearDown]
        public void TearDown()
        {
            Physics.simulationMode = _originalSimulationMode;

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

        private GameObject CreateTrackedObject(string name, Vector3 position)
        {
            GameObject go = new GameObject(name);
            _spawnedObjects.Add(go);
            go.transform.position = position;
            return go;
        }

        private DestructibleCrystal CreateCrystal(
            float maxHealth = 80f,
            float explosionRadius = 8f,
            float explosionDamage = 35f,
            Vector3? position = null)
        {
            GameObject go = CreateTrackedObject("TestDestructibleCrystal", position ?? IsolatedTestOrigin);
            go.SetActive(false);

            DestructibleCrystal crystal = go.AddComponent<DestructibleCrystal>();

            SerializedObject so = new SerializedObject(crystal);
            so.FindProperty("maxHealth").floatValue = maxHealth;
            so.FindProperty("explosionRadius").floatValue = explosionRadius;
            so.FindProperty("explosionDamage").floatValue = explosionDamage;
            so.ApplyModifiedPropertiesWithoutUndo();

            go.SetActive(true);
            return crystal;
        }

        [Test]
        public void DestructibleCrystal_ImplementsIDamageableAndInitializesCurrentHealthInAwake()
        {
            DestructibleCrystal crystal = CreateCrystal(maxHealth: 80f);
            IDamageable damageable = crystal as IDamageable;

            Assert.IsNotNull(damageable, "DestructibleCrystal must implement IDamageable.");
            Assert.AreEqual(80f, crystal.CurrentHealth, 0.0001f);
            Assert.AreEqual(80f, damageable.CurrentHealth, 0.0001f);
            Assert.IsFalse(crystal.IsDestroyed);
            Assert.IsFalse(damageable.IsDestroyed);
        }

        [TestCase(0f)]
        [TestCase(-25f)]
        [TestCase(float.NaN)]
        public void DestructibleCrystal_NonPositiveOrNaNMaxHealth_ClampsToZeroAndStartsDestroyed(float invalidMaxHealth)
        {
            DestructibleCrystal crystal = CreateCrystal(maxHealth: invalidMaxHealth);

            Assert.AreEqual(0f, crystal.CurrentHealth, 0.0001f);
            Assert.IsTrue(crystal.IsDestroyed);

            crystal.TakeDamage(20f);
            Assert.AreEqual(0f, crystal.CurrentHealth, 0.0001f);
            Assert.IsTrue(crystal.IsDestroyed);
        }

        [TestCase(0f)]
        [TestCase(-10f)]
        [TestCase(float.NaN)]
        public void DestructibleCrystal_TakeDamage_NonPositiveAmount_IsNoOp(float invalidDamage)
        {
            DestructibleCrystal crystal = CreateCrystal(maxHealth: 80f);

            crystal.TakeDamage(invalidDamage);

            Assert.AreEqual(80f, crystal.CurrentHealth, 0.0001f);
            Assert.IsFalse(crystal.IsDestroyed);
        }

        [Test]
        public void DestructibleCrystal_TakeDamage_PartialReducesAndFatalOverkillClampsToZero()
        {
            DestructibleCrystal crystal = CreateCrystal(maxHealth: 80f);

            crystal.TakeDamage(30f);
            Assert.AreEqual(50f, crystal.CurrentHealth, 0.0001f);
            Assert.IsFalse(crystal.IsDestroyed);

            crystal.TakeDamage(100f);
            Assert.AreEqual(0f, crystal.CurrentHealth, 0.0001f);
            Assert.IsTrue(crystal.IsDestroyed);
        }

        [Test]
        public void DestructibleCrystal_Explosion_DamagesNearbyNonMechHealthIDamageableWithinRadius()
        {
            DestructibleCrystal crystal = CreateCrystal(
                maxHealth: 50f,
                explosionRadius: 8f,
                explosionDamage: 35f,
                position: IsolatedTestOrigin);

            GameObject targetObj = CreateTrackedObject("TestStubDamageable", IsolatedTestOrigin + new Vector3(3f, 0f, 0f));
            targetObj.AddComponent<SphereCollider>();
            StubDamageableTarget stub = targetObj.AddComponent<StubDamageableTarget>();

            Physics.SyncTransforms();

            crystal.TakeDamage(50f);

            Assert.IsTrue(crystal.IsDestroyed);
            Assert.AreEqual(1, stub.DamageCallCount, "Explosion must damage nearby non-MechHealth IDamageable target once.");
            Assert.AreEqual(35f, stub.TotalDamageReceived, 0.0001f);
            Assert.AreEqual(65f, stub.CurrentHealth, 0.0001f);
        }

        [Test]
        public void DestructibleCrystal_Explosion_MultiColliderChildHierarchy_DeduplicatesDamageAndRigidbodyImpulse()
        {
            DestructibleCrystal crystal = CreateCrystal(
                maxHealth: 50f,
                explosionRadius: 8f,
                explosionDamage: 35f,
                position: IsolatedTestOrigin);

            // Single-collider baseline target at +3m X
            GameObject singleRoot = CreateTrackedObject("SingleColliderTarget", IsolatedTestOrigin + new Vector3(3f, 0f, 0f));
            Rigidbody singleBody = singleRoot.AddComponent<Rigidbody>();
            singleBody.useGravity = false;
            singleBody.mass = 1f;
            singleBody.linearDamping = 0f;
            StubDamageableTarget singleStub = singleRoot.AddComponent<StubDamageableTarget>();

            GameObject singleChild = new GameObject("ChildCollider_0");
            singleChild.transform.SetParent(singleRoot.transform, false);
            singleChild.AddComponent<SphereCollider>();

            // Compound 3-child-collider target at symmetric -3m X
            GameObject compoundRoot = CreateTrackedObject("CompoundColliderTarget", IsolatedTestOrigin + new Vector3(-3f, 0f, 0f));
            Rigidbody compoundBody = compoundRoot.AddComponent<Rigidbody>();
            compoundBody.useGravity = false;
            compoundBody.mass = 1f;
            compoundBody.linearDamping = 0f;
            StubDamageableTarget compoundStub = compoundRoot.AddComponent<StubDamageableTarget>();

            for (int i = 0; i < 3; i++)
            {
                GameObject child = new GameObject($"ChildCollider_{i}");
                child.transform.SetParent(compoundRoot.transform, false);
                child.AddComponent<SphereCollider>();
            }

            Physics.simulationMode = SimulationMode.Script;
            Physics.SyncTransforms();

            crystal.TakeDamage(50f);
            Physics.Simulate(Time.fixedDeltaTime);

            Assert.IsTrue(crystal.IsDestroyed);
            Assert.AreEqual(1, singleStub.DamageCallCount);
            Assert.AreEqual(1, compoundStub.DamageCallCount, "Compound target with 3 child colliders must receive explosion damage once.");
            Assert.AreEqual(35f, compoundStub.TotalDamageReceived, 0.0001f);

            float singleSpeed = singleBody.linearVelocity.magnitude;
            float compoundSpeed = compoundBody.linearVelocity.magnitude;
            Assert.Greater(singleSpeed, 0.01f, "Explosion impulse should impart non-zero velocity to dynamic Rigidbody.");
            Assert.AreEqual(
                singleSpeed,
                compoundSpeed,
                0.001f,
                "Compound Rigidbody with 3 child colliders must receive the same single explosion impulse as a 1-collider Rigidbody.");
        }

        [Test]
        public void DestructibleCrystal_AfterDestruction_SubsequentTakeDamageOrExplodeDoesNotRetriggerAoE()
        {
            DestructibleCrystal crystal = CreateCrystal(
                maxHealth: 50f,
                explosionRadius: 8f,
                explosionDamage: 35f,
                position: IsolatedTestOrigin);

            Physics.SyncTransforms();
            crystal.TakeDamage(50f);
            Assert.IsTrue(crystal.IsDestroyed);

            GameObject lateTargetObj = CreateTrackedObject("LateDamageableTarget", IsolatedTestOrigin + new Vector3(2f, 0f, 0f));
            lateTargetObj.AddComponent<SphereCollider>();
            StubDamageableTarget lateStub = lateTargetObj.AddComponent<StubDamageableTarget>();
            Physics.SyncTransforms();

            crystal.TakeDamage(50f);
            crystal.ExplodeAndDestroy();

            Assert.AreEqual(0, lateStub.DamageCallCount, "Destroyed crystal must never re-trigger AoE explosion.");
            Assert.AreEqual(100f, lateStub.CurrentHealth, 0.0001f);
        }

        private DestructibleBuilding CreateBuilding(float maxHealth = 500f)
        {
            GameObject go = CreateTrackedObject("TestDestructibleBuilding", IsolatedTestOrigin);
            go.SetActive(false);

            DestructibleBuilding building = go.AddComponent<DestructibleBuilding>();

            SerializedObject so = new SerializedObject(building);
            so.FindProperty("maxHealth").floatValue = maxHealth;
            so.ApplyModifiedPropertiesWithoutUndo();

            go.SetActive(true);
            return building;
        }

        [Test]
        public void DestructibleBuilding_ImplementsIDamageableAndInitializesCurrentHealthInAwake()
        {
            DestructibleBuilding building = CreateBuilding(maxHealth: 500f);
            IDamageable damageable = building as IDamageable;

            Assert.IsNotNull(damageable, "DestructibleBuilding must implement IDamageable.");
            Assert.AreEqual(500f, building.CurrentHealth, 0.0001f);
            Assert.AreEqual(500f, damageable.CurrentHealth, 0.0001f);
            Assert.IsFalse(building.IsDestroyed);
            Assert.IsFalse(damageable.IsDestroyed);
        }

        [TestCase(0f)]
        [TestCase(-50f)]
        [TestCase(float.NaN)]
        public void DestructibleBuilding_NonPositiveOrNaNMaxHealth_ClampsToZeroAndStartsDestroyed(float invalidMaxHealth)
        {
            DestructibleBuilding building = CreateBuilding(maxHealth: invalidMaxHealth);

            Assert.AreEqual(0f, building.CurrentHealth, 0.0001f);
            Assert.IsTrue(building.IsDestroyed);

            building.TakeDamage(25f);
            Assert.AreEqual(0f, building.CurrentHealth, 0.0001f);
            Assert.IsTrue(building.IsDestroyed);
        }

        [TestCase(0f)]
        [TestCase(-15f)]
        [TestCase(float.NaN)]
        public void DestructibleBuilding_TakeDamage_NonPositiveAmount_IsNoOp(float invalidDamage)
        {
            DestructibleBuilding building = CreateBuilding(maxHealth: 500f);

            building.TakeDamage(invalidDamage);

            Assert.AreEqual(500f, building.CurrentHealth, 0.0001f);
            Assert.IsFalse(building.IsDestroyed);
        }

        [Test]
        public void DestructibleBuilding_TakeDamage_PartialReducesAndFatalOverkillClampsToZero()
        {
            DestructibleBuilding building = CreateBuilding(maxHealth: 500f);

            building.TakeDamage(150f);
            Assert.AreEqual(350f, building.CurrentHealth, 0.0001f);
            Assert.IsFalse(building.IsDestroyed);

            building.TakeDamage(500f);
            Assert.AreEqual(0f, building.CurrentHealth, 0.0001f);
            Assert.IsTrue(building.IsDestroyed);
        }

        [Test]
        public void DestructibleBuilding_TakeDamage_AfterDestruction_IsIgnoredAndKeepsCurrentHealthAtZero()
        {
            DestructibleBuilding building = CreateBuilding(maxHealth: 100f);

            building.TakeDamage(150f);
            Assert.AreEqual(0f, building.CurrentHealth, 0.0001f);
            Assert.IsTrue(building.IsDestroyed);

            building.TakeDamage(50f);
            Assert.AreEqual(0f, building.CurrentHealth, 0.0001f);
            Assert.IsTrue(building.IsDestroyed);
        }
    }
}
