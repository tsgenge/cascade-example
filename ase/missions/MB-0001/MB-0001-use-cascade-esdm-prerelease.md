---
id: MB-0001
title: Use Cascade ESDM prerelease 1.0.153-alpha.20261225.3
version: 1
status: done
owner: Tim Genge
approver: Tim Genge
approved: 2026-12-25
risk_tier: medium
challenge_status: satisfied
mentorship: ase/missions/MB-0001/mentorship/MP-MB-0001.md
mentorship_packs:
  - MP-cascade-example-core@1
runbook: WR-cascade-example-dotnet@1
mission_runbook: none
continuity_pack: ase/missions/MB-0001/continuity/CP-MB-0001.md
resolutions:
  - RR-MB-0001-01
created: 2026-12-25
---

# MB-0001: Use Cascade ESDM prerelease 1.0.153-alpha.20261225.3

## 1. Goal and intent [core]

- **Objective:** Update Cascade Example so every direct Cascade ESDM package reference uses prerelease `1.0.153-alpha.20261225.3`, adapt the sample application to that package version using the upstream Cascade documentation, and keep the local Cascade agent guidance consistent with the resulting usage.
- **User value:** the example demonstrates current Cascade ESDM prerelease behavior rather than a mixed set of old stable/alpha packages, making it useful as a reference for adopters and as a regression surface for Cascade prerelease changes.
- **Non-goals:**
  - No changes to the upstream `tsgenge/cascade` framework repo from this mission.
  - No Cascade package publishing, versioning, tagging, or release work.
  - No unrelated dependency upgrades, including remediation of the existing transitive `SSH.NET` vulnerability warnings unless required to build with the target Cascade packages.
  - No new domain behavior, HTTP API feature, read-model feature, or external service integration.
  - No domain command/event contract, persisted event format, wire format, HTTP route, request shape, response shape, authentication, or security behavior change unless a consult explicitly approves it.
  - No broad redesign of the example beyond what is needed to consume the target prerelease according to the upstream docs.
- **Non-negotiable constraints:**
  - Target Cascade version is exactly `1.0.153-alpha.20261225.3` for every direct `CascadeEsdm.*` package reference in scope; silently drifting to a later prerelease is out of scope.
  - Current direct Cascade references include `1.0.81-alpha` in the API and build context projects and `1.0.73` in the schema project; mixed stable/prerelease references must not remain.
  - Implementation guidance must come from the upstream Cascade docs at commit `57b184a4b929964ab3df7bff0f414a39830e5b55`, especially `docs/CompositionUsage.md`, `docs/WriteModel.md`, `docs/Commands.md`, `docs/Events.md`, `docs/Entities.md`, `docs/ValueObjects.md`, `docs/EventExtractor.md`, `docs/Contracts.md`, and `docs/Infrastructure.md`.
  - If the upstream docs and the target package behavior conflict, stop and consult rather than guessing.
  - No secrets or real cloud connection strings may be committed.

## 2. Conceptual plan [core]

- **Strategy:** Establish the current package/version inventory and the exact upstream doc guidance for composition, write-model usage, and event extraction. Update package references first, restore, and use compiler/package diagnostics plus the upstream docs to identify required adaptations. Prefer minimal mechanical changes that keep the existing door sample behavior unchanged. Update the local Cascade context documentation in the same change where composition, event extraction, or package usage guidance has changed. Verify with Release build, tests, and an explicit Cascade package-version inventory.
- **Checkpoints:**
  1. Target package availability and current direct-reference inventory confirmed; all in-scope packages resolve at `1.0.153-alpha.20261225.3`.
  2. Restore/build diagnostics after the version update are understood and mapped to upstream doc guidance or escalated as conflicts.
  3. Code and documentation adaptations are complete within the existing door sample scope.
  4. Release build, test suite, and package inventory evidence are captured for merge readiness.
- **Slow-mode triggers / decision boundaries:**
  - A compile or runtime failure cannot be explained by the upstream docs for the target package version.
  - The target prerelease requires a domain contract, HTTP API, persisted format, wire format, security behavior, or new external dependency change.
  - Event extraction behavior requires new tooling, changed generated artifacts, or schema-project restructuring beyond package/version alignment.
  - A later Cascade prerelease appears during execution and appears necessary; the mission targets the approved exact version unless the owner approves a revision.

### Risk basis and challenge analysis [core]

- **Risk-tier basis:** `WR-cascade-example-dotnet@1` medium: “Existing dependency version update, Cascade composition adaptation, additive sample behavior, or internal breaking change contained to this repo.” This mission is an existing Cascade dependency version update with likely composition adaptation. It is not high unless execution encounters a triggering contract, persisted/wire format, security, new dependency, or HTTP API change.
- Medium-risk challenge is required before approval. You should use a different model to perform challenge analysis.

