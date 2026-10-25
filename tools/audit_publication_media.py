"""Check current publication media metadata; visual review remains mandatory."""
import argparse
import base64
import io
from pathlib import Path
import re
import subprocess

from PIL import Image
from pypdf import PdfReader


def image_errors(data, name):
    errors = []
    with Image.open(io.BytesIO(data)) as image:
        if image.getexif():
            errors.append((name, "EXIF metadata remains"))
        forbidden = {"exif", "xmp", "xml:com.adobe.xmp", "author", "comment", "software"}
        if forbidden.intersection(key.lower() for key in image.info):
            errors.append((name, "personal/provenance metadata field remains"))
    return errors


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    args = parser.parse_args()
    root = args.root.resolve()
    names = subprocess.check_output(["git", "ls-files", "-z"], cwd=root).decode().split("\0")
    errors = []
    checked = 0
    for name in names:
        path = root / name
        if not path.is_file():
            continue
        suffix = path.suffix.lower()
        if suffix in {".png", ".jpg", ".jpeg"}:
            errors.extend(image_errors(path.read_bytes(), name))
            checked += 1
        elif suffix == ".pdf":
            reader = PdfReader(path)
            metadata = reader.metadata or {}
            if metadata.get("/Author", "") not in {"", "MeshPDA-CE"}:
                errors.append((name, "PDF author is not the project"))
            if "MeshPDA" not in metadata.get("/Title", ""):
                errors.append((name, "PDF title does not identify the project"))
            checked += 1
        elif suffix == ".svg":
            text = path.read_text(encoding="utf-8-sig")
            if re.search(r"<(?:\w+:)?metadata\b", text):
                errors.append((name, "SVG metadata block remains"))
            for match in re.finditer(r"data:image/[^;]+;base64,([A-Za-z0-9+/=]+)", text):
                errors.extend(image_errors(base64.b64decode(match.group(1)), name + " embedded image"))
            checked += 1
    for name, reason in errors:
        print("REJECT:", name, reason)
    if errors:
        raise SystemExit(1)
    print("Media metadata audit passed:", checked, "files. Image pixels and PDF pages require visual review.")


if __name__ == "__main__":
    main()
