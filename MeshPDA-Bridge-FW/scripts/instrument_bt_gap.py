Import("env")

from pathlib import Path


MARKER = "[B64-GAP]"


# Keep pairing diagnostics useful without writing private device IDs or credentials to UART logs.
def replace_once(source, old, new, label):
    count = source.count(old)
    if count == 0 and MARKER in source:
        return source
    if count != 1:
        raise RuntimeError("BluetoothSerial diagnostic patch could not find unique block: " + label)
    return source.replace(old, new, 1)


platform = env.PioPlatform()
framework_dir = platform.get_package_dir("framework-arduinoespressif32")
if not framework_dir:
    raise RuntimeError("Arduino ESP32 framework package was not found")

source_path = Path(framework_dir) / "libraries" / "BluetoothSerial" / "src" / "BluetoothSerial.cpp"
source = source_path.read_text(encoding="utf-8")
if MARKER not in source:
    source = replace_once(
        source,
        "        case ESP_BT_GAP_AUTH_CMPL_EVT:\n            if (param->auth_cmpl.stat == ESP_BT_STATUS_SUCCESS) {",
        "        case ESP_BT_GAP_AUTH_CMPL_EVT:\n"
        "            Serial.printf(\"[B64-GAP] event=AUTH_CMPL status=%d\\n\", param->auth_cmpl.stat);\n"
        "            if (param->auth_cmpl.stat == ESP_BT_STATUS_SUCCESS) {",
        "AUTH_CMPL",
    )
    source = replace_once(
        source,
        "        case ESP_BT_GAP_PIN_REQ_EVT:\n            // default pairing pins\n            log_i(\"ESP_BT_GAP_PIN_REQ_EVT min_16_digit:%d\", param->pin_req.min_16_digit);",
        "        case ESP_BT_GAP_PIN_REQ_EVT:\n"
        "            Serial.printf(\"[B64-GAP] event=PIN_REQ min16=%d\\n\", param->pin_req.min_16_digit);\n"
        "            // default pairing pins\n            log_i(\"ESP_BT_GAP_PIN_REQ_EVT min_16_digit:%d\", param->pin_req.min_16_digit);",
        "PIN_REQ",
    )
    source = replace_once(
        source,
        "                esp_bt_gap_pin_reply(param->pin_req.bda, true, 16, pin_code);",
        "                esp_err_t pin_reply_status = esp_bt_gap_pin_reply(param->pin_req.bda, true, 16, pin_code);\n"
        "                Serial.printf(\"[B64-GAP] event=PIN_REPLY digits=16 status=%d\\n\", pin_reply_status);",
        "PIN_REPLY_16",
    )
    source = replace_once(
        source,
        "                esp_bt_gap_pin_reply(param->pin_req.bda, true, 4, pin_code);",
        "                esp_err_t pin_reply_status = esp_bt_gap_pin_reply(param->pin_req.bda, true, 4, pin_code);\n"
        "                Serial.printf(\"[B64-GAP] event=PIN_REPLY digits=4 status=%d\\n\", pin_reply_status);",
        "PIN_REPLY_4",
    )
    source = replace_once(
        source,
        "        case ESP_BT_GAP_CFM_REQ_EVT:\n            log_i(\"ESP_BT_GAP_CFM_REQ_EVT Please compare the numeric value: %d\", param->cfm_req.num_val);",
        "        case ESP_BT_GAP_CFM_REQ_EVT:\n"
        "            Serial.printf(\"[B64-GAP] event=SSP_CONFIRM\\n\");\n"
        "            log_i(\"ESP_BT_GAP_CFM_REQ_EVT\");",
        "SSP_CONFIRM",
    )
    source = replace_once(
        source,
        "                esp_bt_gap_ssp_confirm_reply(param->cfm_req.bda, true);",
        "                esp_err_t confirm_status = esp_bt_gap_ssp_confirm_reply(param->cfm_req.bda, true);\n"
        "                Serial.printf(\"[B64-GAP] event=SSP_CONFIRM_REPLY accepted=1 status=%d\\n\", confirm_status);",
        "SSP_CONFIRM_REPLY",
    )
    source = replace_once(
        source,
        "        case ESP_BT_GAP_KEY_NOTIF_EVT:\n            log_i(\"ESP_BT_GAP_KEY_NOTIF_EVT passkey:%d\", param->key_notif.passkey);",
        "        case ESP_BT_GAP_KEY_NOTIF_EVT:\n"
        "            Serial.printf(\"[B64-GAP] event=KEY_NOTIF\\n\");\n"
        "            log_i(\"ESP_BT_GAP_KEY_NOTIF_EVT\");",
        "KEY_NOTIF",
    )
    source = replace_once(
        source,
        "        case ESP_BT_GAP_KEY_REQ_EVT:\n            log_i(\"ESP_BT_GAP_KEY_REQ_EVT Please enter passkey!\");",
        "        case ESP_BT_GAP_KEY_REQ_EVT:\n"
        "            Serial.printf(\"[B64-GAP] event=KEY_REQ\\n\");\n"
        "            log_i(\"ESP_BT_GAP_KEY_REQ_EVT Please enter passkey!\");",
        "KEY_REQ",
    )
    source = source.replace("[B64-GAP]", MARKER)
    source_path.write_text(source, encoding="utf-8")

