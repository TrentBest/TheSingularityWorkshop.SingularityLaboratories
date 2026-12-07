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