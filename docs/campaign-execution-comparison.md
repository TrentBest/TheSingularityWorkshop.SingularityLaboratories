# Campaign execution comparison and evidence packages

## Comparing executions

A campaign definition is immutable and version-bound. Re-running that same definition can produce additional executions whose scenario outcomes need to be compared without losing the lineage of either execution.

The core contract is `ExperimentCampaignExecutionComparison.Compare(before, after)`. It accepts two complete `ExperimentCampaignExecutionRecord` values and requires matching laboratory identity/version, campaign identity/version, experiment identity/version, and model identity/version. It also verifies that the embedded immutable campaign definitions are identical: objective, ordered acceptance criteria, scenario count/order, names, kinds, rationales, and each versioned configuration schema/content type/payload. This prevents a reused campaign version from silently comparing different definitions. Each execution record independently enforces complete scenario identity and order against its own embedded definition.

For each scenario, comparison reports changes in status, configuration, or successful result. Configuration comparison includes schema version, content type, and exact payload text. Result comparison includes content type and exact payload text; SHA-256 fingerprints identify successful result bytes. Run IDs and timestamps remain in the source records but are not treated as scientific differences.

The result payload is opaque. A changed payload is changed evidence; this contract does not infer numeric meaning, uncertainty, statistical significance, causal effect, or scientific equivalence. Those interpretations require model-specific schemas and analysis methods.

## Portable campaign execution evidence

`ExperimentCampaignExecutionPackageSerializer` exports one complete `ExperimentCampaignExecutionRecord` as a portable, versioned JSON package. The payload preserves the exact campaign definition, ordered scenario outcomes, successful run records, configurations, result payloads, failure details, execution identity, and UTC timestamps.

The version-1 single-execution envelope contains the complete serialized execution record as Base64 plus a SHA-256 digest over the exact payload bytes. Import verifies JSON, format version, encoding, digest length/value using a fixed-time comparison, and reconstructs through the domain constructor.

## Multi-execution evidence bundles

`ExperimentCampaignEvidenceBundle` groups at least two distinct executions of the same campaign, laboratory, experiment, and model versions. It retains execution order and derives every pairwise `ExperimentCampaignExecutionComparison` from the included records; comparisons are reproducible outputs, not separately trusted claims.

`ExperimentCampaignEvidenceBundleSerializer` exports a version-1 manifest containing the bundle identity, UTC creation time, campaign identity/version, execution count, and one entry per execution. Each entry contains the execution identity, Base64-encoded complete execution record, and its own SHA-256 digest. The manifest itself is Base64-encoded in the outer package and protected by a separate SHA-256 digest. Import verifies the manifest and every execution payload before reconstructing the executions and validating cross-execution identity/order constraints.

The bundle is a portable, integrity-checked collection, not a digital signature, publisher identity proof, trusted timestamp, protected audit log, tamper-proof archive, or scientific-validity certificate. A party able to replace payloads and their corresponding hashes can create a different internally consistent package. Hashes provide byte-integrity checks, not authenticity or non-repudiation.

## Verification

The comparison contract is covered for equivalent repeated runs, changed run configuration/result/status, campaign identity/version mismatch, and attempts to reuse a campaign version with a changed objective, scenario configuration, or scenario count. Exact-head [.NET workflow #733](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50464251957) passed **215 tests, 0 failed, 0 skipped**, including the strict immutable-definition checks and all persistence/FSM_Execution/Physics/MicroBundle adapter builds.

The single-execution package is covered for full round-trip, deterministic export, tampering, malformed JSON, and unsupported versions. The multi-execution bundle is covered for multi-record round-trip and pairwise comparison reconstruction, deterministic export, manifest tampering, execution-payload tampering even after re-hashing the manifest, unsupported format versions, duplicate execution identities, and campaign-version mismatch. The bundle's initial exact-head run [#727](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50464002893) passed **212 tests, 0 failed, 0 skipped**; the later exact-head #733 run verifies the additional immutable-definition hardening as well.
