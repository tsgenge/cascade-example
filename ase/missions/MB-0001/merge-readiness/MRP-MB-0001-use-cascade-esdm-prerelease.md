---
id: MRP-MB-0001
title: Use Cascade ESDM prerelease 1.0.153-alpha.20261225.3
mission: MB-0001@1
runbook: WR-cascade-example-dotnet@1
mission_runbook: none
mentorship: MP-MB-0001@1
mentorship_packs:
  - MP-cascade-example-core@1
resolutions:
  - RR-MB-0001-01
readiness: merge-ready
branch: devin/1798203848-ase-mission-prerelease-cascade
reviewed_commit: ba801653900ff53260eb41e038d13fb43062e46f
pr: https://github.com/tsgenge/cascade-example/pull/3
risk_tier: medium
challenge_status: satisfied
created: 2026-12-25
review_outcome: accepted
review_resolution: RR-MB-0001-01
---

# MRP-MB-0001: Use Cascade ESDM prerelease 1.0.153-alpha.20261225.3

## Summary [core]

Merge-ready and accepted: 7/7 acceptance properties have passing local evidence under RR-MB-0001-01.
All direct Cascade references are pinned to `1.0.153-alpha.20261225.3`; Release build and the available test command pass; event extraction runs successfully with the matching prerelease tool.
MRP challenge is satisfied; accepted residual risks are thin runtime coverage and future AIContext regeneration overwriting manually corrected local guidance.
Closure is authorized for https://github.com/tsgenge/cascade-example/pull/3; runtime/integration behavior remains essentially unverified because the integration assembly has no discoverable tests.

## Review history [core]

| Reviewed commit | Reviewer | Date | Judgment | Resolution Record | Blocker or disposition |
|---|---|---|---|---|---|
| ba801653900ff53260eb41e038d13fb43062e46f | Tim Genge | 2026-12-25 | accept | RR-MB-0001-01 | accepted; final delivery gates passed and closure authorized |

## 1. Scope-to-proof map [core]

| Acceptance property | Check | Evidence | Status |
|---|---|---|---|
| AC-1: Every direct `CascadeEsdm.*` `PackageReference` in `src/**/*.csproj` is exactly `1.0.153-alpha.20261225.3`; no direct stable `1.0.73` or old alpha `1.0.81-alpha` Cascade references remain | C-3 package inventory plus csproj diff | `ase/missions/MB-0001/evidence/c3-cascade-package-inventory.txt`; inventory table in §2 | pass |
| AC-2: `dotnet restore src/Cascade.Example.sln` and `dotnet build src/Cascade.Example.sln --configuration Release` succeed with no Cascade-related compile errors | C-1 | `ase/missions/MB-0001/evidence/c1-build.txt`: build succeeded, 0 errors; only pre-existing `SSH.NET` NU1903 warnings | pass |
| AC-3: `dotnet test src/Cascade.Example.sln --configuration Release --no-build` succeeds; integration-test exclusions/environmental limits are recorded | C-2 | `ase/missions/MB-0001/evidence/c2-test.txt`: command exit 0, one unit test passed; integration assembly reported no discoverable tests, unchanged from baseline | pass |
| AC-4: Cascade composition, command/executor, event/applier, aggregate/entity/value-object, and event-extraction usage match the cited upstream docs for the target package version, or deviations have an approved RR | Documentation/code mapping and build diagnostics | Contract types moved to `CascadeEsdm.Contracts.*` per `Contracts.md`, `Commands.md`, `Events.md`, and `ValueObjects.md`; composition already matched `CompositionUsage.md`; event extraction completed with 5/5 records found and 0 files needing rewrite on final build. No deviation required an RR | pass |
| AC-5: `cascade-esdm.md` and `src/Cascade.Example.BuildContext/AGENTS.md` are consistent with the implemented target-version usage; stale composition guidance such as the old `Use*`/`Using*` method-shape mismatch is resolved or explicitly shown not to apply | Documentation diff inspection | `ba80165` aligns both files with `UsingOpenTelemetry`, `UsingAzureTableStorage`, and `UsingSignalRNotifications`; no stale `UseSignalR`, `ConfigureSignalROptions`, `WithPolicies`, `WithViews`, or old contract-namespace guidance remains | pass |
| AC-6: Existing door command behavior and HTTP API surface remain unchanged unless a trigger-approved RR documents an unavoidable target-package-required change | API/domain diff inspection | `DoorsController` diff is using-directive-only; command/event record shapes, routes, request bodies, response codes, and domain behavior are unchanged; no RR needed | pass |
| AC-7: Delivery evidence includes a package inventory table showing each direct Cascade package’s old version, new version, and project location | Evidence review | Package inventory table in §2 below | pass |

## 2. Verification bundle [core]

