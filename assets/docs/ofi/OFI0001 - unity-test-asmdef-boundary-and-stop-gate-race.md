---
id: "OFI-0001"
title: "Unity Test Asmdef Boundary and Stop Gate Race"
date: 2026-11-24
phase_reviewed: "Phase 3"
status: "open"
scope: "plugins/rpic/scripts/rpic_pre_tool_gate.ps1, plugins/rpic/scripts/rpic_stop_gate.ps1, agents/rpic-tasker.md, assets/docs/plan/TL0001 - unity-architecture-and-testability-foundation.md"
keywords: [hook-denial, cascading-repair, unity-asmdef, pre-tool-gate, stop-gate, phase-race, approval-timeout, kaizen]
related: [TCS-0001, P-0001, TL-0001]
summary: "Audits the T001 Phase 3b PreToolUse hook denial on VirtualOnRevived.Tests.EditMode.asmdef, the rpic_stop_gate.ps1 phase-transition race against rpic-test-writer, and 60s subagent command-approval timeouts, with Poka-Yoke fixes and immediate TL0001 remediation."
---

# Opportunity for Improvement: OFI-0001

This document tracks process friction, guardrail violations, and opportunities for workflow improvement discovered during the RPIC cycle.

## 1. Context
- **Phase Reviewed:** Phase 3 (Implement — Phase 3a RED & Phase 3b GREEN on `T001`)
- **Driving Artifact(s):** `TCS-0001`, `P-0001`, `TL-0001`, `.agents/rpic-sessions/0071da45-db29-417f-a698-6a4d17654a3e.json`
- **Session Event Summary:** During `T001` execution in session `0071da45-db29-417f-a698-6a4d17654a3e`, three friction events triggered a `CASCADING_REPAIR` / Kaizen audit:
  1. `rpic-backend-engineer` created `VirtualOnRevived.Runtime.asmdef` and `VirtualOnRevived.Editor.asmdef` (0 compile errors), then hit a `PreToolUse` `hook_denial` (`2026-11-24T17:38:02.798Z`) when attempting to update `Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef`.
  2. When the Orchestrator transitioned session phase from `red` to `green` while `rpic-test-writer` was still finishing its final turn, `rpic_stop_gate.ps1` evaluated `rpic-test-writer` against the `green` exit gate (`stop_gate_continue` at `2026-11-24T17:38:17.080Z`).
  3. Subagent `run_command` prompts (`update_task_status.ps1`, `unity command run_tests`) timed out at 60s while waiting for interactive UI approval, contributing to an initial `red` `stop_gate_continue` (`2026-11-24T17:37:01.545Z`).

## 2. Findings

### Friction Points

| ID | Phase / Component | Observed Friction | Impact |
| :--- | :--- | :--- | :--- |
| **F1** | Phase 3b (`T001`) / `TL0001` + `rpic_pre_tool_gate.ps1` | `T001` bundled 3 `.asmdef` files across `Assets/Scripts/`, `Assets/Editor/`, and `Assets/Tests/EditMode/` under a single `target_file` (`VirtualOnRevived.Runtime.asmdef`). When `rpic-backend-engineer` tried to update `VirtualOnRevived.Tests.EditMode.asmdef` under `Assets/Tests/`, `rpic_pre_tool_gate.ps1` denied the write. | Halted `T001` mid-GREEN, forcing a `CASCADING_REPAIR` pause and manual task-list re-scoping. |
| **F2** | Phase 3a→3b handoff / `rpic_stop_gate.ps1` | Switching session `phase` from `red` to `green` before `rpic-test-writer` went idle caused `rpic_stop_gate.ps1` to evaluate `rpic-test-writer`'s stop event against the `green` exit gate (`status=completed`, `tdd=DONE`). | Forced a spurious `stop_gate_continue` loop on a subagent that had already completed Phase 3a and lacked permission to run Phase 3b. |
| **F3** | Phase 3a & 3b / Subagent `run_command` | Subagent shell commands (`update_task_status.ps1`, `unity command run_tests`) timed out after 60s waiting on interactive UI approval. | Delayed state transitions, triggered a `red` `stop_gate_continue` (`17:37:01.545Z`), and increased retry overhead. |

