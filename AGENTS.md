# Repository Guidelines

## Project Structure & Module Organization

This is a Unity 6 project (`6000.5.3f1`) using URP. Runtime code is split across `Assets/Scripts/Core/`, `Gameplay/`, `Presentation/`, `Infrastructure/`, and `Bootstrap/`; dependency rules are documented in `Docs/Architecture/ASSEMBLIES.md`. Editor automation belongs in `Assets/Editor/`. Scenes are stored in `Assets/Scenes/`, render assets in `Assets/Settings/`, package declarations in `Packages/`, and Unity configuration in `ProjectSettings/`.

Keep runtime code out of `Editor` folders. Place pure contracts and lifecycle rules in Core, game rules in Gameplay, visual/audio adapters in Presentation, platform adapters in Infrastructure, and object-graph construction in Bootstrap. Put tests under `Assets/Tests/EditMode/` or `Assets/Tests/PlayMode/`. Commit every Unity asset with its `.meta` file. Do not edit generated `.csproj` or `.sln` files.

## Build, Test, and Development Commands

```powershell
.\Scripts\Validate.ps1
unity test . --editor-version 6000.5.3f1 --mode EditMode --output TestResults\EditMode.xml
unity test . --editor-version 6000.5.3f1 --mode PlayMode --output TestResults\PlayMode.xml
```

The first command runs the complete EditMode, PlayMode, and Windows development-build gate. Close the Editor first; the script rejects a locked project instead of starting dueling Unity processes.

## Coding Style & Naming Conventions

Use four-space indentation and Allman braces. Keep one public type per file and match file/type names. Use `PascalCase` for types, methods, and properties; `camelCase` for locals and private fields; and the `ProjectHelix.<Area>` namespace pattern. Prefer `[SerializeField] private` over public mutable fields. Keep `MonoBehaviour` classes thin and move reusable rules into plain C# types. No formatter or linter is configured, so preserve the existing style.

## Testing Guidelines

Tests use Unity Test Framework/NUnit. `ApplicationLifecycleTests` covers deterministic lifecycle rules; `SampleSceneSmokeTests` verifies the playable scene and composition root. Add EditMode tests for pure rules and PlayMode tests for scene, input, and lifecycle integration. Name fixtures `FeatureNameTests` and methods `Method_State_ExpectedResult`. New gameplay systems must include focused tests and leave the Console free of project-owned warnings or errors.

## Commit & Pull Request Guidelines

No Git history is currently available, so use imperative Conventional Commit subjects, for example `feat(power): add circuit state contract`. Keep commits focused and include related `.meta` files. Pull requests should describe player-visible behavior, list validation performed, link the relevant task/decision, and include screenshots or a short clip for scene, UI, lighting, or VFX changes. Never commit `Library/`, `Temp/`, `Logs/`, `obj/`, IDE settings, builds, or secrets.
