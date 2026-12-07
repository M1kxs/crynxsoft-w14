$ErrorActionPreference = 'Stop'
$repo='C:\Users\migue\RiderProjects\Crynxsoft_Solution'
$sdk='C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\dotnet-sdk\dotnet.exe'
$records='C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\phase07\docs\phase-07\verification'
Set-Location -LiteralPath $repo
$source=Join-Path $repo 'Core/GameSession.cs'
$original=[IO.File]::ReadAllBytes($source)
$before=(Get-FileHash -LiteralPath $source).Hash
& $sdk run --project checks/Crynxsoft.Checks.csproj -- --session-only '--filter=Authoritative restart restores player position' 2>&1 | Tee-Object -FilePath (Join-Path $records 'restart-original-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Correct restart test failed.' }
try {
 $text=[IO.File]::ReadAllText($source)
 $needle='Player.Reset(Level.SpawnPosition, Level.Platforms, keyboard);'
 if (!$text.Contains($needle)) { throw 'Expected authoritative reset call not found.' }
 [IO.File]::WriteAllText($source,$text.Replace($needle,'Player.Reset(Level.SpawnPosition + new Vector2(1f, 0f), Level.Platforms, keyboard);'))
 $mutated=(Get-FileHash -LiteralPath $source).Hash
 & $sdk run --project checks/Crynxsoft.Checks.csproj -- --session-only '--filter=Authoritative restart restores player position' 2>&1 | Tee-Object -FilePath (Join-Path $records 'restart-mutation-fail.txt')
 $failureExit=$LASTEXITCODE
 $failure=Get-Content -LiteralPath (Join-Path $records 'restart-mutation-fail.txt') -Raw
 if ($failureExit -eq 0 -or !$failure.Contains('Restart must restore exact player spawn')) { throw 'Mutation did not fail for intended assertion.' }
} finally { [IO.File]::WriteAllBytes($source,$original) }
$after=(Get-FileHash -LiteralPath $source).Hash
if ($before -ne $after) { throw 'Exact restoration mismatch.' }
@("Original GameSession SHA256: $before","Mutated GameSession SHA256: $mutated","Restored GameSession SHA256: $after","Mutation exit: $failureExit",'Exact original source bytes restored: True') | Set-Content -LiteralPath (Join-Path $records 'restart-restoration.txt')
& $sdk run --project checks/Crynxsoft.Checks.csproj -- --session-only '--filter=Authoritative restart restores player position' 2>&1 | Tee-Object -FilePath (Join-Path $records 'restart-restored-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Restored restart failed.' }
& $sdk run --project checks/Crynxsoft.Checks.csproj 2>&1 | Tee-Object -FilePath (Join-Path $records 'all-final-pass.txt')
if ($LASTEXITCODE -ne 0) { throw 'Final checks failed.' }
& $sdk build Crynxsoft_Solution.slnx --no-restore 2>&1 | Tee-Object -FilePath (Join-Path $records 'final-build.txt')
if ($LASTEXITCODE -ne 0) { throw 'Final build failed.' }
