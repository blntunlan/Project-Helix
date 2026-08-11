# Application Lifecycle

Owner: Architecture. Canonical artifacts: `Assets/Scripts/Core/ApplicationLifecycle.cs` and `Assets/Scripts/Bootstrap/HelixApplicationRoot.cs`. Update this document whenever lifecycle states or composition ownership change.

`HelixApplicationRoot` is created before the first scene and survives scene transitions. It is the only runtime composition root: concrete systems are constructed there and passed to `ApplicationLifecycle`. Gameplay code must not locate services through global state or scene searches.

Systems use a stable `SystemId` and the lifecycle below:

```text
Created -> Initialized -> Running -> Stopped
                            ^          |
                            |----------|
Any non-disposed state -> Disposed
```

Initialization and start occur in registration order. Stop and dispose occur in reverse order so dependants shut down before their dependencies. Duplicate IDs are rejected. Disposal is idempotent; invalid initialization/start transitions throw immediately.
