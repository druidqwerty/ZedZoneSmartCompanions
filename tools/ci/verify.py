"""Independent offline check of the release ZIP against the public build tree."""
import json
from pathlib import Path
import sys
from zipfile import ZIP_STORED, ZipFile


def verify(version: str, dll: Path, archive: Path) -> None:
    root = archive.parents[1]
    expected = {
        'Mods/SmartCompanions/SmartCompanions.dll': dll,
        'Mods/SmartCompanions/mod.json': root / 'workshop/Contents/SmartCompanions/mod.json',
    }
    for name in ('README.md', 'README_RU.md', 'README_CN.md', 'LICENSE',
                 f'docs/verification-{version}.md', f'docs/RELEASE_NOTES_{version}.md',
                 'docs/preview.png'):
        expected[name] = root / name
    with ZipFile(archive) as z:
        if z.namelist() != list(expected) or z.testzip() is not None:
            raise ValueError('Unexpected package structure, duplicate, order or CRC')
        for name, source in expected.items():
            entry = z.getinfo(name)
            if (entry.date_time != (2026, 1, 1, 0, 0, 0) or entry.compress_type != ZIP_STORED
                    or entry.create_system != 3 or entry.external_attr != 0o100644 << 16):
                raise ValueError(f'Noncanonical ZIP metadata: {name}')
            data = source.read_bytes()
            if source.suffix not in ('.dll', '.png'):
                data = data.replace(b'\r\n', b'\n')
            if z.read(name) != data:
                raise ValueError(f'Package content mismatch: {name}')
        manifest = z.read('Mods/SmartCompanions/mod.json').decode('utf-8-sig')
        if json.loads(manifest)['version'] != version:
            raise ValueError('Manifest/tag mismatch')
    print(f'Offline ZIP verification passed ({len(expected)} entries)')


if __name__ == '__main__':
    verify(sys.argv[1], Path(sys.argv[2]), Path(sys.argv[3]))
