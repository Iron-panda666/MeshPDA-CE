"""Verify the repacked A116 archive without starting apps or touching devices."""
import argparse
import hashlib
from pathlib import Path
import zipfile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path)
    args = parser.parse_args()
    with zipfile.ZipFile(args.archive) as archive:
        if archive.testzip():
            raise ValueError("ZIP CRC failure")
        names = set(archive.namelist())
        required = {"MeshPDACE.exe", "zxing.ce3.5.dll", "SHA256SUMS.txt", "THIRD_PARTY_NOTICES.md",
                    "LICENSE_STATUS.md", "LICENSES/Bitstream-Vera.txt", "MeshPDA-CE/BUILD_RECORD.json",
                    "MeshPDA-CE/CAB/MeshPDA-CE-A116.ARM.CAB",
                    "MeshPDA-CE/sources/MeshPDA-CE-A116-source.zip",
                    "MeshPDA-CE/sources/Arduino-ESP32-2.0.17-A116-library-source.zip"}
        if required - names:
            raise ValueError("Missing package members: " + str(sorted(required - names)))
        for line in archive.read("SHA256SUMS.txt").decode("ascii").splitlines():
            digest, name = line.split("  ", 1)
            if hashlib.sha256(archive.read(name)).hexdigest() != digest:
                raise ValueError("Manifest mismatch: " + name)
        expected = {
            "MeshPDACE.exe": "06904ca14f851764bb9e71cba62b3b649ac29908bc585b174f7768471c3cd4af",
            "MeshPDA-CE/firmware/Unified/MeshPDA-Bridge-FW-A116-M5StickC-PLUS2-Unified.bin":
                "215878043bbd916e47d896064fc20738f67d2bfc393454bc114e1755c83a1224",
        }
        for name, digest in expected.items():
            if hashlib.sha256(archive.read(name)).hexdigest() != digest:
                raise ValueError("Accepted A116 identity mismatch: " + name)
        for name in names:
            lower = name.lower()
            if lower.endswith((".log", ".jsonl", ".tsv", ".mbtiles")) or any(part in lower for part in ("ble-pins", "app-settings", "chat-history")):
                raise ValueError("Runtime/private member: " + name)
            if name.endswith("/") and archive.getinfo(name).file_size:
                raise ValueError("Nonempty scaffolding: " + name)
    print("A116 package verified: accepted EXE/BIN, required notices/sources, manifest and empty scaffolding.")


if __name__ == "__main__":
    main()
