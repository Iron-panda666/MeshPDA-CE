# Bluetooth serial port setup on Windows Mobile 6.5

These are the Windows Mobile 6.5 screens used for the A116 setup sequence. I write the guides in spare moments, so the pictures can lag behind a build or ROM change. Follow the service and port names, even if your PDA has moved the buttons. The old photographs have personal details removed; they don't prove a current firmware test passed. [Start with firmware and first installation](../INSTALLATION_AND_FIRST_START.md).

Configure a Bluetooth Serial Port service and an outgoing COM port on your PDA for use with MeshPDA-CE. The PDA connects to an **M5StickC PLUS2 running the MeshPDA bridge firmware**, shown in the Bluetooth device list as **MeshPDA-Bridge**. The illustrated example assigns **COM4**. Before pairing, select **BT -> Bridge -> BLE** on the M5StickC PLUS2.

[Download the illustrated PDF](MeshPDA-CE-Bluetooth-Setup.pdf) · [General PDA and bridge setup](../BRIDGE_SETUP.md)

## Compatibility and example values

- **Platform:** Windows Mobile 6.5 PDA. The original screenshots show the DolphinWM interface; menus and button placement may differ on other PDAs.
- **Windows Mobile 5:** this procedure may be similar, but compatibility has **not been verified**.
- **Bridge hardware:** M5StickC PLUS2 running the MeshPDA bridge firmware, with **BT -> Bridge -> BLE** selected. This guide covers PDA connection setup, not firmware installation.
- **Device name:** `MeshPDA-Bridge` is the device shown in the source. Select your intended bridge if its name differs.
- **Pairing PIN:** the original instructions use `1234`. This is **device-specific**, not a universal Bluetooth PIN. Use the PIN configured for your bridge.
- **COM port:** `COM4` is an **example**. Choose an available outgoing COM port and record its number for the application.

## When to use this bridge

Use the M5StickC PLUS2 in **BT -> Bridge -> BLE** mode to connect the Windows Mobile 6.5 PDA through classic Bluetooth. In this setup, the PDA connects to the M5StickC PLUS2 through Bluetooth Serial Port (SPP), and the bridge connects onward to the NODE through BLE.

## Before you begin

Have the PDA and Bluetooth bridge powered on and close enough to pair. Make the bridge discoverable according to its own instructions. You will need its pairing PIN and a bridge that offers the Bluetooth **Serial Port** service.

## Prepare the M5StickC PLUS2

1. Power on the M5StickC PLUS2 running the MeshPDA bridge firmware.
2. Use its mode control to select **BT -> Bridge -> BLE**. This mode is required for this setup. Verify that the display reads **MODE BT>Bridge>BLE** before pairing the PDA.
3. Check the pairing PIN displayed on the bridge. The supplied photos show **BT SPP PIN 1234**; use the PIN shown by your device.
4. Continue with the PDA setup below, selecting **MeshPDA-Bridge** in the Bluetooth device list, or the name configured for your bridge.

The first photo shows the required mode selected, with **PDA WAIT**, **LINK READY**, **NODE BLE FOUND**, and **TX 0 RX 0**. It is a reference for the mode and waiting state; the other status fields depend on the current connection state.

<img src="images/09-m5stickc-plus2-waiting-cropped.png" alt="M5StickC PLUS2 bridge showing MODE BT Bridge BLE, PIN 1234, and PDA WAIT" width="640">

## Setup

### 1. Turn on Bluetooth

Open the PDA's wireless manager and turn Bluetooth **ON**. The example shows WLAN off and Bluetooth on. The PDA displays **Not visible**; this is the state in the original screenshot, not an instruction to change discoverability.

<img src="images/01-bluetooth-on-bordered.png" alt="Wireless manager showing Bluetooth ON and the PDA as Not visible" width="300">

### 2. Open Bluetooth Settings and pair the bridge

In the illustrated wireless manager, tap **Menu -> Bluetooth Settings**.

<img src="images/02-bluetooth-settings-bordered.png" alt="Wireless manager menu with Bluetooth Settings selected" width="300">

On the **Devices** tab, tap **Add new device…**, search for your bridge, and select it. Complete the pairing prompts using the bridge's PIN. The original instructions name **MeshPDA-Bridge** and use PIN **1234**, but do not include screenshots of the search or PIN-entry prompts.

The screenshot below shows the bridge already added under **Disconnected**. It illustrates the paired device entry; it doesn't demonstrate an active serial connection.

<img src="images/03-paired-device-bordered.png" alt="Devices tab showing MeshPDA-Bridge under Disconnected" width="300">

### 3. Open the bridge's partnership settings

On the **Devices** tab, tap and hold **MeshPDA-Bridge** with the stylus, then choose **Edit**, as described in the original instructions. The context menu itself isn't pictured.

Wait for the service list in **Partnership Settings** to populate. If no services appear, tap **Refresh** and allow time for discovery.

<img src="images/04-service-discovery-bordered.png" alt="Partnership Settings with an empty service list during discovery and a Refresh button" width="300">

### 4. Enable the Serial Port service

Select the checkbox beside **Serial Port**. The screenshot shows the service checked.

Tap **Save** to retain the selection and return to Bluetooth settings.

> **Completion detail:** the original text tells you to select Serial Port but doesn't explicitly instruct you to save it. Tapping **Save** is an inferred completion step based on the button visible in this screen.

<img src="images/05-serial-port-service-bordered.png" alt="Partnership Settings showing Serial Port checked and the Save button" width="300">

### 5. Create an outgoing COM port

