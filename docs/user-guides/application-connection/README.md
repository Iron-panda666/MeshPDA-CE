# Connect MeshPDA CE through the M5 Bluetooth bridge

[Download PDF](MeshPDA-CE-Application-Connection.pdf) · [Installation and first start](../INSTALLATION_AND_FIRST_START.md) · [Windows Mobile pairing and COM port](../bluetooth-serial-port/README.md)

## Illustrated Windows Mobile 6.5 / MeshCore setup reference

I update these notes when I have time and the mood takes me. The screenshots don't always catch up with the app. These pictures show the older setup screens with personal details removed; use the control names below and check your build number. A116 remains the last confirmed working pair. A118/A119 open CON after choosing a protocol; in A116, use SET -> CONNECTION -> Open connection setup. Meshtastic has its own profile and node BLE PIN.

Connect MeshPDA-CE to a MeshCore NODE through an M5StickC PLUS2 in **BT -> Bridge -> BLE** mode. This guide continues after Windows Mobile Bluetooth pairing and outgoing COM-port setup.

**Before you begin**

Power on the M5 and NODE. Select **BT -> Bridge -> BLE** on the M5. Pair the PDA with the bridge and assign an outgoing COM port. Record that port. **Prepare and configure the NODE using its Android companion application first.** MeshPDA-CE doesn't currently initialize the NODE. Have the NODE’s current six-digit BLE PIN ready; if you changed it in Android, use that changed PIN. **Disconnect the NODE from the Android companion before connecting this PDA.**

**Two separate PINs**

The PDA-M5 classic Bluetooth pairing PIN is device-specific; the previous example uses **1234**. The **NODE BLE PIN** belongs to the NODE and is entered inside MeshPDA-CE. These credentials are not interchangeable.

## 1. Start MeshPDA CE

Launch MeshPDA-CE. On the startup screen, tap the **MeshCore** or **Meshtastic** profile shown in the figure’s open hands. **Select MeshCore for this guide.** Choosing a profile continues into the app; A118/A119 open the connection page for either protocol. The historical illustrations show A87-era controls; the current working source/device version is A116. Private node identities have been removed from this guide.

<a href="images/step-1.png"><img src="images/step-1.png" alt="Application startup screen" width="300"></a>

*Application startup screen*

Windows Mobile 5 compatibility has not been verified. The screenshots illustrate one device and connection attempt; menu layout may differ between builds.

## 2. Open the connection section

Tap **SET** in the bottom navigation bar, then expand **CONNECTION**. The first screenshot shows **DEMO**; that is a demonstration state, not a real NODE connection.

<a href="images/step-2.png"><img src="images/step-2.png" alt="SET page with the CONNECTION section collapsed" width="300"></a>

*SET page with the CONNECTION section collapsed*

## 3. Open connection setup

In the expanded **CONNECTION** section, tap **Open connection setup**. This opens the **CONNECT** panel.

<a href="images/step-3.png"><img src="images/step-3.png" alt="Expanded CONNECTION section with Open connection setup" width="300"></a>

*Expanded CONNECTION section with Open connection setup*

## 4. Select the bridge mode and port

Set **Mode** to **BT>Bridge>BLE**, matching the M5. Under **Serial COM**, select the outgoing port assigned in Windows Mobile. **COM4 is only the example shown**. Set **BLE profile** to **MeshCore**. Leave **Expert mode** unchecked for this illustrated workflow.

<a href="images/step-4.png"><img src="images/step-4.png" alt="CONNECT panel showing mode, Serial COM and BLE profile" width="300"></a>

*CONNECT panel showing mode, Serial COM and BLE profile*

## 5. Scan for the NODE

Scroll down to the NODE list and connection controls. Tap **BLE Scan** and wait for discovery to finish. While scanning, the button changes to **Cancel** and the status shows **Scanning...**. An empty list during the scan doesn't yet mean discovery has failed.

<a href="images/step-5.png"><img src="images/step-5.png" alt="BLE discovery in progress; NODE list is still empty" width="300"></a>

*BLE discovery in progress; NODE list is still empty*

## 6. Select the NODE and enter its BLE PIN

