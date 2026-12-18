# Experiment Provider Specimens

**Status:** architecture specimens. The electrical/thermal specimen is source-backed by the existing adapter and declaration. The secure-door specimen is a proposed, deliberately different experiment; it is not yet an implemented model or a registered MicroBundle.

These specimens demonstrate one reusable rule: an experiment declares what it needs, while the trusted host separately reports what actually resolved, loaded, and executed for a particular run.

## Specimen C — fictional shrink-ray incident

**Kind:** deterministic categorical teaching experiment; not a physical or biological model.

The Laboratories domain implementation is `src/SingularityLaboratories/Experiments/ShrinkRayExperiment.cs`. It models three mutually exclusive, exhaustive outcomes:

| Outcome | Theoretical probability | Fictional consequence |
|---|---:|---|
| Target shrinks | 1/3 | The selected animal target shrinks; the investigator remains normal-sized. |
| Player shrinks | 1/3 | The ray backfires and reduces the investigator to ant scale. |
| Player/animal fusion | 1/3 | The investigator enlarges and fuses with the exact animal selected before activation. |

The C# model exposes a canonical `CreateDefinition()` using the existing `ExperimentDefinition` contract at `ConceptDemonstration` validation level, with explicit fictional assumptions and limitations. It also exposes exact rational probability metadata, a deterministic seeded xorshift32 selection path, a forced-outcome seam for tests, and a batch report containing seed, sample size, category counts, empirical proportions, and absolute deviations. The generator's non-zero state cycle has length (2^{32}-1), divisible by three; mapping its states modulo three therefore assigns equal counts across a complete cycle. This is a property of the specified pseudorandom model, not evidence about any real apparatus.

The selected animal is an explicit immutable input and is retained in each trial/batch report. Game-specific scale traversal, animal behavior, fusion visuals, and destruction mechanics belong to GameSystems; StoryBuilder owns the authored reveal and visitor continuity. The standalone `docs/shrink-ray.html` page is a browser teaching presentation and remains separate from the C# domain implementation.

Verification: `tests/SingularityLaboratories.Tests/ShrinkRayExperimentTests.cs` covers all three forced categories, exact rational metadata, deterministic replay, seeded sample convergence, provenance, and invalid inputs. Exact implementation-head [.NET run #655](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/actions/runs/50225056349) passed **189 tests, 0 failed, 0 skipped**, including persistence, FSM_Execution, Physics, and MicroBundle adapter builds.

## Specimen A — electrical-to-thermal coupling

**Kind:** physical model coupling.

The current adapter invokes Physics models directly. Its experiment declaration identifies the electrical and thermodynamic capabilities and exact model versions consumed. It does not claim that a Physics MicroBundle is executing, because this adapter path does not currently resolve those models through one.

Dashboard sections:
- Physics consumed: electrical resistive-load capability; lumped thermodynamic state capability.
- MicroBundle requirements: none declared for the current direct-reference adapter path.
- Runtime observations: empty until a host reports actual MicroBundle activity for a concrete run.
- Configuration: voltage, resistance/load, thermal mass/heat capacity, initial temperature, and model-specific parameters when exposed by the model.
- Provenance: exact experiment/model versions, immutable configuration, run identity, assumptions, limitations, outputs.

This is the baseline specimen for a scientific experiment that consumes Physics directly.

## Specimen B — secure laboratory door

**Kind:** security and gesture-recognition experiment.

This is intentionally not another Physics model. It evaluates whether a fictional laboratory access policy accepts a player's presented evidence under a configured challenge. It can consume multiple non-Physics providers:

| Capability category | Declared role | Dashboard evidence |
|---|---|---|
| Mechanical access challenge | Abstract lock interaction and door state | Challenge rules, attempts, elapsed simulation time, result |
| Gesture recognition | Interpret an in-game hand/body gesture | Gesture provider identity/version, confidence policy, accepted/rejected event |
| Identity verification | Compare a synthetic in-game identity claim with the authorized role | Identity provider identity/version, match result, reason code |
| Cryptographic freshness | Validate a fictional rotating challenge token | Challenge identifier, freshness result, replay rejection result |
| Physics (optional) | Model a physical door/actuator only if the experiment actually consumes such a model | Exact Physics capability/model/version and relevant parameters |

No stable production bundle IDs or provider IDs are assigned by this specimen. They must be sourced from the actual provider registries and composition manifests before being added to a production experiment definition.


The current Gestures repository already supplies useful primitives for this path:
- `GestureDefinition` describes the reusable gesture procedure.
- `GestureOffer` lets a provider declare required actor capabilities and semantic anchors.
- `GestureOfferSelector.Evaluate` deterministically separates eligible offers from rejected offers and explains missing capabilities/anchors.
- `GestureEvaluator` evaluates a gesture definition on a host-supplied timeline using deterministic samples.
- `GestureObservationEvent` records a host-reported occurrence without asserting that the participant achieved a physical goal.

These are good building blocks for a security-door gesture challenge. They are not an authentication system: an eligible offer is not proof that the gesture was performed, and a recognized gesture is not authorization. The trusted security policy must consume the resulting evidence, apply the configured access rule, and emit its own decision/audit event. The host must report which concrete Gesture provider/MicroBundle was actually selected and invoked for the experiment RunId.

### Example experiment progression

1. **Basic lock:** only the abstract mechanical challenge is active. No Gesture or biometric provider is implied.
2. **Gesture-assisted access:** add a registered Gesture provider requirement. The dashboard reports the configured gesture policy separately from the host's actual provider observations.
3. **Multi-factor fictional access:** add synthetic identity and rotating challenge-response providers. Retina/palm are fictional signals or generated tokens; never collect a player's real biometric data.
4. **Adaptive security:** add staff role, time window, facility zone, and risk policy. The experiment explains which evidence contributed to the decision.

The player-facing challenge is a game mechanic, not a real-world lock-picking, biometric-bypass, or cryptographic-attack tutorial.

### Dashboard distinction

- **Declared:** what this experiment requires by design.
- **Resolved:** what the composition host selected.
- **Loaded:** what the host actually loaded.
- **Executing:** what the execution host reports running.
- **Completed / failed / skipped:** terminal or intentionally bypassed lifecycle facts.
- **Not observed:** no authoritative runtime event has been supplied; this is not proof of absence.

Unexpected runtime providers must remain visible. A declared provider with no matching observation is not silently promoted to “loaded”; an observed but undeclared provider is not silently hidden.

## Acceptance rules shared by both specimens

- Every runtime observation belongs to one concrete non-empty RunId.
- A dashboard without a RunId is an authoring preview and contains no runtime observations.
- Declarations and observations retain exact version and provider identity.
- The dashboard does not infer runtime execution from a project reference, package dependency, manifest declaration, or experiment definition.
- A settings change creates a new configuration/run; historical run evidence remains immutable.
- The provider's owning repository remains authoritative for its behavior and version semantics.
- The host is authoritative for what it actually resolved, loaded, and executed.

## Ownership

- Singularity Laboratories owns experiment declarations, scientific/security experiment context, dashboard projection, and run provenance.
- Physics owns physical laws and physical models.
- Gestures owns gesture vocabulary, temporal recognition, and gesture-provider behavior.
- FSM_COS owns MicroBundle composition and actual loaded assembly identity.
- FSM_Execution owns execution lifecycle and run events.
- The trusted host owns access enforcement, secrets, and authorization.
- Renderer/Visualize own presentation, not evidence or authority.
