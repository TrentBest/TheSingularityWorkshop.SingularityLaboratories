# Repository Work Queue

**Canonical task ledger:** this file is the single repository-level view of implementation status. The phase roadmap remains the long-range product direction; GitHub Issues hold detailed acceptance criteria and cross-repository coordination.

**Active branch:** `development`  
**Release-aligned branch:** `master`  
**Last status review:** 2026-12-07 (UTC)

## Status vocabulary

- **Implemented** — code or documentation exists in the repository. This does not imply CI verification, production integration, deployment, or release.
- **Verified** — the stated acceptance evidence has passed in a named CI run or repeatable test.
- **In progress** — implementation has started, but acceptance is incomplete.
- **Planned** — no complete implementation exists yet.
- **Blocked** — progress depends on an external host, decision, permission, or missing capability. State the blocker explicitly.

Keep these states separate. A feature may be implemented but unverified. Never check off a task merely because a contract or mock exists when its acceptance criteria require a live host integration.

## Current implementation

### Domain, experiments, and execution

- [x] Versioned laboratory, facility, instrument, apparatus, measurement-channel, experiment, and configuration contracts.
- [x] Physics adapter boundary and an end-to-end electrical-to-thermal experiment through FSM_Execution.
- [x] Laboratory catalog MicroBundle and FSM_COS composition integration.
- [x] Experiment execution records, atomic filesystem run persistence, result catalog, and version-locked replay.
- [x] Scientific experiment campaigns: immutable version-bound definitions, baseline/scenario execution, failure/cancellation/not-run outcomes, workflow handler, and atomic campaign-envelope persistence.
- [x] Model resource profiles and pre-run budget admission. Estimates are advisory; this is not runtime metering or process isolation.
- [x] Safety metadata, version-bound validation assessments, execution admission policy, and structured denial reasons.
- [x] Authoring templates, schema validation, comparison, compatibility assessment, and integrity-checked export/import.
- [x] Host-neutral experiment settings dashboard contract. Runtime observations require a concrete RunId and remain separate from declared dependencies.
- [x] Typed NIGHT SIGNAL narrative definition and immutable state machine, including fixed opening, source-backed evidence, current-evidence gate, route/evidence consistency, terminal outcomes, and append-only event history.
- [x] Durable NIGHT SIGNAL attempt persistence: atomic filesystem store, exact definition/evidence/event round-trip, duplicate-ID protection, identity checks, and validated terminal restoration. The NUnit persistence tests passed in .NET workflow run #388.
- [x] NIGHT SIGNAL FSM_Execution adapter: timestamped evidence/death/escape commands, JSON-safe attempt output, persisted terminal state, and active-snapshot preservation on cancellation. Workflow integration tests and all adapter builds passed in .NET workflow run #404.
- [x] NIGHT SIGNAL facility room/apparatus/instrument/channel binding: all six stable narrative location IDs map to unique version-bound `LaboratoryRoom` IDs; apparatus, fictional state instruments, and on-demand state channels are validated against their parent identities. Campaign/facility identity, room existence, equipment ownership, and fixed-start consistency are tested (full .NET workflow run #433).
- [x] NIGHT SIGNAL staff-role binding: the fixed campaign player role maps to a host-supplied `LaboratoryStaffAssignment`; exact laboratory identity, required role, and active interval are validated at a host-supplied UTC instant. This is responsibility metadata, not authentication or authorization (full .NET workflow run #443).
- [x] NIGHT SIGNAL facility status projection: requires one host-authored observation per mapped room and preserves opaque status code, source, UTC observation time, and explicit current/stale flag. Rejects unknown, duplicate, missing, and future-dated rooms without inferring freshness or safety (full .NET workflow run #451).
- [x] Browser-only NIGHT SIGNAL playable specimen and local event export. This is a prototype, not a runtime-backed execution.

### Documentation and experience

- [x] Core Laboratory Manual and Technical Companion.
- [x] Author the Laboratories-specific cinematic opening brief, including story beats, visitor handoff, CreatorNetwork media requirements, ownership boundaries, and a measured Visualize/Renderer GPU proof ladder. This is an authored plan, not a rendered cinematic or GPU implementation: [Cinematic Opening](docs/cinematic-opening.md).
- [x] Update the cinematic brief's GPU evidence boundary after Visualize's indexed-instanced Vulkan pixel proof: the current verified path is Mesa lavapipe software Vulkan, not physical-GPU, hardware-benchmark, cinematic-quality, or host-presentation evidence. Record MyVR's host-owned Vulkan boundary separately.
- [x] Three declared SURPS-oriented sourcebooks with book metadata, reading paths, cover art, and living diagrams.
- [x] Pages source with capability atlas, campaign-draft workbench, fictional campus explorer, and NIGHT SIGNAL browser prototype.
- [x] Upgrade the capability atlas into an accessible client-side explorer with full-text search, implementation-status filters, live result counts, empty-state feedback, keyboard focus treatment, and reduced-motion support. This filters authored repository descriptions only; it does not imply live host telemetry.
- [x] Add a guided research mission navigator with four authored journeys (learn, design, investigate, audit), contextual three-step routes, and direct links into the campus, workbench, NIGHT SIGNAL, evidence board, and supporting source material. Routes are client-side navigation guidance, not workflow dispatch.
- [x] Expand the campus explorer into a facility-interior directory: eight destinations now expose authored spaces, instrument concepts, research programs, and staff responsibilities, with category filters and empty states. All records are explicitly illustrative; no live inventory, telemetry, calibration, staffing, or permissions are claimed.
- [x] Add a campaign-draft preflight panel covering required identity/question fields, specimen/factor selection, finite baseline/scenario values, units, scenario coverage, and distinct labels. This is browser-side draft hygiene only, not domain-schema validation or execution admission.
- [x] Documentation validator for sourcebook structure, local links, HTML anchors, diagrams, SVG accessibility metadata, canonical work-queue sections, and README/docs-index work-queue links.
- [x] GitHub Actions workflows for .NET validation, documentation validation, and Pages deployment source.
- [x] Pages build pipeline assembles the complete `docs/` experience into `_site`, adds `.nojekyll`, and validates the root entry point, local files/fragments, and SVG well-formedness before artifact upload. Build and validation passed in Pages workflow runs [#116](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45333577162), [#118](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45333932466), [#119](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45337894938) and [#120](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45338283313), including the guided-mission, facility-interior, and campaign-preflight updates. The deploy job still fails; its logs are unavailable, so the precise host-side failure is not confirmed.
- [ ] First live Pages deployment — the validated artifact is ready, but the deploy job has not succeeded. Confirm repository Pages is enabled with GitHub Actions as its source, then rerun/verify deployment.

## Active work — next in execution order

1. **Deterministic laboratory scene → Visualize Vulkan proof — in progress.** [Laboratories #10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10) is coordinated with [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) and [StoryBuilder #32](https://github.com/TrentBest/StoryBuilder/issues/32), which now owns the cross-repository canonical authored scene/beat contract. Visualize's public scene/frame/resource resolver, workload encoder, and offscreen Vulkan render entry point are already present; the missing implementation is the cross-repository scientific fixture and semantic-ID-to-draw mapping. A shared [versioned scientific specimen](samples/ScientificSceneSpecimen/README.md) and manifest now declare the illustrative calorimetry facility, instrument/channel graph, Physics-backed educational model configuration/expected output, and stable semantic scene IDs. A new NUnit test reconstructs the real facility contracts and invokes the Physics adapter. The first CI attempt found a test-source syntax error (not a domain/API failure); corrected in commit `006ae75bf2afcdd1b0e5a8964e7f7b3eab917a59`. Full .NET validation then passed in [run #514](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/47726874698), including the new facility/Physics specimen test and all adapter builds. Visualize now consumes the manifest rather than duplicating its scientific values, maps three stable semantic IDs through the public scene/frame/resource path, and asserts the corresponding indexed-instanced, compute-to-render, and depth-order pixels. The Vulkan job passed in [Visualize run #1818](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47727240226), job `146328220089`; the other Visualize jobs were still running at last check. Keep StoryBuilder's canonical beat contract in [StoryBuilder #32](https://github.com/TrentBest/StoryBuilder/issues/32); no graphics API leakage into Laboratories domain.
2. **NIGHT SIGNAL live host-feed integration — in progress.** The host-neutral facility status projection is implemented and CI verified. Connect ServerApp/host observations to it with reliable source and timestamp provenance; status semantics, authentication, authorization, and geometry remain host-owned.
3. **Host dashboard observation projection — [Issue #5](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/5).** Project trustworthy host observations into the existing dashboard and separate timeline. ServerApp has an optional RunId/RuntimeId-correlated observer seam in PR #22; its CI was reported passing by the host repository. Loaded membership is not provider invocation. Per-provider dispatch instrumentation remains a separate evidence gate. Keep the Laboratories core free of ServerApp dependencies.
4. **SURPS living-book adoption — [Issue #6](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/6).** Finish the dual-adapter authoring standard, authoritative domain ownership/provenance, worked mechanics, meaningful living illustrations, and independent SURPS review. Current books are authored and structured; do not call the repository enrolled or independently approved.
5. **Pages activation.** The build/validation pipeline is implemented on `development`; verify its CI run, then enable GitHub Pages with GitHub Actions as source and verify a successful deployment. Do not change repository Pages settings without explicit owner authorization.
6. **Narrative workflow cancellation test — investigate.** `Workflow_CancellationPersistsTheLastCompleteActiveAttempt` failed in .NET runs [#476](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45337939373) and [#478](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45338283280) because the workflow completed before cancellation was observed; adjacent run [#477](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/45338196870) passed. Determine whether this is test timing or a cancellation lifecycle defect before changing the assertion or implementation.

## Planned platform work

### Runtime, governance, and reliability

- [ ] Runtime resource metering/enforcement, measured resource history, cancellation integration, and evidence-based model estimates.
- [ ] Durable staff assignment storage, change history, revocation, and separation-of-duty policy.
- [ ] Fine-grained authorization scopes for laboratories, facilities, apparatus, experiments, datasets, runs, and publications.
- [ ] Demonstrate the same laboratory through multiple hosts without changing scientific identity.
- [ ] Cross-store transaction/recovery policy for campaign envelopes and individual run records.
- [ ] Host-backed tenant isolation, protected audit, retention/deletion, sandboxing, and incident response.

### Education and research

- [ ] Guided lessons, instructor-authored sequences, learner workspaces, assignments, and accessible progression.
- [ ] Research workspaces, hypothesis/variant studies, batch execution, checkpointing, and long-running jobs.
- [ ] Dataset lineage, comparison, annotation, collaboration, reproducible exports, and expert review/publication.

### Hosts and experiences

- [ ] Minimal game-host adapter for facilities, apparatus interactions, experiment events, and discoverable research records.
- [ ] Workshop and Singularity City host integrations, preserving the portable laboratory identity.
- [ ] Customer-facing capability catalog with model fidelity, validation evidence, assumptions, limits, dependencies, and resource estimates.
- [ ] Reservation lifecycle, tenant workspaces, quotas, metering, billing reconciliation, and virtual-to-physical handoff governance.
- [ ] Connect the browser campaign prototype to a trusted host only after the C# persistence and workflow boundaries are complete.

## Cross-repository coordination

- **ServerApp:** optional observation seam is implemented in PR #22 according to the ServerApp CI report. Follow up on per-provider invocation evidence before projecting providers as Executing/Completed.
- **SURPS:** canonical living-book and adapter standards are upstream. This repository's participation manifest currently reports `integrated-not-enrolled`; independent review remains pending.
- **Physics:** owns physical models, equations, numerical methods, and model-specific scientific validity.
- **FSM_COS:** owns composition and authoritative loaded-bundle membership.
- **FSM_Execution:** owns workflow lifecycle, cancellation, and workflow run identity.
- **Hosts:** own identity, authorization, tenancy, enforcement, runtime observations, and provider invocation evidence.

## Verification and release gates

**Latest observed CI snapshot (2026-12-07 UTC):**

- **.NET:** full workflow passed on the scientific-specimen test in [run #514](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/47726874698), commit `06e7a47ce1b16328bb416701a5449ebe835dc213`; this includes repository-source restore/build, all laboratory domain/adapter tests, and persistence, FSM_Execution, Physics, and MicroBundle adapter builds. The earlier #510/#512 attempts exposed and then repeated a test-source syntax error; the correction is included in #514. The run checked out the repository-source dependencies, restored and built FSM_COS against those sources, ran the laboratory domain/adapter tests, and built persistence, FSM_Execution, Physics, and MicroBundle adapters.
- **Documentation/SURPS:** passed — [run #112](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/47726874757), validating sourcebook declarations, links, and the Pages entry point.
- **Pages:** build and site validation passed again — [run #131](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/47727460289). The publish-through-CiAi job was skipped; no deployment occurred. The repository Pages setting still requires owner enablement and a successful explicitly authorized deployment.
- **Visualize cross-repository scene path:** public scene/frame/resource/workload proof passed in [run #47700376819](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47700376819). The Laboratories-backed software-Vulkan job passed in [run #1818](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47727240226), job `146328220089`, including three semantic entities, indexed-instanced pixels, compute-to-render, and depth-order-independent pixels. All four Visualize jobs passed in #1818 (Vulkan specimen, Drone construction frame, GUI.SVG package, main build/test). This remains software Vulkan only—not physical-GPU or host-presentation proof.
- **Scientific specimen contract:** added in commit `e8a7d457cdf3d3183a849c2e70bab02f7eedb633`; documentation in `cae5ea3d3a47d6a980f97980466dff3d9a13aa21`; NUnit integration test in `7725d8b90303adacb433dd6d7277b96355531d12`; fixture copy wired into test output in `b95a8a1eb519d9eca6526f8c20560cf343649012`. Full .NET validation is queued as run #510.
- **Branches:** Laboratories remains exactly `development` and `master`. Cross-repository branch audit: Visualize `architecture/visualize-microbundle-delivery` is 13 commits ahead / 430 behind and contains unique MicroBundle/Renderer integration work; Visualize `experience/visualize-cinematic-arrival` is 7 ahead / 77 behind and contains unique cinematic Pages assets/workflow; StoryBuilder `feature/surps-storybuilder-pages` is 16 ahead / 332 behind and contains the authoring-journey site, destination registry, narrative charter, and gated Pages workflow. These are diverged, not safe wholesale merge candidates. Reconcile useful content through [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) and [StoryBuilder #33](https://github.com/TrentBest/StoryBuilder/issues/33) before recommending owner-side deletion. No branches were deleted.

- [x] .NET tests and all adapter builds passed in run #503.
- [x] Documentation/SURPS validation passed in run #108.
- [x] Pages artifact assembly and validation passed in run #128.
- [ ] Pages deployment verified after Pages is enabled and deployment is explicitly authorized.
- [x] Exactly two active branches remain: `development` and `master` (last checked 2026-12-06 UTC).
- [x] No promotion to `master`, NuGet publication, or release action performed in this workstream.

## Maintenance rule

When implementation changes, update this file, the relevant phase roadmap, and the feature's technical documentation in the same workstream. Record the evidence (test name, CI run, or host integration) that justifies each status change. If a task becomes blocked, state the external dependency instead of leaving an ambiguous unchecked box.

## Cross-repository host integration

- [ ] **WebPage host integration — planned.** Coordinate with [issue #7](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/7) and the [WebPage ecosystem showcase plan](https://github.com/TrentBest/WebPage/issues/137). Inventory WebPage laboratory models, facility/entrance interactions, campaign prototypes, and documentation; preserve their behavior with tests; migrate portable scientific semantics here; expose the laboratory through the existing MicroBundle/FSM_COS boundary; and make WebPage consume the canonical contracts.
- [ ] **Second-host identity proof — planned.** Demonstrate the same laboratory and experiment identities in both the standalone laboratory host and WebPage without changing scientific definitions, model versions, run provenance, or result identity.
- [ ] **City facility handoff — planned.** Define the cross-domain reference from a City-owned place/anchor to a Laboratory-owned facility/entry point. City owns geography and resident identity; this repository owns laboratory/facility/experiment semantics; WebPage owns browser navigation and host adapters. Do not conflate LaboratoryStaffAssignment principal references with City Digiten IDs or host authorization.