### Violated Responsibilities or Hook Denials
- **Hook Denial (`2026-11-24T17:38:02.798Z`, phase `green`):** `rpic_pre_tool_gate.ps1` blocked `rpic-backend-engineer` from modifying `Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef` under the Phase 3b test-file write boundary (`Test-TestFilePath` matched `/tests/`).
- **Stop Gate Continue (`2026-11-24T17:37:01.545Z`, phase `red`):** `rpic_stop_gate.ps1` prevented `rpic-test-writer` from exiting because `T001` was not yet marked `tdd=RED` in `TL0001` after `update_task_status.ps1` timed out awaiting approval.
- **Stop Gate Continue (`2026-11-24T17:38:17.080Z`, phase `green`):** `rpic_stop_gate.ps1` re-entered a finishing subagent demanding `T001` be marked `status=completed` / `tdd=DONE` because the session ledger had already transitioned to `green` with `activeSubagentId: null`.

### Root Cause
- **F1 (Unity test `.asmdef` hook denial — 5 Whys):**
  1. Why was `rpic-backend-engineer` blocked on `VirtualOnRevived.Tests.EditMode.asmdef`? Because `rpic_pre_tool_gate.ps1` treats any path containing `/tests/` as a test file (`Test-TestFilePath`) and blocks Phase 3b writes unless `$isAllowedTargetInTests` is true (`$relTarget -eq $activeTargetRel` and `$relTarget -ne $activeTestRel`).
  2. Why did `$isAllowedTargetInTests` evaluate to `$false`? Because `T001`'s `target_file` was `Virtual-on-revived/Assets/Scripts/VirtualOnRevived.Runtime.asmdef`, while `VirtualOnRevived.Tests.EditMode.asmdef` was only mentioned inside `export_contract`.
  3. Why was a test-folder `.asmdef` bundled into a runtime `.asmdef` task? Because `rpic-tasker` did not enforce a rule that any deliverable inside `tests/` / `Assets/Tests/` (such as Unity test `.asmdef` manifests) must either be isolated as its own task with `target_file` pointing directly to that file, or owned exclusively by `rpic-test-writer` in Phase 3a.
  4. **Clarification for `T002`:** Unlike `T001`, `T002` already sets `target_file: "Virtual-on-revived/Assets/Tests/PlayMode/VirtualOnRevived.Tests.PlayMode.asmdef"` and `test_file: "Virtual-on-revived/Assets/Tests/PlayMode/PlayModeSmokeTests.cs"`. Because `$relTarget -eq $activeTargetRel` and `$relTarget -ne $activeTestRel`, `rpic_pre_tool_gate.ps1` lines 218–222 **already permit** `rpic-backend-engineer` to write `VirtualOnRevived.Tests.PlayMode.asmdef` in Phase 3b—provided the Orchestrator passes `--target-file` when setting the `green` phase.
- **F2 (Stop gate phase race — 5 Whys):**
  1. Why did `rpic_stop_gate.ps1` apply the `green` exit gate to `rpic-test-writer`? Because the Orchestrator updated `.agents/rpic-sessions/<id>.json` to `phase: "green"` immediately upon receiving `rpic-test-writer`'s `send_message`, before `rpic-test-writer`'s turn terminated and fired its `Stop` hook.
  2. Why didn't `rpic_stop_gate.ps1` ignore `rpic-test-writer`? Because `rpic_stop_gate.ps1` (lines 91–94) only filters by `$session['activeSubagentId'] -ne $inputObj['conversationId']`, and `activeSubagentId` was `null` in the session ledger; furthermore, `rpic_stop_gate.ps1` does not check the subagent's role identity (`rpic-test-writer` vs. `green` phase) from the transcript.
- **F3 (60s `run_command` timeout):**
  - Interactive UI approval prompts for recurring, deterministic RPIC/Unity commands (`update_task_status.ps1`, `unity recompile`, `unity command run_tests`) require manual user clicks within 60s on every subagent invocation when not pre-approved or batch-permitted.

