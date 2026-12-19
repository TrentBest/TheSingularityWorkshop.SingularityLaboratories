# Campaign execution comparison and evidence packages

## Comparing executions

A campaign definition is immutable and version-bound. Re-running that same definition can produce a second execution whose scenario outcomes need to be compared without losing the lineage of either execution.

The core contract is `ExperimentCampaignExecutionComparison.Compare(before, after)`. It accepts two complete `ExperimentCampaignExecutionRecord` values and requires matching laboratory identity/version, campaign identity/version, experiment identity/version, and model identity/version. Both execution records enforce complete scenario identity and order against the embedded campaign definition.

For each scenario, comparison reports changes in status, configuration, or successful result. Configuration comparison includes schema version, content type, and exact payload text. Result comparison includes content type and exact payload text; SHA-256 fingerprints identify successful result bytes. Run IDs and timestamps remain in the source records but are not treated as scientific differences.

The result payload is opaque. A changed payload is changed evidence; this contract does not infer numeric meaning, uncertainty, statistical significance, causal effect, or scientific equivalence. Those interpretations require model-specific schemas and analysis methods.

## Portable campaign execution evidence

`ExperimentCampaignExecutionPackageSerializer` exports one complete `ExperimentCampaignExecutionRecord` as a portable, versioned JSON package. The payload preserves the exact campaign definition, ordered scenario outcomes, successful run records, configurations, result payloads, failure details, execution identity, and UTC timestamps.

The outer package contains:
- A format version (currently version 1).
- The complete serialized execution envelope, Base64-encoded.
- A SHA-256 digest over the exact payload bytes.

Import verifies the package JSON, supported format version, Base64 encoding, digest length and value using a fixed-time comparison, and then reconstructs the execution envelope through its domain constructor. This ensures the embedded campaign identities, scenario completeness/order, run lineage, timestamps, and aggregate outcome invariants are checked before the record is returned.

The digest detects payload changes relative to the package's recorded digest. It is **not** a digital signature, publisher identity proof, trusted timestamp, protected audit log, tamper-proof archive, or scientific-validity certificate. A party able to replace both payload and digest can create a different internally consistent package. The format currently packages one complete execution envelope rather than a multi-file archive or a comparison of two executions.

## Verification

The campaign comparison and package serializers have focused NUnit coverage for repeated-run equivalence, changed configuration/result/status detection, identity/version mismatch, complete execution round-trip, deterministic export, tampered payload rejection, unsupported format versions, and malformed package JSON. Exact-head CI verification is pending for the initial package implementation.
