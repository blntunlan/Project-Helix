# Project Helix

Project Helix is a Unity 6 first-person systemic-infiltration vertical slice for Windows. The player reroutes facility power and manipulates doors, cameras, alarms, and a security drone to escape without lethal combat.

## Requirements

- Unity Editor `6000.5.3f1`
- Git and Git LFS
- Windows development target

Open the repository through Unity Hub with the pinned Editor version. Package versions are declared in `Packages/manifest.json`; allow Unity to restore them before entering Play Mode.

## Source of Truth

- `Assets/`, `Packages/`, and `ProjectSettings/` define the implemented Unity project.
- Tests and build reports provide validation evidence.
- Notion owns product intent, design decisions, scope, and milestone status; it must link back to repository artifacts instead of duplicating implementation details.
- Generated directories such as `Library/`, `Temp/`, `Logs/`, `obj/`, IDE files, and local builds are never committed.

Contributor workflow and verified command patterns are documented in [AGENTS.md](AGENTS.md). Current production work follows M0 Engineering Foundation before gameplay feature development.

Run the complete local quality gate with Unity closed:

```powershell
.\Scripts\Validate.ps1
```