| Version | Challenger | Model | Counterargument, assumptions and evidence checked | Disposition / residual risk |
|---|---|---|---|---|
| 1 | Devin | unknown exact model | Strongest counterargument: a same-day alpha prerelease may not exactly match the pinned docs, and moving the schema project from stable `1.0.73` to alpha may broaden risk beyond the existing API/write-model alpha consumption. Alternatives checked: stay on mixed current versions (rejected because it violates the user's prerelease objective and leaves inconsistent package generations); move all direct references to latest stable `1.0.134` (rejected because the user explicitly requested the prerelease); use a floating/latest prerelease (rejected because silent drift would make evidence non-reproducible). Assumptions checked: all eight direct Cascade packages publish `1.0.153-alpha.20261225.3` on NuGet.org; upstream docs at commit `57b184a4b929964ab3df7bff0f414a39830e5b55` describe the current composition/docs surface; contract/API/persisted-format changes are not presumed and remain escalation triggers. Evidence that would change the recommendation: missing package assets, nuspec dependency mismatch, docs/package behavior conflict, or a required contract/security/new-dependency change. | No objection to proceeding as a controlled medium-risk dependency adaptation. Residual risk: same-day docs/package drift and undocumented breaking changes; mitigated by exact-version pinning, build/test evidence, and T-2/T-4 escalation. |

## 3. Success criteria [core]

- **In scope:**
  - Direct `CascadeEsdm.*` package references in `src/**/*.csproj` and any transitive/package inventory evidence needed to verify consistency.
  - Minimal C# adaptations in `src/` required by the target prerelease.
  - Test adaptations in `tests/` required by the target prerelease, without weakening meaningful assertions.
  - `cascade-esdm.md` and `src/Cascade.Example.BuildContext/AGENTS.md` updates needed to keep local Cascade guidance aligned with the implemented usage.
  - Mission evidence: old→new package inventory, doc references used, build/test output, and any intentional skips.
- **Out of scope:**
  - Upstream Cascade framework implementation changes.
  - Non-Cascade dependency upgrades, new external packages, new external services, production hardening, deployment, publishing, or release automation.
  - Domain expansion, read-model implementation, API feature work, or sample redesign.
- **Acceptance properties** (prefer properties and invariants over examples):
  - AC-1: Every direct `CascadeEsdm.*` `PackageReference` in `src/**/*.csproj` is exactly `1.0.153-alpha.20261225.3`; no direct stable `1.0.73` or old alpha `1.0.81-alpha` Cascade references remain.
  - AC-2: `dotnet restore src/Cascade.Example.sln` and `dotnet build src/Cascade.Example.sln --configuration Release` succeed with no Cascade-related compile errors.
  - AC-3: `dotnet test src/Cascade.Example.sln --configuration Release --no-build` succeeds; if Docker-dependent integration tests cannot run in the execution environment, the precise excluded tests and environmental reason are recorded rather than silently skipped.
  - AC-4: Cascade composition, command/executor, event/applier, aggregate/entity/value-object, and event-extraction usage match the upstream Cascade docs cited in section 4 for the target package version, or any unavoidable deviation has an approved Resolution Record.
  - AC-5: `cascade-esdm.md` and `src/Cascade.Example.BuildContext/AGENTS.md` are consistent with the implemented target-version usage; stale composition guidance such as the old `Use*`/`Using*` method-shape mismatch is resolved or explicitly shown not to apply.
  - AC-6: Existing door command behavior and HTTP API surface remain unchanged unless a trigger-approved Resolution Record documents an unavoidable target-package-required change.
  - AC-7: Delivery evidence includes a package inventory table showing each direct Cascade package’s old version, new version, and project location.
- **Preconditions:**
  - `MP-cascade-example-core@1` and `WR-cascade-example-dotnet@1` are approved and active.
  - Mission mentorship pack is approved with this brief.
  - Required medium-risk challenge is satisfied.
  - Baseline checkout builds: on 2026-12-25, `dotnet build src/Cascade.Example.sln --configuration Release` succeeded before the upgrade with existing warnings only.
  - NuGet.org is reachable; Docker is available if the integration suite requires it.
- **Postconditions:**
  - Cascade Example consumes the approved Cascade prerelease consistently.
  - The sample builds and tests against that prerelease.
  - Local Cascade guidance reflects the implemented usage.
  - No unresolved consultation or package-version ambiguity remains.
- **Budgets** (latency, cost, time, tokens): no explicit latency, cost, time, or token budget was supplied. Use local build/tests and existing Testcontainers infrastructure; do not create paid external services.

## 4. Curated context [core]

- **Touch set:**
  - Files / modules: `src/**/*.csproj`, `src/**/*.cs`, `tests/**/*.csproj`, `tests/**/*.cs`, `cascade-esdm.md`, `src/Cascade.Example.BuildContext/AGENTS.md`
  - Domains: package-consumption, cascade-composition, write-model, event-extraction, api-host, tests, documentation
  - Change classes: dependency-upgrade, package-api-adaptation, documentation-alignment, test-verification
- **Key files / modules:**
  - `src/Cascade.Example.Api/Cascade.Example.Api.csproj` — direct references to `CascadeEsdm.DistributedLocks`, `CascadeEsdm.Logging.OpenTelemetry`, `CascadeEsdm.Storage.Azure`, `CascadeEsdm.Storage.CosmosDb`, and `CascadeEsdm.WriteModel` currently at `1.0.81-alpha`.
  - `src/Cascade.Example.BuildContext/Cascade.Example.BuildContext.csproj` — direct references to `CascadeEsdm.AIContext` and `CascadeEsdm.WriteModel.Abstractions` currently at `1.0.81-alpha`.
  - `src/Cascade.Example.BuildContext.Schema/Cascade.Example.BuildContext.Schema.csproj` — direct reference to `CascadeEsdm.SharedKernel.Abstractions` currently at stable `1.0.73`.
  - `src/Cascade.Example.Api/Extensions/ServiceCollectionExtensions.cs` — Cascade composition entry point.
  - `src/Cascade.Example.BuildContext/Domain/Doors/**` — existing aggregate, commands, events, appliers, entities, and value objects.
  - `src/Cascade.Example.BuildContext/Domain/EventStreamContainer.cs` — storage container shape that may be affected by upstream storage abstraction changes.
- **Architectural boundaries:** this repo consumes Cascade packages; framework implementation remains upstream. `src/` contains the sample application and domain, while `tests/` contains verification only. The schema project is the event/schema extraction target and should not become a general domain implementation assembly.
- **Known gotchas:**
  - NuGet.org listed `1.0.153-alpha.20261225.3` as the latest prerelease for all direct Cascade packages checked on 2026-12-25.
  - The 2026-12-25 baseline build succeeded but emitted existing transitive `SSH.NET` NU1903 warnings and `cascade-extract-events` tool-not-installed warnings; those warnings are not automatically failures or license to broaden scope.
  - `cascade-esdm.md` currently shows `Using*` composition methods while `src/Cascade.Example.BuildContext/AGENTS.md` still contains older `Use*` examples; the implemented target-version usage and upstream docs must reconcile this mismatch.
  - The upstream docs are explanatory and can lag package behavior; conflicts trigger consultation rather than guesswork.
- **Upstream Cascade documentation entry points** (pinned to commit `57b184a4b929964ab3df7bff0f414a39830e5b55`):
  - [CompositionUsage.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/CompositionUsage.md)
  - [WriteModel.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/WriteModel.md)
  - [Commands.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/Commands.md)
  - [Events.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/Events.md)
  - [Entities.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/Entities.md)
  - [ValueObjects.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/ValueObjects.md)
  - [EventExtractor.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/EventExtractor.md)
  - [Contracts.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/Contracts.md)
  - [Infrastructure.md](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/docs/Infrastructure.md)
  - [README prerelease publishing guidance](https://github.com/tsgenge/cascade/blob/57b184a4b929964ab3df7bff0f414a39830e5b55/README.md#publishing-packages-maintainers)
- **Mentorship Packs in scope:** `ase/missions/MB-0001/mentorship/MP-MB-0001.md`, derived from `MP-cascade-example-core@1`.
- **Mentorship rules relied on:** `MP-cascade-example-core@1#R-1` through `MP-cascade-example-core@1#R-7`; especially R-1 upstream-docs fidelity, R-4 package consistency, R-6 documentation currency, and R-7 no code comments.
- **Workflow Runbook entry point:** `WR-cascade-example-dotnet@1`; no mission-specific runbook.
- **Examples to follow:** existing door aggregate layout under `src/Cascade.Example.BuildContext/Domain/Doors/**` and upstream Cascade documentation examples.
- **Data model notes:** no persisted model, wire model, event contract, storage schema, or HTTP API contract changes are permitted without escalation.
- **Resuming from:** n/a

## 5. Implementation guidance [extend]

- **Preferred patterns:** minimal package-reference updates first; mechanical composition/API adaptations guided by upstream docs; preserve the existing door sample behavior; update docs in the same change as usage changes.
- **Areas to avoid:** broad refactoring, speculative rearchitecture, copying upstream framework implementation into the example, changing domain contracts merely to silence warnings, and upgrading unrelated dependencies.
- **Do-not-touch APIs:** existing HTTP routes and request/response shapes; existing door command and event public contracts unless escalation approves otherwise.
- **Compatibility constraints:** target `net10.0` application/test projects and `netstandard2.1` schema project remain unchanged; exact target package version remains unchanged unless the owner approves a brief revision.
- **Security constraints:** no secrets in source, tests, configuration, artifacts, or PR evidence; no authentication/security behavior changes.

## 6. Validation plan and evidence obligation [core]

| Acceptance property | Check method | Required evidence |
|---|---|---|
| AC-1 | WR-cascade-example-dotnet C-3 plus inspection of all csproj files | Package inventory table with project, package, old version, new version |
| AC-2 | WR-cascade-example-dotnet C-1 after restore | Restore/build output, warnings distinguished from errors |
| AC-3 | WR-cascade-example-dotnet C-2 | Test output; explicit environmental explanation for any Docker-dependent test that could not run |
| AC-4 | Compare implementation diff against cited upstream docs; inspect package assemblies/errors where needed | Continuity/MRP mapping of upstream doc sections to adaptations; RR link for any approved deviation |
| AC-5 | Inspect `cascade-esdm.md` and `src/Cascade.Example.BuildContext/AGENTS.md` diff against implemented usage | Documentation diff summary proving composition/event-extraction guidance matches the target implementation |
| AC-6 | Inspect HTTP/controller and domain command/event diffs | MRP statement either confirming no contract/API diff or linking the approving RR |
| AC-7 | Review delivery evidence | Inventory table in CP/MRP or PR description |

- **Required checks / test tiers:** WR-cascade-example-dotnet C-1, C-2, and C-3. No mission-specific checks are required beyond the repo runbook.

## 7. Autonomy envelope [core]

- **Allowed decisions:**
  - Exact ordering of package-reference updates, restore/build diagnostics, and mechanical code adaptations.
  - How to map compiler/package errors to upstream documentation sections, provided conflicts are escalated rather than guessed.
  - Minimal internal implementation changes needed for target-version compilation while preserving existing behavior.
  - Test placement and assertion adjustments required by target-version behavior, provided meaningful coverage is not weakened.
  - Documentation wording needed to align `cascade-esdm.md` and nested `AGENTS.md` with implemented usage.
- **Must escalate** (decision → target role):
  - Any persisted or wire format change, including event contract serialization or storage schema shape → repo owner (WR-cascade-example-dotnet T-1)
  - Cascade documentation and package behavior conflict, or correct adaptation cannot be determined from upstream docs → repo owner (WR-cascade-example-dotnet T-2)
  - Any new external NuGet dependency or new external service/credential requirement → repo owner (WR-cascade-example-dotnet T-3)
  - Any scope, touch-set, acceptance-property, or conceptual-plan divergence, including moving to a different Cascade prerelease → repo owner (WR-cascade-example-dotnet T-4)
  - Any security-relevant change → repo owner (WR-cascade-example-dotnet T-5)
  - Any HTTP API route/request/response or domain command/event contract change beyond this brief → repo owner (WR-cascade-example-dotnet T-6)
- **Forbidden actions:**
  - Publishing packages, pushing upstream Cascade tags, editing the upstream Cascade repo, force-pushing, rewriting history, or committing secrets/generated package artifacts.
  - Adding new external dependencies or external services.
  - Weakening, deleting, skipping, or adding assertionless tests merely to make the suite pass.
  - Leaving mixed stable/old-alpha Cascade package references without explicit approval.
  - Adding code comments.
- **Stop conditions:**
  - Any must-escalate trigger fires.
  - The target package cannot restore or the required adaptation is ambiguous after consulting the cited docs.
  - A required integration-test dependency such as Docker is unavailable; record the limitation rather than broadening scope or hiding the failure.
- **Consult triggers:** WR-cascade-example-dotnet T-1 through T-6.
- **Acceptable risk thresholds:** medium-tier triggers are blocking; low-risk reversible implementation choices inside the existing sample may be made and recorded in the Continuity Pack.

## 8. Version management [core]

| Version | Date | Change | Author | Model | Resolution Record |
|---|---|---|---|---|---|
| 1 | 2026-12-25 | Initial draft | Devin | unknown exact model | — |
| 1 | 2026-12-25 | Mission, mission mentorship pack, source mentorship pack, and workflow runbook approved; challenge satisfied | Tim Genge | n/a | — |
| 1 | 2026-12-25 | Execution started | Tim Genge | n/a | — |
| 1 | 2026-12-25 | Execution evidence completed and MRP-MB-0001 prepared for merge-readiness review | Devin | unknown exact model | — |
| 1 | 2026-12-25 | MRP-MB-0001 accepted; mission closed with delivery reference https://github.com/tsgenge/cascade-example/pull/3 at reviewed implementation commit `ba801653900ff53260eb41e038d13fb43062e46f` | Tim Genge | n/a | RR-MB-0001-01 |
