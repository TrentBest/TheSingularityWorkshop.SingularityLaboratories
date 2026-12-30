# Manifest-loaded five-host convergence

**Status:** architecture and ownership contract. This document describes the intended shared runtime boundary and the current evidence checkpoint; it does not claim that all five hosts already load and execute every Experience.

## The common pipeline

```text
Canonical Experience manifest
          |
          v
Experiences identity + version
          |
          v
MicroBundleRepository
  immutable artifact bytes
  BundleId + Version + ContentHash
          |
          v
FSM_COS
  resolve / validate / compose
          |
          v
RuntimeAssembly
          |
          v
FSM_Execution
  shared lifecycle / outcomes
          |
          +-------------------------------+
          |               |               |
          v               v               v
       AnyApp           WebApp           MyVR
          |               |               |
          +---------------+---------------+
                          |
             ServerApp / ConsoleApp
               when appropriate
```

The hosts are manifestations of one composed Experience, not five copies of the Experience and not five competing composition engines. FSM_COS assembles. FSM_Execution owns the shared execution lifecycle where integrated. Each host supplies the capabilities that only its environment can provide.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Canonical Experience identity, authored manifest, version | Experiences |
| Immutable MicroBundle bytes, retrieval, content hash | MicroBundleRepository |
| Capability resolution and composition | FSM_COS |
| Shared workflow execution lifecycle and outcomes | FSM_Execution |
| Laboratory/facility/instrument/experiment/campaign semantics | Singularity Laboratories |
| Equations, numerical state, physical units, model validation | Physics |
| Semantic interaction intent and host input adaptation | FSM_UserIO and host adapters |
| User interface semantics and accessibility | GUI |
| Observer-relative scene selection and spatial projection | Renderer / Visualize |
| Canonical place, scene, beat, pacing, and narrative continuity | StoryBuilder |
| Native desktop lifecycle and desktop capabilities | AnyApp |
| Browser/server lifecycle and browser capabilities | WebApp |
| Device/session, OpenXR, tracking, stereo presentation | MyVR |
| Governed remote role lifecycle, persistence, and operational policy | ServerApp |
| Terminal session and registered operator executors | ConsoleApp |

Laboratories domain assemblies must remain free of direct dependencies on AnyApp, WebApp, MyVR, ServerApp, ConsoleApp, GUI, Renderer, Visualize, and StoryBuilder. They expose scientific capability through domain contracts and existing MicroBundle/composition boundaries.

## Five manifestations, different capability envelopes

### AnyApp — native desktop