When the scan finishes, select the intended NODE in the list. The illustration intentionally shows setup without a personal device list. Select your own NODE after discovery; the selected name and result count are device-specific.

Enter the NODE’s **six-digit BLE PIN** in **BLE PIN** before connecting. Use the current PIN configured on your NODE through Android. **If you changed the PIN, enter your changed value.** **123456** is the default used in the project’s setup example, not a guaranteed PIN for every NODE. The screenshot masks the value, so it can't verify which PIN was entered. If the on-screen keyboard opens, tap **Hotovo** (Done) to finish editing.

<a href="images/step-6.png"><img src="images/step-6.png" alt="Privacy-safe setup reference; personal discovery results omitted" width="300"></a>

*Privacy-safe setup reference; personal discovery results omitted*

## 7. Connect and wait

Tap **BLE Conn**. The application progresses through bridge setup stages **1/5, 2/5 and onward to 5/5**; the early steps are usually brief, but let the node connection finish. Repeated taps won't make BLE run faster. A message such as **Bridge 4/5: BLE connect (up to 60s)...** is an intermediate progress message; it is described here rather than exposing a private connection screenshot. The displayed 60 seconds is the allowed wait, not the expected duration.

**Do not press a separate Connect button afterward.** BLE Conn also starts the application connection. On success, the next screen opens automatically; depending on the application version, a confirmation popup may also appear. Avoid repeated taps while the attempt is in progress.

<a href="images/step-7.png"><img src="images/step-7.png" alt="Privacy-safe setup reference; follow connection progress on your PDA" width="300"></a>

*Privacy-safe setup reference; follow connection progress on your PDA*

## 8. Confirm the application connection

After connection completes, check for the green **ON** indicator and **MeshCore connected**. Your local contact name will be device-specific. The illustration shows the disconnected setup entry only; it isn't evidence of connection success. Open **DEV / diagnostics** to inspect the current handshake and synchronization state.

<a href="images/step-8.png"><img src="images/step-8.png" alt="Disconnected setup reference; verify actual ON status on your own PDA" width="300"></a>

*Disconnected setup reference; verify actual ON status on your own PDA*

**Allow time for the first data load**

Wait for synchronization and initial loading to finish before using the menus or sending. If progress stops, inspect DEV and the failed stage. Avoid repeatedly starting the connection; no fixed 15-second wait is a requirement for every PDA.

On current A116 M5 firmware, **PDA OK** confirms app communication, **NODE BLE OK** confirms the companion handshake, and **LINK READY** requires the app lease and node handshake. These are separate from merely pairing or associating Wi-Fi. Older setup photos use earlier status meanings. Confirm actual communication by watching **TX/RX counters change** and checking application responses. The supplied screenshots do not show M5 counters, and connection status alone doesn't prove radio delivery to another mesh device.

## If the connection doesn't complete

**No NODE found:** check NODE power and BLE availability and the M5 mode. **The NODE must be disconnected from its Android companion application**; disconnect it in Android before retrying **BLE Scan**. If discovery remains unavailable, verify the PDA-to-M5 route and inspect DEV before retrying. An empty list doesn't prove which other client is connected.

**Authentication failure:** verify the NODE’s current six-digit PIN; do not substitute the M5 pairing PIN. A timeout or unanswered command isn't by itself a rejected PIN. A restart doesn't remove an incompatible saved bond.

**Wrong port:** select the outgoing PDA COM port assigned to the bridge, not the M5’s PC USB port.

**M5 unavailable:** verify power, selected mode and Wi-Fi association or the PDA outgoing COM port, then inspect the failed stage. Preserve settings and bonds.

The eight setup illustrations use the privacy-reviewed assets; private node lists/connected identities are omitted. Their 300 px preview width and natural aspect ratio are retained. Click an image to view it at full size. The examples do not establish the hidden PIN value or successful mesh radio delivery.

## Publication privacy

Personal node-result and connected-identity screenshots were replaced on 2026-10-25 with existing disconnected setup illustrations. They do not depict success or a live node list. The PDF is rebuilt from these sanitized assets. Image metadata is removed; PDF metadata identifies MeshPDA-CE.
