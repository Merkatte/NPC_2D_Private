---
name: assemble-unity-objects
description: Edit scoped Unity scenes and prefabs through bounded YAML edits or Unity Editor tools/scripts. Use for object composition, components, serialized references and sprite import; not gameplay code authoring or image generation.
---

# Assemble Unity Objects

> Scene retirement — 2026-12-11: FarmerTest and GuardTest below are historical examples; both scenes have been deleted. Only DefenseTest and TempleTransitionTest remain. Preserve the former examples as history, not executable targets or authority to recreate them. Role boundaries and safeguards still apply.

Produce a scoped Unity asset candidate, not final acceptance. Ordinary work permits
small `.unity`/`.prefab` YAML edits under SceneWork.md; this does not authorize direct
`.asset` or importer `.meta` editing or bypass a selected legacy Job contract.

Follow `../orchestrate-unity-work/references/worker-coordination.md` as the assigned
assembly worker. Do not author/modify C# or raster images, including temporary
helper/eval logic. Request needed code from the code role and execute the supplied
helper only within your asset scope.

## Choose the Execution Route First

**Ordinary scene work (default):** read
[references/editor-workflow.md](references/editor-workflow.md). Use the available
bounded YAML route or Unity Editor tools for the exact assigned scene/prefab paths. FarmerTest and GuardTest
were former work targets and are now deleted; those examples never granted access to every scene. This route is
not a Harness Job and must not be passed to the legacy v1 `verify-scope` contract.
Follow the editor-workflow reference and return its concise report; the legacy
sections below do not apply. The root delegates this role to a separate worker,
including existing authoring-tool execution, unless the user explicitly requests an exception.

Ordinary work edits the original project directly; do not create a scene/project
copy by default. Reserve the existing isolated workflow for large/high-impact work
under SceneWork.md's selection criteria. Preserve uncommitted/unsaved work. YAML
file edits do not require an Editor connection; live API execution does.

**Legacy fixture work:** use the sections below only when the root explicitly selects
`execution.kind: harness-job` / WorkerAssignment v1. Its TestOnly allowlists remain
unchanged. Do not widen them or invent a fixture-specific gate to do ordinary work.

## Required Assignment

Require a bounded assignment containing:

- `assignmentId`, `runId`, `roleSkill`, `policyVersion`, and `objective`;
- `execution.kind: harness-job` with explicit Job/receipt paths, component types, overwrite authority, and `taskSpecification` hierarchy, components, transforms, and serialized values;
- `requiredContext`, exact `writablePaths`, and explicit `forbiddenPaths`;
- `allowedTools` and `forbiddenOperations`;
- existing code and art inputs in `requiredContext`;
- separate run `artifactPaths` for the worker report and log;
- root-recorded `baselineCommit` and `baselineDirtyFiles`;
- `acceptanceGate`, observable `acceptanceConditions`, `preliminaryChecks`, and `reportRequirements`.

The assignment must be serialized as WorkerAssignment v1 under
`.harness-runs/<runId>/assignments/` and must select
`Tools/NpcHarness/SkillPolicies/assemble-unity-objects.json` v1. Read
`Tools/NpcHarness/Schemas/worker-assignment.schema.json` when authoring that contract. The assignment may narrow the tracked policy but never broaden it.
The root orchestrator owns this file, records its SHA-256 before delegation, and supplies that digest separately. Do not edit the assignment or recompute a replacement digest.

If required assignment fields or exact serialized values are absent, return `status: Blocked` with `reasonCode: AssignmentIncomplete`. If a required component, asset type, property, or path is not supported by the current adapter, use `reasonCode: ToolCapabilityGap`. Never bypass a missing Tool with direct YAML, ad hoc Editor scripting, or an unassigned C# helper.

## Confirm Current Capabilities

Read [references/current-tool-contract.md](references/current-tool-contract.md) before producing a Job. The current adapter is intentionally narrow and supports only `Assets/TestOnly` scene work with its registered allowlists. Assignment text cannot expand those allowlists.

Verify that required scripts, sprites, materials, and other dependencies already exist. Do not author code or graphics in this role.

## Build and Run the Job

1. Create one schema-versioned Job under an assigned `artifactPaths` location; do not treat the scene's writable ownership as permission to create arbitrary repository files.
2. Use only registered atomic Tools and stable, unique step IDs.
3. Create parent objects before children and components before configuration.
4. Put `SaveScene` after all changes to that scene.
5. Validate the Job against `Tools/NpcHarness/Schemas/harness-job.schema.json` and adapter policy before execution.
6. Run `./run-harness.sh run-adapter --job <path>` when the Unity project is closed. Use `--allow-overwrite` only when the assignment records explicit user approval for every value managed by the Tool, including documented implicit values.
7. If the project is locked by an open Editor and no automated interactive adapter path is available, return `status: Blocked` with `reasonCode: UnityProjectLocked`; do not take over the user's Editor or close it implicitly.
8. Preserve the result JSON and logs as Tool receipts. Job success or `NoChange` creates a candidate but does not prove acceptance.
9. After the adapter receipt exists, return the candidate and receipts to the root. The root must run `./run-harness.sh verify-scope --policy Tools/NpcHarness/SkillPolicies/assemble-unity-objects.json --assignment <assignment-path> --assignment-sha256 <pre-delegation-hash> --run-id <runId>`. Do not run this trust-boundary gate as the worker and do not rewrite the assignment or policy to fit the diff.
10. The assignment's `acceptanceGate` identifies the independent task-specific manifest and profile. Do not run or interpret that accepting gate as this worker; the root executes it only after the scope GateResult passes and the candidate is reconciled.

## Boundaries

- Do not modify C#, sprites, source art, accepting gates, validator fixtures, or unrelated scenes.
- Do not add a generic reflection/property-setting Tool to finish one assignment.
- Do not remove or overwrite unknown existing components or values.
- Treat a scene and its `.meta` as one ownership unit. Never run concurrent Unity mutations in the same project.
- Report any unrequested import, `.meta`, scene, or project-setting change as a deviation.
- Because `SaveScene` also calls `AssetDatabase.SaveAssets()`, execute against a closed-Editor batch project or an isolated copy with a recorded baseline. Do not execute when unrelated in-memory dirty assets could be persisted.

## Return a WorkerReport

Return one structured report with:

```json
{
  "assignmentId": "assignment-id",
  "roleSkill": "assemble-unity-objects",
  "status": "Candidate | Blocked | Failed",
  "reasonCode": "None | AssignmentIncomplete | ToolCapabilityGap | UnityProjectLocked | AdapterFailure",
  "jobPath": "execution.jobPath",
  "adapterResultPath": "execution.adapterResultPath",
  "assignmentSha256": "root-supplied pre-delegation digest",
  "scopeGateResultPath": "pending root verification",
  "acceptanceGate": {
    "manifestPath": "",
    "profile": "",
    "profileVersion": 1
  },
  "changedFiles": [],
  "checksRun": [],
  "evidence": [],
  "unresolved": [],
  "deviations": []
}
```

`Candidate` means the Tool-produced object slice is ready for root inspection and an independent deterministic gate. It never means `Accepted`.
