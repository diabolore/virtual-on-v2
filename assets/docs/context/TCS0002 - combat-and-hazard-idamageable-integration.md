---
id: "TCS-0002"
title: "Combat and Hazard IDamageable Integration"
date: 2026-12-07
status: "active"
track: "full"
scope: "Virtual-on-revived/Assets/Scripts/Combat, Virtual-on-revived/Assets/Scripts/Environment, Virtual-on-revived/Assets/Tests"
keywords: [unity-6, combat, hazard-vent, projectile, laser-sword, machine-gun, idamageable, hit-detection, physics, tdd]
related: [R-0001, ADR-0001, C-0001, OFI-0001]
summary: "Wire Projectile, MachineGun, LaserSword, and HazardVent to the shared IDamageable contract (TD-006) with attacker self-hit exclusion, per-swing melee deduplication, compound-collider trigger overlap tracking, and deterministic TDD coverage."
---

# Task Context Summary: TCS-0002

## 1. Task Objective & Track
- **Primary Goal**: Pay down `TD-006` by wiring all weapons and environmental hazards to the shared `VirtualOnRevived.Core.IDamageable` contract (`CurrentHealth`, `IsDestroyed`, `TakeDamage(float)`) with clean domain decoupling, attacker self-hit exclusion, and multi-collider safety:
  1. **`Projectile` & `MachineGun` (`VirtualOnRevived.Combat`)**: Apply `IDamageable` damage on impact, prevent shooter self-hits on spawn/collision (excluding the attacker's own root hierarchy), prevent double-damage/double-release to `IObjectPool<Projectile>`, and verify compatibility with solid and trigger colliders (including `EnergyBarrier`).
  2. **`LaserSword` (`VirtualOnRevived.Combat`)**: Apply `IDamageable` damage during active melee swings while excluding the wielder's own root hierarchy, deduplicating damage per swing across compound multi-collider targets, and cleanly resetting swing state on disable.
  3. **`HazardVent` (`VirtualOnRevived.Environment`)**: Decouple `HazardVent` from `VirtualOnRevived.Health.MechHealth` so it damages any overlapping `IDamageable` (mechs and destructible props alike), accurately tracks compound-collider enter/exit without premature removal when one child collider exits, safely prunes destroyed Unity `Object`s / `IsDestroyed` targets, and exposes clean, reflection-free testability seams.
- **User Scope Decisions (Confirmed Phase 0)**:
  - **RPIC Track**: `full` (`TCS-0002 -> R-0002 -> P-0002/ADR -> TL-0002 -> TDD -> Review -> C-0002`).
  - **Scope Boundary**: Focused strictly on `TD-006` (`Projectile`, `MachineGun`, `LaserSword`, `HazardVent` + self-hit & compound-collider safety). Broad `PERF-001` non-alloc physics audit (`TargetingSystem` / `DestructibleCrystal` `OverlapSphereNonAlloc`) is deferred to Cycle 3, though new Cycle 2 code must avoid per-frame GC allocations.
  - **Target Filtering Policy**: Weapons damage any `IDamageable` except colliders belonging to the attacker's own `Transform` root hierarchy; `HazardVent` damages any overlapping `IDamageable` (no faction/team system or `HazardVent` `LayerMask` filter in Cycle 2).
  - **Command Approval Policy**: Explicit user confirmation is required before each `approve_document.ps1` or `unity` CLI compile/test command invocation.
- **Selected RPIC Track**: `full`
- **Referenced Upstream Artifacts (`related`)**: `R-0001`, `ADR-0001`, `C-0001`, `OFI-0001`.

## 2. Relevant Architecture & Stack
- **Affected Layers / Modules**:
  - `Virtual-on-revived/Assets/Scripts/Combat/`: `Projectile.cs`, `MachineGun.cs`, `LaserSword.cs` (plus read-only interaction context in `WeaponBase.cs`, `WeaponController.cs`, `TargetingSystem.cs`).
  - `Virtual-on-revived/Assets/Scripts/Environment/`: `HazardVent.cs` (plus read-only interaction context in `EnergyBarrier.cs`, `DestructibleCrystal.cs`, `DestructibleBuilding.cs`).
  - `Virtual-on-revived/Assets/Tests/EditMode/` and/or `Virtual-on-revived/Assets/Tests/PlayMode/`: Unit/contract EditMode tests and physics/trigger integration tests.
- **Tech Stack & Runtime Constraints**:
  - Unity `6000.6.4f1` (Unity 6), URP `17.6.0`, Test Framework `1.8.0` (`NUnit`).
  - **4-Assembly `.asmdef` DAG (`ADR-0001`)**: `Combat` and `Environment` reside in `VirtualOnRevived.Runtime.asmdef`; removing `using VirtualOnRevived.Health;` from `HazardVent.cs` enforces the intra-runtime domain DAG (`Environment -> Core`, not `Environment -> Health`).
  - **Serialization Safety**: Preserve `.cs.meta` files and existing serialized field names (`speed`, `lifetime`, `damage`, `lungeRange`, `lungeSpeed`, `targetingSystem`, `damagePerSecond`, `tickInterval`, etc.) so existing `.unity` scenes and `.prefab` assets remain intact.

## 3. Conventions & Testing Standards
- **Coding Conventions (`conventions.md`)**:
  - Mandatory `VirtualOnRevived.<Domain>` namespaces, Allman braces, 4-space indentation, defensive guards at public boundaries (`NaN`/non-positive/destroyed checks), initialization in `Awake()`, and explicit test-callable methods instead of `System.Reflection` lifecycle hacks.
- **Testing & Mocking Strategy (`testing.md`)**:
  - EditMode NUnit tests (`59` baseline passing) using tracked `GameObject`s at isolated world coordinates (`>= 10000` units), inactive-first `SerializedObject` setup, `Object.DestroyImmediate` teardown, and `SimulationMode.Script` + `Physics.Simulate(Time.fixedDeltaTime)` when testing Unity PhysX collisions/triggers in EditMode (or PlayMode `[UnityTest]` where frame/coroutine timing is verified).
  - Headless CLI verification: `unity test Virtual-on-revived --mode EditMode --format json` and `--mode PlayMode --format json` (requires explicit user approval before each `unity` CLI invocation).

## 4. Known Friction, Risks, or Areas of Concern
- **Relevant Concerns / OFIs**:
  - `TD-006`: Direct `MechHealth` coupling in `HazardVent.cs` and unwired hit-detection TODOs in `Projectile.cs:46` and `LaserSword.cs:58-59`.
  - **Unity Interface Null-Check Gotcha**: Holding `IDamageable` references across frames in `HazardVent` requires checking `(target as UnityEngine.Object) == null` in addition to C# `target == null` and `target.IsDestroyed`, because Unity overloads `==` on `UnityEngine.Object`, not on C# interfaces.
  - **Pooling Lifecycle Order**: `MachineGun.cs:30-35` currently activates pooled `Projectile` instances in `actionOnGet` (`OnEnable` fires before `SetPool` / shooter assignment); owner initialization and double-release protection must be researched carefully.
  - **`OFI-0001` Process Guardrails**: Never bundle `/Tests/` files into a Phase 3b runtime `export_contract`; always pass single unchained PowerShell commands; never run `unity` CLI or `approve_document.ps1` without asking the user first.
- **Security / Performance Boundaries**:
  - Offline local Unity 6 client (no network/auth surface). Avoid per-frame heap allocations inside `Update`, `DamageTickRoutine`, or physics callbacks (reuse pre-allocated collections such as `HashSet<IDamageable>` / `Dictionary<IDamageable, int>` cleared on reset/disable).
