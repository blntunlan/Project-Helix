[CmdletBinding()]
param(
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$projectPath = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$unityCli = Get-Command unity -ErrorAction Stop
$resultsPath = Join-Path $projectPath 'TestResults'

if (Test-Path -LiteralPath (Join-Path $projectPath 'Temp\UnityLockfile')) {
    throw 'Project Helix is open in Unity. Close the Editor before running headless validation.'
}

New-Item -ItemType Directory -Path $resultsPath -Force | Out-Null

function Invoke-UnityStep {
    param(
        [Parameter(Mandatory)]
        [string]$Name,
        [Parameter(Mandatory)]
        [string[]]$Arguments
    )

    Write-Host "[Project Helix] $Name"
    & $unityCli.Source @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Name failed with exit code $LASTEXITCODE."
    }
}

Invoke-UnityStep -Name 'EditMode tests' -Arguments @(
    'test', $projectPath,
    '--editor-version', '6000.5.3f1',
    '--mode', 'EditMode',
    '--output', (Join-Path $resultsPath 'EditMode.xml'),
    '--timeout', '600',
    '--format', 'json',
    '--no-banner'
)

Invoke-UnityStep -Name 'PlayMode tests' -Arguments @(
    'test', $projectPath,
    '--editor-version', '6000.5.3f1',
    '--mode', 'PlayMode',
    '--output', (Join-Path $resultsPath 'PlayMode.xml'),
    '--timeout', '600',
    '--format', 'json',
    '--no-banner'
)

if (-not $SkipBuild) {
    Invoke-UnityStep -Name 'Windows development build' -Arguments @(
        'build', $projectPath,
        '--editor-version', '6000.5.3f1',
        '--target', 'StandaloneWindows64',
        '--execute-method', 'ProjectHelix.Editor.ProjectBuild.BuildWindowsDevelopment',
        '--output-path', (Join-Path $projectPath 'Builds\Windows\ProjectHelix.exe'),
        '--allow-dirty-build',
        '--format', 'json',
        '--no-banner'
    )
}

Write-Host '[Project Helix] Validation succeeded.'
