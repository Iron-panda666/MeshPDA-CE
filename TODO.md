# Open work

A119 is ready for device testing. The [current status](docs/development/CURRENT_STATUS.md) and [A119 record](docs/development/A119_WIFI_RADIO.md) show what has been checked so far. Issue state is tracked on [GitHub](https://github.com/Iron-panda666/MeshPDA-CE/issues).

## Start here

Fix [#80](https://github.com/Iron-panda666/MeshPDA-CE/issues/80), the old regression runner's missing source dependencies, so the documented full command works again. The temporary diagnostic copy passes, but the checked-in runner hasn't been repaired.

Test #52, #55, #59 and #70 together: one private text, reception on the second node, ACK/NO ACK behavior, duplicate handling and the actual selected Meshtastic channel/recipient. [#44](https://github.com/Iron-panda666/MeshPDA-CE/issues/44) still needs local Clear/restart checks using a safe test copy of the data.

For TCP/LAN use, [#81](https://github.com/Iron-panda666/MeshPDA-CE/issues/81) tracks the remaining network-control and relay limits. Use an isolated network with enforced firewall rules until those limits are addressed.

## Connection and UI checks

Both protocols open CONNECT, but #69 still includes the wider connection-flow cleanup. #72 covers M5 Wi-Fi scan/save/association, #73 the SPP Set target action and #74 the route names and Expert visibility. #77 has passed the M5 radio checks; real PDA/SPP/BLE traffic and Wi-Fi client reconnection are still needed.

Check the composer and picker (#50, #54) and map marker selection (#51).

### Completed in A116

- [x] [#46](https://github.com/Iron-panda666/MeshPDA-CE/issues/46) Chat history scrolling and hardware navigation
- [x] [#47](https://github.com/Iron-panda666/MeshPDA-CE/issues/47) Unicode emoji entry and rendering
- [x] [#49](https://github.com/Iron-panda666/MeshPDA-CE/issues/49) Separate bridge timeouts from PIN errors
- [x] [#53](https://github.com/Iron-panda666/MeshPDA-CE/issues/53) Stored calendar dates in message history

For future regression testing, check Wi-Fi and SPP reconnect failures, Android emoji exchange and QVGA/VGA history with active drafts, incoming messages and delivery indicators. Full device coverage remains unverified.

## Other functions still needing a device test

Contact import (#67) needs file/low-memory tests on hx4700 and ScanWedge/camera checks on Dolphin. CAB installation is also unverified. My advert/history (#48), telemetry (#45), manual repeater routes (#56) and Flood scope/radio readback (#57) need their own deliberate tests; don't send RF traffic or change radio settings automatically.

## Later

- [ ] [#82](https://github.com/Iron-panda666/MeshPDA-CE/issues/82) Verify a generic ESP-WROOM-32 Bridge build. Check flash and heap on a 4 MB board, then test Wi-Fi-to-BLE and Classic Bluetooth SPP-to-BLE with a real PDA and node.

[#76](https://github.com/Iron-panda666/MeshPDA-CE/issues/76) is optional support for credits attached to user-supplied maps. It isn't a mandatory licence view for the dataset-free viewer. [#78](https://github.com/Iron-panda666/MeshPDA-CE/issues/78) records the [Vita-first web proposal](docs/development/VITA_PSP_WEB_PROPOSAL.md); no web service is enabled. Palm integration is deferred.

The separate [license/provenance review](LICENSE_STATUS.md) is still open.
