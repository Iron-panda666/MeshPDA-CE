"""Package only named release artifacts; never copy runtime data from an SD card."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import zipfile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--version", required=True)
    parser.add_argument("--artifact-root", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--source-commit")
    parser.add_argument("--build-record", type=Path)
    parser.add_argument("--source-archive", type=Path, action="append", required=True,
                        help="Corresponding source ZIP; repeat for modified dependency sources")
    parser.add_argument("--validation", required=True)
    parser.add_argument("--candidate", action="store_true", help="Do not label an unaccepted A-series build as working")
    args = parser.parse_args()
    if not re.fullmatch(r"[AB]\d+", args.version):
        parser.error("An A-series milestone or B-series development identifier is required")
    if args.source_commit and not re.fullmatch(r"[0-9a-f]{40}", args.source_commit):
        parser.error("source-commit must be a complete Git commit ID")
    version = args.version
    root = args.artifact_root.resolve()
    payloads = {}
    names = ["MeshPDACE.exe", f"MeshPDA-CE/CAB/MeshPDA-CE-{version}.ARM.CAB"]
    names.append(f"MeshPDA-CE/firmware/Unified/MeshPDA-Bridge-FW-{version}-M5StickC-PLUS2-Unified.bin")
    for name in names:
        payloads[name] = (root / name).read_bytes()
        if not payloads[name]:
            raise ValueError(f"Empty release artifact: {name}")
    # The Windows version resource is stored as UTF-16 text in the EXE.
    number = int(version[1:])
    if f"0.3.{number}.0".encode("utf-16-le") not in payloads["MeshPDACE.exe"]:
        raise ValueError("PDA file version does not match the package identifier")
    for name in names[2:]:
        if (version + "\0").encode("ascii") not in payloads[name]:
            raise ValueError(f"Firmware identifier missing from {name}")

    repo = Path(__file__).resolve().parent.parent
    # GPL binary downloads need corresponding source, not only license labels.
    # Require explicit source inputs rather than collecting an arbitrary tree.
    source_names = set()
    for source in args.source_archive:
        if source.suffix.lower() != ".zip" or source.name in source_names:
            raise ValueError("Source inputs must be uniquely named ZIP archives")
        source_names.add(source.name)
        with zipfile.ZipFile(source) as archive:
            if not archive.namelist() or archive.testzip() is not None:
                raise ValueError(f"Invalid source archive: {source.name}")
        payloads["MeshPDA-CE/sources/" + source.name] = source.read_bytes()
    changelog = (repo / "CHANGELOG.md").read_text(encoding="utf-8-sig")
    match = re.search(rf"^## (?:Unreleased - )?{version} - .*?(?=^## |\Z)", changelog, re.M | re.S)
    if not match:
        raise ValueError(f"Missing changelog section for {version}")
    payloads[f"MeshPDA-CE/RELEASE_NOTES-{version}.txt"] = match.group().strip().encode("utf-8")
    for guide in ("BRIDGE_SETUP.md", "BRIDGE_TCP_SETUP.md", "INSTALLATION_AND_FIRST_START.md", "M5_FIRMWARE_INSTALL.md", "OFFLINE_MAPS.md", "CONTACT_IMPORT.md", "CHANNELS_AND_CHAT.md", "CLOCK_AND_MESSAGES.md", "ADVERT_AND_CONTACT_ACTIONS.md"):
        payloads[f"MeshPDA-CE/docs/{guide}"] = (repo / "docs" / "user-guides" / guide).read_bytes()
    # Preserve illustrated-guide paths for offline PNG/PDF navigation. Only
    # tracked publication assets are eligible; never collect a card/data tree.
    guides = subprocess.check_output(["git", "ls-files", "-z", "docs/user-guides"], cwd=repo).decode().split("\0")
    published_guides = [name for name in guides if name]
    large_photos = {name for name in published_guides if Path(name).suffix.lower() == ".png" and (repo / name).stat().st_size > 1024 * 1024}
    for relative in published_guides:
        if relative in large_photos or Path(relative).suffix.lower() not in {".md", ".pdf", ".png", ".svg"}:
            continue
        data = (repo / relative).read_bytes()
        if relative.endswith(".md"):
            text = data.decode("utf-8-sig")
            for photo in large_photos:
                try:
                    local = Path(photo).relative_to(Path(relative).parent).as_posix()
                except ValueError:
                    continue
                text = text.replace(local, "https://raw.githubusercontent.com/Iron-panda666/MeshPDA-CE/main/" + photo)
            data = text.encode("utf-8")
        payloads["MeshPDA-CE/" + relative] = data
    # License materials belong to every new distribution, not only the source
    # repository. Keep an explicit allowlist; never copy a storage-card tree.
    for notice in ("LICENSE", "COPYRIGHT.md", "THIRD_PARTY_NOTICES.md", "LICENSE_STATUS.md"):
        payloads[notice] = (repo / notice).read_bytes()
        payloads["MeshPDA-CE/" + notice] = payloads[notice]
    for notice in sorted((repo / "LICENSES").rglob("*")):
        if notice.is_file():
            relative = notice.relative_to(repo).as_posix()
            payloads[relative] = notice.read_bytes()
            payloads["MeshPDA-CE/" + relative] = payloads[relative]
    decoder = repo / "ThirdParty" / "ZXing.Net-0.16.11" / "zxing.ce3.5.dll"
    if decoder.is_file():
        payloads["zxing.ce3.5.dll"] = decoder.read_bytes()
    for component in ("NotoEmoji", "ZXing.Net-0.16.11"):
        for notice in (("README.md", "LICENSE.txt", "ATTRIBUTION.md", "provenance.json", "upstream-release-evidence.json", "ZXing.Net-0.16.11-CF-source.zip") if component.startswith("ZXing") else ("README.md", "LICENSE.txt")):
            relative = "ThirdParty/" + component + "/" + notice
            payloads[relative] = (repo / relative).read_bytes()
            payloads["MeshPDA-CE/" + relative] = payloads[relative]
    status = "Evaluation candidate: hardware acceptance pending." if args.candidate or version.startswith("B") else "Working milestone; see validation details."
    install = (f"Extract into a separate {args.version} evaluation folder on the card; preserve the accepted copy and run only one EXE." if args.candidate else "Extract to the SD root, preserving existing data and settings.")
    readme = f"""MeshPDA-CE {version} - paired build
