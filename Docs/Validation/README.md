# Validation

Owner: Build/QA. Canonical artifacts: `Scripts/Validate.ps1`, Unity test assemblies, test XML, and Windows build output. Update this document when a validation gate or command changes.

Close Unity before running the complete M0 gate:

```powershell
.\Scripts\Validate.ps1
```

The script runs EditMode tests, PlayMode scene smoke tests, and a strict Windows development build with Unity `6000.5.3f1`. Reports are written to `TestResults/`; the player is written to `Builds/Windows/`. Both directories are generated evidence and remain ignored by Git.

Use `-SkipBuild` only for a focused test pass. A milestone may close only after the full command succeeds and the Unity Console contains no new project-owned error.
