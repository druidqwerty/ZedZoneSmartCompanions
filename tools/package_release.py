"""Package a verified release into staging + ZIP; never installs or publishes it.

Usage: python tools/package_release.py <version> [<dll path>]
"""
from pathlib import Path
import hashlib
import json
import re
import shutil
import sys
import zipfile

ROOT = Path(__file__).resolve().parents[1]
VERSION = sys.argv[1]
DLL = Path(sys.argv[2]).resolve() if len(sys.argv) > 2 else ROOT / "src/SmartCompanions/bin/SmartCompanions.dll"
REPORT = ROOT / f"docs/verification-{VERSION}.md"
NOTES = ROOT / f"docs/RELEASE_NOTES_{VERSION}.md"


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+", VERSION):
        raise SystemExit("Expected a numeric release version.")
    report = REPORT.read_text(encoding="utf-8-sig")
    dll_hash = digest(DLL)
    for key, expected in (("RELEASE_READY", "true"), ("PRODUCTION_DLL_SHA256", dll_hash)):
        matches = [line for line in report.splitlines() if line.lstrip().startswith(key + ":")]
        if matches != [f"{key}: {expected}"]:
            raise SystemExit(f"Require exactly one matching {key} field in the verification report.")
    notes = NOTES.read_text(encoding="utf-8-sig")
    if "Candidate verification is pending" in notes or "Проверка кандидата не завершена" in notes:
        raise SystemExit("Replace pending release-note paragraphs with final verification evidence.")
    canonical = ROOT / "workshop/Contents/SmartCompanions/mod.json"
    manifest = json.loads(canonical.read_text(encoding="utf-8-sig"))
    if manifest["version"] != VERSION:
        raise SystemExit("Wrong staging manifest version.")
    source_project = ROOT / "src/SmartCompanions/SmartCompanions.csproj"
    source_plugin = ROOT / "src/SmartCompanions/SmartCompanionsPlugin.cs"
    if f"<Version>{VERSION}</Version>" not in source_project.read_text(encoding="utf-8-sig"):
        raise SystemExit("Wrong source project version.")
    if f'PluginVersion = "{VERSION}"' not in source_plugin.read_text(encoding="utf-8-sig"):
        raise SystemExit("Wrong plugin version.")

    # Do not publish loose files, test harnesses, or a second copy of this plugin.
    contents = ROOT / "workshop/Contents"
    allowed = {canonical, canonical.with_name("SmartCompanions.dll")}
    for p in contents.rglob("*"):
        if p.is_symlink() or (p.is_file() and p not in allowed):
            raise SystemExit(f"Unexpected staging file: {p}")
    target = ROOT / "workshop/Contents/SmartCompanions"
    target.mkdir(parents=True, exist_ok=True)
    shutil.copy2(DLL, target / "SmartCompanions.dll")
    if (target / "mod.json").resolve() != canonical.resolve():
        shutil.copy2(canonical, target / "mod.json")
    assert digest(target / "SmartCompanions.dll") == dll_hash

    files = ["README.md", "README_RU.md", "README_CN.md", "LICENSE",
             str(REPORT.relative_to(ROOT)), str(NOTES.relative_to(ROOT)),
             "docs/preview.png"]
    # Whitelist release files. Never glob local player logs or unreviewed screenshots.
    payload = [(DLL, "Mods/SmartCompanions/SmartCompanions.dll"),
               (canonical, "Mods/SmartCompanions/mod.json")]
    payload.extend((ROOT / name, Path(name).as_posix()) for name in files)
    dist = ROOT / "dist"
    dist.mkdir(exist_ok=True)
    archive = dist / f"ZedZoneSmartCompanions-{VERSION}.zip"
    # Fixed UTC-independent timestamps and stored entries make this reproducible
    # across Python/zlib versions and Windows checkout settings.
    with zipfile.ZipFile(archive, "w", zipfile.ZIP_STORED) as z:
        for path, name in payload:
            entry = zipfile.ZipInfo(name, (2026, 1, 1, 0, 0, 0))
            entry.create_system = 3
            entry.external_attr = 0o100644 << 16
            data = path.read_bytes()
            if path.suffix not in (".dll", ".png"):
                data = data.replace(b"\r\n", b"\n")
            z.writestr(entry, data)
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert hashlib.sha256(z.read("Mods/SmartCompanions/SmartCompanions.dll")).hexdigest() == dll_hash
        assert json.loads(z.read("Mods/SmartCompanions/mod.json"))["version"] == VERSION
        assert not any("Smoke" in name or name.endswith(".pdb") for name in z.namelist())
        entries = z.namelist()
    sha = digest(archive)
    archive.with_suffix(".zip.sha256").write_text(f"{sha}  {archive.name}\n", encoding="ascii")
    result = {"zip": str(archive), "size": archive.stat().st_size,
              "sha256": sha, "dll_sha256": dll_hash, "entries": entries}
    (dist / f"package-{VERSION}.json").write_text(json.dumps(result, indent=2), encoding="utf-8")
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
