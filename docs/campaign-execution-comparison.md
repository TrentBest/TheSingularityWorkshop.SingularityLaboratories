# Campaign execution comparison

## Purpose

A campaign definition is immutable and version-bound. Re-running that same definition can produce a second execution whose scenario outcomes need to be compared without losing the lineage of either execution.

The core contract is `ExperimentCampaignExecutionComparison.Compare(before, after)`. It accepts two complete `ExperimentCampaignExecutionRecord` values and requires matching laboratory identity/version, campaign identity/version, experiment identity/version, and model identity/version. Both execution records already enforce complete scenario identity and order against the embedded campaign definition.

## What the comparison reports

For each scenario, the comparison reports a difference when its status changes, its configuration changes, or its successful result changes. Configuration comparison includes schema version, content type, and exact payload text. Result comparison includes content type and exact payload text; SHA-256 fingerprints are emitted for successful results so downstream evidence tooling can identify the compared bytes without copying the full result into the comparison.

Run IDs and timestamps remain in the original execution records but are deliberately not treated as scientific differences. Re-running an unchanged deterministic scenario therefore does not become a difference merely because it has a new run ID or wall-clock time.

## Scientific boundary

The result payload is opaque to this contract. A changed JSON string is reported as changed evidence; the contract does not infer numeric meaning, uncertainty, statistical significance, causal effect, or scientific equivalence. Those interpretations require model-specific schemas and analysis methods owned by the relevant scientific discipline.

A missing run is not silently treated as an empty result: scenario status changes remain visible, and the original execution records retain failure, cancellation, and not-run details.

## Evidence-package work still planned

A portable evidence package is a separate capability. It should include a versioned manifest, the exact campaign definition, both execution envelopes, referenced result payloads, and integrity hashes for every included file. Import must validate identities, hashes, schema versions, and completeness before exposing the package.

The current comparison contract is not a package serializer, signature system, trusted timestamp, protected audit log, or tamper-proof archive. Those guarantees must not be implied until separately implemented and verified.

## Verification

Focused tests cover equivalence across distinct execution/run identities and timestamps, changed opaque result detection with SHA-256 fingerprints, and rejection of a different campaign version. The exact-head [.NET workflow run #710](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50447870332) passed **198 tests, 0 failed, 0 skipped**, including the campaign-comparison tests and the persistence, FSM_Execution, Physics, and MicroBundle adapter builds.
