"""Reject runtime/private files in the current tracked tree or a clean artifact folder."""
import argparse
from pathlib import Path, PurePosixPath
import re
import subprocess
import zipfile

PRIVATE_NAME = re.compile(r"^(?:app-settings.*|ble-pins.*|position-settings.*|my-adverts.*|chat-history.*|chat-reception.*|chat-radio-routes.*|received-messages.*|meshcore-(?:contacts|favorites|routers).*|rooms\.tsv|channels\.tsv|nodes\.tsv)$", re.I)
RUNTIME_PARTS = {"data", "backup", "logs", "log", "uart", "maps"}

def reason(name):
    path = PurePosixPath(name.replace('\\', '/'))
    if PRIVATE_NAME.match(path.name):
        return "personal settings/state"
    if path.suffix.lower() in {'.log', '.jsonl', '.tsv', '.csv', '.mbtiles', '.pbf'}:
        return "runtime capture/data"
    if set(p.lower() for p in path.parts) & RUNTIME_PARTS:
        return "runtime/map directory"
    return ""

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--artifact-root', type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent.parent
    if args.artifact_root:
        folder = args.artifact_root.resolve()
        files = [(p.relative_to(folder).as_posix(), p) for p in folder.rglob('*') if p.is_file()]
    else:
        names = subprocess.check_output(['git', 'ls-files', '-z'], cwd=root).decode().split('\0')
        files = [(n, root / n) for n in names if n and (root / n).is_file()]
    errors = []
    for name, file in files:
        violation = reason(name)
        if violation:
            errors.append((name, violation))
        if file.suffix.lower() == '.zip':
            with zipfile.ZipFile(file) as archive:
                for item in archive.infolist():
                    if item.is_dir() or not item.file_size:
                        continue
                    # Historic protected packages contain explanatory README
                    # scaffolding, not actual runtime records. Preserve hashes.
                    if item.filename.endswith('/README.txt') and item.file_size < 1024:
                        continue
                    if reason(item.filename):
                        errors.append((name + ':' + item.filename, 'archive contains runtime data'))
        if file.suffix.lower() == '.svg':
            # Published graphics may describe position without precise numbers.
            text = file.read_text(encoding='utf-8-sig')
            if re.search(r'\b-?\d{1,3}[.,]\d{4,}\s*[NSEW]\b', text, re.I):
                errors.append((name, 'precise coordinate in vector image'))
    for name, violation in errors:
        print('REJECT:', name, '-', violation)
    if errors:
        raise SystemExit(1)
    print('Publication audit passed:', len(files), 'files; no tracked runtime records. Review image pixels separately.')

if __name__ == '__main__':
    main()