PDA: 03-{version} / 0.3.{number}.0. The unified M5StickC PLUS2 image reports {version}.
Status: {status}
Validation: {args.validation}

Portable installation: {install} Start MeshPDACE.exe there;
keep MeshPDA-CE and maps beside it. Preserve existing maps, logs, data and backup
when updating. No personal files or map tiles are included.
Illustrated PDFs are included for offline use. Original high-resolution photos
remain linked online rather than duplicated in this compact download.
Alternatively install MeshPDA-CE/CAB/MeshPDA-CE-{version}.ARM.CAB to Program Files.
CAB installation remains unvalidated. Do not run both copies of the application.

Use the paired PDA/M5 build for this version's transport capabilities.
Keep the previous device-accepted A116 package for rollback.
For a new M5, install firmware/Unified's single application. Use button A to choose
WiFi>Bridge>BLE, BT>Bridge>BLE, WiFi>Bridge>TCP or BT>Bridge>TCP; choose the same
mode in PDA SET. Mode switching requires no restart or firmware replacement.
Both BLE routes use Bluedroid; Classic SPP starts for BT PDA transport.
Hold B for three seconds to lock/unlock physical mode selection. BLE scanning
is initiated by the PDA application. See the bundled docs folder for guides.
The BIN is an application image at 0x10000, not a merged full-flash image.
Prefer PlatformIO upload from matching source for bootloader/partitions.
Preserve NVS/bonds; use targeted maintenance only after diagnosis.
See https://github.com/Iron-panda666/MeshPDA-CE/blob/main/docs/user-guides/BRIDGE_SETUP.md

Source commit: {args.source_commit or 'Unknown for this historical local build; no tag invented'}
BUILD_RECORD.json identifies inputs; SHA256SUMS.txt covers all packaged files.
Original project code: GPL-3.0-only. Read LICENSE, COPYRIGHT.md and
LICENSE_STATUS.md for scope and unresolved Honeywell/provenance review.
Corresponding source inputs are under MeshPDA-CE/sources/. Archive inclusion
alone does not establish that a source input matches the supplied binaries.
Compilation and node command acceptance do not prove reception by another node.
"""
    payloads[f"MeshPDA-CE/README-{version}.txt"] = readme.encode("utf-8")
    record = json.loads(args.build_record.read_text(encoding="utf-8-sig")) if args.build_record else {}
    record.update(version=version, source_commit=args.source_commit,
                  validation=args.validation, artifact_sha256={name: hashlib.sha256(payloads[name]).hexdigest() for name in names})
    payloads["MeshPDA-CE/BUILD_RECORD.json"] = (json.dumps(record, indent=2, ensure_ascii=True) + "\n").encode("utf-8")
    manifest = "".join(f"{hashlib.sha256(data).hexdigest()}  {name}\n" for name, data in sorted(payloads.items()))
    payloads["MeshPDA-CE/SHA256SUMS.txt"] = manifest.encode("ascii")
    folders = ["maps", "MeshPDA-CE/maps", "MeshPDA-CE/logs", "MeshPDA-CE/data", "MeshPDA-CE/backup", "MeshPDA-CE/UART", "MeshPDA-CE/firmware/logs"]
    args.output.parent.mkdir(parents=True, exist_ok=True)
    if args.output.exists():
        raise FileExistsError(f"Refusing to replace an existing package: {args.output}")
    with zipfile.ZipFile(args.output, "w", zipfile.ZIP_DEFLATED) as archive:
        for name, data in sorted(payloads.items()):
            archive.writestr(name, data)
        for folder in folders:
            archive.writestr(folder + "/", b"")
    # Inspect the actual archive before reporting success.
    with zipfile.ZipFile(args.output) as archive:
        if archive.testzip() is not None:
            raise ValueError("Package CRC verification failed")
        for name, data in payloads.items():
            if archive.read(name) != data:
                raise ValueError(f"Package bytes differ: {name}")
    print(f"{hashlib.sha256(args.output.read_bytes()).hexdigest()}  {args.output.name}")


if __name__ == "__main__":
    main()
