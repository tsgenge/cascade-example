---
id: MP-cascade-example-core
title: Cascade Example repo — cross-cutting conventions
scope: cross-cutting
applies_to: all
summary: How the Cascade Example .NET solution is structured, built, tested, and kept aligned with Cascade ESDM package documentation.
parent: none
version: 1
status: draft
owner: Tim Genge
---

# MP-cascade-example-core: Cascade Example repo — cross-cutting conventions

Rules are tagged `[invariant]` (must hold) or `[preference]` (guides trade-offs). Every rule has an ID (`R-n`) that is stable across versions; never reuse a retired ID. Cite a rule as `MP-cascade-example-core@<version>#R-n` and a section as `MP-cascade-example-core@<version>§n`.

## 1. Map [core]

- **System overview:** Cascade Example is a .NET sample application consuming the Cascade ESDM NuGet packages. Solution `src/Cascade.Example.sln`.
- **Architecture map / key modules and boundaries:**
  - `src/Cascade.Example.Api/` — ASP.NET Core host, controllers, composition, and API-facing extensions
  - `src/Cascade.Example.BuildContext/` — example event-sourced domain model using Cascade ESDM write-model abstractions
  - `src/Cascade.Example.BuildContext.Schema/` — extracted event/schema assembly target
  - `tests/` — unit and integration test projects
  - `ase/missions/` — mission briefs and mission-scoped ASE artifacts
- **UI surfaces:** HTTP API exposed by `Cascade.Example.Api`; no browser UI is part of the current sample.
- **Tech stack:** .NET `net10.0` application and tests, `netstandard2.1` schema assembly, Cascade ESDM NuGet packages, xUnit, Testcontainers.
- **Agent role here:** implement approved Mission Briefs inside their autonomy envelope; escalate on runbook triggers.

## 2. Engineering intent [core]

- **Goals:** demonstrate current Cascade ESDM usage faithfully; keep package consumption aligned with upstream Cascade documentation; keep the sample buildable and testable.
- **Non-functional priorities** (ordered): 1) faithful Cascade ESDM usage, 2) build/test reliability, 3) minimal sample complexity.
- **Design rationale pointers:** `cascade-esdm.md`, `src/Cascade.Example.BuildContext/AGENTS.md`, and upstream Cascade docs in `https://github.com/tsgenge/cascade/tree/develop/docs`.
- **De-scoped areas:** no production service hardening, no unrelated domain expansion, no Cascade framework implementation changes in this repo.
- **Do-not-touch boundaries:** persisted event shapes, command/event public contracts, HTTP API routes, and authentication/security behavior without an approved brief.

| ID | Rule | Priority | Enforced via |
|---|---|---|---|
| R-1 | Cascade ESDM usage in this repo must follow the upstream Cascade documentation for the package version in use; when docs and code disagree during an upgrade, stop and escalate rather than guessing | [invariant] | WR-cascade-example-dotnet T-2 |
| R-2 | Domain state must be mutated only inside event appliers; command executors validate hydrated state and yield events | [invariant] | WR-cascade-example-dotnet C-2 |
| R-3 | Commands are immutable records, command executors are internal and live in the same file as their command, and aggregate folders follow the Cascade conventions documented in `cascade-esdm.md` | [invariant] | WR-cascade-example-dotnet C-2 |
| R-4 | Cascade package references must be intentional and consistent; mixed stable/prerelease CascadeEsdm versions require explicit mission approval | [invariant] | WR-cascade-example-dotnet C-1 |
| R-5 | Tests use xUnit and existing neighboring test conventions; integration tests should use existing Testcontainers infrastructure rather than new external services | [preference] | none |
| R-6 | Changes that alter Cascade composition, event extraction, package usage, or public sample workflows must update `cascade-esdm.md` and applicable nested `AGENTS.md` guidance in the same change | [invariant] | WR-cascade-example-dotnet S-4 |
| R-7 | Do not place comments into code; they become stale and provide outdated guidance | [invariant] | WR-cascade-example-dotnet S-3 |

