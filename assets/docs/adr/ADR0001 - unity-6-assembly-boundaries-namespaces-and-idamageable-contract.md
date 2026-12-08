---
id: "ADR-0001"
title: "Unity 6 Assembly Boundaries, Namespaces, and IDamageable Contract"
status: accepted
date: 2026-11-24
approved_date: "2026-11-24"
review_date: ""
risk: low
keywords: [unity-6, asmdef, namespaces, idamageable, test-framework, unity-cli, architecture]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode, IDamageable, MechHealth]
related: [TCS-0001, R-0001, P-0001]
supersedes: []
superseded_by: []
summary: "Establishes a 4-assembly Unity 6 .asmdef topology, full VirtualOnRevived.<Domain> namespace unification, a minimal IDamageable contract with MechHealth defensive guards, and dual-path unity-cli test execution."
---

# ADR-0001: Unity 6 Assembly Boundaries, Namespaces, and IDamageable Contract

## Context
`Virtual-on-revived` (Unity `6000.6.4f1`, URP `17.6.0`, Input System `1.20.0`, uGUI `2.6.0` + TextMeshPro, Test Framework `1.8.0`) currently compiles all 31 runtime scripts under `Assets/Scripts/` into the monolithic default `Assembly-CSharp` assembly. An audit in `R-0001` identified four foundational blockers to maintainability and strict TDD:
1. **No Runtime/Editor Assembly Boundaries**: Runtime and editor scripts lack `.asmdef` boundaries, preventing fast incremental compilation, explicit test assembly references, and player-build isolation.
2. **Namespace Fragmentation & Collision**: 13 of 33 project scripts violate `VirtualOnRevived.<Domain>` conventions—6 sit in the global namespace (`ObjectPoolManager`, `MechHealth`, `DetachableArmor`, `MechFuel`, `MechMotor`, `ModularArmorDetacher`), 6 use bare `namespace Combat`, and `MechCameraController.cs` declares `namespace Camera`, colliding with `UnityEngine.Camera`.
3. **Duplicated Damage API & Missing Guards**: `MechHealth`, `DestructibleCrystal`, and `DestructibleBuilding` each implement `TakeDamage(float)` independently without a shared interface. `MechHealth` lacks `damage <= 0` and `maxHealth <= 0` guards (allowing negative damage to heal and division by zero to emit `NaN`/`Infinity`) and has no `OnDeath` event. `DestructibleCrystal` and `DestructibleBuilding` initialize health in `Start()` rather than `Awake()`, forcing reflection hacks in unit tests.
4. **Disabled & Leaky Test Suite**: `Assets/Tests/PlayMode/PlayModeTests.asmdef` disables compilation via `"defineConstraints": ["EXCLUDE_FROM_COMPILATION"]`. `ArenaTests.cs` resides in `Assets/Editor/` instead of a dedicated EditMode test assembly, leaks `GameObject` instances and `Physics.gravity` state on failure, and invokes private Unity callbacks via reflection.

## Decision Drivers
- **Must**: Preserve all existing `.cs.meta` GUIDs so zero `.unity` scene or `.prefab` `m_Script` references break.
- **Must**: Eliminate the `namespace Camera` collision and all global-namespace runtime classes across all 33 project scripts (excluding `Assets/TutorialInfo/`).
- **Must**: Provide a single, zero-allocation `IDamageable` contract with defensive guards (`damage <= 0`, `maxHealth <= 0`, single-fire `OnDeath`) verifiable in EditMode unit tests without reflection hacks.
- **Must**: Enable deterministic EditMode and PlayMode test execution via `unity-cli` both against the open Unity `6000.6.4f1` Editor (`com.unity.pipeline`) and in headless CI.
- **Should**: Keep `.asmdef` maintenance lightweight and right-sized for a 33-script codebase (YAGNI), while remaining trivial to split per-domain later.
- **Should**: Isolate `Assets/TutorialInfo/` URP sample scripts outside project assemblies.

## Considered Options

### Option A: 4-Assembly Foundation + Full Namespace Unification + Minimal `IDamageable` + Dual-Path `unity-cli`

