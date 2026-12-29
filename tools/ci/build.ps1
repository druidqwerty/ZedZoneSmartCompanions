#requires -Version 7.2
[CmdletBinding(DefaultParameterSetName='Check')]
param(
    [Parameter(Mandatory, ParameterSetName='Generate')][switch]$Regenerate,
    [Parameter(ParameterSetName='Generate')][string]$BepInEx,
    [Parameter(Mandatory, ParameterSetName='Release')][ValidatePattern('^v\d+\.\d+\.\d+$')][string]$ReleaseTag,
    [Parameter(ParameterSetName='Release')][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$work = (New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) "sc-build-$([guid]::NewGuid())")).FullName
if ($OutputDirectory) { $OutputDirectory = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory) }
else { $OutputDirectory = "$work/artifacts" }
Write-Host "Isolated workspace: $work"
function Run([string]$program, [string[]]$arguments) {
    & $program @arguments
    if ($LASTEXITCODE -ne 0) { throw "$program exited with $LASTEXITCODE" }
}
function Compare-Dll([string]$expected, [string]$actual) {
    $want = (Get-FileHash -LiteralPath $expected -Algorithm SHA256).Hash
    $got = (Get-FileHash -LiteralPath $actual -Algorithm SHA256).Hash
    if ($want -cne $got) { throw "Rebuild differs: expected $want, compiled $got. Do not release." }
    Write-Host "Identical SHA-256: $got"
}
function Copy-Input([string]$relative) {
    $target = Join-Path "$work/public" $relative
    [IO.Directory]::CreateDirectory((Split-Path -Parent $target)) | Out-Null
    Copy-Item -LiteralPath (Join-Path $root $relative) -Destination $target
}
Push-Location $work
try {
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
    $env:DOTNET_NOLOGO = '1'
    $env:NUGET_PACKAGES = "$work/packages"
    '{"sdk":{"version":"8.0.427","rollForward":"disable"}}' | Set-Content global.json
    '<configuration><packageSources><clear/></packageSources></configuration>' | Set-Content NuGet.Config
    if ((dotnet --version) -ne '8.0.427') { throw 'Install .NET SDK 8.0.427' }
    $sdk = dotnet --list-sdks | Where-Object { $_ -match '^6\.0\.428 \[(.*)\]$' } | Select-Object -First 1
    if ($sdk -notmatch '^6\.0\.428 \[(.*)\]$' -or !$sdk) { throw 'Install .NET SDK 6.0.428 (same dotnet root)' }
    $framework = (Resolve-Path "$($Matches[1])/../packs/Microsoft.NETCore.App.Ref/6.0.36/ref/net6.0").Path
    $sdkCecil = (Resolve-Path "$($Matches[1])/6.0.428/Sdks/Microsoft.NET.ILLink.Tasks/tools/net6.0/Mono.Cecil.dll").Path
    if ((Get-FileHash $sdkCecil).Hash -ne '339CBAC380B7B5429A3502F1D86F08EF5A4038D0BA327039724CFB557C286852') {
        throw 'Unexpected SDK Cecil. Review the SDK before updating the pinned hash.'
    }
    $public = "$work/public"
    $src = "$public/src/SmartCompanions"
    $refs = "$work/references"
    $api = "$PSScriptRoot/api"
    $dll = "$src/bin/SmartCompanions.dll"
    $project = "$src/SmartCompanions.csproj"
    $build = @('-c', 'Release', '-p:NuGetAudit=false', '-p:IncludeSourceRevisionInInformationalVersion=false')
    Copy-Input 'src/SmartCompanions/SmartCompanions.csproj'
    Copy-Input 'tools/normalize_assembly_refs.ps1'
    Copy-Item "$root/src/SmartCompanions/*.cs" $src
    if (Get-ChildItem "$root/src/SmartCompanions" -Directory | Where-Object { $_.Name -notin 'bin','obj' }) {
        throw 'Review new project subdirectories before copying sources.'
    }
    Copy-Item "$PSScriptRoot/Contracts.cs*" $work
    Run dotnet (@('build','Contracts.csproj') + $build)
    $tool = "$work/bin/Release/net8.0/Contracts.dll"
    if ($Regenerate) {
        if ($env:CI -eq 'true') { throw 'Regeneration is local only.' }
        $api = "$work/api"
        if (!$BepInEx) { $BepInEx = Join-Path ([xml](Get-Content -Raw $project)).Project.PropertyGroup.GameRoot 'BepInEx' }
        $BepInEx = (Resolve-Path $BepInEx).Path
        Run dotnet @($tool, 'extract', $src, $api, $BepInEx, $framework)
        Copy-Item $public "$work/installed" -Recurse
        Run dotnet (@('build', "$work/installed/src/SmartCompanions", "-p:BepInExCore=$BepInEx/core/", "-p:InteropDir=$BepInEx/interop/") + $build)
    }
    Run dotnet @($tool, 'emit', $src, $api, $refs, $framework)
    # Modify only this temporary project: omit unused dependencies; never resolve anything in GameRoot.
    $xml = [xml](Get-Content -Raw $project)
    foreach ($node in @($xml.SelectNodes('//Reference'))) {
        if (!(Test-Path -LiteralPath "$refs/$($node.Include).dll")) { $node.ParentNode.RemoveChild($node) | Out-Null }
    }
    $xml.Save($project)
    Run dotnet (@('build', $project, "-p:CecilPath=$sdkCecil", "-p:GameRoot=$work/empty/", "-p:BepInExCore=$refs/", "-p:InteropDir=$refs/") + $build)
    if ($Regenerate) {
        Compare-Dll "$work/installed/src/SmartCompanions/bin/SmartCompanions.dll" $dll
        [IO.Directory]::CreateDirectory("$PSScriptRoot/api") | Out-Null
        foreach ($file in Get-ChildItem "$PSScriptRoot/api" -Filter '*.cs') {
            if (!(Test-Path -LiteralPath "$api/$($file.Name)")) { throw "Review and remove stale declaration: $file" }
        }
        Copy-Item "$api/*.cs" "$PSScriptRoot/api/"
        Write-Host 'Updated declarations after comparison. Review the diff before committing.'
        return
    }
    if ($ReleaseTag) { Compare-Dll "$root/workshop/Contents/SmartCompanions/SmartCompanions.dll" $dll }
    Copy-Input 'tools/ControlTests/ControlTests.csproj'
    Copy-Item "$root/tools/ControlTests/*.cs" "$public/tools/ControlTests/" -ErrorAction Stop
    Run dotnet (@('run', '--project', "$public/tools/ControlTests/ControlTests.csproj") + $build)
    if (!$ReleaseTag) { return }
    $version = $ReleaseTag.Substring(1)
    foreach ($file in @('tools/package_release.py', 'workshop/Contents/SmartCompanions/mod.json',
        'README.md', 'README_RU.md', 'README_CN.md', 'LICENSE', 'docs/preview.png',
        "docs/verification-$version.md", "docs/RELEASE_NOTES_$version.md")) { Copy-Input $file }
    Run python @('-I', "$public/tools/package_release.py", $version, $dll)
    $zip = "$public/dist/ZedZoneSmartCompanions-$version.zip"
    Run python @('-I', "$PSScriptRoot/verify.py", $version, $dll, $zip)
    New-Item -ItemType Directory -Path $OutputDirectory | Out-Null
    $sums = foreach ($path in @($dll, $zip)) {
        $name = Split-Path $path -Leaf
        Copy-Item -LiteralPath $path -Destination $OutputDirectory
        (Get-FileHash -LiteralPath "$OutputDirectory/$name").Hash.ToLowerInvariant() + '  ' + $name
    }
    [IO.File]::WriteAllText("$OutputDirectory/SHA256SUMS.txt", ($sums -join "`n") + "`n")
    Write-Host "Verified artifacts: $OutputDirectory"
    $sums
} finally { Pop-Location }
