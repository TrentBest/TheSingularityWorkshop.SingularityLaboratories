# Hermit integration

**Status: companion presence preview and the first host-neutral discovery projection are implemented; live host integration is not connected.** The owner-side integration boundary is tracked in [issue #8](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/8).

## Why Hermit belongs here

Hermit can be a visitor, collaborator, and assistant to a researcher inside a Singularity Laboratory. It can help people explore laboratory capabilities, understand definitions and evidence, prepare questions, and draft campaign proposals.

Hermit remains a separate companion runtime. The Laboratory must not own Hermit's identity, memory, planning, agency, or creator relationship. Conversely, Hermit must not become the owner of laboratory definitions, experiments, instruments, scientific models, or run provenance.

## Ownership

| Concern | Owner |
|---|---|
| Companion identity, agency, memory, planning, proposals | Hermit |
| Laboratory, facility, instrument, experiment, campaign, result, scientific provenance | Singularity Laboratories |
| Physical models and numerical observations | Physics and the owning scientific model |
| Authentication, tenancy, permissions, approval, enforcement | Trusted host |
| Navigation and presentation | Hosting experience |

A staff assignment is responsibility metadata, not permission. A character/person identifier is not a tenant or security principal. An illustrative facility or instrument is not a live service or measurement.

## Current campus presentation

The campus page now includes a Hermit companion-presence panel with a link to Hermit's browser experience and an explicit integration status. It is a launch/presentation surface only:

- It does not embed a running Hermit session.
- It does not share identity, memory, or session state.
- It does not claim that a live Laboratory catalog is connected.
- It does not authorize reservations, campaign changes, or experiment execution.

This distinction is deliberate. A visual link is not a host adapter.

## Target integration

1. A trusted host supplies a versioned, read-only projection of Laboratory identities, facilities, capabilities, and evidence disclosures.
2. Hermit consumes that projection and can inspect only the real identities and operations declared by the Laboratory.
3. Hermit may submit an immutable proposal bound to the exact catalog revision, laboratory/capability identity, host session, and monotonic sequence.
4. The trusted host independently authenticates the caller, checks current authorization and approval, and forwards approved work to the Laboratory's existing admission/workflow path.
5. The Laboratory returns its authoritative result/run identity and provenance. Hermit can explain that evidence but cannot alter it.

The first state-changing candidate should be preparing/exporting a campaign draft. Experiment execution, reservations, physical equipment, and billing remain outside the first slice.

## Integration contract and evidence

Hermit's companion-side contract is being developed in [TheSingularityWorkshop.Hermit](https://github.com/TrentBest/TheSingularityWorkshop.Hermit), documented in its [Laboratory integration contract](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/blob/development/docs/SINGULARITY_LABORATORY_INTEGRATION.md).

The owner-side questions are recorded in [Singularity Laboratories issue #8](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/8): canonical read-only projections, safe first proposal target, mounting point, and version compatibility.

The discovery projection is the canonical owner-side read-only starting point. A host adapter, explicit availability/session envelope, and Hermit consumer integration remain necessary before the integration is called live.
