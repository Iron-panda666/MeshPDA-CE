"""Source guards for connection navigation; no devices, network or app state."""
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parent.parent
main = (ROOT / "MeshPDA-CE/MainForm.cs").read_text(encoding="utf-8-sig")
state = (ROOT / "MeshPDA-CE/MainForm.ProtocolState.cs").read_text(encoding="utf-8-sig")
checks = 0


def check(condition, message):
    global checks
    checks += 1
    if not condition:
        raise AssertionError(message)


def method(source, name):
    start = re.search(r"^        private[^\n]*\b" + name + r"\(", source, re.M)
    if start is None:
        raise AssertionError("Missing method: " + name)
    end = re.search(r"^        private", source[start.end():], re.M)
    return source[start.start():start.end() + end.start()] if end else source[start.start():]


selection = method(main, "SelectProtocol")
check(selection.count("ShowPanel(connectPanel)") == 2, "Both protocol choices open CONNECT")
check("RestoreProtocolAppPreferences(protocol)" in selection, "Saved protocol profiles retained")
layout = method(main, "LayoutConnectDynamic")
check("bool bridgeBle = mode == 3 || mode == 6" in layout, "Both BLE routes use one action policy")
check("bridgeGenericConnectButton.Visible = !bridgeBle" in layout, "Resizing cannot reveal duplicate Connect")
check("bridgeDisconnectButton.Width = bridgeBle ? 210 : 100" in layout, "Disconnect remains available on BLE")
check('bridgeBleConnectButton.Text = "Connect"' in main, "BLE action has canonical Connect caption")
check("BLE Conn" not in main, "Connection guidance uses the visible caption")
check("ConnectClick(sender, e)" in method(main, "BridgeBleConnectClick"), "BLE action opens the whole data session")
for name in ("ConnectClick", "ConnectMeshCoreBridgeBle", "ConnectMeshCoreBridgeBtBle", "MeshCoreRawConnectCompleted", "RadioStatusChanged"):
    check("ShowPanel(devPanel)" not in method(main, name), name + " does not force diagnostic navigation")
check("ShowPanel(devPanel)" not in method(state, "ConnectMeshtasticBridgeSerial"), "SPP connection stays in context")
check("connectSessionStatus.Text = status.Text" in method(main, "UpdateOverviewStatus"), "CON shows protocol status")
check("connectSessionStatus.Text = text" in method(main, "SetBridgeProgress"), "CON shows bridge progress")
check("DisconnectBridgeBleTarget(mode)" in method(main, "DisconnectClick"), "Disconnect still releases BLE")
for path in ("MeshPDA-CE/MainForm.BridgeWifiSetup.cs", "MeshPDA-CE/Core/ScanSources.cs"):
    source = (ROOT / path).read_text(encoding="utf-8-sig")
    check(not re.search(r"\.IsBackground\s*=", source), path + " avoids unavailable CF setter")
print(f"PASS: {checks} connection-flow source guards; native layout/connection acceptance remains separate.")
