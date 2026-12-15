# Scientific scene specimen

This directory contains the versioned, renderer-neutral specimen used to connect a real Laboratories domain fixture to Visualize.

## Source of truth

- `specimen.json` declares the stable fixture/facility/experiment identities, instrument and measurement-channel relationships, input configuration, expected educational observation, and semantic scene entities.
- `ElectricalThermalCouplingModel` delegates numerical evaluation to the authoritative Physics implementation. The JSON expected values are regression expectations, not a second implementation of the equations.
- The fixture's semantic IDs are scientific/authoring identities. Visualize entity IDs, geometry IDs, material IDs, and draw commands are separate presentation mappings.

## Evidence classification

This is a deterministic **educational model fixture**, not physical telemetry or a real calibrated facility. The facility, room, apparatus, instruments, and channels are illustrative declarations. The model is explicitly classified as `EducationalModel` and carries its own assumptions and limitations. The fixture must never be described as a physical measurement, validated engineering prediction, or safety certification.

The expected observation is calculated from the fixed configuration by the existing Physics adapter test. Any visual scene dressing (campus architecture, bench layout, cables, labels, lights, camera) is illustrative and must not change the scientific source identities or values.

## Cross-repository use

Visualize issue [#56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) tracks the Visualize-owned Renderer adapter and Vulkan consumer proof. Laboratories issue [#12](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12) tracks the scientific source projection and end-to-end consumer acceptance. StoryBuilder issue [#32](https://github.com/TrentBest/StoryBuilder/issues/32) owns the canonical authored scene/beat contract; this specimen is not a competing story format.

No graphics API is referenced by the Laboratories domain model.

## Deterministic source projection

`LaboratorySceneSourceProjection` is a sample-side, graphics-free projection for downstream consumers. It snapshots the fixture, facility, experiment/model, room, apparatus, instrument, measurement-channel, and semantic-scene identities. It carries an explicit monotonic source revision and a SHA-256 token computed from the exact fixture bytes. The projection deliberately assigns no Renderer entity/part IDs, geometry/material resources, transforms, or camera policy: those belong to the downstream presentation integration. Regression coverage proves deterministic revision identity for identical bytes and a changed token when the source bytes change.

## Renderer-selected consumer status

The earlier direct Laboratories → Visualize specimen/pixel proof remains a deterministic baseline and did not exercise Renderer selection. The Visualize-owned Vulkan proof now additionally consumes this projection, builds two source-provenanced Renderer frames using the real event-horizon observer policy, adapts them with entity/part identity, resolves the explicit Visualize resource catalog, and sends the selected frame's encoded workload through the existing Mesa lavapipe path. The adapter preserves retained-image metadata through a separate image-ID mapper, including source/content/observer revisions. Renderer remains independent of Visualize; Laboratories domain assemblies remain graphics-free. This new Renderer-selected proof and its workflow validator are implemented on Visualize `development` head `0953455ea21486cac68600322499623eeb4501f2`; exact-head build and observer proof runs [#49436378813](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49436378813) and [#49436378598](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49436378598) are queued. Until those runs and the artifact validator pass, treat the new path as implemented but unverified. Even after CI passes, this will be a deterministic Renderer-selected contract proof on software Vulkan—not a live host camera/scene integration or physical-GPU performance result.
