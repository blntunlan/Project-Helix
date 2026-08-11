# Assembly Boundaries

Owner: Architecture. Canonical artifacts: `Assets/**/*.asmdef`. Update this file whenever an assembly or reference changes.

| Assembly | May reference | Responsibility |
| --- | --- | --- |
| `Helix.Core` | none | Pure contracts, IDs, events, and value types |
| `Helix.Gameplay` | Core, Input System | Player and game rules |
| `Helix.Presentation` | Core, Gameplay | UI, camera, audio, VFX, and animation adapters |
| `Helix.Infrastructure` | Core | Save, input, platform, and asset adapters |
| `Helix.Bootstrap` | all runtime layers | Concrete construction and application lifecycle |
| `Helix.Editor` | runtime assemblies | Editor-only tools and validators |
| `Helix.Tests.*` | tested runtime assemblies | EditMode and PlayMode verification |

Dependencies point inward toward contracts. Gameplay must not reference Presentation, Infrastructure implementations, Bootstrap, Editor, or Tests. Presentation must not define gameplay rules. Infrastructure must not own gameplay state. Bootstrap is the only runtime assembly allowed to construct the complete object graph.

Do not add an assembly for folder organization alone. Add one only when it enforces a meaningful dependency, platform, test, or compilation boundary. Circular references and cross-system `Find*` lookups are prohibited.