AnyApp selects an Experience manifest, resolves MicroBundles, delegates composition to FSM_COS, and provides native Windows presentation and local capabilities. The local development Moniker manifest path exists. The ordinary package-launch/transport path and RuntimeAssembly → FSM_Execution handoff remain incomplete; see [AnyApp #27](https://github.com/TrentBest/AnyApp/issues/27), [#46](https://github.com/TrentBest/AnyApp/issues/46), and [#57](https://github.com/TrentBest/AnyApp/issues/57).

### WebApp — browser/server

WebApp is the browser-facing host, not a proxy to the desktop executable and not a second composition engine. Its documentation describes the canonical Experience manifest and MicroBundleRepository path. Package-consumer availability, trusted-publisher admission for in-process materialization, and canonical execution-owner integration remain open. Its Pages portal is static evidence, not the live ASP.NET host.

### MyVR — spatial device

MyVR consumes Experience manifest plus configuration, while owning VR session identity, device lifecycle, OpenXR/Vulkan interaction, tracking, and stereo presentation. The current native work is a swapchain foundation: no canonical Experience resolver, Vulkan draw, or submitted projection layer is claimed. Frame-critical tracking and presentation remain local to the headset; remote compute is optional.

### ServerApp — governed remote compute

ServerApp provisions bounded server roles from manifests and composes registered role adapters through FSM_COS and FSM_Execution. Current evidence is an in-process host and workflow boundary, not a public fleet service. Independent provider/artifact trust, durable evidence acceptance, governed human approval, and replay-safe evidence-to-Execution transitions remain incomplete.

### ConsoleApp — operator/headless

ConsoleApp owns terminal streams, session lifetime, and a catalog of registered executors. The current catalog is an in-process extension seam, not a general external manifest/plugin platform, workflow scheduler, or background-service supervisor. General workflow lifecycle remains FSM_Execution's responsibility.

## Identity must survive every host

Keep these identity domains distinct:

- **Experience artifact:** `BundleId + Version + ContentHash`.
- **Laboratory domain:** `LaboratoryId`, facility/instrument/apparatus/channel identities.
- **Scientific definition:** `ExperimentId + ExperimentVersion`, `ModelId + ModelVersion`, scenario/configuration identity.
- **Research execution:** `CampaignId + CampaignVersion`, `RunId`, source revision, units, assumptions, observations, result and evidence digests.
- **Host session:** a host-owned session/instance identity; it must not replace any canonical identity above.

A host may add a representation, observer, session, or input context. It must not silently rewrite the experiment, model, scenario, or run. A browser page showing a static run projection is not proof of a live host execution.

## The current Laboratories evidence slice

The laboratory catalog MicroBundle now implements the shared `IPortableMicroBundle` contract with the stable ontology `workshop/laboratories/catalog`, exact artifact version, and an explicit empty portable dependency set. Its FSM_COS adapter tests exercise a content-pinned `PortableRuntimeManifest` through an explicit platform-slot/Domain binding whose SHA-256 is supplied by the trusted materializer; a digest mismatch is rejected before composition. The repository-backed integration test now exercises both artifact layers against the actual MicroBundleRepository REST host in filesystem mode with publisher-key authorization: it stores and publishes a canonical `ExperienceManifest` using the Experiences contracts, retrieves the immutable publication address and exact manifest bytes, parses the manifest, resolves its digest-pinned MicroBundle root through `RestPortableMicroBundleCatalog.PreloadClosureAsync`, materializes the assembly, and composes it through FSM_COS. The semantic-capability extension now authors only the root artifact in the Experience manifest and resolves the required `workshop.laboratories.repository-roundtrip` capability to a separate provider artifact with a distinct SHA-256. `ExperienceManifestResolver.Resolve` produces the two-artifact ordered closure; both independently stored artifacts are retrieved by exact identity, materialized, and observed in the resulting FSM_COS composition. The provider fixture is intentionally only a minimal `IPortableMicroBundle` implementation: this proves independent artifact selection and composition plumbing, not that a production provider fulfills the semantic behavior contract. The fixture Experience ID is explicitly test-only and is not a reserved production identity. Assertions cover publication/address identity, exact manifest bytes, canonical manifest parsing, MicroBundle identity/content hash/bytes, binding count, Domain ID resolution, and slot assignment. This proves the local REST/filesystem Experience-publication → MicroBundle-retrieval → FSM_COS composition path; it does not prove production publisher trust, arbitrary-code sandboxing, FSM_Execution handoff, or five-host execution. The [wave-basin exhibit](wave-basin.html) is a first concrete consumer of the cross-repository model boundary. It displays a projection extracted from Physics CI's generated rainfall run record and retains the original record SHA-256, exact Physics source revision, source workflow run, units, five time/volume checkpoints, final cell-depth field, and model limitations. The browser is a read-only evidence inspector; it does not launch a .NET experiment, compose a RuntimeAssembly, or present a Renderer scene.

The [five-host conformance work item](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/14) coordinates the next integration steps. Existing issue work remains authoritative for the detailed slices: [Laboratories #1](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/1), [#5](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/5), [#7](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/7), [#9](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/9), [#12](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12), and [#13](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/13). The current Visualize consumer handoff is [Visualize #56](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/56); canonical visitor continuity remains with [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26).

## Incremental acceptance path

1. Select a versioned Laboratories capability through a canonical Experience manifest.
2. Resolve immutable MicroBundle bytes and verify BundleId, version, and content hash.
3. Materialize the catalog MicroBundle and bind its portable ontology/version to a host-local slot and Domain ID, carrying the materializer-verified digest.
4. Compose the exact artifact through FSM_COS into a RuntimeAssembly.
5. Execute through the supported canonical execution owner; persist a traceable run.
6. Adapt only host capabilities and presentation. Do not copy the solver or campaign runner into a host.
7. Run the same Experience in at least two distinct host manifestations and compare canonical scientific identities and provenance.
8. Keep unsupported capabilities unavailable and fail closed rather than filling gaps with illustrative behavior.

No NuGet publication, release, master promotion, or branch deletion is part of this architecture note.


## Repository-backed portable materialization — sibling implementation inspected

The Repository side of the artifact path is implemented on its current `development` branch. Keep the two artifact layers distinct:

- **Experience artifact/publication:** `IExperienceRepository`, `ExperienceArtifact`, and `IExperienceCatalog` store and publish the canonical Experience payload. The filesystem provider work is tracked by [MicroBundleRepository #43](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/43).
- **MicroBundle artifact:** `IMicroBundleRepository` retrieves immutable bundle bytes by the complete repository address; `MicroBundleArtifact` verifies SHA-256 when constructed.
- **Portable identity resolution:** [MicroBundleRepository #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24) owns ontology + exact-version (+ digest) resolution and fail-closed dependency closure semantics. [#32](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/32) owns durable repository-local ontology ↔ numeric-handle bindings.
- **FSM_COS bridge:** `IPortableMicroBundleArtifactMaterializer`, `AssemblyMicroBundleArtifactMaterializer`, and `RestPortableMicroBundleCatalog.PreloadClosureAsync` resolve a digest-pinned transitive closure, verify repository bindings and artifact identity, materialize bundles, validate dependency projection, allocate platform slots, and publish the binding set only after the closure is staged successfully.
- **Full host path:** [MicroBundleRepository #22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22) tracks publication lookup → Experience retrieval/verification → exact MicroBundle retrieval → FSM_COS composition/activation.

This is the preferred integration seam. Laboratories must consume it rather than creating a second artifact loader or adding repository responsibilities to the laboratory domain. Labs now has a passing repository-backed retrieval/materialization round-trip test, tracked under [Laboratories #14](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/14), coordinated with the Repository issues above. The test uses the real REST host in local filesystem mode rather than a custom transport double.

**Latest CI evidence:** [.NET workflow #52427946973](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/52427946973) passed on `development` at commit `2e9d64b931554d869b8ba6225dbf552bb51f39db`. It builds the repository-source dependency graph and passes the real REST-host canonical Experience publication/retrieval test, semantic capability resolution to an independent provider artifact, digest-pinned retrieval of both artifacts, assembly materialization, and FSM_COS composition. This still does not prove production provider behavior, publisher trust, arbitrary-code sandboxing, FSM_Execution handoff, or cross-host execution.

**Trust boundary:** the assembly materializer loads managed code in-process. A matching SHA-256 proves byte integrity, not publisher authorization, code safety, or sandboxing. Hosts must admit only explicitly trusted publishers before invoking this materializer. Digestless resolution remains fail-closed; no latest-version or inventory-order selection is permitted.


## Semantic provider-selection evidence handoff

A sibling-source audit has narrowed one remaining cross-repository seam. Experiences' `ExperienceManifestResolver.Resolve` is the authoritative pure resolver: it returns both `CapabilitySelections` and a dependency-first `OrderedArtifacts` closure. It performs no repository IO, assembly loading, or host selection. AnyApp's `CanonicalExperiencePublicationAdapter.ResolvePortableProjection` already calls that resolver and returns an in-memory `CanonicalExperiencePortableProjection` containing the portable launch document, the exact capability selections, and the ordered artifact identities. The selected provider artifacts are also included as explicit content-pinned portable roots.

That evidence does not yet survive the full portable launch path. AnyApp's serialized `PortableExperienceManifest` stores roots and resolved configuration snapshots, but not the selection records. Its normal `ComposePortableAsync` path passes the portable roots and verified platform binding set to FSM_COS. FSM_COS `PortableRuntimeManifest` likewise carries roots, runtime identity, optional context, and intent; the current `RuntimeAssembly` retains loaded bundles, arbitration rounds, intent, and resolved configuration, but not the Experiences capability-selection records. Therefore, successful provider selection and artifact composition are proven, while post-composition inspection/audit of *why* each semantic provider was selected is not.

Ownership remains split: Experiences owns requirement matching and selection evidence; MicroBundleRepository owns immutable artifact retrieval and byte verification; AnyApp owns its serialized portable launch document and host adapter; FSM_COS owns composition and the RuntimeAssembly evidence boundary. Any persisted or runtime evidence projection must be agreed at those owner boundaries rather than duplicated in Laboratories. This is separate from MicroBundleDomain #20's still-unimplemented inherited ontology contribution/provenance model, and separate again from #19's scheduling-intent contract. Provider IDs, dependency order, and loaded bundle order are not substitutes for effective semantic contributions or executable work declarations.

Coordination: [AnyApp #65](https://github.com/TrentBest/AnyApp/issues/65), [FSM_COS #48](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/48), [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74), and [MicroBundleDomain #20](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/20). No new Labs adapter or speculative public contract is introduced by this checkpoint.


## Verified repository-backed consumer proof

The Labs test `PortableAssembly_RoundTripsThroughFilesystemRepositoryAndRestCatalog_BeforeFsmCosComposition` runs the MicroBundleRepository REST host with `Repository:Mode=Local` and a test publisher key. It writes the test assembly artifact through `RestMicroBundleRepository.PutAsync`; authors and stores an Experiences-contract `ExperienceManifest` through `RestExperiencePublisher`; publishes its immutable address; retrieves the published address and exact bytes through `RestExperienceClient`; parses the manifest; and resolves the authored root plus a separately published semantic-capability provider artifact. `ExperienceManifestResolver.Resolve` selects that provider and returns the exact two-artifact closure. Both artifacts are retrieved by digest-pinned identity, materialized, and composed through FSM_COS. The Experience ID is a test fixture only, not a production reservation. The passing [.NET workflow #52427946973](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/52427946973) is the current evidence checkpoint. The provider fixture proves selection and composition plumbing only; it is not a production semantic-behavior proof. This remains a local integration proof, not a production trust/sandbox claim, an FSM_Execution handoff, or a five-host conformance result.
