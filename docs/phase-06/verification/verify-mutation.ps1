$ErrorActionPreference = 'Stop'
$repo = 'C:\Users\migue\RiderProjects\Crynxsoft_Solution'
$sdk = 'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\dotnet-sdk\dotnet.exe'
$records = 'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\phase06\docs\phase-06\verification'
$source = Join-Path $repo 'Core\Tuning.cs'
$original = [IO.File]::ReadAllBytes($source)
$before = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
Set-Location -LiteralPath $repo
& $sdk run --project checks/Crynxsoft.Checks.csproj -- --drone-only 2>&1 | Tee-Object -FilePath (Join-Path $records 'patrol-original-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Original patrol suite failed.' }
try {
    $text = [IO.File]::ReadAllText($source)
    $needle = 'public const float DronePatrolSpeed = 150f;'
    if (($text.Split($needle).Length - 1) -ne 1) { throw 'Expected exactly one production speed constant.' }
    [IO.File]::WriteAllText($source, $text.Replace($needle, 'public const float DronePatrolSpeed = 0f;'))
    $brokenHash = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
    & $sdk run --project checks/Crynxsoft.Checks.csproj -- --drone-only '--filter=Complete patrol cycle production defaults' 2>&1 | Tee-Object -FilePath (Join-Path $records 'patrol-mutation-fail.txt')
    $failureExit = $LASTEXITCODE
    $failure = Get-Content -LiteralPath (Join-Path $records 'patrol-mutation-fail.txt') -Raw
    if ($failureExit -eq 0 -or !$failure.Contains('Drone must move away from its starting position')) { throw 'Mutation did not fail for the intended movement assertion.' }
}
finally { [IO.File]::WriteAllBytes($source, $original) }
$after = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
if ($before -ne $after) { throw 'Source restoration hash mismatch.' }
@("Original SHA256: $before", "Mutated SHA256: $brokenHash", "Restored SHA256: $after", "Mutation exit: $failureExit", 'Original bytes restored: True') | Set-Content -LiteralPath (Join-Path $records 'mutation-restoration.txt')
& $sdk run --project checks/Crynxsoft.Checks.csproj -- --drone-only 2>&1 | Tee-Object -FilePath (Join-Path $records 'patrol-restored-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Restored patrol suite failed.' }
& $sdk run --project checks/Crynxsoft.Checks.csproj 2>&1 | Tee-Object -FilePath (Join-Path $records 'all-restored-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Full restored suite failed.' }
& $sdk build Crynxsoft_Solution.slnx --no-restore 2>&1 | Tee-Object -FilePath (Join-Path $records 'final-build.txt')
if ($LASTEXITCODE -ne 0) { throw 'Final build failed.' }
