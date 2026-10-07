# Firmware roadmap

## ESP bridge responsibilities

- UART stream to the CF serial section.
- BLE central/client connection to Heltec V4.
- Optional Wi-Fi bridge for TCP/UDP tests.
- Reconnect after BLE loss.
- Simple USB-UART diagnostics.
- Status LEDs and logical error states.

## Raspberry Pi fallback responsibilities

- UART stream to the CF serial section through `/dev/tty*`.
- Linux BLE/Wi-Fi/USB libraries for the selected mode.
- USB host/hub support, preferably with a powered hub.
- Logging, configuration and watchdog through systemd.
- Rapid laboratory protocol development before porting to ESP32 firmware only.

## Phases

### FW-0: Laboratory UART

- ESP echo/loopback over UART.
- Configurable baud rate, for example 115200 8N1 by default.
- Log over USB-UART.
- Test with a PC terminal instead of the PDA.

### FW-1: BLE scan and connect

- Scan for Meshtastic/Heltec BLE devices.
- Select manually by MAC/name through the debug console.
- Connect, disconnect and reconnect.
- Show `BLE_CONN` state on an LED.

### FW-2: Meshtastic BLE GATT

- Find the correct Meshtastic BLE services/characteristics.
- Read notifications from Heltec V4.
- Write data to Heltec V4.
- Log MTU, errors and timeouts.

### FW-3: UART-to-BLE bridge

- Use a byte stream or framing that matches the actual Meshtastic BLE API.
- RX/TX queues, timeouts and backpressure.
- Optional RTS/CTS.
- Watchdog and reconnect without restarting the whole ESP.

### FW-3b: UART-to-Wi-Fi/USB gateway

- TCP/UDP server or client for testing without BLE.
- Optional USB debug channel separate from the production UART stream.
- Never send logs into the PDA data stream.

### RPI-0: Optional Linux fallback

- Open the CF serial UART as `/dev/tty*`.
- Implement a simple serial echo daemon.
- Add Wi-Fi/BLE/USB libraries for the target test.
- Run it as a systemd service and log errors.
- Do not treat it as the target firmware because of power use and boot time.

### FW-4: PDA integration

- Test `COMx` from a Windows Mobile terminal.
- Test the MeshPDA-CE serial transport.
- Suspend/resume test: sleep and wake the PDA, then confirm the COM port recovers.
- Run a long connection test and check behavior after BLE signal loss.

## Configuration

Rev. A may be configured through the debug console:

- Heltec BLE MAC or name prefix.
- Baud rate.
- Flow control on/off.
- Log level.
- BLE reconnect interval.

A simple AT-like command mode on the same COM port can be added later, after the data mode is stable.

## Future MeshPDA-CE integration

MeshPDA-CE may later add a transport:

```text
CONNECT -> SERIAL/COM
```

Minimum settings:

- Port: `COM1` through `COM9`.
- Baud rate: 9600 / 57600 / 115200.
- Flow control: none / RTS-CTS.
- Auto reconnect.

Keep the transport isolated from the UI like the TCP transport. The Meshtastic codec can remain shared if the ESP provides the same stream framing as the TCP API. If the BLE API needs different framing, translate it primarily in the ESP so the PDA stays simple.

The Raspberry Pi option may be used as a quick development step: validate the protocol in Python/C on Linux, then port the stable parts to ESP32.

## Rev. A diagnostic commands

| Command | Meaning |
|---|---|
| `status` | BLE/UART state, queues and uptime |
| `scan` | List available BLE devices |
| `connect <addr>` | Connect to Heltec |
| `disconnect` | Disconnect BLE |
| `set baud <n>` | Set UART baud rate |
| `log <level>` | Set log verbosity |
| `reboot` | Restart ESP |

## Firmware risks

- Meshtastic BLE is not the same transport as a TCP socket; it may need a GATT translation layer.
- BLE MTU and notifications can limit transfer size and throughput.
- BLE loss must not leave the PDA COM port stuck.
- If MeshPDA-CE uses the ESP UART for data, the ESP must not send debug text into that production stream.