print("[BT-BRIDGE] BluetoothSerial GAP pairing diagnostics enabled in " + str(source_path))


def patch_spp_session(source):
    """Keep queued bytes attached to the SPP connection that accepted them."""
    marker = "[BRIDGE-SPP-SESSION]"
    receive_anchor = "    case ESP_SPP_DATA_IND_EVT://connection received data"
    receive_guard = receive_anchor + """
#if defined(MESH_PDA_SPP_SESSION_GUARD)
        if (param->data_ind.handle != _spp_session_snapshot().handle) break;
#endif"""
    if marker in source:
        if receive_guard not in source:
            if source.count(receive_anchor) != 1:
                raise RuntimeError("SPP session patch could not find unique receive block")
            source = source.replace(receive_anchor, receive_guard, 1)
        return source

    def replace(old, new, label):
        nonlocal source
        if source.count(old) != 1:
            raise RuntimeError("SPP session patch could not find unique block: " + label)
        source = source.replace(old, new, 1)

    replace("static uint32_t _spp_client = 0;", """static uint32_t _spp_client = 0;
#if defined(MESH_PDA_SPP_SESSION_GUARD)
// [BRIDGE-SPP-SESSION] No queued bytes may cross a CLOSE/OPEN boundary.
#include "SppSession.h"
static SppSession _spp_session;
static portMUX_TYPE _spp_session_mux = portMUX_INITIALIZER_UNLOCKED;
static SppSession _spp_session_snapshot() {
    portENTER_CRITICAL(&_spp_session_mux);
    SppSession current = _spp_session;
    portEXIT_CRITICAL(&_spp_session_mux);
    return current;
}
#endif""", "session identity")
    replace("typedef struct {\n        size_t len;\n        uint8_t data[];", """typedef struct {
        size_t len;
#if defined(MESH_PDA_SPP_SESSION_GUARD)
        SppSession session;
#endif
        uint8_t data[];""", "queued packet owner")
    replace("static esp_err_t _spp_queue_packet(uint8_t *data, size_t len){", """static esp_err_t _spp_queue_packet(uint8_t *data, size_t len
#if defined(MESH_PDA_SPP_SESSION_GUARD)
    , const SppSession *owner = nullptr
#endif
){
#if defined(MESH_PDA_SPP_SESSION_GUARD)
    SppSession current = _spp_session_snapshot();
    if (!current.handle || (owner && !owner->matches(current))) return ESP_FAIL;
#endif""", "enqueue owner argument")
    replace("    packet->len = len;\n    memcpy(packet->data, data, len);", """    packet->len = len;
#if defined(MESH_PDA_SPP_SESSION_GUARD)
    packet->session = current;
#endif
    memcpy(packet->data, data, len);""", "capture enqueue generation")
    replace("const uint16_t SPP_TX_MAX = 330;", """#if defined(MESH_PDA_SPP_SESSION_GUARD)
extern "C" size_t meshPdaSppWrite(uint32_t generation, uint32_t handle,
                                 const uint8_t *data, size_t length) {
    SppSession owner;
    owner.generation = generation; owner.handle = handle;
    return _spp_queue_packet(const_cast<uint8_t *>(data), length, &owner) == ESP_OK ? length : 0;
}
static SppSession _spp_tx_buffer_session;
#endif
const uint16_t SPP_TX_MAX = 330;""", "explicit-owner write entry")
    replace("        esp_err_t err = esp_spp_write(_spp_client, _spp_tx_buffer_len, _spp_tx_buffer);", """#if defined(MESH_PDA_SPP_SESSION_GUARD)
        SppSession current = _spp_session_snapshot();
        if (!_spp_tx_buffer_session.matches(current)) {
            _spp_tx_buffer_len = 0;
            return false;
        }
        // Use the captured handle, never whichever client arrived most recently.
        esp_err_t err = esp_spp_write(current.handle, _spp_tx_buffer_len, _spp_tx_buffer);
#else
        esp_err_t err = esp_spp_write(_spp_client, _spp_tx_buffer_len, _spp_tx_buffer);
#endif""", "worker send owner")
    replace("        if(_spp_tx_queue && xQueueReceive(_spp_tx_queue, &packet, portMAX_DELAY) == pdTRUE && packet){", """        if(_spp_tx_queue && xQueueReceive(_spp_tx_queue, &packet, portMAX_DELAY) == pdTRUE && packet){
#if defined(MESH_PDA_SPP_SESSION_GUARD)
            if (!packet->session.matches(_spp_session_snapshot())) {
                free(packet); packet = NULL;
                _spp_tx_buffer_len = 0;
                continue;
            }
            if (!_spp_tx_buffer_session.matches(packet->session)) _spp_tx_buffer_len = 0;
            _spp_tx_buffer_session = packet->session;
#endif""", "worker dequeue owner")
    for event in ("srv_open", "open"):
        old = "                _spp_client = param->" + event + ".handle;"
        new = old + """
#if defined(MESH_PDA_SPP_SESSION_GUARD)
                portENTER_CRITICAL(&_spp_session_mux);
                _spp_session.open(_spp_client);
                portEXIT_CRITICAL(&_spp_session_mux);
                if (_spp_rx_queue) xQueueReset(_spp_rx_queue);
#endif"""
        replace(old, new, event + " boundary")
    old = """            if(secondConnectionAttempt) {
                secondConnectionAttempt = false;
            } else {
                _spp_client = 0;
                xEventGroupSetBits(_spp_event_group, SPP_DISCONNECTED);
                xEventGroupSetBits(_spp_event_group, SPP_CONGESTED);
                xEventGroupSetBits(_spp_event_group, SPP_CLOSED);
                xEventGroupClearBits(_spp_event_group, SPP_CONNECTED);
            }"""
    replace(old, """#if defined(MESH_PDA_SPP_SESSION_GUARD)
            if (param->close.handle == _spp_client) {
                portENTER_CRITICAL(&_spp_session_mux);
                _spp_session.close(param->close.handle);
                portEXIT_CRITICAL(&_spp_session_mux);
                _spp_client = 0;
                xEventGroupSetBits(_spp_event_group, SPP_DISCONNECTED);
                xEventGroupSetBits(_spp_event_group, SPP_CONGESTED);
                xEventGroupSetBits(_spp_event_group, SPP_CLOSED);
                xEventGroupClearBits(_spp_event_group, SPP_CONNECTED);
            }
#else
""" + old + "\n#endif", "close matching handle")
    replace(receive_anchor, receive_guard, "receive matching handle")
    return source