| Pros | Cons |
| :--- | :--- |
| Minimal boilerplate for 31 runtime scripts; immediately escapes monolithic `Assembly-CSharp` and isolates Editor code from player builds. | Internal runtime folder boundaries (`Combat` vs `Mech` vs `UI`) rely on namespace/review conventions rather than compile-time `.asmdef` enforcement until split at scale. |
| 100% consistent `VirtualOnRevived.<Domain>` namespace mapping across all 33 scripts; eliminates `namespace Camera` collision and global pollution. | Requires a one-time mechanical update of `using` directives across ~10 referencing scripts. |
| Minimal `IDamageable` (`CurrentHealth`, `IsDestroyed`, `TakeDamage(float)`) matches existing signatures with zero heap allocations and zero speculative fields. | Does not carry hit point, impulse, instigator, or damage type until an overload or struct is actually needed. |
| Dual-path `unity-cli` (`unity recompile` + `unity command run_tests` live; `unity test` headless) runs EditMode tests in <3s without closing the active Unity Editor. | Live `run_tests` requires verifying `editor_status` (`playMode == stopped`) first; `unity test` exits with code `6` if an Editor is open. |

### Option B: Per-Domain Runtime `.asmdef`s (11+ Assemblies) + Rich `DamageInfo` Struct + Batch-Only `Unity.exe -runTests`

| Pros | Cons |
| :--- | :--- |
| Enforces strict compile-time acyclic dependency boundaries between every domain folder (`Core`, `Health`, `Combat`, `Camera`, `Mech`, `AI`, `Environment`, `UI`). | Over-engineered for 33 scripts (3 assemblies would contain only 1 script each); increases Roslyn per-assembly overhead and `.asmdef` reference churn. |
| Rich `readonly struct DamageInfo` supports hit points, knockback impulses, instigators, and damage types upfront. | Violates YAGNI—no current consumer uses hit point, instigator, or damage type, adding unnecessary test fixture boilerplate. |
| Batch-mode-only `unity test` provides a single uniform CLI invocation path. | Requires closing the developer's active Unity Editor on every TDD cycle and incurs 20–30s cold-start delays per test run. |

**Selected**: Option A — Right-sized for a 33-script Unity 6 project, eliminates all architectural/testability blockers immediately with zero serialization risk, and preserves a clean upgrade path to per-domain assemblies if the codebase scales past ~100 scripts.

## Decision
We adopt **Option A** with the following concrete architectural boundaries:

1. **4-Assembly `.asmdef` Topology**:
   - `Virtual-on-revived/Assets/Scripts/VirtualOnRevived.Runtime.asmdef`: `rootNamespace: "VirtualOnRevived"`, `references: ["Unity.InputSystem", "Unity.TextMeshPro"]`, `autoReferenced: true`.
   - `Virtual-on-revived/Assets/Editor/VirtualOnRevived.Editor.asmdef`: `rootNamespace: "VirtualOnRevived.Editor"`, `includePlatforms: ["Editor"]`, `references: ["VirtualOnRevived.Runtime"]`.
   - `Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef`: `rootNamespace: "VirtualOnRevived.Tests.EditMode"`, `includePlatforms: ["Editor"]`, `references: ["VirtualOnRevived.Runtime", "VirtualOnRevived.Editor", "UnityEngine.TestRunner", "UnityEditor.TestRunner"]`, `overrideReferences: true`, `precompiledReferences: ["nunit.framework.dll"]`, `autoReferenced: false`, `defineConstraints: ["UNITY_INCLUDE_TESTS"]`.
   - `Virtual-on-revived/Assets/Tests/PlayMode/VirtualOnRevived.Tests.PlayMode.asmdef` (replacing `PlayModeTests.asmdef`): `rootNamespace: "VirtualOnRevived.Tests.PlayMode"`, `includePlatforms: []`, `references: ["VirtualOnRevived.Runtime", "UnityEngine.TestRunner"]`, `overrideReferences: true`, `precompiledReferences: ["nunit.framework.dll"]`, `autoReferenced: false`, `defineConstraints: ["UNITY_INCLUDE_TESTS"]` (removing `EXCLUDE_FROM_COMPILATION`).
   - `Assets/TutorialInfo/` remains untouched outside all project assemblies.

