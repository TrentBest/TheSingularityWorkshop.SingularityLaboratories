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

Visualize issue [#56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56) tracks mapping these stable semantic identities through Visualize's public scene/frame/resource contracts and Vulkan pixel proof. Laboratories issue [#10](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/10) tracks the scientific-to-renderer vertical slice. StoryBuilder issue [#32](https://github.com/TrentBest/StoryBuilder/issues/32) owns the canonical authored scene/beat contract; this specimen is not a competing story format.

No graphics API is referenced by the Laboratories domain model.

## Deterministic source projection

`LaboratorySceneSourceProjection` is a sample-side, graphics-free projection for downstream consumers. It snapshots the fixture, facility, experiment/model, room, apparatus, instrument, measurement-channel, and semantic-scene identities. It carries an explicit monotonic source revision and a SHA-256 token computed from the exact fixture bytes. The projection deliberately assigns no Renderer entity/part IDs, geometry/material resources, transforms, or camera policy: those belong to the downstream presentation integration. Regression coverage proves deterministic revision identity for identical bytes and a changed token when the source bytes change.

## Next integration boundary

The completed direct Laboratories → Visualize specimen/pixel proof does not yet exercise Renderer selection. Follow-up [Laboratories #12](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12) tracks a source-provenanced Laboratories projection through Renderer observer policy and `RenderFrame`, then the Visualize-owned `RendererFrameAdapter` and existing software-Vulkan workload path. Renderer remains independent of Visualize; Laboratories domain assemblies remain graphics-free. The Visualize-owned adapter preserves part identity and retained-image mapping, including separate image-ID namespace mapping and source/content/observer revision metadata. Its latest build/proof CI is still pending. The Visualize-owned Vulkan proof now consumes this projection, builds two source-provenanced Renderer frames using the real event-horizon observer policy, adapts the selected frame with entity/part identity, resolves the explicit Visualize resource catalog, and sends the encoded workload through the existing Mesa lavapipe path. The proof and workflow validator are implemented on Visualize `development`; exact-head CI is pending. Until this follow-up passes, describe the current pixel artifact as a direct Visualize specimen proof, not a live Renderer-driven frame.
