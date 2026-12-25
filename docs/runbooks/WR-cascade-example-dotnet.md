---
id: WR-cascade-example-dotnet
title: Cascade Example .NET repo workflow
version: 1
status: draft
owner: Tim Genge
applies_to: all changes in this repository
mission: none
parent: none
risk_tiers:
  low: Documentation-only, test-only, or internal behavior-preserving change with no package, HTTP API, domain contract, or persisted-format impact
  medium: Existing dependency version update, Cascade composition adaptation, additive sample behavior, or internal breaking change contained to this repo
  high: Breaking change to HTTP API or domain command/event contracts, persisted/wire format change, new external dependency, security-relevant change, or uncertainty about which tier applies
---

# WR-cascade-example-dotnet: Cascade Example .NET repo workflow

## 1. Entry gate [core]

- [ ] Mission Brief active (`status: active`) and current required challenge satisfied
- [ ] Repo runbook active at the brief's version, mission delta active with matching parent if present
- [ ] Active mission mentorship pack loaded and sources checked for version and status changes
- [ ] Governing RRs active, affected path free of pending decisions
- [ ] On resume, CP open and execution authority checked for each RR being applied
- [ ] Environment ready: `dotnet --version` (repo targets `net10.0`, with `Cascade.Example.BuildContext.Schema` targeting `netstandard2.1`)
- [ ] Baseline checks green: `dotnet build src/Cascade.Example.sln --configuration Release` and `dotnet test src/Cascade.Example.sln --configuration Release --no-build` on a clean checkout

## 2. Stages and gates [core]

| Stage | Checkpoint | Gate type | Stop rule | Required outputs |
|---|---|---|---|---|
| S-1 Understand | Touch set, current package versions, target package versions, and upstream documentation closure mapped; approach chosen | agentic | No path forward without a consult trigger firing | Notes in Continuity Pack |
| S-2 Implement | Changes made inside the brief's autonomy envelope | agentic | Any T-n trigger fires | Continuity Pack at reset points |
| S-3 Verify | C-1 and C-2 green for touched scope | deterministic | Any check fails after reasonable fix attempts | Check output referenced in Continuity Pack |
| S-4 Deliver | Merge-Readiness Pack produced | agentic + human | Human approves merge | Merge-Readiness Pack |

## 3. Deterministic checks [core]

| ID | Check | Command | Required at stage |
|---|---|---|---|
| C-1 | Build | `dotnet build src/Cascade.Example.sln --configuration Release` | S-3 |
| C-2 | Tests | `dotnet test src/Cascade.Example.sln --configuration Release --no-build` | S-3 |
| C-3 | Cascade package inventory | `rg 'CascadeEsdm\\.' src tests --glob '*.csproj'` manually inspected for unintended mixed versions | S-3 when Cascade package references change |

## 4. Exploration policy [extend]

- **Alternatives required:** ≥2 candidate approaches for any change above low risk, including the do-nothing baseline where sensible.
- **Comparison criteria:** fidelity to upstream Cascade docs, blast radius on the sample application, reversibility, test coverage cost.
- **Decision rule:** prefer the smallest change that satisfies the acceptance properties; record the rejected alternatives and why in the Continuity Pack.

## 5. Decomposition and ownership protocol [extend]

- **How work is split:** single-agent missions by default; split only at API/domain/test-project boundaries.
- **Ownership boundaries:** `src/` production sample code vs `tests/` test code; upstream Cascade framework changes belong in `tsgenge/cascade`, not this repo.
- **Interface expectations:** HTTP API, command/event contracts, and composition behavior changes must be deliberate and listed in the Merge-Readiness Pack.
- **Handoff rules:** Continuity Pack required at every handoff and reset point.

## 6. Escalation triggers [core]

| ID | Condition | Target role | Risk tier | Urgency |
|---|---|---|---|---|
| T-1 | Persisted or wire format change, including event contract serialization or storage schema shape | repo owner | high | blocking |
| T-2 | Cascade documentation and package behavior conflict, or the correct adaptation cannot be determined from upstream docs | repo owner | medium | blocking |
| T-3 | New external NuGet dependency or new external service/credential requirement | repo owner | high | blocking |
| T-4 | Divergence from the conceptual plan that changes scope, touch set, or acceptance properties | repo owner | per brief risk tier | blocking |
| T-5 | Security-relevant change, including authentication, claims, tenant handling, or secrets handling | repo owner | high | blocking |
| T-6 | HTTP API route, request shape, response shape, domain command contract, or domain event contract change beyond what the brief approves | repo owner | high | blocking |

Routing metadata required on every Consultation Request Pack: `id`, `owner`, `target_role`, `risk_tier`, `urgency`, `status`, `trigger`, `mission`.

## 7. Required outputs [core]

| Output | When | Required fields |
|---|---|---|
| Continuity Pack | Every reset point | all [core] |
| Consultation Request Pack | On any T-n | all |
| Merge-Readiness Pack | S-4 | [core] + executed plan and divergence map (§9) |
| Resolution Record | Each consult and merge decision | all [core] |

## 8. Layered readiness and integration scheduling [core]

Before review and at acceptance, apply the delivery gates in `ase-merge-readiness`. Each level requires the previous level. Use `incomplete` below code-complete. An active RR may defer a partial or unverified AC only when the RR explicitly says so.

| Level | `readiness` token | Definition (testable) |
|---|---|---|
| Code complete | `code-complete` | Implementation and required tests exist for the agreed scope; C-1 and C-2 pass locally. |
| Merge-ready | `merge-ready` | Applicable checks pass, ACs pass or have permitted deferrals, divergences approved, queues empty, docs currency per MP-cascade-example-core R-6 verified. |
| Integration-ready | `integration-ready` | The merged result still passes C-1 and C-2. |
| Right time to land | `right-time-to-land` | No open CRPs and no unresolved package-version or upstream-docs ambiguity. |

- **Sequencing / timing rules:** package-consuming projects must restore against the target Cascade package versions before code adaptation is judged; upstream Cascade framework fixes are not made in this repo.

## 9. Plan ledger and divergence rules [extend]

- The executed plan and divergence map are captured in the Merge-Readiness Pack.
- **Divergences requiring approval:** any change to scope, touched boundaries, HTTP/domain contracts, persisted formats, or public sample behavior.

## 10. Commands and triggers [extend]

| Name | Kind | Fires when | Does | Accessible to | Wired in |
|---|---|---|---|---|---|
| dotnet-build | deterministic | manual / mission verification | Restores and builds the solution | both | manual |
| dotnet-test | deterministic | manual / mission verification | Runs unit and integration tests | both | manual |

## 11. Traceability and explainability [extend]

- **What is logged when a gate or trigger runs:** check commands and outcomes recorded in the Continuity Pack; consult triggers recorded in CRPs.
- **Where logs and traces live:** local terminal output referenced from packs; PR checks if CI is later added.
- **How packs link to them:** Continuity Pack cites command + outcome; Merge-Readiness Pack cites evidence and PR links.
- **Agent-authored GitHub comments:** when using the GitHub CLI or API to write or reply to PR comments, prefix the comment body with `**devin**` so agent output is visually distinct from the repo owner's own comments.

## Changelog

| Version | Date | Change | Source | Approved by |
|---|---|---|---|---|
| 1 | 2026-12-25 | Initial draft for ASE adoption | MB-0001 drafting | pending |
