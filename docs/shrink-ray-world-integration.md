# Shrink-Ray Incident — cross-repository world integration

> Status: integration contract and experience plan. The Laboratories probability model is implemented and verified; the playable scale-changing worlds, animal pickup, fusion mechanics, and authored reveal are not yet implemented end to end.

## Experience promise

The Shrink-Ray Incident is a hidden, optional discovery inside the laboratory—not the institution's mandatory front door. A visitor finds the apparatus, sees several animals in secure enclosures, physically approaches and picks up one animal, and activates the ray while holding that exact animal. The held animal identity becomes immutable incident input before outcome selection.

The incident has three mutually exclusive outcomes with exact theoretical probability 1/3 each:

1. **The target shrinks.** The held animal is the intended target and becomes tiny; the player remains at ordinary scale. The player can inspect the tiny target and the apparatus aftermath.
2. **The player shrinks.** The player becomes insect/ant scale while the animal remains at ordinary scale. The laboratory is now a huge traversable environment. Bench seams become routes, cables become bridges, drawers and equipment become cliffs or buildings, and droplets, dust, airflow, vibration, and moving machinery become environmental phenomena. The player should be able to walk around the laboratory rather than merely view a zoomed-in room.
3. **Player/animal fusion.** The player enlarges and merges with the exact animal held at activation. The experience transitions into a playful city-scale rampage world. The animal choice changes the resulting hybrid's silhouette, movement character, animation, and interaction profile; it must not be rerolled or replaced after the accident. Destruction is limited to explicitly authored, destructible set pieces and remains game fiction.

The animal roster currently shown by the browser specimen (rabbit, fox, raven, tortoise, red panda) is illustrative input data, not a claim that species-specific rigs or mechanics already exist. The owning Experience must define the actual phenotype/ability mapping. Do not invent scientific or biological claims from this fantasy transformation.

## Authoritative model and event handoff

Laboratories owns the versioned experiment definition, the three-outcome categorical model, deterministic seeded selection, exact rational probability metadata, and experiment/run provenance. Its current implementation is `src/SingularityLaboratories/Experiments/ShrinkRayExperiment.cs`, tested by `tests/SingularityLaboratories.Tests/ShrinkRayExperimentTests.cs`.

The next consumer contract must preserve, at minimum:

- experiment ID and version;
- incident/run identity and deterministic seed or explicit forced-outcome marker;
- outcome enum;
- held animal stable ID and display label captured before activation;
- the fact that the animal was held at activation (not merely selected later);
- source/model revision and evidence classification;
- any authored Experience variant/phenotype reference, without making it part of the scientific probability model.

A run must be replayable. A test override must force each branch without changing the declared probability distribution. The browser page is currently a teaching presentation; it must not become a second probability authority. The C# model exposes an explicit `ShrinkRayActivationInput` carrying the immutable animal identity asserted to be held at activation. Both single-trial and batch APIs accept this input; `ShrinkRayTrial.AnimalWasHeldAtActivation` and `ShrinkRayBatchResult.AnimalWasHeldAtActivation` distinguish it from compatibility paths that only supply a preselected animal. Batch reports preserve the held animal identity alongside seed, sample size, counts, empirical proportions, and deviations. This is an input/provenance contract only: Laboratories cannot verify that a gameplay host actually performed a physical pickup. The physical pickup interaction, trusted held-state capture, and world-transition integration remain future work.

## Ownership and cross-repository composition