source = patch_spp_session(source_path.read_text(encoding="utf-8"))
source_path.write_text(source, encoding="utf-8")
print("[BT-BRIDGE] SPP queue session guard enabled in " + str(source_path))


# The Arduino Bluedroid wrapper's BLERemoteDescriptor::writeValue() waits for
# ESP_GATTC_WRITE_DESCR_EVT but discards its ATT status. Expose the status for
# the CCCD subscription probe so a failed notification enable is actionable.
gatt_marker = "[B64-GATT]"
descriptor_path = Path(framework_dir) / "libraries" / "BLE" / "src" / "BLERemoteDescriptor.cpp"
descriptor_source = descriptor_path.read_text(encoding="utf-8")
if '#include "Arduino.h"' not in descriptor_source:
    descriptor_source = replace_once(
        descriptor_source,
        '#include "GeneralUtils.h"\n',
        '#include "GeneralUtils.h"\n#include "Arduino.h"\n',
        "Arduino Serial diagnostics include",
    )
if gatt_marker not in descriptor_source:
    descriptor_source = replace_once(
        descriptor_source,
        "\t\tcase ESP_GATTC_READ_DESCR_EVT:\n"
        "\t\t\t// If this event is not for us, then nothing further to do.\n",
        "\t\tcase ESP_GATTC_READ_DESCR_EVT:\n"
        "\t\t\tSerial.printf(\"[B64-GATT] event=READ_DESCR handle=%u status=%d len=%u\\n\",\n"
        "\t\t\t\t\tevtParam->read.handle, evtParam->read.status, evtParam->read.value_len);\n"
        "\t\t\t// If this event is not for us, then nothing further to do.\n",
        "READ_DESCR",
    )
    descriptor_source = replace_once(
        descriptor_source,
        "\t\tcase ESP_GATTC_WRITE_DESCR_EVT:\n"
        "\t\t\tif (evtParam->write.handle != getHandle())\n",
        "\t\tcase ESP_GATTC_WRITE_DESCR_EVT:\n"
        "\t\t\tSerial.printf(\"[B64-GATT] event=WRITE_DESCR handle=%u status=%d\\n\",\n"
        "\t\t\t\t\tevtParam->write.handle, evtParam->write.status);\n"
        "\t\t\tif (evtParam->write.handle != getHandle())\n",
        "WRITE_DESCR",
    )

