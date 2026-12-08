using System;
using System.Reflection;
using NUnit.Framework;
using VirtualOnRevived.Core;

namespace VirtualOnRevived.Tests.EditMode
{
    public class IDamageableContractTests
    {
        private sealed class FakeDamageable : IDamageable
        {
            public float CurrentHealth { get; private set; }
            public bool IsDestroyed => CurrentHealth <= 0f;

            public FakeDamageable(float initialHealth)
            {
                CurrentHealth = initialHealth > 0f ? initialHealth : 0f;
            }

            public void TakeDamage(float amount)
            {
                if (IsDestroyed || amount <= 0f)
                {
                    return;
                }

                CurrentHealth = Math.Max(0f, CurrentHealth - amount);
            }
        }

        [Test]
        public void IDamageable_IsPublicInterfaceWithReadOnlyHealthDestroyedAndTakeDamageMethod()
        {
            Type contractType = typeof(IDamageable);

            Assert.IsTrue(contractType.IsInterface, "IDamageable must be an interface.");
            Assert.IsTrue(contractType.IsPublic, "IDamageable must be public.");
            Assert.AreEqual("VirtualOnRevived.Core", contractType.Namespace);

            PropertyInfo currentHealthProp = contractType.GetProperty("CurrentHealth");
            Assert.IsNotNull(currentHealthProp, "IDamageable must expose CurrentHealth property.");
            Assert.AreEqual(typeof(float), currentHealthProp.PropertyType);
            Assert.IsTrue(currentHealthProp.CanRead, "CurrentHealth must be readable.");
            Assert.IsFalse(currentHealthProp.CanWrite, "CurrentHealth must be read-only.");

            PropertyInfo isDestroyedProp = contractType.GetProperty("IsDestroyed");
            Assert.IsNotNull(isDestroyedProp, "IDamageable must expose IsDestroyed property.");
            Assert.AreEqual(typeof(bool), isDestroyedProp.PropertyType);
            Assert.IsTrue(isDestroyedProp.CanRead, "IsDestroyed must be readable.");
            Assert.IsFalse(isDestroyedProp.CanWrite, "IsDestroyed must be read-only.");

            MethodInfo takeDamageMethod = contractType.GetMethod("TakeDamage", new[] { typeof(float) });
            Assert.IsNotNull(takeDamageMethod, "IDamageable must expose TakeDamage(float) method.");
            Assert.AreEqual(typeof(void), takeDamageMethod.ReturnType);
        }

        [Test]
        public void IDamageable_PolymorphicTakeDamage_ReducesHealthAndTransitionsToDestroyed()
        {
            IDamageable target = new FakeDamageable(100f);

            Assert.AreEqual(100f, target.CurrentHealth);
            Assert.IsFalse(target.IsDestroyed);

            target.TakeDamage(40f);
            Assert.AreEqual(60f, target.CurrentHealth);
            Assert.IsFalse(target.IsDestroyed);

            target.TakeDamage(80f);
            Assert.AreEqual(0f, target.CurrentHealth);
            Assert.IsTrue(target.IsDestroyed);
        }
    }
}