| Concern | Owner | Boundary |
|---|---|---|
| Experiment definition, categorical probabilities, deterministic outcome, seed, run provenance | Singularity Laboratories | No rendering, traversal, animal rig, or city-destruction logic in the scientific model |
| Hidden entrance, suspense, animal enclosures, pickup beat, reveal, return path, authored scene/beat identity | StoryBuilder | Canonical authored-scene workflow; no competing local story schema |
| Reusable scale modes, surface identity/adjacency, corner/bridge/plane transitions, stable avatar anchor, deterministic traversal tests | GameSystems | Generic mechanics; no Laboratories dependency or story-specific animal lore |
| Animal phenotype, avatar/animal fusion presentation, ant-scale and rampage world rules, destructible city set pieces | Owning Experience/gameplay composition | Consumes the stable incident outcome and held-animal identity; owns game-specific consequences |
| Physical models, collision/query observations, and generated source records | Physics | May supply supported collision/query primitives (see [Physics #73](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/73)) and source-backed phenomena; does not own the fictional ray or fantasy transformation. Its current static-AABB visitor chain is not a complete character controller. |
| Observer-relative representation selection and platform-neutral frame semantics | Renderer | Receives explicit scene projection and observer context; does not own game state or depend on Visualize |
| Resource mapping, scene/frame portrayal, workload execution and pixel/readback evidence | Visualize | Uses existing public adapter/resource contracts; no parallel renderer |
| Stable city, district, parcel, street, building, entrance, and spatial-anchor identities | Singularity City | Owns persistent city geography and place identity; the rampage experience references City-owned places rather than inventing a competing city catalog |
| In-world consoles, specimen/enclosure labels, evidence displays, status panels and diegetic interaction surfaces | GUI | Consume the [world-space workstation showcase](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110). GUI remains semantic and interactive on world surfaces; a screenshot on a mesh is not sufficient. |
| Visitor identity, camera/input/viewport lifecycle, trust, authority, world streaming and host services | Trusted host / host application | Browser teaching adapters are not trusted runtime authority |

The first-person laboratory should demonstrate GUI-in-world as a first-class capability: visitors approach a wall-mounted console, inspect the specimen record on a physical-looking display, pick up and carry an animal, use the ray controls, and read the incident evidence on a separate terminal. The same semantic information should remain accessible through keyboard, touch, captions/transcript, and a conventional accessible fallback.

## World and traversal expectations

### Ant-scale laboratory

- Preserve player identity and control while changing scale/world context.
- Use recognizable laboratory objects as meaningful landmarks and traversable geometry, not merely enlarged textures.
- Give the player a coherent route network: bench/floor, cables, equipment, containers, furniture, and machinery.
- Make environmental interactions legible and bounded. Physics may provide source-backed phenomena or records, but do not imply that every visual hazard is a live Physics simulation.
- Provide inspection of the incident record and a clear route back to the normal-scale lab or a safe exit.

### City-scale rampage

- Preserve the exact held-animal identity through the fusion transition.
- Give each supported animal a visibly distinct hybrid profile, with authored movement and interaction affordances.
- Start with a small, readable city block and a limited set of destructible structures.
- Reuse the explicit isometric surface-traversal state model: building face, corner link, ground plane, bridge link, and plane selection. Keep input intent, active plane, legal transition, avatar anchor, and camera presentation separate.
- On a building face, crossing a corner transitions onto the adjacent face while the camera orbits around a stable avatar anchor.
- On ground or a connecting bridge, right continues along the active plane; up/down selects/rotates to the next plane as defined by the GameSystems contract.
- Defer the exact circular camera-arc refinement until corner, ground, and bridge transitions are reliable.
- Destruction state belongs to the Experience/world composition, not the Laboratories experiment model or generic Renderer.

## Integration sequence

1. **Incident input:** extend the interaction from choosing an animal to physically picking it up. Lock the animal identity at activation and include it in the incident/run record.
2. **Model-to-experience adapter:** consume the authoritative Laboratories outcome without reimplementing probability selection in the game. Support deterministic forced outcomes in tests.
3. **StoryBuilder authored sequence:** preserve the pinned seven-beat institutional opening. Use StoryBuilder's separate hidden-lab incident narrative (StoryBuilder #44) for the optional discovery, pickup, accident, and branch-specific reveal. Do not locally edit StoryBuilder manifest bytes or beat identity.
4. **Ant-scale playable slice:** implement scale mode, stable controls, recognizable laboratory landmarks, collision/traversal, inspection, and return.
5. **Fusion/rampage playable slice:** implement held-animal phenotype handoff, hybrid presentation, small destructible city block, and isometric face/corner/ground/bridge transitions.
6. **Diegetic GUI:** place specimen identity, experiment state, controls, and evidence on in-world screens and instruments; preserve accessible non-diegetic alternatives.
7. **Custom-stack portrayal:** project the active world through Renderer observer selection and Visualize's existing resource/frame path. Retain semantic identity, part identity, source revision, resource mapping, and pixel/readback evidence. Do not claim a physical-GPU or host-presented result from software-Vulkan or browser-only evidence.
8. **Cross-repository validation:** run exact-head tests in each owning repository and record the commit, workflow, and artifact for each handoff. Update documentation and issue status only to the level actually demonstrated.

## Current evidence and remaining gaps

- **Verified:** Laboratories C# three-outcome model, exact 1/3 probability metadata, deterministic seeded trials/batches, selected-animal provenance, forced-outcome seam, and 195 passing tests (0 failed, 0 skipped) in exact implementation-head [.NET run #695](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50434556002), including the single-trial and batch held-activation provenance contracts; [SURPS Sourcebook Validation #184](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50434556040) also passed on that implementation revision. The later documentation-only head `0a07871616f65b9a24dd51b66e53b0d4732ad38a` independently passed [.NET run #697](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50445754682): 195 passed, 0 failed, 0 skipped.
- **Implemented teaching surface:** [shrink-ray.html](shrink-ray.html) presents the categorical model, animal selection, seeded batch, and forced outcomes. It is not yet a playable pickup, ant-scale world, or city rampage.
- **Existing ownership briefs:** [StoryBuilder #44](https://github.com/TrentBest/StoryBuilder/issues/44) and [GameSystems #3](https://github.com/TrentBest/TheSingularityWorkshop.GameSystems/issues/3). Their issue histories need to remain synchronized with the three-outcome clarification and held-animal identity.
- **Not yet proven:** physical animal pickup; authoritative held-state capture; outcome-to-world adapter; ant-scale navigation; animal-specific fusion phenotype; city destruction; isometric traversal implementation; StoryBuilder-authored scene export for the hidden incident; GUI-in-world manifestation; Renderer → Visualize → host end-to-end portrayal.

## Acceptance gates

- [ ] The player physically picks up an animal before activation; the held ID is locked into the incident input.
- [ ] All three outcomes are reachable and test-forcible at exactly 1/3 theoretical probability each.
- [ ] Target-shrinks leaves the player at ordinary scale and shrinks the held target.
- [ ] Player-shrinks enters a navigable insect-scale laboratory with stable player identity and control.
- [ ] Fusion enlarges the player and uses the exact held animal; distinct supported animals produce distinct authored hybrid profiles.
- [ ] The rampage world supports building faces, corners, ground, bridges, and explicit plane transitions with stable avatar anchoring.
- [ ] Destructible city state is owned by the Experience and limited to authored set pieces.
- [ ] StoryBuilder supplies canonical authored scene/beat export; the pinned seven-beat institutional opening remains unchanged.
- [ ] In-world GUI surfaces expose the specimen, experiment, controls, and evidence while accessible alternatives remain available.
- [ ] Renderer/Visualize/host integration preserves semantic identity and provenance and has retained evidence appropriate to each claim.
- [ ] README, work queue, roadmap, experiment page, and cross-repository issue briefs agree on implementation maturity.

## Related work

- [Laboratories #11 — reproducible three-outcome experiment](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/11)
- [Laboratories #12 — scientific specimen through Renderer into Visualize](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12)
- [StoryBuilder #44 — hidden lab catastrophe](https://github.com/TrentBest/StoryBuilder/issues/44)
- [GameSystems #3 — scale catastrophe and isometric traversal](https://github.com/TrentBest/TheSingularityWorkshop.GameSystems/issues/3)
- [FSM_UserIO #15 — first-person semantic input consumer](https://github.com/TrentBest/FSM_UserIO/issues/15)
- [Singularity City #6 — stable place and experience-entry contracts](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/6)
- [Physics #73 — character/world collision and query boundary](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/73)
- [Physics — Worlds in Motion source-record destination](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/site/worlds-in-motion.html)
- [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer)
- [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize)
- [GUI #110 — interactive world-space workstation](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/110)
- [GUI repository](https://github.com/TrentBest/TheSingularityWorkshop.GUI)