## 3. Operating playbook [core]

- **Setup:** `dotnet restore src/Cascade.Example.sln`.
- **Build and run:** `dotnet build src/Cascade.Example.sln --configuration Release`; tests `dotnet test src/Cascade.Example.sln --configuration Release --no-build`.
- **Testing expectations:** unit tests under `tests/Cascade.Example.UnitTests`; integration tests under `tests/Cascade.Example.IntegrationTests` using Testcontainers where infrastructure behavior is under test.
- **Debugging practices:** standard `dotnet` CLI; inspect upstream Cascade docs and package assemblies when package behavior changes.
- **CI and release flow:** no repo-specific CI workflow is present at the time this pack is drafted; local deterministic checks are authoritative until one is added.
- **Conventions:** file-scoped namespaces, `Nullable`/`ImplicitUsings` enabled, minimal sample code, no production framework implementation in this repo.
- **Patterns and examples:** `src/Cascade.Example.BuildContext/Domain/Doors/**`, `src/Cascade.Example.Api/Extensions/ServiceCollectionExtensions.cs`, and upstream Cascade docs.

## 4. Context engineering rules [extend]

- **Context budget:** mission pack target ≈ one screen of rules plus pointers; load source sections on demand only.
- **Mission pack carry-over:** §5 owners, risk tiers, consult protocol, RR authorship policy, secrets handling — always excerpted into mission packs.
- **Priority semantics:** invariant over preference; narrower scope over broader scope.
- **Retrieval rules:** truth lives in source (`src/`, `tests/`, csproj files, solution files); `cascade-esdm.md`, nested `AGENTS.md`, and upstream docs are explanatory and may lag code — verify against code and package behavior.
- **Quarantine policy:** `bin/`, `obj/`, and generated build output are not sources.
- **Compaction visibility rules:** mission ID, approved brief path, open CRPs, and must-escalate items must survive compaction.
- **Contradiction handling:** code and package behavior win over docs; on unresolved rule conflict raise a CRP.

## 5. Governance and safety [core]

- **Owners** (area → owner/role):
  - whole repo / package consumption / sample architecture → Tim Genge (repo owner)
  - `src/Cascade.Example.Api/` → Tim Genge
  - `src/Cascade.Example.BuildContext/` → Tim Genge
  - `tests/` → Tim Genge
- **Approval thresholds / risk tiers:** defined in `WR-cascade-example-dotnet` frontmatter (`low`/`medium`/`high`).
- **Consult protocol:** any `T-n` trigger → Consultation Request Pack (`ase-consultation-request`) citing `WR-cascade-example-dotnet T-n`; target role repo owner; urgency per trigger table.
- **Resolution Record authorship policy:** high-risk decisions require a named human RR; medium/low may be recorded by the agent and acknowledged at merge-readiness.
- **Secrets handling:** no secrets in repo; connection strings, API keys, and cloud credentials only via local configuration or CI secrets; never commit generated package artifacts.
- **Risky operations:** force-push, history rewrite, package publish, persisted event-format changes, and external service creation are forbidden without explicit human approval.
- **Required evidence for sensitive changes:** public API or contract diffs, serialization/compatibility evidence where applicable, and build/test output for package consumption changes.

## 6. Lifecycle and references [extend]

- **Precedence:** org policy > this cross-cutting pack > narrower packs (none yet) > mission packs.
- **Deprecations:** none yet.
- **Retirement rules:** a pack retires via Resolution Record; mission packs close (`status: closed`) when their mission is done.
- **References:** `agents.md`, `cascade-esdm.md`, `testing-cascade.md`, upstream Cascade docs at `https://github.com/tsgenge/cascade/tree/develop/docs`, upstream release guidance at `https://github.com/tsgenge/cascade/blob/develop/README.md`.

## Changelog

| Version | Date | Change | Source (RR / review link) | Approved by |
|---|---|---|---|---|
| 1 | 2026-12-25 | Initial draft for ASE adoption | MB-0001 drafting | pending |
