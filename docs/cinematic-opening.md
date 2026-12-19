# Cinematic Opening — Singularity Laboratories

**Status:** authored direction plus a procedural 2D browser preview at [opening.html](opening.html); not yet a production 3D cinematic or CreatorNetwork media integration. A Laboratories-backed direct Visualize software-Vulkan specimen/pixel proof exists, but it is not yet a Renderer-selected frame, physical-GPU, benchmark, or host-presentation evidence. The Visualize-owned Renderer adapter now preserves entity-part identity and retained-image provenance; its CI validation is pending. The Laboratories-driven observer-selected frame and Vulkan readback remain tracked in [issue #12](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12).

## The experience we are making

The opening is a short, cinematic invitation into scientific discovery. It should communicate the purpose of Singularity Laboratories before the visitor is asked to navigate a catalog or read documentation.

**Core thought:** the unknown becomes investigable when curiosity is joined to method, measurement, evidence, and reproducibility.

The opening must feel like entering a living research institution—not watching a product advertisement. Its final image should resolve into an explorable laboratory environment, with the visitor in control.

## First cut: “From the Unknown to Evidence”

Target duration: 55–75 seconds, with a persistent, accessible Skip control. The sequence is a proposed editorial target, not a claim that the assets or runtime already exist.

| Beat | Picture and movement | Sound direction | Meaning |
|---|---|---|---|
| 01 · The unknown | Begin in near-black. A sparse field of distant points slowly reveals scale; camera moves through cosmic structure toward a single luminous phenomenon. | A restrained low-frequency bed; delicate spatial details emerge rather than a conventional trailer hit. | Discovery starts with something not yet understood. |
| 02 · A question | The phenomenon resolves into a question represented visually: a pattern, anomaly, or changing signal. The camera follows it inward. | A small tonal motif appears; a subtle pulse establishes a sense of inquiry. | Observation becomes a question worth testing. |
| 03 · Build the experiment | Transition through a continuous visual match into a laboratory apparatus. Components assemble with purposeful motion; materials, fields, and instruments become legible. | Mechanical textures and precise instrument sounds, designed as musical rhythm rather than random noise. | Experiments are designed, configured, and bounded. |
| 04 · Measure | Show a phenomenon evolving; instruments sample it and produce channels, traces, and measurements. Camera moves between the physical scene and its abstract data. | The score gains harmonic structure; measurement sounds are sparse, meaningful cues. | Instruments turn events into observations with units and limits. |
| 05 · Challenge the result | A scenario branches; competing outcomes appear. One result is questioned, assumptions are exposed, and provenance follows the surviving evidence. | A moment of tension, then a clear resolving motif—not a triumphal claim of certainty. | Results need context, uncertainty, and traceable history. |
| 06 · The institution | Pull back to reveal connected workspaces and disciplines. The scene communicates that the same portable laboratory can be hosted in different worlds. | Motif broadens into the main theme. | Laboratories are portable capabilities, not merely buildings. |
| 07 · Invitation | Camera settles at an entrance or orientation point. The title resolves: **Singularity Laboratories — Explore. Experiment. Understand.** | Theme resolves and leaves room for the visitor's first action. | The visitor is now the investigator. |

The sequence may use scientific imagery, but any displayed values, labels, or outcomes must either be sourced from real repository data or clearly marked as illustrative. A cinematic visual is not a scientific validation claim.

## Procedural Pages preview

The first browser portrayal is now available at [opening.html](opening.html), linked as the primary entry from the Pages homepage. It reads the exact StoryBuilder proposal snapshot shipped alongside the site, verifies its SHA-256 digest in the browser, and drives the seven authored beats in their 65-second editorial order. Captions and accessibility descriptions come from the manifest; the page provides a transcript, explicit Begin/Skip/Replay/Enter controls, keyboard navigation, and a reduced-motion manual progression path. It is silent by design while creator-approved media and rights remain unavailable.

The scene is composed from procedural Canvas 2D shapes and animation. It is an authored browser portrayal—not a Renderer frame, Visualize execution, 3D host scene, physical-GPU output, or scientific observation. The manifest's scene status remains `readyForReview` and all beats remain `proposed`. The Pages build copies the pinned manifest and consumer map into the published artifact, and the validator checks the exact digest, revision identity, beat order, and mapping coverage before upload.


## Visitor handoff

After the opening, the visitor should enter the experience rather than land on a conventional scrolling marketing page.

- Offer **Enter** and **Skip**; allow replay from an obvious control.
- Respect reduced-motion preferences and provide a static/low-motion route.
- Do not autoplay audio before user interaction. Provide a clear mute/volume control once the visitor opts in.
- Preserve keyboard access, visible focus, captions or a text transcript for meaningful narration, and a non-audio route through the same information.
- The first interactive destination should be a compact laboratory orientation space. From there, visitors can choose a research mission and move into the campus, capability atlas, NIGHT SIGNAL, or campaign workbench.
- The first-person route now has a standalone browser prototype at [`first-person.html`](first-person.html). It demonstrates WASD movement/strafe, arrow turning, optional pointer-lock mouse look, keyboard/touch interaction, a diegetic objective/HUD, a small facility map, and three research stations. It is an authored 2.5D raycast simulation, not a host-rendered 3D scene or runtime-backed experiment. A future host may offer this FPS route or click-to-move avatar navigation without hard-coding either control scheme into the scientific domain.

## Semantic input integration

The first-person visitor now routes keyboard movement, pointer/arrow/touch look, and station inspection through a browser-local semantic interaction adapter. Keyboard and touch movement converge on `workshop.navigation.move`; look remains `workshop.navigation.look`; inspection remains the separately host-gated `workshop.navigation.inspect`. Source observations, expressions, correlation context, and the consumer-owned `fsm-userio.first-person-navigation.v1` payload follow the mapping exercised by FSM_UserIO's compile-verified .NET 10 first-person host sample.

This browser adapter is a teaching model, not a loaded .NET assembly, trusted server, or authorization boundary. Held movement is released on blur, visibility loss, and touch cancellation/release. See the [first-person semantic input integration contract](first-person-userio-integration.md) for ownership, lifecycle, evidence, and the future trusted-host/custom-stack gates.

## First-person orientation prototype

The first interactive vertical slice is available at [`docs/first-person.html`](first-person.html). Visitors enter an illustrative facility, navigate its corridors, and activate three stations: experiment design, instrument/measurement semantics, and evidence/reproducibility. Each station explains a real Laboratories capability and states its evidence boundary. The browser scene uses a small deterministic raycaster and local authored geometry; it does not dispatch a C# workflow, invoke Physics, read live facility status, or claim actual instrument telemetry. Keyboard operation is primary, mouse look is optional, touch controls are available, and the visitor can return to the conventional capability explorer at any time.

This is the first-person interaction prototype—not the final cinematic. Its next quality gates are automated browser tests, stronger authored environment art, a canonical StoryBuilder beat/scene binding, approved CreatorNetwork media, and eventual Visualize/Renderer and trusted-host presentation. Keep the current fallback lightweight and functional while those integrations mature.

## Ownership and cross-repository pipeline

| Concern | Owner | Contract at this boundary |
|---|---|---|
| Story premise, narration, beat order, timing, scene intent, localization, and revisions | StoryBuilder | Supplies the canonical authored sequence and provenance. The opening must remain editable as a story, not be buried in page code. |
| Creator-approved music, score stems, sound effects, voice, and alternate representations | CreatorNetwork and the relevant creator | Supplies references to approved, versioned media plus attribution, rights, intended-use, and provenance declarations. A reference is not proof that media bytes are reachable or that a license permits every use. |
| Laboratory facts, experiment identity, instrument semantics, measurements, result lineage, and evidence limits | Singularity Laboratories | Supplies factual subject matter and exact source identities. It does not own the cinematic narrative or media rights. |
| Observer-relative detail, representation selection, and render work description | Renderer | Decides what representation and work are justified for the observer. It should not become the owner of story meaning. |
| Scene presentation, visual resources, frame execution, backend integration, diagnostics | Visualize | Turns scene/presentation inputs into visible output. It should not invent laboratory facts or silently claim GPU execution when using a CPU/SVG path. |
| Window, input, audio-device permissions, and final host experience | AnyApp / host | Owns platform lifecycle, input and audio permissions, and the final user-facing experience. |

StoryBuilder's future coordination should bind the authored beats to stable scene and media references. Laboratories should not independently invent a competing story format. CreatorNetwork remains a publication/portability boundary; it is not the audio editor, capture engine, transcoder, or player.

### StoryBuilder authored-scene/beat consumer contract (pinned and consumed)

StoryBuilder authored the Laboratories-specific seven-beat proposal **From the Unknown to Evidence** using the read-only, versioned `storybuilder.authored-scene-beat.v1` contract. The normative [contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md) and [JSON Schema](https://github.com/TrentBest/StoryBuilder/blob/development/contracts/authored-scene-beat.v1.schema.json) define stable scene/revision identity, authored beat identity/order/intent, optional duration, text alternatives, canonical event references, and exact visual-asset revision references with rights provenance. StoryBuilder owns the narrative; Laboratories consumes it without introducing a local story schema.

The exact proposal snapshot is retained at [`samples/StoryBuilderOpening/storybuilder-authored-scene-beat.v1.json`](../samples/StoryBuilderOpening/storybuilder-authored-scene-beat.v1.json), scene revision `10000000-0000-4000-8000-000000000003`, revision 1. Its SHA-256 is `6838c7b9d2cde8232d468be94aca5e50dff50b4a609ccac97d1db96026478285`; its seven beats total 65 seconds. Scene status is `readyForReview` and every beat remains `proposed`, not accepted canon. The manifest contains no canonical event IDs, scientific measurements/results, or media references. The exact bytes are pinned by a deterministic NUnit consumer test.

The consumer map is retained at [`laboratories-opening-consumer-map.v1.json`](../samples/StoryBuilderOpening/laboratories-opening-consumer-map.v1.json). It maps the seven canonical beat IDs to local portrayal targets without duplicating StoryBuilder's scene/beat model. The current first-person orientation implements beats 3–5 as experiment-design, measurement, and evidence stations; beat 7 maps to the existing entry point. Beats 1–2 (cinematic unknown/question) and beat 6 (institution reveal) remain explicitly planned, not rendered. The mapping test verifies exact scene/revision identity, all seven ordered beat IDs, target uniqueness, and implemented/planned status.

The consumer retains the exact manifest bytes and digest because StoryBuilder's mutable workspace retains only the current scene body. Rights fields remain author-declared provenance, not legal determinations or automatic playback/derivative permissions. Laboratories continues to own scientific methods, model values, measurements, results, and their provenance. All phenomenon/apparatus/data imagery in the proposal remains illustrative until bound to source-backed Laboratory records and approved assets.

## Scientific specimen source for the first scene

The first source-backed scene specimen is maintained in [`samples/ScientificSceneSpecimen/`](../samples/ScientificSceneSpecimen/README.md). Its versioned manifest links the educational electrical-to-lumped-thermal experiment to an illustrative facility, apparatus, instruments, measurement channels, expected model observation, and stable semantic scene identities. The fixture test constructs the real Laboratories facility contracts and calls the Physics adapter; it does not invent a second equation implementation.

The expected values are deterministic **educational model output**, not physical measurements or calibrated instrument telemetry. The facility and equipment are illustrative. The scene may surround them with cinematic architecture, apparatus geometry, light, atmosphere, and camera motion, but must preserve source identities, model version, assumptions, limitations, and evidence class. Visualize consumes three semantic IDs from the shared manifest through its public scene/frame/resource path and passes indexed-instanced, compute-to-render, and order-independent depth pixel assertions on Mesa lavapipe software Vulkan. The exact-head Visualize workflow [Build and test #1864](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47932446102) passed all four jobs. Its Vulkan job validated the semantic-to-scene-object-to-resolved-draw manifest, resource/instance mapping, workload invariants, PNG signatures and hashes, and raw RGBA lengths/hashes before uploading the artifact laboratory-scene-pixel-proof (ID 16109343522). The retained bundle was downloaded and inspected; it contains the manifest, three raw RGBA readbacks, and three PNG images whose SHA-256 values match the manifest. The manifest explicitly records SOFTWARE_VULKAN_ONLY and the three Laboratories semantic identities. Companion evidence includes Renderer tri-view identity/order and CPU/SVG outputs, perspective-projected 3D mesh, deterministic environment/MyCity scenes, city material skins, tactical-map authoring, crowd instances, Drone construction frame, and GUI.SVG package consumption. This remains software-Vulkan proof, not a physical-GPU benchmark, live Renderer-driven Vulkan scene, or host-presented cinematic. The implementation is coordinated through [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) and [Laboratories #10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10).

## Media requirements for CreatorNetwork

For the first cut, request a coherent, original score package rather than unrelated stock clips:

- Main theme, 55–75 second edit, with clean intro and outro.
- Stems or separated layers for low-frequency bed, harmonic motif, rhythmic/mechanical layer, and climax/resolution, where the creator can provide them.
- Short transition and impact cues that can be mixed without forcing every visitor to hear the full score.
- A small designed SFX library: ambient lab room tone, instrument activation, controlled mechanical movement, measurement cues, data/field transitions, and restrained cinematic transitions.
- Optional narration and a caption/transcript source, with voice and language variants represented explicitly.
- Loopable ambient beds for the interactive space after the opener.

Each selected asset must retain its creator, publication/asset identity, exact revision, attribution, rights declaration, intended uses, media type, and integrity metadata when available. Confirm the actual permission scope for public Pages playback, modification/editing, synchronization with visuals, redistribution, and commercial use before integration. Do not assume that display permission grants derivative, download, or commercial rights. Keep a fallback silent experience and do not block entry if media delivery is unavailable.

The current CreatorNetwork documentation describes publication and media portability boundaries, but does not establish that a production audio authoring, transcoding, hosting, or streaming service is ready. The opener can begin with locally authored, clearly licensed placeholder assets while the creator workflow is developed; placeholders must not be misrepresented as CreatorNetwork-delivered media.

## Visualize and GPU ambition — honest proof ladder

The visual target is ambitious: cinematic scale, physically coherent lighting/material response, fluid camera motion, rich apparatus detail, atmospheric transitions, and a high-quality final composition. The implementation must climb a measurable proof ladder.

1. **Scene specification:** author a stable, data-driven scene with named beats, camera intent, semantic objects, transitions, and deterministic timing. Keep scientific meaning separate from its visual representation.
2. **Visualize scene proof:** construct the opening scene through Visualize's public scene/frame contracts. Preserve stable semantic identities and deterministic output.
3. **Renderer handoff:** feed observer-selected representations and platform-neutral render commands into the visual pipeline. Show which detail was selected and why.
4. **Physical-GPU execution and benchmark:** produce a frame from a Renderer frame, translate it into a Workshop-owned GPU packet, upload the minimum resources, execute a draw on a named physical GPU/driver, and measure CPU preparation, transfer, GPU execution, and presentation separately. The current software-Vulkan specimen proof establishes the contract and pixel assertions, not this hardware gate.
5. **Cinematic GPU workload:** add instancing, material/shader inputs, lighting, particles/volumetrics, post-processing, and scene streaming only as the concrete backend proves each capability. Benchmark frame time, memory, command count, upload cost, and quality at representative resolutions.
6. **Host integration:** run the same authored scene through the intended AnyApp/browser host path, with capability detection and graceful fallback.

**Current evidence boundary (verified 2026-12-07):** the older CPU/SVG-only description is now incomplete. Visualize has an optional native Vulkan adapter with a real offscreen graphics path: it consumes Visualize-encoded vertex, index, and 80-byte instance arrays, uploads device-local buffers, submits an indexed-instanced draw, and reads pixels back for deterministic assertions. The earlier pixel proof is Actions run [47619631029](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47619631029), which passed on Mesa lavapipe (software Vulkan). The proof harness now also constructs its workload through Visualize's public resource catalog, scene snapshot, fixed-observer frame resolver, and workload encoder before submitting that workload to Vulkan; the complete Visualize workflow passed in [run #47700376819](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47700376819). It verified distinct red/green instances, excluded a sentinel source instance, and checked the black background. This is **GPU-executed and pixel-verified on a software Vulkan device**; it is not physical-GPU evidence, a hardware benchmark, a depth-tested cinematic renderer, or AnyApp host presentation.

The native Vulkan proof is tracked in [Visualize issue #54](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/54) and specified in [Native Vulkan GPU Proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/GPU_NATIVE_VULKAN_DEVICE_PROOF.md). The next gates are a named physical GPU/driver run, retained image plus machine-readable evidence, richer material/depth/lighting work, and host presentation. Do not describe this opener as hardware-verified or host-presented until those separate gates pass.

**MyVR integration is a distinct host-owned-device path.** MyVR's OpenXR runtime creates and owns its Vulkan instance/device/queue; Visualize must add a borrowed-context mode that creates and destroys only Visualize-owned child resources and obeys the host's queue/synchronization contract. MyVR retains OpenXR frame pacing, swapchain lifecycle, projection views, and xrEndFrame. Offscreen Vulkan proof does not establish this integration. Keep the opener's scene and beat data backend-neutral so it can eventually use either Visualize's standalone device path or a host-owned device path without making Laboratories own graphics handles.

SVG remains useful as deterministic storyboard, reference/fallback, diagrams, and authored UI; it is not the final high-fidelity cinematic target.

GPU ambition should not become GPU dependency for every visitor. Select a capable path when available, scale quality to measured capabilities, and preserve a usable fallback. No specific graphics API is selected by this document.

## Acceptance gates

- [ ] StoryBuilder authors and versions the opening beats, timing, narration/captions, and scene intent through the canonical contract tracked in [StoryBuilder #32](https://github.com/TrentBest/StoryBuilder/issues/32).
- [ ] Visualize consumes the shared [Scientific Scene Specimen](../samples/ScientificSceneSpecimen/specimen.json) without copying its scientific values and verifies stable semantic IDs in the Vulkan pixel proof.
- [ ] The opener explains the Laboratory's purpose without relying on a README or a long text page.
- [ ] Every scientific statement and visualized measurement has an identified source or is visibly illustrative.
- [ ] Creator media references resolve to exact approved assets and retain attribution, rights, revision, and provenance.
- [ ] Public playback, modification, synchronization, redistribution, and commercial-use permissions are verified separately.
- [ ] The visitor can skip, replay, mute, use reduced motion, and enter without audio or media-provider availability.
- [ ] Visualize consumes a stable scene specification and produces deterministic scene/frame evidence.
- [ ] Renderer-to-Visualize handoff is demonstrated with the platform-neutral command contract.
- [ ] A physical-GPU frame is executed and independently measured before the cinematic is labelled hardware-verified.
- [ ] Pages/AnyApp experience works responsively and hands off to the chosen navigation mode.
- [ ] Automated checks validate local assets, media metadata, accessibility alternatives, and all navigation targets.

## Coordination notes

- This is the Laboratories-specific story and scene brief. Other repositories should create their own cinematic stories using the shared pipeline, not reuse this laboratory narrative.
- StoryBuilder remains the canonical owner of authored story structure. Cross-repository story structure is tracked in [StoryBuilder #32 — canonical authored scene beats](https://github.com/TrentBest/StoryBuilder/issues/32), and the public authoring-journey Pages reconciliation is tracked in [StoryBuilder #33](https://github.com/TrentBest/StoryBuilder/issues/33); until that contract is implemented and versioned, this document remains a Laboratories-specific creative brief, not an upstream schema. The Laboratories specimen-to-scene integration is separately tracked in [Laboratories #10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10) and [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56).
- CreatorNetwork media work must be coordinated with the creators and their actual rights declarations. Do not upload or republish third-party music/SFX merely because they are available.
- Keep all implementation on development. Do not publish packages, change master, or deploy Pages as part of this work.


## The visitor's first world — handoff into Physics

The cinematic should not resolve into a static menu. Its final camera move should carry the visitor through the threshold into an explorable research environment, with the first experiment already visible and the next action obvious. The laboratory institution is the organizing layer; individual domain destinations supply the phenomena and scientific authority.

A first Physics-side world-stage prototype now exists on Physics `development`: [Worlds in Motion](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/site/worlds-in-motion.html). It brings together four existing Physics-generated records—projectile motion, edited terrain, a free-field acoustic observation, and an electrical-grid overload—inside one orbitable perspective stage. It also links to the dedicated Squirrel3/SquirrelNoise5 proving ground and the optional first-person Observatory Fieldwalk. This is a useful visual direction for the first post-cinematic destination: one connected world with distinct scientific stations, each preserving its own model identity, record, units, and limitations.

This is a development prototype, not a deployed public destination. It currently uses a small Canvas 2D perspective renderer and source-generated records; it does not claim a live solver, Renderer/Visualize frame, physical-GPU output, or host runtime. Laboratories should not duplicate Physics models or their evidence. The Laboratories opening remains the institutional invitation; Physics remains authoritative for physical models and numerical observations. StoryBuilder remains canonical for scene/beat identity, authored order, captions, timing, and narrative continuity.

The next narrative iteration should connect the last two beats—**The institution** and **Invitation**—to the visitor's arrival in a world where they can immediately inspect a phenomenon, move between disciplines, and follow any displayed value back to its source. Keep the seven-beat manifest pinned and treat any new visual beat or asset as a StoryBuilder-authored revision rather than a local competing story schema.


## Arrival-world continuity and evidence contract — 2026-12-18

The intended ending is now more concrete: the seven-beat institutional invitation should resolve into a continuous, explorable research world—not a menu, a list of links, or a hard cut to an unrelated demo. The camera/visitor crosses the institution threshold, arrives with one phenomenon already in view, can inspect its source and limitations, and can then move among discipline stations. The institution is the shared navigation and learning layer; each discipline remains authoritative for its own models, records, and claims.

### First destination candidate: Physics Worlds in Motion

Physics development has a connected stage prototype at [Worlds in Motion](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/site/worlds-in-motion.html). The current Physics development page exposes six selectable source-record stations in one orbitable perspective stage: projectile trajectory, edited terrain, free-field acoustic observation, electrical-grid load scenarios, airborne-particulate mass transport, and coupled sphere-contact mechanics. Visitors can switch stations, inspect model identity and limitations, and examine recorded states. The page also links to the separate Squirrel proving-ground and Observatory experiences. Its records are loaded from versioned JSON files; the browser draws explanatory geometry from those records rather than running the C# solvers.

This is a useful destination candidate and design reference, not a deployed route or a Laboratories-owned simulation. Its current presentation is a browser Canvas 2D perspective view over source-generated records. It is not a live solver, host runtime, Renderer/Visualize frame, physical-GPU result, or proof of a production 3D world. Physics owns the physical models, equations, generated records, units, and model limitations. Laboratories owns portable facility/experiment semantics and must not copy Physics calculations or claim its observations as Laboratory measurements. StoryBuilder owns the authored transition and continuity.

### Required handoff behavior

- Preserve the exact pinned seven-beat StoryBuilder manifest and its current proposed status; do not locally rewrite beat text, IDs, order, or canon state.
- Ask StoryBuilder to author a separate continuation/arrival scene (or explicitly revise the final beat through its normal revision workflow) that bridges the institution threshold to an explorable discipline world. Keep the continuation distinct from Visualize's five-beat proposal and the Observatory proposal.
- Treat the first visible phenomenon as a source-backed Physics record. Every displayed value must retain its model/record identity, units, scenario context, and limitations; distinguish source-generated records from live execution and measured physical observations.
- Provide an inspect action before requiring navigation: the visitor should be able to reveal what generated the phenomenon, what is being visualized, and what is not being claimed.
- Keep discipline transitions in the host/experience layer. Do not make Physics depend on Laboratories or make Laboratories depend on Physics presentation code.
- Preserve a usable keyboard, touch, reduced-motion, caption/transcript, skip, replay, and direct-entry path while the higher-fidelity portrayal is developed.

### Portrayal proof ladder

1. **Narrative continuity:** StoryBuilder supplies the authored continuation and stable scene/beat identities.
2. **Source identity:** the destination consumes existing Physics record identities and provenance without copying numerical authority.
3. **Portable scene:** Renderer selects observer-relative detail; Visualize maps it to explicit resources and executes its existing presentation path.
4. **Host arrival:** the intended host supplies camera, input, viewport, lifecycle, and any borrowed graphics context. No host integration is implied by a browser prototype.
5. **Hardware and quality evidence:** named physical-GPU execution, retained pixel evidence, and measured CPU/transfer/GPU/presentation costs precede hardware/performance claims.

The present state is: narrative opening pinned; browser opening preview and first-person orientation implemented; Physics world-stage candidate available on development; continuous threshold-to-world transition, custom-stack portrayal, host integration, and physical-GPU cinematic proof remain planned. This is the target experience, not a claim that those remaining stages already exist.


The first interactive vertical slice is available at [`docs/first-person.html`](first-person.html). Visitors enter an illustrative facility, navigate its corridors, and activate three stations: experiment design, instrument/measurement semantics, and evidence/reproducibility. Each station explains a real Laboratories capability and states its evidence boundary. The browser scene uses a small deterministic raycaster and local authored geometry; it does not dispatch a C# workflow, invoke Physics, read live facility status, or claim actual instrument telemetry. Keyboard operation is primary, mouse look is optional, touch controls are available, and the visitor can return to the conventional capability explorer at any time.

This is the first-person interaction prototype—not the final cinematic. Its next quality gates are automated browser tests, stronger authored environment art, a canonical StoryBuilder beat/scene binding, approved CreatorNetwork media, and eventual Visualize/Renderer and trusted-host presentation. Keep the current fallback lightweight and functional while those integrations mature.

## Ownership and cross-repository pipeline

| Concern | Owner | Contract at this boundary |
|---|---|---|
| Story premise, narration, beat order, timing, scene intent, localization, and revisions | StoryBuilder | Supplies the canonical authored sequence and provenance. The opening must remain editable as a story, not be buried in page code. |
| Creator-approved music, score stems, sound effects, voice, and alternate representations | CreatorNetwork and the relevant creator | Supplies references to approved, versioned media plus attribution, rights, intended-use, and provenance declarations. A reference is not proof that media bytes are reachable or that a license permits every use. |
| Laboratory facts, experiment identity, instrument semantics, measurements, result lineage, and evidence limits | Singularity Laboratories | Supplies factual subject matter and exact source identities. It does not own the cinematic narrative or media rights. |
| Observer-relative detail, representation selection, and render work description | Renderer | Decides what representation and work are justified for the observer. It should not become the owner of story meaning. |
| Scene presentation, visual resources, frame execution, backend integration, diagnostics | Visualize | Turns scene/presentation inputs into visible output. It should not invent laboratory facts or silently claim GPU execution when using a CPU/SVG path. |
| Window, input, audio-device permissions, and final host experience | AnyApp / host | Owns platform lifecycle, input and audio permissions, and the final user-facing experience. |

StoryBuilder's future coordination should bind the authored beats to stable scene and media references. Laboratories should not independently invent a competing story format. CreatorNetwork remains a publication/portability boundary; it is not the audio editor, capture engine, transcoder, or player.

### StoryBuilder authored-scene/beat consumer contract (pinned and consumed)

StoryBuilder authored the Laboratories-specific seven-beat proposal **From the Unknown to Evidence** using the read-only, versioned `storybuilder.authored-scene-beat.v1` contract. The normative [contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md) and [JSON Schema](https://github.com/TrentBest/StoryBuilder/blob/development/contracts/authored-scene-beat.v1.schema.json) define stable scene/revision identity, authored beat identity/order/intent, optional duration, text alternatives, canonical event references, and exact visual-asset revision references with rights provenance. StoryBuilder owns the narrative; Laboratories consumes it without introducing a local story schema.

The exact proposal snapshot is retained at [`samples/StoryBuilderOpening/storybuilder-authored-scene-beat.v1.json`](../samples/StoryBuilderOpening/storybuilder-authored-scene-beat.v1.json), scene revision `10000000-0000-4000-8000-000000000003`, revision 1. Its SHA-256 is `6838c7b9d2cde8232d468be94aca5e50dff50b4a609ccac97d1db96026478285`; its seven beats total 65 seconds. Scene status is `readyForReview` and every beat remains `proposed`, not accepted canon. The manifest contains no canonical event IDs, scientific measurements/results, or media references. The exact bytes are pinned by a deterministic NUnit consumer test.

The consumer map is retained at [`laboratories-opening-consumer-map.v1.json`](../samples/StoryBuilderOpening/laboratories-opening-consumer-map.v1.json). It maps the seven canonical beat IDs to local portrayal targets without duplicating StoryBuilder's scene/beat model. The current first-person orientation implements beats 3–5 as experiment-design, measurement, and evidence stations; beat 7 maps to the existing entry point. Beats 1–2 (cinematic unknown/question) and beat 6 (institution reveal) remain explicitly planned, not rendered. The mapping test verifies exact scene/revision identity, all seven ordered beat IDs, target uniqueness, and implemented/planned status.

The consumer retains the exact manifest bytes and digest because StoryBuilder's mutable workspace retains only the current scene body. Rights fields remain author-declared provenance, not legal determinations or automatic playback/derivative permissions. Laboratories continues to own scientific methods, model values, measurements, results, and their provenance. All phenomenon/apparatus/data imagery in the proposal remains illustrative until bound to source-backed Laboratory records and approved assets.

## Scientific specimen source for the first scene

The first source-backed scene specimen is maintained in [`samples/ScientificSceneSpecimen/`](../samples/ScientificSceneSpecimen/README.md). Its versioned manifest links the educational electrical-to-lumped-thermal experiment to an illustrative facility, apparatus, instruments, measurement channels, expected model observation, and stable semantic scene identities. The fixture test constructs the real Laboratories facility contracts and calls the Physics adapter; it does not invent a second equation implementation.

The expected values are deterministic **educational model output**, not physical measurements or calibrated instrument telemetry. The facility and equipment are illustrative. The scene may surround them with cinematic architecture, apparatus geometry, light, atmosphere, and camera motion, but must preserve source identities, model version, assumptions, limitations, and evidence class. Visualize consumes three semantic IDs from the shared manifest through its public scene/frame/resource path and passes indexed-instanced, compute-to-render, and order-independent depth pixel assertions on Mesa lavapipe software Vulkan. The exact-head Visualize workflow [Build and test #1864](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47932446102) passed all four jobs. Its Vulkan job validated the semantic-to-scene-object-to-resolved-draw manifest, resource/instance mapping, workload invariants, PNG signatures and hashes, and raw RGBA lengths/hashes before uploading the artifact laboratory-scene-pixel-proof (ID 16109343522). The retained bundle was downloaded and inspected; it contains the manifest, three raw RGBA readbacks, and three PNG images whose SHA-256 values match the manifest. The manifest explicitly records SOFTWARE_VULKAN_ONLY and the three Laboratories semantic identities. Companion evidence includes Renderer tri-view identity/order and CPU/SVG outputs, perspective-projected 3D mesh, deterministic environment/MyCity scenes, city material skins, tactical-map authoring, crowd instances, Drone construction frame, and GUI.SVG package consumption. This remains software-Vulkan proof, not a physical-GPU benchmark, live Renderer-driven Vulkan scene, or host-presented cinematic. The implementation is coordinated through [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) and [Laboratories #10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10).

## Media requirements for CreatorNetwork

For the first cut, request a coherent, original score package rather than unrelated stock clips:

- Main theme, 55–75 second edit, with clean intro and outro.
- Stems or separated layers for low-frequency bed, harmonic motif, rhythmic/mechanical layer, and climax/resolution, where the creator can provide them.
- Short transition and impact cues that can be mixed without forcing every visitor to hear the full score.
- A small designed SFX library: ambient lab room tone, instrument activation, controlled mechanical movement, measurement cues, data/field transitions, and restrained cinematic transitions.
- Optional narration and a caption/transcript source, with voice and language variants represented explicitly.
- Loopable ambient beds for the interactive space after the opener.

Each selected asset must retain its creator, publication/asset identity, exact revision, attribution, rights declaration, intended uses, media type, and integrity metadata when available. Confirm the actual permission scope for public Pages playback, modification/editing, synchronization with visuals, redistribution, and commercial use before integration. Do not assume that display permission grants derivative, download, or commercial rights. Keep a fallback silent experience and do not block entry if media delivery is unavailable.

The current CreatorNetwork documentation describes publication and media portability boundaries, but does not establish that a production audio authoring, transcoding, hosting, or streaming service is ready. The opener can begin with locally authored, clearly licensed placeholder assets while the creator workflow is developed; placeholders must not be misrepresented as CreatorNetwork-delivered media.

## Visualize and GPU ambition — honest proof ladder

The visual target is ambitious: cinematic scale, physically coherent lighting/material response, fluid camera motion, rich apparatus detail, atmospheric transitions, and a high-quality final composition. The implementation must climb a measurable proof ladder.

1. **Scene specification:** author a stable, data-driven scene with named beats, camera intent, semantic objects, transitions, and deterministic timing. Keep scientific meaning separate from its visual representation.
2. **Visualize scene proof:** construct the opening scene through Visualize's public scene/frame contracts. Preserve stable semantic identities and deterministic output.
3. **Renderer handoff:** feed observer-selected representations and platform-neutral render commands into the visual pipeline. Show which detail was selected and why.
4. **Physical-GPU execution and benchmark:** produce a frame from a Renderer frame, translate it into a Workshop-owned GPU packet, upload the minimum resources, execute a draw on a named physical GPU/driver, and measure CPU preparation, transfer, GPU execution, and presentation separately. The current software-Vulkan specimen proof establishes the contract and pixel assertions, not this hardware gate.
5. **Cinematic GPU workload:** add instancing, material/shader inputs, lighting, particles/volumetrics, post-processing, and scene streaming only as the concrete backend proves each capability. Benchmark frame time, memory, command count, upload cost, and quality at representative resolutions.
6. **Host integration:** run the same authored scene through the intended AnyApp/browser host path, with capability detection and graceful fallback.

**Current evidence boundary (verified 2026-12-07):** the older CPU/SVG-only description is now incomplete. Visualize has an optional native Vulkan adapter with a real offscreen graphics path: it consumes Visualize-encoded vertex, index, and 80-byte instance arrays, uploads device-local buffers, submits an indexed-instanced draw, and reads pixels back for deterministic assertions. The earlier pixel proof is Actions run [47619631029](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47619631029), which passed on Mesa lavapipe (software Vulkan). The proof harness now also constructs its workload through Visualize's public resource catalog, scene snapshot, fixed-observer frame resolver, and workload encoder before submitting that workload to Vulkan; the complete Visualize workflow passed in [run #47700376819](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/47700376819). It verified distinct red/green instances, excluded a sentinel source instance, and checked the black background. This is **GPU-executed and pixel-verified on a software Vulkan device**; it is not physical-GPU evidence, a hardware benchmark, a depth-tested cinematic renderer, or AnyApp host presentation.

The native Vulkan proof is tracked in [Visualize issue #54](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/54) and specified in [Native Vulkan GPU Proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/GPU_NATIVE_VULKAN_DEVICE_PROOF.md). The next gates are a named physical GPU/driver run, retained image plus machine-readable evidence, richer material/depth/lighting work, and host presentation. Do not describe this opener as hardware-verified or host-presented until those separate gates pass.

**MyVR integration is a distinct host-owned-device path.** MyVR's OpenXR runtime creates and owns its Vulkan instance/device/queue; Visualize must add a borrowed-context mode that creates and destroys only Visualize-owned child resources and obeys the host's queue/synchronization contract. MyVR retains OpenXR frame pacing, swapchain lifecycle, projection views, and xrEndFrame. Offscreen Vulkan proof does not establish this integration. Keep the opener's scene and beat data backend-neutral so it can eventually use either Visualize's standalone device path or a host-owned device path without making Laboratories own graphics handles.

SVG remains useful as deterministic storyboard, reference/fallback, diagrams, and authored UI; it is not the final high-fidelity cinematic target.

GPU ambition should not become GPU dependency for every visitor. Select a capable path when available, scale quality to measured capabilities, and preserve a usable fallback. No specific graphics API is selected by this document.

## Acceptance gates

- [ ] StoryBuilder authors and versions the opening beats, timing, narration/captions, and scene intent through the canonical contract tracked in [StoryBuilder #32](https://github.com/TrentBest/StoryBuilder/issues/32).
- [ ] Visualize consumes the shared [Scientific Scene Specimen](../samples/ScientificSceneSpecimen/specimen.json) without copying its scientific values and verifies stable semantic IDs in the Vulkan pixel proof.
- [ ] The opener explains the Laboratory's purpose without relying on a README or a long text page.
- [ ] Every scientific statement and visualized measurement has an identified source or is visibly illustrative.
- [ ] Creator media references resolve to exact approved assets and retain attribution, rights, revision, and provenance.
- [ ] Public playback, modification, synchronization, redistribution, and commercial-use permissions are verified separately.
- [ ] The visitor can skip, replay, mute, use reduced motion, and enter without audio or media-provider availability.
- [ ] Visualize consumes a stable scene specification and produces deterministic scene/frame evidence.
- [ ] Renderer-to-Visualize handoff is demonstrated with the platform-neutral command contract.
- [ ] A physical-GPU frame is executed and independently measured before the cinematic is labelled hardware-verified.
- [ ] Pages/AnyApp experience works responsively and hands off to the chosen navigation mode.
- [ ] Automated checks validate local assets, media metadata, accessibility alternatives, and all navigation targets.

## Coordination notes

- This is the Laboratories-specific story and scene brief. Other repositories should create their own cinematic stories using the shared pipeline, not reuse this laboratory narrative.
- StoryBuilder remains the canonical owner of authored story structure. Cross-repository story structure is tracked in [StoryBuilder #32 — canonical authored scene beats](https://github.com/TrentBest/StoryBuilder/issues/32), and the public authoring-journey Pages reconciliation is tracked in [StoryBuilder #33](https://github.com/TrentBest/StoryBuilder/issues/33); until that contract is implemented and versioned, this document remains a Laboratories-specific creative brief, not an upstream schema. The Laboratories specimen-to-scene integration is separately tracked in [Laboratories #10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10) and [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56).
- CreatorNetwork media work must be coordinated with the creators and their actual rights declarations. Do not upload or republish third-party music/SFX merely because they are available.
- Keep all implementation on development. Do not publish packages, change master, or deploy Pages as part of this work.


## The visitor's first world — handoff into Physics

The cinematic should not resolve into a static menu. Its final camera move should carry the visitor through the threshold into an explorable research environment, with the first experiment already visible and the next action obvious. The laboratory institution is the organizing layer; individual domain destinations supply the phenomena and scientific authority.

A first Physics-side world-stage prototype now exists on Physics `development`: [Worlds in Motion](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/site/worlds-in-motion.html). It brings together four existing Physics-generated records—projectile motion, edited terrain, a free-field acoustic observation, and an electrical-grid overload—inside one orbitable perspective stage. It also links to the dedicated Squirrel3/SquirrelNoise5 proving ground and the optional first-person Observatory Fieldwalk. This is a useful visual direction for the first post-cinematic destination: one connected world with distinct scientific stations, each preserving its own model identity, record, units, and limitations.

This is a development prototype, not a deployed public destination. It currently uses a small Canvas 2D perspective renderer and source-generated records; it does not claim a live solver, Renderer/Visualize frame, physical-GPU output, or host runtime. Laboratories should not duplicate Physics models or their evidence. The Laboratories opening remains the institutional invitation; Physics remains authoritative for physical models and numerical observations. StoryBuilder remains canonical for scene/beat identity, authored order, captions, timing, and narrative continuity.

The next narrative iteration should connect the last two beats—**The institution** and **Invitation**—to the visitor's arrival in a world where they can immediately inspect a phenomenon, move between disciplines, and follow any displayed value back to its source. Keep the seven-beat manifest pinned and treat any new visual beat or asset as a StoryBuilder-authored revision rather than a local competing story schema.


## Arrival-world continuity and evidence contract — 2026-12-18

The intended ending is now more concrete: the seven-beat institutional invitation should resolve into a continuous, explorable research world—not a menu, a list of links, or a hard cut to an unrelated demo. The camera/visitor crosses the institution threshold, arrives with one phenomenon already in view, can inspect its source and limitations, and can then move among discipline stations. The institution is the shared navigation and learning layer; each discipline remains authoritative for its own models, records, and claims.

### First destination candidate: Physics Worlds in Motion

Physics development has a connected stage prototype at [Worlds in Motion](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/site/worlds-in-motion.html). The current Physics development page exposes six selectable source-record stations in one orbitable perspective stage: projectile trajectory, edited terrain, free-field acoustic observation, electrical-grid load scenarios, airborne-particulate mass transport, and coupled sphere-contact mechanics. Visitors can switch stations, inspect model identity and limitations, and examine recorded states. The page also links to the separate Squirrel proving-ground and Observatory experiences. Its records are loaded from versioned JSON files; the browser draws explanatory geometry from those records rather than running the C# solvers.

This is a useful destination candidate and design reference, not a deployed route or a Laboratories-owned simulation. Its current presentation is a browser Canvas 2D perspective view over source-generated records. It is not a live solver, host runtime, Renderer/Visualize frame, physical-GPU result, or proof of a production 3D world. Physics owns the physical models, equations, generated records, units, and model limitations. Laboratories owns portable facility/experiment semantics and must not copy Physics calculations or claim its observations as Laboratory measurements. StoryBuilder owns the authored transition and continuity.

### Required handoff behavior

- Preserve the exact pinned seven-beat StoryBuilder manifest and its current proposed status; do not locally rewrite beat text, IDs, order, or canon state.
- Ask StoryBuilder to author a separate continuation/arrival scene (or explicitly revise the final beat through its normal revision workflow) that bridges the institution threshold to an explorable discipline world. Keep the continuation distinct from Visualize's five-beat proposal and the Observatory proposal.
- Treat the first visible phenomenon as a source-backed Physics record. Every displayed value must retain its model/record identity, units, scenario context, and limitations; distinguish source-generated records from live execution and measured physical observations.
- Provide an inspect action before requiring navigation: the visitor should be able to reveal what generated the phenomenon, what is being visualized, and what is not being claimed.
- Keep discipline transitions in the host/experience layer. Do not make Physics depend on Laboratories or make Laboratories depend on Physics presentation code.
- Preserve a usable keyboard, touch, reduced-motion, caption/transcript, skip, replay, and direct-entry path while the higher-fidelity portrayal is developed.

### Portrayal proof ladder

1. **Narrative continuity:** StoryBuilder supplies the authored continuation and stable scene/beat identities.
2. **Source identity:** the destination consumes existing Physics record identities and provenance without copying numerical authority.
3. **Portable scene:** Renderer selects observer-relative detail; Visualize maps it to explicit resources and executes its existing presentation path.
4. **Host arrival:** the intended host supplies camera, input, viewport, lifecycle, and any borrowed graphics context. No host integration is implied by a browser prototype.
5. **Hardware and quality evidence:** named physical-GPU execution, retained pixel evidence, and measured CPU/transfer/GPU/presentation costs precede hardware/performance claims.

The present state is: narrative opening pinned; browser opening preview and first-person orientation implemented; Physics world-stage candidate available on development; continuous threshold-to-world transition, custom-stack portrayal, host integration, and physical-GPU cinematic proof remain planned. This is the target experience, not a claim that those remaining stages already exist.
