"""Build an explicit PDA-only evaluation package; never read a storage card."""
from pathlib import Path
import argparse
import hashlib
import json
import os
import subprocess
import tempfile
import zipfile
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
DLL_SHA = '7efcfadfb62068257783dc09f4ecbc34cf2e9da682c816bb51819240ad4c866d'

def digest(data):
    return hashlib.sha256(data).hexdigest()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--app-dir', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--cabwiz', type=Path, default=Path(r'C:\Program Files (x86)\Windows Mobile 6 SDK\Tools\CabWiz\Cabwiz.exe'))
    args = parser.parse_args()
    if args.output.exists():
        raise FileExistsError('Preserve existing candidates; choose a new output path')
    dirty = subprocess.check_output(['git', '-C', str(ROOT), 'status', '--porcelain', '--',
        'MeshPDA-CE', 'ThirdParty', 'LICENSES', 'tools', 'LICENSE', 'COPYRIGHT.md',
        'LICENSE_STATUS.md', 'THIRD_PARTY_NOTICES.md', 'README.md', 'docs/user-guides/CONTACT_IMPORT.md'], text=True)
    if dirty.strip():
        raise ValueError('Commit candidate source, dependencies and packaging inputs before packaging')
    app = args.app_dir.resolve()
    exe = (app / 'MeshPDACE.exe').read_bytes()
    dll = (app / 'zxing.ce3.5.dll').read_bytes()
    if digest(dll) != DLL_SHA or b'0\x00.\x003\x00.\x001\x001\x006\x00.\x001\x00' not in exe:
        raise ValueError('Candidate identity or official decoder hash mismatch')
    checker = ROOT / 'tmp/portable-qr/checks/check-scan-references.exe'
    inspection = subprocess.check_output([str(checker), str(app)], text=True)
    if 'PASS:' not in inspection:
        raise ValueError('Assembly reference validation failed')
    notices = ['LICENSE', 'COPYRIGHT.md', 'LICENSE_STATUS.md', 'THIRD_PARTY_NOTICES.md']
    installed = {'MeshPDACE.exe': exe, 'zxing.ce3.5.dll': dll}
    for name in notices:
        installed[name] = (ROOT / name).read_bytes()
    for p in sorted((ROOT / 'LICENSES').rglob('*')):
        if p.is_file(): installed[p.relative_to(ROOT).as_posix()] = p.read_bytes()
    for component in ['NotoEmoji', 'ZXing.Net-0.16.11']:
        for name in ['README.md', 'LICENSE.txt']:
            rel = 'ThirdParty/' + component + '/' + name
            installed[rel] = (ROOT / rel).read_bytes()
    for name in ['ATTRIBUTION.md', 'provenance.json', 'upstream-release-evidence.json', 'ZXing.Net-0.16.11-CF-source.zip']:
        rel = 'ThirdParty/ZXing.Net-0.16.11/' + name
        installed[rel] = (ROOT / rel).read_bytes()
    provenance = json.loads(installed['ThirdParty/ZXing.Net-0.16.11/provenance.json'])
    if digest(installed['ThirdParty/ZXing.Net-0.16.11/ZXing.Net-0.16.11-CF-source.zip']) != provenance['source_zip_sha256']:
        raise ValueError('Decoder corresponding source mismatch')
    commit = subprocess.check_output(['git', '-C', str(ROOT), 'rev-parse', 'HEAD'], text=True).strip()
    source_files = {}
    for p in (ROOT / 'MeshPDA-CE').rglob('*'):
        relative = p.relative_to(ROOT)
        if p.is_file() and not {'bin', 'obj', '.vs'}.intersection(relative.parts) and p.suffix.lower() in {'.cs', '.csproj', '.resx', '.rc', '.ico', '.png', '.svg', '.bmp', '.jpg', '.txt'}:
            source_files[relative.as_posix()] = p.read_bytes()
    for name in notices + ['README.md']:
        source_files[name] = (ROOT / name).read_bytes()
    source_files.update({name: data for name, data in installed.items() if name.startswith(('LICENSES/', 'ThirdParty/'))})
    source_files['ThirdParty/ZXing.Net-0.16.11/zxing.ce3.5.dll'] = dll
    for name in ['build_contact_import.ps1', 'package_contact_import.py', 'check_portable_qr.cs', 'check_portable_qr.ps1', 'check_scan_references.cs', 'audit_publication.py']:
        source_files['tools/' + name] = (ROOT / 'tools' / name).read_bytes()
    source_files['docs/user-guides/CONTACT_IMPORT.md'] = (ROOT / 'docs/user-guides/CONTACT_IMPORT.md').read_bytes()
    source_files['BUILD-CANDIDATE.txt'] = b'Build with tools/build_contact_import.ps1 using VS2008/CF 3.5 and Windows Mobile SDK RC/CabWiz.\nNo Honeywell SDK or signing keys are needed. This is PDA-only; do not rebuild/flash M5.\n'
    source_hashes = {name: digest(data) for name, data in sorted(source_files.items())}
    readme = ('MeshPDA-CE portable contact import CANDIDATE, PDA 0.3.116.1\n'
              'Based on A116; this is not the accepted A116 executable or a promoted release.\n'
              'M5 A116 is unchanged; no firmware is included or flashed.\n'
              'Portable: extract to a separate evaluation folder; keep zxing.ce3.5.dll beside MeshPDACE.exe.\n'
              'CAB: installs to Program Files/MeshPDA-CE-QR-Candidate. Do not run two app copies.\n'
              'Preserve existing maps, settings, contacts, history and backups. No user records are included.\n'
              'Text/ScanWedge, Clipboard, Image file and optional Camera feed the contact preview.\n'
              'Enter/Check validates; Import requires explicit confirmation. Configure ScanWedge separately.\n'
              'Oversize images are refused before full pixel allocation; start near 640x480.\n'
              'Build/synthetic/package checks do not establish PDA camera, ScanWedge, memory or CAB acceptance.\n'
              'Original code is GPL-3.0-only. Read LICENSE_STATUS.md and THIRD_PARTY_NOTICES.md.\n'
              'ZXing is verified official Apache-2.0 CF 3.5. Corresponding sources and notices are included.\n'
              'Meshtastic provenance, historical Honeywell-linked binaries and other dependency obligations remain open.\n')
    installed['README-CANDIDATE.txt'] = readme.encode()
    installed['docs/CONTACT_IMPORT.md'] = (ROOT / 'docs/user-guides/CONTACT_IMPORT.md').read_bytes()
    args.output.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix='contact-package-', dir=str(ROOT / 'tmp/portable-qr')) as temp:
        temp = Path(temp)
        source_zip = temp / 'MeshPDA-CE-ContactImport-source.zip'
        with zipfile.ZipFile(source_zip, 'w', zipfile.ZIP_DEFLATED) as archive:
            for name, data in sorted(source_files.items()): archive.writestr(name, data)
        installed['sources/' + source_zip.name] = source_zip.read_bytes()
        folders = sorted({str(Path(name).parent).replace('\\', '/') for name in installed})
        numbers = {folder: 100 + n for n, folder in enumerate(folders)}
        inf = ['[Version]', 'Signature="$Windows NT$"', 'CESignature="$Windows CE$"', 'Provider="Iron-panda666"',
               '[CEDevice]', 'VersionMin=5.0', 'VersionMax=1000.0', 'ProcessorType=2577', '[CEStrings]',
               'AppName="MeshPDA-CE QR Candidate"', 'InstallDir="\\Program Files\\MeshPDA-CE-QR-Candidate"',
               '[DefaultInstall]', 'CopyFiles=' + ','.join('F' + str(numbers[f]) for f in folders), 'CEShortcuts=Shortcuts',
               '[DestinationDirs]', 'Shortcuts=0,%CE11%']
        for folder in folders:
            suffix = '' if folder == '.' else '\\' + folder.replace('/', '\\')
            inf.append('F' + str(numbers[folder]) + '=0,%InstallDir%' + suffix)
        inf += ['[SourceDisksNames]', '1=,"MeshPDA-CE candidate",,.', '[SourceDisksFiles]']
        entries = []
        for n, (name, data) in enumerate(sorted(installed.items())):
            short = 'f' + str(n).zfill(4) + '.dat'
            (temp / short).write_bytes(data)
            inf.append(short + '=1')
            entries.append((name, short))
        for folder in folders:
            inf.append('[F' + str(numbers[folder]) + ']')
            for name, short in entries:
                if str(Path(name).parent).replace('\\', '/') == folder:
                    inf.append('"' + Path(name).name + '",' + short + ',,0x00000000')
        inf += ['[Shortcuts]', '"MeshPDA-CE QR Candidate",0,MeshPDACE.exe,%InstallDir%']
        infpath = temp / 'ContactImport.inf'
        infpath.write_text('\n'.join(inf), encoding='ascii')
        result = subprocess.run([str(args.cabwiz), str(infpath), '/dest', str(temp), '/err', str(temp / 'cab.err')], cwd=temp, capture_output=True)
        cab = temp / 'ContactImport.CAB'
        if result.returncode or not cab.exists(): raise RuntimeError('CAB packaging failed: ' + result.stdout.decode(errors='replace'))
        inspect = temp / 'inspect'; inspect.mkdir()
        subprocess.run([str(Path(os.environ['SystemRoot']) / 'System32/expand.exe'), '-F:*', str(cab), str(inspect)], check=True, stdout=subprocess.DEVNULL)
        cab_members = {p.name: p.read_bytes() for p in inspect.iterdir() if p.is_file()}
        for name, data in installed.items():
            if data not in cab_members.values(): raise ValueError('Missing CAB payload: ' + name)
        xml = ET.fromstring(cab_members['_setup.xml'])
        parameters = {p.attrib['name']: p.attrib['value'] for p in xml.iter('parm')}
        if parameters['NumFiles'] != str(len(installed)) or parameters['NumShortcuts'] != '1': raise ValueError('CAB layout differs')
        if parameters['InstallDir'] != r'\Program Files\MeshPDA-CE-QR-Candidate': raise ValueError('CAB installation folder differs')
        actual_installed = {}
        for operation in xml.findall("./characteristic[@type='FileOperation']/characteristic"):
            folder = operation.attrib['type']
            if not folder.startswith('%InstallDir%'): continue
            folder = folder[len('%InstallDir%'):].strip('\\').replace('\\', '/')
            for file in operation.findall('characteristic'):
                extract = file.find("./characteristic[@type='Extract']/parm[@name='Source']")
                if extract is not None:
                    name = (folder + '/' if folder else '') + file.attrib['type']
                    actual_installed[name] = cab_members[extract.attrib['value']]
        if actual_installed != installed: raise ValueError('CAB file destinations or payloads differ')
        payload = dict(installed)
        payload['MeshPDA-CE-ContactImport-Candidate.ARM.CAB'] = cab.read_bytes()
        record = {'candidate': 'portable-contact-import', 'pda_version': '0.3.116.1', 'source_commit': commit,
                  'source_input_sha256': source_hashes, 'exe_sha256': digest(exe), 'zxing_sha256': digest(dll),
                  'm5': 'A116 unchanged; not bundled', 'validation': 'CF Release, desktop synthetic checks, assembly references and extracted CAB/ZIP checks; native PDA acceptance pending',
                  'licensing': 'GPL-3.0-only original code; Apache-2.0 verified current ZXing; independent/historical reviews retained',
                  'cab_installed_files': len(installed)}
        payload['BUILD_RECORD.json'] = (json.dumps(record, indent=2) + '\n').encode()
        payload['SHA256SUMS.txt'] = ''.join(digest(data) + '  ' + name + '\n' for name, data in sorted(payload.items())).encode('ascii')
        with zipfile.ZipFile(args.output, 'w', zipfile.ZIP_DEFLATED) as archive:
            for name, data in sorted(payload.items()):
                if 'hsm.embedded' in name.lower() or 'decodeassembly' in name.lower(): raise ValueError('Vendor DLL in package')
                archive.writestr(name, data)
        with zipfile.ZipFile(args.output) as archive:
            if archive.testzip(): raise ValueError('Package CRC failed')
            for row in archive.read('SHA256SUMS.txt').decode().splitlines():
                expected, name = row.split('  ', 1)
                if digest(archive.read(name)) != expected: raise ValueError(name)
    print(json.dumps({'package': args.output.name, 'bytes': args.output.stat().st_size, 'sha256': digest(args.output.read_bytes()), 'cab_license_and_source_payloads_verified': True}))

if __name__ == '__main__':
    main()