Open the **COM Ports** tab and tap **New Outgoing Port**.

The example screen already lists **MeshPDA-Bridge (COM4)**. If you already have an outgoing port for the intended bridge, record that port and check its settings before creating another.

<img src="images/06-com-ports-bordered.png" alt="COM Ports tab showing MeshPDA-Bridge COM4 and New Outgoing Port" width="300">

### 6. Select the bridge

In **Add a Device**, select **MeshPDA-Bridge** or your intended bridge, then tap **Next**.

<img src="images/07-select-device-bordered.png" alt="Add a Device screen with MeshPDA-Bridge selected and the Next button" width="300">

### 7. Choose the port and finish

Select an available port from the **Port** list. The illustrated choice is **COM4**; your available port numbers may differ.

The screenshot also shows **Secure Connection** checked. Match this setting to your bridge's requirements; the source doesn't establish whether it is required for other devices.

Tap **Finish** to complete the outgoing-port wizard.

> **Completion detail:** the original text doesn't explicitly finish port selection or saving. Choosing the port and tapping **Finish** are inferred completion steps based on the final wizard screen, rather than a recorded confirmation that setup succeeded.

<img src="images/08-select-com-port-bordered.png" alt="Outgoing port wizard showing COM4, Secure Connection checked, and the Finish button" width="300">

### 8. Confirm the assignment

Return to **COM Ports** and check that your bridge is listed with the port you selected, for example **MeshPDA-Bridge (COM4)**. Record this number for the serial-port setting used by MeshPDA-CE.

This is a recommended verification step. The source includes a COM Ports screen with that entry, but doesn't establish that it was captured after completing this wizard. The original document doesn't show MeshPDA-CE opening the port or exchanging data. Continue with the bridge status check in step 9.

### 9. Connect the application and verify communication

Pairing in Windows Mobile and assigning an outgoing COM port only prepare the PDA transport. They do not establish a MeshPDA-CE application session or prove communication with the NODE.

1. Open **CONNECT** in MeshPDA-CE. Select **BT -> Bridge -> BLE** and the outgoing PDA COM port assigned above. The application mode must match the M5 mode.
2. Use the application's connection controls to connect to the intended NODE. Complete the node selection and BLE connection, then wait for the application session and initial communication.
3. Check the bridge display and confirm that the **TX/RX counters change during communication**. A static nonzero value can reflect earlier traffic; the exact values in the photo are not targets to reproduce.

Read the status rows separately:

- **Current A116 LINK READY:** the app lease and node handshake are verified. The older photographed LINK READY state had a different meaning and must not be used as proof of current A116 readiness.
- **Current A116 PDA OK:** app communication is verified; the node handshake and complete LINK state still need separate checks.
- **NODE BLE OK:** the bridge's BLE connection to the NODE is ready. It is separate from the PDA connection and doesn't alone prove PDA-to-NODE traffic.
- **TX/RX activity:** changing counters show transport traffic. Check application responses as well; the counters do not prove that a message was delivered over the mesh radio network.

The supplied photo illustrates a later connected state with **PDA OK**, **LINK READY**, **NODE BLE OK**, and counters **TX 241 RX 54k**. This is a reference for checking the application connection after using **CONNECT**, rather than an expected result immediately after Windows Mobile pairing or COM-port setup. A single photo can't show whether counters are currently increasing.

<img src="images/10-m5stickc-plus2-connected-cropped.png" alt="M5StickC PLUS2 connected-state reference after application connection, showing PDA OK, NODE BLE OK, and TX RX counters" width="640">

## If setup doesn't proceed

- **Incorrect bridge mode:** select **BT -> Bridge -> BLE** on the M5StickC PLUS2 and confirm **MODE BT>Bridge>BLE** on its display before continuing.
- **Bridge not found:** verify power, BT>Bridge>BLE mode and Bluetooth on the PDA, then retry device discovery. Confirm the expected bridge name and port before changing saved settings.
- **Pairing rejected:** verify the bridge's actual PIN. Do not assume that `1234` applies to your device.
- **Serial Port missing:** wait for discovery and tap **Refresh**, as the original instructions suggest. Confirm that your bridge provides the Serial Port service if it still doesn't appear.
- **COM4 unavailable:** select another available outgoing port and use that same port in the application.
- **Port listed but application can't connect:** confirm that the application uses the assigned port and that the bridge's connection requirements, including Secure Connection, are met. A saved port entry alone doesn't prove a working data connection.

### Connection stalls after pairing

A saved partnership or outgoing port doesn't prove a data session. Inspect the actual route, assigned PDA port and DEV stage. Avoid repeated connection taps and preserve bonds/settings. Record the failure before deciding whether an application/device restart is needed.

## Screenshot provenance and documentation limits

The eight OS screenshots were extracted from the supplied Windows Mobile setup document and retained as privacy-sanitized copies alongside display copies with a thin gray border. They are arranged here in setup order rather than their original placement. The English instructions retain the original workflow and distinguish visible controls from completion and verification steps that the source doesn't explicitly document.

The two additional M5StickC PLUS2 photos supplied with this guide are retained as privacy-sanitized copies alongside cropped display copies with a thin gray border. They show the required bridge mode and examples of waiting and connected status. The bridge hardware identification and required mode were supplied by the author.

Windows Mobile 5 compatibility and device-specific security requirements remain unverified. The connected-state photo shows bridge status and nonzero counters; it doesn't independently verify a particular MeshPDA-CE version or its COM-port configuration.

Image metadata was removed for publication on 2026-10-25. PDF author/title metadata identifies MeshPDA-CE.
