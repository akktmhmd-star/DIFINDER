from pathlib import Path
import re
import sys
from collections import defaultdict

ROOT = Path(__file__).resolve().parents[1]
scripts = ROOT / "Assets" / "Scripts"
declarations = defaultdict(list)
pattern = re.compile(r"\b(?:class|interface|enum)\s+([A-Za-z_]\w*)")

if scripts.exists():
    for path in scripts.rglob("*.cs"):
        try:
            source = path.read_text(encoding="utf-8-sig")
        except UnicodeDecodeError:
            source = path.read_text(encoding="utf-8", errors="replace")
        for match in pattern.finditer(source):
            declarations[match.group(1)].append(path.relative_to(ROOT).as_posix())

duplicates = {name: paths for name, paths in declarations.items() if len(paths) > 1}
if duplicates:
    print("ERROR: duplicate C# type declarations detected:")
    for name, paths in sorted(duplicates.items()):
        print(f"  {name}:")
        for path in paths:
            print(f"    - {path}")
    sys.exit(1)

print(f"PASS: scanned {sum(1 for _ in scripts.rglob('*.cs')) if scripts.exists() else 0} C# source files; no duplicate type declarations.")

required = [
    ROOT / "Assets",
    ROOT / "Packages" / "manifest.json",
    ROOT / "ProjectSettings" / "ProjectVersion.txt",
    ROOT / "Assets" / "Scenes",
]
missing = [str(path.relative_to(ROOT)) for path in required if not path.exists()]
if missing:
    print("BLOCKED: this repository is currently a source-code snapshot, not a complete Unity project.")
    print("Missing Unity project components:")
    for item in missing:
        print(f"  - {item}")
    print("Unity Editor build and WebGL deployment are intentionally not claimed or attempted.")
else:
    print("Unity project structure is present. A licensed Unity build is still a separate validation step.")
