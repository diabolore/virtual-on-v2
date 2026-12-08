---
id: "CONCERNS"
title: "Concerns Register"
status: active
date: 2026-12-07
review_date: ""
keywords: [concerns, tech-debt, security, performance]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode, DestructibleCrystal]
related: [R-0001, ADR-0001, C-0001, OFI-0001]
---

# Concerns Register

## Active Technical Debt

| ID | Category | Description | Location | Severity | Impact | Effort | Workaround |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| TD-006 | architecture | `Projectile.cs` (`:46`), `LaserSword.cs` (`:58-59`), and `HazardVent.cs` (`:35,143`) still have unwired combat hit-detection TODOs or reference `MechHealth` directly instead of `IDamageable`. | `Virtual-on-revived/Assets/Scripts/Combat/`, `Assets/Scripts/Environment/HazardVent.cs` | med | Weapons/hazards not yet using unified `IDamageable` contract | M | Deferred by design from `P-0001` to downstream combat/gameplay cycle |
| TD-007 | architecture | Internal runtime folders (`Core`, `Combat`, `Mech`, `UI`, etc.) share a single `VirtualOnRevived.Runtime.asmdef`; intra-runtime dependency direction is enforced by convention/review rather than compiler. | `Virtual-on-revived/Assets/Scripts/VirtualOnRevived.Runtime.asmdef` | low | Low risk at 31 scripts; revisit if script count exceeds ~100–150 | M | Maintain DAG per `ADR-0001` and split per-domain `.asmdef`s at scale |
| TD-008 | process | RPIC workflow friction logged in `OFI-0001` (`PreToolUse` test-folder `.asmdef` boundary, `rpic_stop_gate.ps1` RED->GREEN handoff race, 60s subagent approval timeouts). | `assets/docs/ofi/OFI0001 - unity-test-asmdef-boundary-and-stop-gate-race.md` | low | Workflow overhead during multi-manifest tasks | S | Isolate test-folder `.asmdef` tasks with explicit `target_file` |

### Resolved Technical Debt (Cycle 1 Hardening — 2026-12-07)

| ID | Category | Resolution |
| :--- | :--- | :--- |
| TD-001 | code-quality | Moved PlayMode `.asmdef` JSON disk inspection out of `PlayModeSmokeTests.cs` into EditMode `AssemblyTopologyTests.cs`, and replaced it with a standalone-safe `[UnityTest]` runtime frame smoke test (`RuntimeDamageable_AcrossPlayModeFrame_InitializesAndTransitionsToDestroyed`). |
| TD-002 | testing | Isolated AoE crystal/collider spawns in `DestructibleTests.cs` (`(12000, 12000, 12000)`) and `ArenaTests.cs` (`(10000, 10000, 10000)`) away from `Vector3.zero`. |
| TD-003 | testing | Aligned `ArenaTests.cs` (`DestructibleCrystal_TakeFatalDamage_MarksCrystalDestroyedWithoutReflection`) with the inactive-first `Awake()` fixture pattern and verified `maxHealth = 50f` initialization prior to damage. |
| TD-004 | code-quality | Extracted shared `AssemblyDefinitionData` and `AssemblyDefinitionTestHelper.LoadFromAssets` in `Assets/Tests/EditMode/AssemblyDefinitionTestHelper.cs`, removing all 3 duplicate DTO definitions. |
| TD-005 | testing | Added `DestructibleCrystal_Explosion_MultiColliderChildHierarchy_DeduplicatesDamageAndRigidbodyImpulse` plus post-destruction idempotency, `NaN`/`<= 0` `maxHealth` guards, and Editor namespace hierarchy assertions (59/59 EditMode, 2/2 PlayMode passing). |

## Bugs

| ID | Category | Description | Severity | Status | Reproduction | Resolution / Workaround |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| BUG-001 | edge-case | `DestructibleCrystal.TriggerAoEExplosion()` deduplicated damage via `HashSet<IDamageable>`, but `AddExplosionForce` fired once per child collider on multi-collider Rigidbodies. | low | resolved | Place a Rigidbody with multiple child colliders within `explosionRadius` and explode a `DestructibleCrystal`. | Resolved (2026-12-07): Deduplicated dynamic `Rigidbody` impulses via `HashSet<Rigidbody>` in `DestructibleCrystal.cs` and verified with `DestructibleTests.cs`. |

## Security

| ID | Category | Description | Components | Risk | Mitigation Status | Timeline |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| N/A | N/A | Offline/local Unity 6 game client with no authentication, network endpoints, or stored secrets. | All | low | complete | N/A |

## Performance

| ID | Category | Description | Current | Target | Bottleneck | Optimization |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| PERF-001 | memory | Per-frame GC allocation and physics tuning audit deferred from `P-0001` foundation cycle. | Baseline (`IDamageable` contract is zero-alloc) | Zero per-frame GC in combat/physics loops | Unaudited legacy combat/AI/environment loops (`OverlapSphere` allocations, etc.) | Migrate to `Physics.OverlapSphereNonAlloc` and pool effects in downstream gameplay cycle. |