| Check | Command | Result | Output |
|---|---|---|---|
| C-1 | `dotnet build src/Cascade.Example.sln --configuration Release --nologo` | Pass: build succeeded, 0 errors, 4 pre-existing NU1903 warnings; event extraction completed | `ase/missions/MB-0001/evidence/c1-build.txt` |
| C-2 | `dotnet test src/Cascade.Example.sln --configuration Release --no-build --nologo` | Pass: exit 0; 1/1 discoverable unit test passed; integration assembly had no discoverable tests | `ase/missions/MB-0001/evidence/c2-test.txt` |
| C-3 | `rg 'PackageReference Include="CascadeEsdm\.' src tests --glob '*.csproj'` | Pass: eight direct Cascade references, all `1.0.153-alpha.20261225.3` | `ase/missions/MB-0001/evidence/c3-cascade-package-inventory.txt` |

### Package inventory

| Project | Package | Old version | New version |
|---|---|---|---|
| `src/Cascade.Example.Api/Cascade.Example.Api.csproj` | `CascadeEsdm.DistributedLocks` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.Api/Cascade.Example.Api.csproj` | `CascadeEsdm.Logging.OpenTelemetry` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.Api/Cascade.Example.Api.csproj` | `CascadeEsdm.Storage.Azure` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.Api/Cascade.Example.Api.csproj` | `CascadeEsdm.Storage.CosmosDb` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.Api/Cascade.Example.Api.csproj` | `CascadeEsdm.WriteModel` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.BuildContext/Cascade.Example.BuildContext.csproj` | `CascadeEsdm.AIContext` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.BuildContext/Cascade.Example.BuildContext.csproj` | `CascadeEsdm.WriteModel.Abstractions` | `1.0.81-alpha` | `1.0.153-alpha.20261225.3` |
| `src/Cascade.Example.BuildContext.Schema/Cascade.Example.BuildContext.Schema.csproj` | `CascadeEsdm.SharedKernel.Abstractions` | `1.0.73` | `1.0.153-alpha.20261225.3` |

- **New tests added:** none; no new behavior was added and the existing mission scope did not authorize broad test-infrastructure redesign.
- **Edge and failure cases covered:** compile-time migration of all command/event/value-object contract references; event extraction of all five door events; no-op behavior preserved by unchanged executor logic.
- **Property-style checks:** all direct Cascade package versions are identical; no mixed stable/old-alpha references remain; public door command/event shapes and HTTP surface are unchanged.
- **Relevant logs:** `ase/missions/MB-0001/evidence/c1-build.txt`, `ase/missions/MB-0001/evidence/c2-test.txt`, `ase/missions/MB-0001/evidence/c3-cascade-package-inventory.txt`.

## 3. Engineering hygiene evidence [core]

- **Lint / static analysis:** no separate lint gate exists in this repo. Release compiler output has 0 errors. The only NuGet warnings are pre-existing transitive `SSH.NET` NU1903 warnings explicitly excluded from scope.
- **Complexity signals:** production code changes are mechanical namespace/package-reference updates; no control-flow changes.
- **Change coherence** (touch set matches scope): implementation files are inside the approved touch set. ASE governance/evidence artifacts are additional mission artifacts rather than application scope drift.
- **Style adherence:** no code comments added; file-scoped namespaces and existing record/executor/applier layout preserved.

## 4. Rationale and trade-offs [core]

- **What was done:** updated all direct Cascade packages to the approved prerelease; migrated contract imports to `CascadeEsdm.Contracts.*`; regenerated/updated schema event files through the matching EventExtractor; refreshed generated Cascade AI context and corrected stale local composition guidance; left domain behavior and API shape unchanged.
- **Why this approach:** it is the smallest reversible adaptation that satisfies the exact-version objective and follows the pinned upstream documentation.
- **Alternatives considered and why rejected:** staying on mixed versions rejected because it violates the mission objective; using latest stable rejected because the user explicitly requested prerelease; floating to the newest future prerelease rejected as non-reproducible; adding a direct `CascadeEsdm.Contracts` reference to the schema project rejected as unnecessary because the existing generated csproj compiles through `SharedKernel.Abstractions` and is intentionally not overwritten; changing `EventStreamContainer.TimeToLive` rejected as a possible storage-semantics change outside the mission.

### Case Against Merge [core]

| Reviewed commit | Challenger | Model | Counterargument, missing ACs and evidence checked | Disposition / residual risk |
|---|---|---|---|---|
| ba801653900ff53260eb41e038d13fb43062e46f | Devin | unknown exact model | Strongest reason not to merge: build success and one placeholder unit test do not prove the application starts, connects to Cosmos/Azurite, executes a door command, writes events, or preserves serialization behavior at runtime. Checked missing/weak evidence: no discoverable integration tests; no HTTP smoke test; no serialization round-trip test; no runtime composition bootstrap evidence. Also checked whether docs could be wrong: local guidance is manually corrected, but `CascadeEsdm.AIContext` may regenerate overwritten content on a later build because the package owns the root file copy behavior. Checked whether scope crept: no HTTP/domain contract, control-flow, external dependency, or upstream framework diff found. | No blocking objection under the approved brief because its required checks pass and this thin test baseline predates the mission. Residual risks: runtime regression may remain undetected; future AIContext regeneration can reintroduce stale generated guidance; alpha package behavior may drift from the pinned docs. Reviewer should decide whether the missing runtime smoke coverage is acceptable for this example-repo dependency update. |

