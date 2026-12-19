# First-person semantic input integration

## Purpose

The first-person orientation is a real Laboratories visitor interaction, so its input path must distinguish source events from application meaning. The browser prototype now follows the consumer mapping demonstrated by [FSM_UserIO's compile-verified first-person host sample](https://github.com/TrentBest/FSM_UserIO/tree/development/samples/FirstPersonInteractionHostSample).

This is a browser-local teaching adapter. It does **not** load the FSM_UserIO .NET assembly, connect to a trusted remote host, or authorize domain operations. The corresponding .NET sample is the compile-verified proof that the current development-source contracts can carry the same semantic channels.

## Mapping

| Source event | Semantic intent | Application effect |
|---|---|---|
| Keyboard WASD and Up/Down arrow down/up | `workshop.navigation.move` | Host updates held movement state |
| Touch movement down/release | `workshop.navigation.move` | Same host movement state as keyboard |
| Pointer relative motion / arrow look / touch look | `workshop.navigation.look` | Host validates finite degree deltas, then converts to the raycaster's radian yaw independently |
| Keyboard Enter/E or touch interact | `workshop.navigation.inspect` | Host checks proximity before opening a station |

Each browser-local envelope carries a descriptive source observation, expression, correlation ID, participant label, and a versioned consumer payload (`fsm-userio.first-person-navigation.v1`). These values are not authenticated identity. The payload schema belongs to this Laboratories consumer; it is not a new FSM_UserIO core type.

## Authority and lifecycle

- The browser source adapter translates keyboard, pointer, and touch events; it does not define laboratory meaning.
- The local page host validates the consumer payload and applies navigation to its own player state.
- Station inspection is a separate semantic action and is rejected when no station is within interaction range.
- Window blur and document visibility loss release held movement; touch pointer cancellation, release, leave, and lost capture also stop movement.
- The renderer/simulation receives the host's current player state. FSM_UserIO does not own player state, camera state, collision, physics, or simulation execution.
- A static Pages client is untrusted. This local prototype has no privileged backend and makes no claim of remote authorization or live C# execution.

## Evidence ladder

1. **Browser teaching path:** source events are mapped into semantic envelopes and applied by a local host in `docs/first-person.html`.
2. **Contract consumer:** FSM_UserIO's [.NET 10 sample](https://github.com/TrentBest/FSM_UserIO/tree/development/samples/FirstPersonInteractionHostSample) compiles against the development project and self-tests keyboard/touch convergence, independent look, deterministic replay, invalid-value rejection, source-loss stop, and host-gated inspection.
3. **Future trusted host:** any real experiment dispatch or protected action must cross a separately hosted boundary that authenticates, validates, authorizes, and returns explicit feedback. No browser event or semantic intent is authority.
4. **Future custom-stack host:** platform lifecycle and input remain host-owned; Renderer/Visualize own observer-relative portrayal and execution. The browser raycaster is not that integration.

## Cross-repository coordination

- [FSM_UserIO issue #15](https://github.com/TrentBest/FSM_UserIO/issues/15) owns the real first-person semantic consumer contract and its acceptance.
- [Laboratories issue #12](https://github.com/TrentBest/TheSingularityWorkshop.SingularityLaboratories/issues/12) owns the scientific source-to-Renderer-to-Visualize vertical slice.
- [StoryBuilder issue #32](https://github.com/TrentBest/StoryBuilder/issues/32) owns the authored visitor journey and arrival continuity.

This integration adds no dependency to Laboratories domain assemblies and does not change the published FSM_UserIO Alpha 1 package. No NuGet release is implied.
