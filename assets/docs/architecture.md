---
id: "ARCH"
title: "Architecture Documentation"
status: active
date: 2026-12-07
keywords: [architecture, layers, components]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode, IDamageable, MechHealth]
related: [ADR-0001, P-0001, C-0001]
---

# Architecture Documentation

## Overview

| Attribute | Value |
| :--- | :--- |
| Primary Style | Unity 6 Component-Based (`MonoBehaviour`) with 4-Assembly `.asmdef` Isolation |
| Key Patterns | Polymorphic Contracts (`IDamageable`), Event-Driven Health/UI Decoupling, Object Pooling, Acyclic Domain Namespaces (`VirtualOnRevived.<Domain>`) |

## Core Layers

| Layer | Responsibility | Details |
| :--- | :--- | :--- |
| Runtime (`VirtualOnRevived.Runtime`) | All gameplay, combat, camera, mech, AI, environment, health, core, and UI runtime scripts | Root namespace `VirtualOnRevived`; references `Unity.InputSystem`, `Unity.TextMeshPro` (`autoReferenced: true`). Internal folder DAG: `Core`, `Health`, `AI`, `Combat` -> `Camera` -> `Mech`, `Environment`, `UI`. |
| Editor (`VirtualOnRevived.Editor`) | Editor-only tooling and scene generation (`LevelSceneGenerator`) | `includePlatforms: ["Editor"]`; references `VirtualOnRevived.Runtime`. Excluded from player builds. |
| EditMode Tests (`VirtualOnRevived.Tests.EditMode`) | Fast NUnit unit, contract, topology, and namespace verification tests | `includePlatforms: ["Editor"]`; references `VirtualOnRevived.Runtime`, `VirtualOnRevived.Editor`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, `nunit.framework.dll`; `defineConstraints: ["UNITY_INCLUDE_TESTS"]`. |
| PlayMode Tests (`VirtualOnRevived.Tests.PlayMode`) | Runtime integration and smoke tests | `includePlatforms: []`; references `VirtualOnRevived.Runtime`, `UnityEngine.TestRunner`, `nunit.framework.dll`; `defineConstraints: ["UNITY_INCLUDE_TESTS"]`. |

## Component Overview

| Component | Type | Responsibility | Dependencies |
| :--- | :--- | :--- | :--- |
| `IDamageable` (`VirtualOnRevived.Core`) | Interface | Minimal zero-allocation damage contract (`CurrentHealth`, `IsDestroyed`, `TakeDamage(float)`) | None |
| `ArenaBootstrapper` (`VirtualOnRevived.Core`) | MonoBehaviour | Arena gravity override/restore (`ApplyGravityOverride()`, `RestoreGravity()`) | `UnityEngine.Physics` |
| `ObjectPoolManager` (`VirtualOnRevived.Core`) | MonoBehaviour | Pooled GameObject lifecycle management | `UnityEngine` |
| `MechHealth` (`VirtualOnRevived.Health`) | MonoBehaviour (`IDamageable`) | Mech health state, `Awake()` init, defensive guards (`damage <= 0`, `maxHealth <= 0`, `NaN`), zero clamping, single-fire `OnDeath` | `VirtualOnRevived.Core` |
| `DestructibleCrystal` / `DestructibleBuilding` (`VirtualOnRevived.Environment`) | MonoBehaviour (`IDamageable`) | Destructible arena props; `Awake()` init, `NaN`/non-positive guarded `TakeDamage(float)`, polymorphic `IDamageable` + `Rigidbody` deduplicated AoE explosion (`DestructibleCrystal`) | `VirtualOnRevived.Core` |
| `MechCameraController` (`VirtualOnRevived.Camera`) | MonoBehaviour | Lock-on and third-person mech camera control | `Unity.InputSystem`, `VirtualOnRevived.Combat` |
| `MechPlayerController` / `MechMotor` / `MechFuel` (`VirtualOnRevived.Mech`) | MonoBehaviour | Player input, movement, boost fuel, and modular armor detachment | `Unity.InputSystem`, `VirtualOnRevived.Camera`, `VirtualOnRevived.Combat` |
| `WeaponBase` / `WeaponController` / `TargetingSystem` (`VirtualOnRevived.Combat`) | MonoBehaviour | Weapon firing, targeting, and projectile/melee abstractions | `VirtualOnRevived.Core` |

## Data & Event Flow

### Gameplay & Damage Flow
`Input (Unity.InputSystem)` -> `MechPlayerController` / `WeaponController` -> `IDamageable.TakeDamage(float)` -> `MechHealth` / `DestructibleCrystal` / `DestructibleBuilding` -> `OnHealthChanged` / `OnDamageTakenRatio` / `OnDeath` -> UI & Destruction Handlers.

### Event Flow

| Source | Handler | Delivery Model |
| :--- | :--- | :--- |
| `MechHealth.OnHealthChanged` | HUD / health listeners | C# `Action<float>` (synchronous, emits normalized health ratio) |
| `MechHealth.OnDamageTakenRatio` | Inspector / UI listeners | `UnityEvent<float>` (synchronous, `NaN`-guarded) |
| `MechHealth.OnDeath` | Match / destruction listeners | C# `Action` (synchronous, fires exactly once on transition to `0` health) |

## Communication & Storage

| Type | Choice | Context / Strategy |
| :--- | :--- | :--- |
| Sync | Direct C# interfaces & Unity physics (`Physics.OverlapSphere`) | Zero-allocation `IDamageable` calls with `HashSet<IDamageable>` and `HashSet<Rigidbody>` AoE deduplication |
| Async | Unity lifecycle callbacks (`Awake`, `Update`, `FixedUpdate`, coroutines) | Single-threaded Unity main loop |
| Scene / Prefab Storage | Unity YAML `.unity` & `.prefab` assets | `m_Script` GUID references preserved via in-place `.cs.meta` retention |
| Caching | `ObjectPoolManager` | Runtime GameObject pooling |

## Infrastructure & Security

| Domain | Policy / Tool | Details |
| :--- | :--- | :--- |
| Auth | N/A | Offline/local Unity 6 game client |
| Secrets | N/A | No remote credentials or backend secrets |
| Sample Isolation | `Assets/TutorialInfo/` | URP template sample scripts remain outside project `.asmdef` assemblies |
| Verification | `unity-cli` + `com.unity.pipeline` | Local live compile/test (`unity recompile`, `unity command run_tests`) and headless CI (`unity test`) |

## Notes
- Architecture locked in `ADR-0001` (Option A: 4-assembly `.asmdef` topology). Revisit per-domain `.asmdef` splitting only if runtime script count scales past ~100–150 scripts.