# The upstream wrapper logs a failed descriptor write and then waits forever
# for a completion event that may never arrive. Release its waiter on immediate
# API errors, especially while the peer negotiates the requested MITM level.
write_guard = "[B64-GATT-WRITE-GUARD]"
if write_guard not in descriptor_source:
    descriptor_source = replace_once(
        descriptor_source,
        '\tif (errRc != ESP_OK) {\n'
        '\t\tlog_e("esp_ble_gattc_write_char_descr: %d", errRc);\n'
        '\t}\n\n'
        '\tm_semaphoreWriteDescrEvt.wait("writeValue");',
        '\tif (errRc != ESP_OK) {\n'
        '\t\tlog_e("esp_ble_gattc_write_char_descr: %d", errRc);\n'
        '\t\tm_semaphoreWriteDescrEvt.give(); // [B64-GATT-WRITE-GUARD]\n'
        '\t\treturn;\n'
        '\t}\n\n'
        '\tm_semaphoreWriteDescrEvt.wait("writeValue");',
        "descriptor write immediate-error guard",
    )

# Bound Bluedroid descriptor waits. A peer can reject a secured CCCD operation
# without the Arduino wrapper surfacing it to registerForNotify()/readValue().
descriptor_timeouts = [
    (
        '\tm_semaphoreReadDescrEvt.wait("readValue");',
        '\tif (!m_semaphoreReadDescrEvt.timedWait("readValue", 5000)) {\n'
        '\t\tlog_e("[B64-GATT] read descriptor timed out: handle=%u", getHandle());\n'
        '\t\treturn "";\n'
        '\t} // [B64-GATT-TIMEOUT]\n',
        "descriptor read timeout",
    ),
    (
        '\tm_semaphoreWriteDescrEvt.wait("writeValue");',
        '\tif (!m_semaphoreWriteDescrEvt.timedWait("writeValue", 5000)) {\n'
        '\t\tlog_e("[B64-GATT] write descriptor timed out: handle=%u", getHandle());\n'
        '\t\treturn;\n'
        '\t} // [B64-GATT-TIMEOUT]\n',
        "descriptor write timeout",
    ),
]
if (
    '\t\tlog_e("esp_ble_gattc_read_char: rc=%d %s", errRc, GeneralUtils::errorToString(errRc));\n'
    '\t\treturn "";' in descriptor_source
):
    descriptor_source = replace_once(
        descriptor_source,
        '\t\tlog_e("esp_ble_gattc_read_char: rc=%d %s", errRc, GeneralUtils::errorToString(errRc));\n'
        '\t\treturn "";',
        '\t\tlog_e("esp_ble_gattc_read_char: rc=%d %s", errRc, GeneralUtils::errorToString(errRc));\n'
        '\t\tm_semaphoreReadDescrEvt.give(); // [B64-GATT-READ-GUARD]\n'
        '\t\treturn "";',
        "descriptor read immediate-error guard",
    )
for old, new, label in descriptor_timeouts:
    if old in descriptor_source:
        descriptor_source = replace_once(descriptor_source, old, new, label)

descriptor_path.write_text(descriptor_source, encoding="utf-8")

print("[BT-BRIDGE] Bluedroid descriptor ATT diagnostics enabled in " + str(descriptor_path))