## 5. Plan ledger [extend]

| Conceptual plan checkpoint | Executed | Divergence | Rationale / RR |
|---|---|---|---|
| Target package availability and current direct-reference inventory confirmed; all in-scope packages resolve at `1.0.153-alpha.20261225.3` | yes | none | NuGet availability checked before editing; C-3 inventory green |
| Restore/build diagnostics after the version update understood and mapped to upstream doc guidance or escalated as conflicts | yes | none | 94 initial errors were explained by the documented Contracts extraction/namespaces; no unresolved docs/package conflict |
| Code and documentation adaptations complete within the existing door sample scope | yes | none | contract namespaces and guidance updated; no domain redesign |
| Release build, test suite, and package inventory evidence captured for merge readiness | yes | none | C-1/C-2/C-3 evidence files committed |

## 6. Exploration archive [extend]

| Experiment / approach | Outcome | Key measurement | Pointer |
|---|---|---|---|
| Package-only upgrade build | failed as expected with namespace errors | 94 compile errors before adaptation | CP-MB-0001 dead ends |
| Exact prerelease EventExtractor installation and build | passed | `cascade-extract-events: extraction complete`; 5 source files with events, 5 total records, 0 files written on final build | `ase/missions/MB-0001/evidence/c1-build.txt` |
| Relying only on generated AIContext guidance | rejected as insufficient for AC-5 | stale `UsingApplicationInsights`, `UseSignalR`, `ConfigureSignalROptions` remained before manual correction | commit `ba80165` |

## 7. Machine-readable manifest [extend]

```yaml
evidence:
  - id: E-1
    type: log
    pointer: ase/missions/MB-0001/evidence/c1-build.txt
    access: internal
  - id: E-2
    type: test-run
    pointer: ase/missions/MB-0001/evidence/c2-test.txt
    access: internal
  - id: E-3
    type: log
    pointer: ase/missions/MB-0001/evidence/c3-cascade-package-inventory.txt
    access: internal
```

## 8. Audit trail [extend]

- **Mission Brief:** MB-0001@1
- **Workflow Runbook:** WR-cascade-example-dotnet@1
- **Mission Runbook:** none
- **Mentorship Packs:** MP-MB-0001@1, derived from MP-cascade-example-core@1
- **Resolution Records:** RR-MB-0001-01 (acceptance of this MRP)
- **Consultation Request Packs raised:** none
- **Key tool outputs / logs / traces:** E-1 through E-3; implementation commits `9f4675a` and `ba80165`; continuity pack `CP-MB-0001`

## 9. Risk and rollout plan [core]

- **Blast radius:** example application package consumption, contract namespaces, generated schema files, and Cascade agent guidance. No upstream framework code or production service deployment is affected.
- **Backward compatibility:** source-level namespace references changed because the target prerelease moved contract types; domain event record shapes and HTTP surface are unchanged. Consumers of this example repo are not a published package audience.
- **Rollout steps:** review and merge PR #3; developers should install the matching `CascadeEsdm.EventExtractor` prerelease if they want extraction enforcement locally.
- **Rollback plan:** revert the PR commit series to restore prior package versions and imports.
- **Open risks:** no meaningful runtime/integration verification exists; future AIContext regeneration may overwrite corrected guidance; pre-existing `SSH.NET` vulnerability warnings remain out of scope.

## 10. Compliance, access, and retention notes [extend]

- **Access control / redaction:** no secrets added. Existing development emulator connection strings remain unchanged.
- **Data-handling constraints:** no production data or external cloud resources used.
- **Retention expectations:** ASE artifacts and evidence files are committed as the mission audit trail.

## 11. Integration readiness and timing [extend]

- **Dependencies:** NuGet.org availability for `1.0.153-alpha.20261225.3`; .NET `10.0.405` used locally; `CascadeEsdm.EventExtractor` `1.0.153-alpha.20261225.3` installed locally for verification.
- **Compatibility notes:** `Cascade.Example.BuildContext.Schema` remains `netstandard2.1`; API/domain/test projects remain `net10.0`.
- **Recommended sequencing:** merge only after repo-owner review; consider adding real integration smoke tests as a follow-up mission rather than expanding this one.
- **Flags:** none.

## 12. Revision history [core]

| Reviewed commit | Date | Pack change | Author | Model |
|---|---|---|---|---|
| ba801653900ff53260eb41e038d13fb43062e46f | 2026-12-25 | Initial merge-readiness pack | Devin | unknown exact model |
| ba801653900ff53260eb41e038d13fb43062e46f | 2026-12-25 | Recorded acceptance under RR-MB-0001-01 and recalculated readiness as merge-ready | Devin | unknown exact model |