2. **Full `VirtualOnRevived.<Domain>` Namespace Unification**:
   - All 33 project scripts reside in `VirtualOnRevived.<Domain>` matching their folder hierarchy: `Core`, `Health`, `Mech`, `Combat`, `Camera`, `AI`, `Environment`, `UI`, `Editor`, `Tests.EditMode`, and `Tests.PlayMode`.
   - All `.cs.meta` files are preserved in place to guarantee unbroken `m_Script` GUID references in `.unity` scenes and `.prefab` assets.

3. **Minimal `IDamageable` Contract & Hardened `MechHealth`**:
   - Define `public interface IDamageable` in `VirtualOnRevived.Core` (`Assets/Scripts/Core/IDamageable.cs`) with:
     - `float CurrentHealth { get; }`
     - `bool IsDestroyed { get; }`
     - `void TakeDamage(float amount);`
   - Implement `IDamageable` on `MechHealth`, `DestructibleCrystal`, and `DestructibleBuilding`.
   - Harden `MechHealth`: initialize `_currentHealth = Mathf.Max(0f, maxHealth)` in `Awake()`, guard `if (damage <= 0f || IsDestroyed) return;`, guard `maxHealth <= 0f` ratio calculation against `NaN`/`Infinity`, expose `public event Action OnDeath;` firing exactly once upon transition to `0` health.
   - Move health initialization in `DestructibleCrystal` and `DestructibleBuilding` from `Start()` to `Awake()`, add `amount <= 0f` guards, clamp health at `0f`, and update `DestructibleCrystal.TriggerAoEExplosion()` to target `IDamageable`.

4. **Dual-Path `unity-cli` Test Execution & Clean EditMode Suite**:
   - Local development with open Editor: `unity recompile --project-path Virtual-on-revived --format json` followed by `unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived` (after confirming `editor_status` reports `playMode == stopped`).
   - Headless CI (Editor closed): `unity test --project-path Virtual-on-revived --mode EditMode` and `--mode PlayMode`.
   - Migrate `ArenaTests.cs` from `Assets/Editor/` to `Assets/Tests/EditMode/`, expose explicit test-callable methods on `ArenaBootstrapper` (`ApplyGravityOverride()` / `RestoreGravity()`) to eliminate reflection hacks, and enforce `[SetUp]`/`[TearDown]` cleanup of all spawned `GameObject`s and `Physics.gravity`.

## Consequences

| Impact | Description |
| :--- | :--- |
| **Positive** | Fast incremental compilation and clear Runtime / Editor / EditMode / PlayMode separation; zero `namespace Camera` collisions or global namespace pollution; unified polymorphic damage handling via `IDamageable`; defensive `MechHealth` invariants (`NaN`-free, no negative-damage healing, single-fire `OnDeath`); fast (<3s) live TDD loop via `unity-cli`. |
| **Negative** | One-time mechanical refactor of `using` statements across ~10 files; internal runtime folders are not compile-time isolated from one another until a future per-domain `.asmdef` split; `VirtualOnRevived.Camera` still requires `UnityEngine.Camera` qualification if `UnityEngine.Camera` is ever referenced *inside* that namespace. |

## Risks & Mitigations

| Risk | Likelihood | Impact | Mitigation |
| :--- | :--- | :--- | :--- |
| Deleting/recreating `.cs` files instead of editing in place breaks `.cs.meta` GUIDs in `.unity`/`.prefab` assets. | Low | High | Edit all `.cs` files in place; when moving `ArenaTests.cs` (not referenced by any scene/prefab), delete the old file and `.meta` cleanly. Verify zero missing-script warnings after `unity recompile`. |
| Missing UPM assembly reference in `VirtualOnRevived.Runtime.asmdef` causes compile errors. | Low | Medium | Include `Unity.InputSystem` and `Unity.TextMeshPro` explicitly (verified in `R-0001`), and run `unity recompile` immediately after creating `.asmdef` files before modifying any C# scripts. |
| Running `unity command run_tests` while Editor is in Play Mode or compiling fails or stalls. | Medium | Low | Check `unity command editor_status` (`playMode == stopped`) and `unity recompile` exit code `0` prior to invoking `run_tests`. |
| `ArenaTests` or new EditMode tests leak `GameObject`s or mutate `Physics.gravity` on assertion failure. | Low | Medium | Track all spawned test objects in a list and destroy them in `[TearDown]`, and restore captured `Physics.gravity` in `[TearDown]`. |

## Approval
- **ADR Approval**: Approved - 2026-11-24
