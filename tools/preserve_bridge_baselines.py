"""Preserve byte-exact bridge reference images; never overwrite a baseline."""
import hashlib
import json
import subprocess
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[1]
DEST = ROOT / "ReleasePackages" / "ProtectedBaselines"
REFERENCES = (
    ("MeshPDA-CE-Ver-03-A74-MeshCoreBluetoothBridge-Milestone.zip",
     "M5StickC-PLUS2/MeshPDA-Bridge-FW-A74-M5StickC-PLUS2.bin",
     "BT-A74.bin", "168a10ac13210781106e2275e072ded7d813676d095937aa656b43fb7d6cb019"),
    ("MeshPDA-CE-Ver-03-A76-DirectIpBridgeConnection.zip",
     "MeshPDA-CE/firmware/WiFi-Bridge-BLE/MeshPDA-Bridge-FW-A76-M5StickC-PLUS2-WiFi-Bridge-BLE.bin",
     "WiFi-A76.bin", "0d4e86bccf55088269348b8de840975ed243a45652a5a83618570be5ee47ca4d"),
    ("MeshPDA-CE-Ver-03-A77-NodeChannelRouting.zip",
     "MeshPDA-CE/firmware/WiFi-Bridge-BLE/MeshPDA-Bridge-FW-A77-M5StickC-PLUS2-WiFi-Bridge-BLE.bin",
     "WiFi-A77.bin", None),
)


def main():
    DEST.mkdir(parents=True, exist_ok=True)
    records = []
    for package, member, name, expected in REFERENCES:
        archive = ROOT / "ReleasePackages" / package
        with zipfile.ZipFile(archive) as source:
            data = source.read(member)
        digest = hashlib.sha256(data).hexdigest()
        if expected and digest != expected:
            raise RuntimeError(f"Reference hash mismatch: {name}")
        target = DEST / name
        if target.exists():
            if target.read_bytes() != data:
                raise RuntimeError(f"Refusing to overwrite protected image: {target}")
        else:
            with target.open("xb") as output:
                output.write(data)
        records.append(dict(file=name, bytes=len(data), sha256=digest,
                            source_package=package, source_member=member))
    manifest = DEST / "MANIFEST.json"
    content = json.dumps(dict(policy="Never prune these baselines or their source ZIPs; explicit user authorization required.",
                              artifacts=records), indent=2) + "\n"
    if manifest.exists() and manifest.read_text(encoding="utf-8") != content:
        raise RuntimeError("Refusing to alter protected manifest")
    if not manifest.exists():
        manifest.write_text(content, encoding="utf-8")
    source_manifest = DEST / "SourceReferences" / "MANIFEST.json"
    if source_manifest.exists():
        # A fresh notebook clone has the committed references, not local tmp
        # snapshots. Verify their recorded bytes without requiring that PC.
        for record in json.loads(source_manifest.read_text(encoding="utf-8")):
            target = (DEST / record["file"].replace("\\", "/")).resolve()
            target.relative_to(DEST.resolve())
            if hashlib.sha256(target.read_bytes()).hexdigest() != record["sha256"]:
                raise RuntimeError(f"Protected source hash mismatch: {target}")
        print("Protected bridge images and source references verified: BT A74, WiFi A76, WiFi A77")
        return
    source_records = []
    for baseline in ("A76", "A77"):
        source_root = ROOT / "tmp" / f"{baseline}-working-source" / "MeshPDA-Bridge-FW"
        for relative in ("src/main.cpp", "include/BridgeConfig.h", "platformio.ini"):
            data = (source_root / relative).read_bytes()
            target = DEST / "SourceReferences" / baseline / relative
            target.parent.mkdir(parents=True, exist_ok=True)
            if target.exists() and target.read_bytes() != data:
                raise RuntimeError(f"Refusing to overwrite source reference: {target}")
            if not target.exists():
                with target.open("xb") as output:
                    output.write(data)
            source_records.append(dict(file=str(target.relative_to(DEST)),
                                       sha256=hashlib.sha256(data).hexdigest(),
                                       provenance=f"Local {baseline} snapshot; binary identity not established"))
    for relative in ("src/main.cpp", "include/BridgeConfig.h", "platformio.ini", "scripts/instrument_bt_gap.py"):
        data = subprocess.check_output(["git", "show", f"79a38fa:MeshPDA-Bridge-FW/{relative}"], cwd=ROOT)
        target = DEST / "SourceReferences" / "B74-BT-milestone" / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        if target.exists() and target.read_bytes() != data:
            raise RuntimeError(f"Refusing to overwrite BT source reference: {target}")
        if not target.exists():
            with target.open("xb") as output:
                output.write(data)
        source_records.append(dict(file=str(target.relative_to(DEST)),
                                   sha256=hashlib.sha256(data).hexdigest(),
                                   provenance="Git 79a38fa; successful field binary identity not established"))
    source_manifest = DEST / "SourceReferences" / "MANIFEST.json"
    source_content = json.dumps(source_records, indent=2) + "\n"
    if source_manifest.exists() and source_manifest.read_text(encoding="utf-8") != source_content:
        raise RuntimeError("Refusing to alter protected source manifest")
    if not source_manifest.exists():
        source_manifest.write_text(source_content, encoding="utf-8")
    print("Protected bridge images verified: BT A74, WiFi A76, WiFi A77")


if __name__ == "__main__":
    main()
