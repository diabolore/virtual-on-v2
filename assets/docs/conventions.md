---
id: "CONV"
title: "Coding Conventions"
status: active
date: 2026-11-24
language: "C# (Unity 6)"
keywords: [conventions, naming, namespaces, unity-6, error-handling, testing]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode]
related: [ADR-0001, P-0001, C-0001]
---

# Coding Conventions

## Naming
- **Variables**: `camelCase` for local variables and parameters; `_camelCase` for private fields; `[SerializeField] private` for Inspector-bound state.
- **Functions**: `PascalCase` for methods, properties, and C# events (`OnDeath`, `OnHealthChanged`).
- **Classes / Components**: `PascalCase`; interfaces prefixed with `I` (`IDamageable`).
- **Namespaces**: Mandatory `VirtualOnRevived.<Domain>` matching folder hierarchy (`Core`, `Health`, `Mech`, `Combat`, `Camera`, `AI`, `Environment`, `UI`, `Editor`, `Tests.EditMode`, `Tests.PlayMode`). Global-namespace types, bare `namespace Combat`, and colliding `namespace Camera` are prohibited and enforced by `NamespaceConventionTests.cs`.
- **Files / Directories**: One primary `MonoBehaviour`/class per `.cs` file matching the class name; preserve `.cs.meta` files in place when refactoring to protect scene/prefab `m_Script` GUIDs.

## Formatting
- **Indentation**: 4 spaces (standard Unity C#).
- **Line Length**: Prefer <= 120 characters for readability.
- **Wrapping**: Allman-style braces for types and methods.
- **Braces / Spacing**: Single space after control-flow keywords (`if`, `foreach`, `for`); explicit braces for multi-line blocks.

## Error Handling
- **Patterns**: Defensive input guards at public API boundaries (`if (amount <= 0f || IsDestroyed) return;`, `Mathf.Max(0f, maxHealth)`, `maxHealth > 0f` ratio checks to prevent `NaN`/`Infinity`).
- **Lifecycle Initialization**: Initialize runtime component state (such as `_currentHealth`) in `Awake()` rather than `Start()` so EditMode tests and same-frame callers work without reflection hacks.
- **Try / Catch**: Reserve for external I/O or Editor tooling; avoid exception-driven control flow in per-frame gameplay loops.
- **Logging**: Use `UnityEngine.Debug.LogWarning` / `Debug.LogError` sparingly; keep test runs free of unexpected error logs.

## Imports & Exports
- **Order**: `System.*`, `UnityEngine.*` / `UnityEditor.*`, then `VirtualOnRevived.*`.
- **Import Style**: Explicit `using` directives; qualify `UnityEngine.Camera` when referenced inside `VirtualOnRevived.Camera` to avoid shadowing.
- **Exports**: Minimal public API surface; expose interfaces (`IDamageable`) and explicit test-callable methods (`ArenaBootstrapper.ApplyGravityOverride()`, `RestoreGravity()`) instead of reflecting on private Unity lifecycle methods.
- **Assembly Boundaries**: Runtime code lives in `VirtualOnRevived.Runtime.asmdef`; Editor-only code lives in `VirtualOnRevived.Editor.asmdef` (`includePlatforms: ["Editor"]`).

## File & Module Organization
- **File Scope**: Keep runtime scripts under `Virtual-on-revived/Assets/Scripts/<Domain>/` and editor scripts under `Virtual-on-revived/Assets/Editor/`.
- **Feature / Domain Grouping**: Group by domain (`Core`, `Health`, `Mech`, `Combat`, `Camera`, `AI`, `Environment`, `UI`).
- **Dependency Flow**: Acyclic DAG (`Core`/`Health`/`AI`/`Combat` at base; `Camera`/`Mech`/`Environment`/`UI` depend downward; `Editor` depends on `Runtime`; tests depend on `Runtime`/`Editor`).
- **Shared Code**: Cross-domain contracts (`IDamageable`, `ObjectPoolManager`, `ArenaBootstrapper`) belong in `VirtualOnRevived.Core`.

## Testing
- **File Naming**: `<ComponentOrContract>Tests.cs` in `Assets/Tests/EditMode/` or `Assets/Tests/PlayMode/`.
- **Assertion Style**: NUnit (`Assert.That` / `Assert.AreEqual` / `Assert.IsTrue`) with clear behavioral test names.
- **Mocking Policy**: Prefer real `MonoBehaviour` components on tracked temporary `GameObject`s or lightweight nested fakes implementing interfaces (`IDamageable`). Configure serialized fields on inactive GameObjects (`SetActive(false)` -> `AddComponent` -> configure -> `SetActive(true)`) to trigger `Awake()` cleanly. Track and `Object.DestroyImmediate` all spawned objects and restore `Physics.gravity` in `[TearDown]`. Zero `System.Reflection` hacks for Unity lifecycle methods.

## Tooling
- **Linting & Compile Gate**: `unity recompile --project-path Virtual-on-revived --format json` (must exit `0` with `0` errors).
- **Project Scripts**: `unity command list_tests` and `unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived --format json`.
- **Environment Variables**: None required for local Unity Editor execution. 
