![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Singularity Laboratories

**From the subatomic to the astronomical. From a single experiment to a living research institution.**

Singularity Laboratories is the Workshop domain for portable laboratories, experiments, instruments, scientific workflows, education, and research. A laboratory can be hosted in a classroom, research workspace, Singularity City campus, remote field station, starship, or game.

## Enter the experience

- [From the Unknown to Evidence — cinematic opening](opening.html): the silent, source-pinned seven-beat browser preview.
- [First-person laboratory orientation](first-person.html): explore the three implemented stations and their evidence boundaries.
- [Measured wave basin](wave-basin.html): inspect a Physics-CI-generated 12 × 8 shallow-water run, its final depth field, five recorded volume checkpoints, source revision, and conservation ledger. This is a source-backed 2D evidence inspector, not a 3D ocean or vessel simulation.
- [The Shrink-Ray Incident](shrink-ray.html): a fictional, reproducible three-outcome experiment with exact one-third theoretical probabilities, seeded batches, and explicit evidence boundaries. The Laboratories C# domain model is in `src/SingularityLaboratories/Experiments/ShrinkRayExperiment.cs`; deterministic contract tests are in `tests/SingularityLaboratories.Tests/ShrinkRayExperimentTests.cs`. The browser page is a teaching presentation, not the authoritative model or a physical experiment. The planned ant-scale laboratory and animal-specific city-rampage worlds are specified in the [cross-repository world integration contract](shrink-ray-world-integration.md); they are not yet playable implementations.
- [Cinematic production brief](cinematic-opening.md): narrative ownership, creator-media requirements, and the Renderer/Visualize/host proof ladder.
- [Campaign execution comparison and evidence bundles](campaign-execution-comparison.md): compare repeated executions of one immutable campaign version, then package multiple complete executions with a hashed manifest, per-execution integrity digests, and reproducible pairwise comparisons. The guide states the limits of opaque scientific result formats and the distinction between integrity and authenticity.
- [Manifest-loaded five-host convergence](five-host-convergence.md): define how Laboratories participates in the canonical Experiences → MicroBundleRepository → FSM_COS → FSM_Execution pipeline across AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp without duplicating scientific ownership. The catalog adapter now implements `IPortableMicroBundle` and has content-pinned portable composition and digest-rejection tests.


![Flagship Laboratory Facilities](books/covers/flagship-laboratory-facilities.svg)

## Explore the sourcebooks

- [LOD 1 — Laboratory domain](../README.md): experiments, apparatus, instruments, measurement, research, education, and provenance.
- [LOD 1 — Scientific Inquiry](books/scientific-inquiry.md): scientific method, global history of science, research-method diversity, evidence, uncertainty, and reproducibility.
- [LOD 2 — Laboratory NPCs](books/laboratory-npcs.md): staff, learners, guests, positions, qualifications, shifts, and governance.
- [LOD 3 — Flagship Laboratory Facilities](books/flagship-laboratory-facilities.md): Frankenstein's fictional laboratory, public-history Area 51, CERN's Large Hadron Collider, NASA JPL, EMBL, Los Alamos, and original future institutions.
- [Complete sourcebook catalogue](books/README.md).

## Scientific inquiry

The scientific method is not a universal five-step recipe. Different fields use experiments, observation, fieldwork, mathematical proof, computational models, historical inference, interviews, and evidence synthesis. They share commitments to transparent methods, evidence, criticism, uncertainty, and correction.

Start with the [Scientific Inquiry sourcebook](books/scientific-inquiry.md), then explore the [global history](history-of-science.md), [research methods atlas](research-methods-atlas.md), and [reproducibility guide](reproducibility-and-open-science.md). The flagship playable campaign specimen is [NIGHT SIGNAL — Containment Breach](specimens/night-signal-containment-campaign.md), an original outbreak-survival scenario with a fixed player role, evidence-gated safe escape, death ending, and explicit fictional safety boundary. Concrete method specimens now include [field observation](specimens/field-observation-watershed.md), [historical/archival inquiry](specimens/historical-archival-inquiry.md), and [computational study](specimens/computational-study.md). Every experiment also has a [Physics settings dashboard contract](experiment-physics-settings-dashboard.md) that separates declared Physics consumption from host-observed MicroBundle execution, plus [distinct provider specimens](experiment-provider-specimens.md) demonstrating the electrical/thermal model and a proposed gesture-driven security experiment.

## Virtual laboratory service

**Break it in concept before you try it in reality.** The long-term service lets a scientist reserve a virtual workspace, prepare a versioned experiment, challenge it with deliberate scenarios, inspect uncertainty and limitations, and export a reproducible evidence package before deciding whether a physical test is justified.

Read the [Virtual Laboratory Service domain specification](virtual-laboratory-service.md) for the customer journey, experiment campaigns, scenario design, fidelity disclosures, reservation boundaries, and acceptance gates. This describes the intended service; hosted rental, billing, physical instrument control, and research-grade validation are not yet claimed as implemented.

## What makes the experience different?

A facility is not merely a collection of rooms. It is an institution with a mission, people, programs, instruments, infrastructure, maintenance, safety and security governance, evidence, archives, and an operational rhythm. Every profile distinguishes documented fact, reconstruction, fiction, and speculation.

## Ownership boundaries

- [Singularity City](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity) owns the general people, resident, visitor, and NPC identity model and the civic/spatial host.
- Singularity Laboratories owns portable laboratory and experiment semantics, facility composition, and laboratory-specific staffing and governance.
- Physics owns scientific models and numerical methods.
- FSM_Execution owns workflow lifecycle and execution.
- Trusted hosts own authentication, authorization, and enforcement.
- Renderer / Visualize own presentation.

**Implementation status:** These sourcebooks are design and research artifacts. They do not claim that the featured real facilities have been reconstructed or that all described runtime capabilities are implemented.


For current implementation status and outstanding work, see the [repository work queue](../TODO.md) and [long-range roadmap](../ROADMAP.md).
