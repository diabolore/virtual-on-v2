using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace VirtualOnRevived.Tests.EditMode
{
    public class NamespaceConventionTests
    {
        private const string RuntimeAssemblyName = "VirtualOnRevived.Runtime";
        private const string EditorAssemblyName = "VirtualOnRevived.Editor";

        private static Assembly LoadAssembly(string assemblyName)
        {
            Assembly assembly = Assembly.Load(assemblyName);
            Assert.IsNotNull(assembly, $"Expected assembly '{assemblyName}' to be loadable.");
            return assembly;
        }

        private static Assembly LoadRuntimeAssembly()
        {
            return LoadAssembly(RuntimeAssemblyName);
        }

        private static bool IsUserDefinedType(Type type)
        {
            for (Type current = type; current != null; current = current.DeclaringType)
            {
                if (current.IsDefined(typeof(CompilerGeneratedAttribute), false) ||
                    current.Name.StartsWith("<", StringComparison.Ordinal) ||
                    current.Name.StartsWith("UnitySourceGenerated", StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }

        private static Type FindSingleRuntimeTypeByName(string typeName)
        {
            Type[] matches = LoadRuntimeAssembly()
                .GetTypes()
                .Where(t => IsUserDefinedType(t) && string.Equals(t.Name, typeName, StringComparison.Ordinal))
                .ToArray();

            Assert.AreEqual(
                1,
                matches.Length,
                $"Expected exactly one runtime type named '{typeName}', but found {matches.Length}.");

            return matches[0];
        }

        [Test]
        public void RuntimeAssembly_HasNoUserDefinedTypesInGlobalNamespace()
        {
            string[] globalNamespaceTypes = LoadRuntimeAssembly()
                .GetTypes()
                .Where(IsUserDefinedType)
                .Where(t => string.IsNullOrEmpty(t.Namespace))
                .Select(t => t.FullName)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToArray();

            Assert.IsEmpty(
                globalNamespaceTypes,
                $"Found runtime types in the global namespace: {string.Join(", ", globalNamespaceTypes)}");
        }

        [Test]
        public void ObjectPoolManager_ResidesInVirtualOnRevivedCoreNamespace()
        {
            Type type = FindSingleRuntimeTypeByName("ObjectPoolManager");
            Assert.AreEqual("VirtualOnRevived.Core", type.Namespace);
        }

        [Test]
        public void MechHealth_ResidesInVirtualOnRevivedHealthNamespace()
        {
            Type type = FindSingleRuntimeTypeByName("MechHealth");
            Assert.AreEqual("VirtualOnRevived.Health", type.Namespace);
        }

        [TestCase("DetachableArmor")]
        [TestCase("MechFuel")]
        [TestCase("MechMotor")]
        [TestCase("ModularArmorDetacher")]
        public void MechRuntimeTypes_ResideInVirtualOnRevivedMechNamespace(string typeName)
        {
            Type type = FindSingleRuntimeTypeByName(typeName);
            Assert.AreEqual("VirtualOnRevived.Mech", type.Namespace);
        }

        [Test]
        public void RuntimeAndEditorAssemblies_HaveNoTypesInCameraOrBareCombatNamespaces()
        {
            Assembly[] assemblies =
            {
                LoadAssembly(RuntimeAssemblyName),
                LoadAssembly(EditorAssemblyName)
            };

            string[] forbiddenNamespaceTypes = assemblies
                .SelectMany(a => a.GetTypes())
                .Where(IsUserDefinedType)
                .Where(t =>
                    string.Equals(t.Namespace, "Camera", StringComparison.Ordinal) ||
                    string.Equals(t.Namespace, "Combat", StringComparison.Ordinal))
                .Select(t => t.FullName)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToArray();

            Assert.IsEmpty(
                forbiddenNamespaceTypes,
                $"Found types in forbidden 'Camera' or bare 'Combat' namespaces: {string.Join(", ", forbiddenNamespaceTypes)}");
        }

        [Test]
        public void RuntimeAssembly_AllUserDefinedTypesStartWithVirtualOnRevivedNamespace()
        {
            string[] nonConformingTypes = LoadRuntimeAssembly()
                .GetTypes()
                .Where(IsUserDefinedType)
                .Where(t =>
                    string.IsNullOrEmpty(t.Namespace) ||
                    !t.Namespace.StartsWith("VirtualOnRevived.", StringComparison.Ordinal))
                .Select(t => t.FullName)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToArray();

            Assert.IsEmpty(
                nonConformingTypes,
                $"Found runtime types outside 'VirtualOnRevived.*' namespaces: {string.Join(", ", nonConformingTypes)}");
        }

        [Test]
        public void EditorAssembly_AllUserDefinedTypesResideInVirtualOnRevivedNamespaceHierarchy()
        {
            string[] nonConformingEditorTypes = LoadAssembly(EditorAssemblyName)
                .GetTypes()
                .Where(IsUserDefinedType)
                .Where(t =>
                    string.IsNullOrEmpty(t.Namespace) ||
                    !(string.Equals(t.Namespace, "VirtualOnRevived.Editor", StringComparison.Ordinal) ||
                      t.Namespace.StartsWith("VirtualOnRevived.Editor.", StringComparison.Ordinal)))
                .Select(t => t.FullName)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToArray();

            Assert.IsEmpty(
                nonConformingEditorTypes,
                $"Found editor types outside 'VirtualOnRevived.Editor' namespace hierarchy: {string.Join(", ", nonConformingEditorTypes)}");
        }

        [Test]
        public void MechCameraController_ResidesInVirtualOnRevivedCameraNamespace()
        {
            Type type = FindSingleRuntimeTypeByName("MechCameraController");
            Assert.AreEqual("VirtualOnRevived.Camera", type.Namespace);
        }

        [TestCase("LaserSword")]
        [TestCase("MachineGun")]
        [TestCase("Projectile")]
        [TestCase("TargetingSystem")]
        [TestCase("WeaponBase")]
        [TestCase("WeaponController")]
        public void CombatRuntimeTypes_ResideInVirtualOnRevivedCombatNamespace(string typeName)
        {
            Type type = FindSingleRuntimeTypeByName(typeName);
            Assert.AreEqual("VirtualOnRevived.Combat", type.Namespace);
        }
    }
}