## 3. Proposed Kaizen Improvements

### Immediate Next Step for `TL0001` (Unblocking `T001` & `T002`)
- **Option A (Recommended — Minimal, Poka-Yoke):** In `task-list` phase, split the `VirtualOnRevived.Tests.EditMode.asmdef` update out of `T001` into a dedicated atomic task (`T001b`) whose `target_file` is `Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef` and `test_file` is `Virtual-on-revived/Assets/Tests/EditMode/AssemblyTopologyTests.cs`, and tighten `T001`'s assertions to verify only `VirtualOnRevived.Runtime.asmdef` and `VirtualOnRevived.Editor.asmdef`.
  - This leverages `rpic_pre_tool_gate.ps1`'s existing `$isAllowedTargetInTests` carve-out cleanly without weakening any hook guardrail.
  - Alternatively (Option B), because `rpic-test-writer` already bootstrapped `VirtualOnRevived.Tests.EditMode.asmdef` in Phase 3a, `T001` can narrow its scope to `Runtime`/`Editor` `.asmdef` creation while `rpic-test-writer` owns test `.asmdef` reference updates in Phase 3a of `T003` (once `Runtime`/`Editor` `.asmdef` files exist and compile).
- **For `T002`:** Keep `target_file: "Virtual-on-revived/Assets/Tests/PlayMode/VirtualOnRevived.Tests.PlayMode.asmdef"` (already compatible with `$isAllowedTargetInTests` when `activeTask.targetFile` is registered via `rpic_state.ps1`). Ensure the deletion of legacy `PlayModeTests.asmdef` and `PlayModeTests.asmdef.meta` is explicitly documented as a shell `Remove-Item` step (since `PreToolUse` only intercepts file-write tools) and verified by `PlayModeSmokeTests.cs`.

### Poka-Yoke Improvements for RPIC Plugin & Workflow

| Target | Countermeasure (Poka-Yoke) | Prevents |
| :--- | :--- | :--- |
| **`agents/rpic-tasker.md`** | Add a mandatory task-decomposition rule: any deliverable inside a test directory (`tests/`, `Assets/Tests/`, `__tests__/`) such as a Unity test `.asmdef` **must** be its own task with `target_file` set to that exact path (and `target_file != test_file`), never bundled inside a multi-file `export_contract` whose `target_file` is outside `tests/`. | Prevents `PreToolUse` `hook_denial` on test-folder configuration files during Phase 3b. |
| **`plugins/rpic/scripts/rpic_pre_tool_gate.ps1`** | (Optional enhancement) Support an optional `extra_target_files` (or `config_files`) list on `activeTask` for legitimate multi-manifest tasks, or treat `.asmdef` JSON manifests inside `Assets/Tests/` separately from test source files (`*.cs`) when explicitly listed in the active task's `export_contract`. | Eliminates false-positive test-file blocks on Unity assembly manifests while keeping `*.cs` test files strictly protected. |
| **`plugins/rpic/scripts/rpic_stop_gate.ps1`** | 1. Add a role-phase mismatch guard inspecting the transcript header: if the stopping subagent is `rpic-test-writer` and `$phase -ne 'red'`, immediately return `{}` (do not evaluate `green` exit gates on a RED subagent).<br>2. Require the Orchestrator to record `--subagent-id` (`activeSubagentId`) on every Phase 3a/3b dispatch, and never mutate `phase` from `red` to `green` until `activeSubagentId` is updated to the incoming `green` subagent (or cleared only after the RED subagent is idle). | Eliminates cross-phase `stop_gate_continue` races during RED→GREEN handoffs. |
| **Workspace / Session Command Approvals** | Pre-approve or allowlist deterministic, read/state-only RPIC and Unity CLI commands (`update_task_status.ps1`, `lint_runner.ps1`, `unity recompile`, `unity command list_tests`, `unity command run_tests`) at session start, or have the Orchestrator execute `update_task_status.ps1` if a subagent reports an approval timeout. | Prevents 60s interactive approval timeouts and spurious `stop_gate_continue` retries. |
