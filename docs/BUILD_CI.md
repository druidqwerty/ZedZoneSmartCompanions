# Rebuilding Smart Companions without the game

The [tag workflow](../.github/workflows/release.yml) compiles the full `net6.0` plugin from the tagged sources on `windows-latest`. It does **not** distribute ZED ZONE, Unity, BepInEx or runtime dependencies. The tracked [Workshop DLL](../workshop/Contents/SmartCompanions/SmartCompanions.dll) is a comparison target only. A different SHA-256 stops the release build; there is no fallback to shipping that file.

## Public reproduction

Use Windows x64, PowerShell 7.2+, Python 3.10+ and both official .NET SDKs **6.0.428** and **8.0.427** installed side by side under the same `dotnet` root. The older SDK supplies the 6.0.36 reference pack and the pinned Cecil 0.11.4 from ILLink. The newer SDK supplies MSBuild, Roslyn and the test host. The plugin still targets .NET 6. No game, NuGet feed, credentials or game-specific environment variables are needed. The workflow provisions these tools before the offline build.

From the repository root, in a clean checkout:

```powershell
# Compile and run the standalone controls/loot tests. No release approval required.
pwsh -NoProfile -File tools/ci/build.ps1

# For an approved release tag only (substitute the actual tag).
pwsh -NoProfile -File tools/ci/build.ps1 -ReleaseTag v3.3.0
```

The script prints a fresh temporary workspace. `-ReleaseTag` also compares the compiled DLL with Workshop, runs the [release packager](../tools/package_release.py) in the copy, independently checks all nine ZIP entries, and writes `SmartCompanions.dll`, `ZedZoneSmartCompanions-<version>.zip` and `SHA256SUMS.txt` in its `artifacts` directory. Use `-OutputDirectory <new-directory>` to choose an unused destination. The original project, `bin`, `obj`, Workshop tree and release reports are not edited. Temporary workspaces may be removed after review.

## What is compiled

1. [Contracts.cs](../tools/ci/Contracts.cs) emits metadata-only reference assemblies from the [declarations](../tools/ci/api). The declarations describe the names, types, selected members, necessary base types, compile-time constants and binding details used by this plugin. They are not runtime substitutes. For instance, a `nameof` method group only needs one visible overload. Reflection-only names in strings are not an inventory of runtime APIs.
2. [build.ps1](../tools/ci/build.ps1) copies the plugin sources and project outside Git, excludes unused references in that copy and points the remaining references at the temporary metadata. It uses Release, a pinned SDK, no package sources and no commit suffix in the informational version. The same [post-build normalizer](../tools/normalize_assembly_refs.ps1) runs with the SDK's Cecil path passed as an MSBuild property. It normalizes `Assembly-CSharp` to `0.0.0.0`. Neither reference files nor PDBs are packaged.
3. The [offline tests](../tools/ControlTests) compile and exercise production logic without starting the game. Game integration, actual method availability at runtime and gameplay must be checked separately on an authorized local installation. A passing CI job does not certify these.

## Maintainer: refresh declarations before tagging

After the last source/API change, with a current local interop installation and **outside CI**:

```powershell
pwsh -NoProfile -File tools/ci/build.ps1 -Regenerate
# Optional: append -BepInEx 'D:\path\to\BepInEx' (contains core and interop).
pwsh -NoProfile -File tools/ci/build.ps1
```

Regeneration uses Roslyn to bind the mod's syntax against local references, not to decompile dependencies. It selects symbols from those uses, including implicit conversions, enumerators and interpolated-string handlers. It builds the same sources twice: with installed references and their Cecil, then with the generated declarations and SDK Cecil. It only writes declarations into the repository after matching SHA-256. Review all declaration changes, including untracked files. If the extractor cannot express a new construct, fix the extractor and repeat; never substitute a binary, export a full API or bypass the comparison.

Build, test and approve the real candidate independently, update the versioned verification report and release notes, and stage the exact DLL with the standard packager. Run the `-ReleaseTag` command above and compare both hashes with the local release. Include the refreshed declarations and staged DLL in the tagged commit. The tag must be `v<major>.<minor>.<patch>` and match the project, plugin and manifest. Do not use a CI-skip directive on that commit.

## Provenance and release handoff

A `v*` tag push or manual run **on a version tag** starts the workflow. The build job has read-only repository access. Only the separate provenance job receives OIDC and attestation write permissions; it downloads the build artifact from the same run and uses `actions/attest-build-provenance@v2` for the DLL and ZIP. It does not check out or execute the plugin. No GitHub Release is created or edited.

Wait for **both jobs** to succeed. Download and unpack the `smart-companions` Actions artifact, then verify the individual files, not the outer artifact container:

```powershell
gh attestation verify SmartCompanions.dll --repo druidqwerty/ZedZoneSmartCompanions --signer-workflow druidqwerty/ZedZoneSmartCompanions/.github/workflows/release.yml --source-ref refs/tags/v3.3.0
gh attestation verify ZedZoneSmartCompanions-3.3.0.zip --repo druidqwerty/ZedZoneSmartCompanions --signer-workflow druidqwerty/ZedZoneSmartCompanions/.github/workflows/release.yml --source-ref refs/tags/v3.3.0
```

Substitute the exact tag and file name. Check the source commit and compare SHA-256 with the local files and the installed DLL before distributing the unchanged ZIP. Checksums are for comparison; the GitHub attestations establish workflow provenance, not game compatibility or a malware-free guarantee.