# registerForNotify() also waits forever for the registration-complete event.
characteristic_path = Path(framework_dir) / "libraries" / "BLE" / "src" / "BLERemoteCharacteristic.cpp"
characteristic_source = characteristic_path.read_text(encoding="utf-8")
characteristic_timeout_marker = "[B64-GATT-REG-TIMEOUT]"
if characteristic_timeout_marker not in characteristic_source:
    characteristic_source = replace_once(
        characteristic_source,
        '\tm_semaphoreRegForNotifyEvt.wait("registerForNotify");',
        '\tif (!m_semaphoreRegForNotifyEvt.timedWait("registerForNotify", 5000)) {\n'
        '\t\tlog_e("[B64-GATT] register notify timed out: handle=%u", getHandle());\n'
        '\t\treturn;\n'
        '\t} // [B64-GATT-REG-TIMEOUT]\n',
        "register notify timeout",
    )
    characteristic_path.write_text(characteristic_source, encoding="utf-8")

print("[BT-BRIDGE] Bluedroid notification-registration timeout enabled in " + str(characteristic_path))

# Arduino 2.0.17 drops every later report for an address, including a scan
# response carrying its name. Merge only name/RSSI into the existing record;
# reparsing into that record would keep appending duplicate service UUIDs.
scan_path = Path(framework_dir) / "libraries" / "BLE" / "src" / "BLEScan.cpp"
scan_source = scan_path.read_text(encoding="utf-8")
scan_marker = "[B74-SCAN-NAME-MERGE]"
if scan_marker not in scan_source:
    old = ('\t\t\t\t\t\t\tlog_d("Ignoring %s, already seen it.", advertisedAddress.toString().c_str());\n')
    new = (
        '\t\t\t\t\t\t\t// [B74-SCAN-NAME-MERGE] Retain names from later scan responses.\n'
        '\t\t\t\t\t\t\tBLEAdvertisedDevice* existing = m_scanResults.m_vectorAdvertisedDevices[advertisedAddress.toString()];\n'
        '\t\t\t\t\t\t\texisting->setRSSI(param->scan_rst.rssi);\n'
        '\t\t\t\t\t\t\tif (m_shouldParse && param->scan_rst.adv_data_len + param->scan_rst.scan_rsp_len > 0) {\n'
        '\t\t\t\t\t\t\t\tBLEAdvertisedDevice update;\n'
        '\t\t\t\t\t\t\t\tupdate.parseAdvertisement((uint8_t*)param->scan_rst.ble_adv, param->scan_rst.adv_data_len + param->scan_rst.scan_rsp_len);\n'
        '\t\t\t\t\t\t\t\tif (update.haveName() && !update.getName().empty()) existing->setName(update.getName());\n'
        '\t\t\t\t\t\t\t}\n'
    )
    if scan_source.count(old) != 1:
        raise RuntimeError("BLEScan name-merge patch could not find unique duplicate block")
    scan_path.write_text(scan_source.replace(old, new, 1), encoding="utf-8")
print("[BT-BRIDGE] Bluedroid scan-response name merge enabled in " + str(scan_path))

# Arduino 2.0.17's CONNECT handler can run before OPEN assigns m_conn_id and
# then skips MTU exchange. Let this application issue it after connect()
# returns. The build flag leaves every other project/baseline behavior intact.
client_path = Path(framework_dir) / "libraries" / "BLE" / "src" / "BLEClient.cpp"
client_source = client_path.read_text(encoding="utf-8")
mtu_marker = "[BRIDGE-EXPLICIT-MTU]"
if mtu_marker not in client_source:
    old = ('\t\t\tesp_err_t errRc = esp_ble_gattc_send_mtu_req(gattc_if, evtParam->connect.conn_id);\n'
           '\t\t\tif (errRc != ESP_OK) {\n'
           '\t\t\t\tlog_e("esp_ble_gattc_send_mtu_req: rc=%d %s", errRc, GeneralUtils::errorToString(errRc));\n'
           '\t\t\t}\n')
    new = ('\t\t\t// [BRIDGE-EXPLICIT-MTU] Exchange owned by the unified bridge.\n'
           '#if !defined(MESH_PDA_EXPLICIT_MTU_EXCHANGE)\n' + old + '#endif\n')
    client_source = replace_once(client_source, old, new, "CONNECT MTU ownership")
    client_path.write_text(client_source, encoding="utf-8")
print("[BT-BRIDGE] Explicit MTU exchange build guard enabled in " + str(client_path))
