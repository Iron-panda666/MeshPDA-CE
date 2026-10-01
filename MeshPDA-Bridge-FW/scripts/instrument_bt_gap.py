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

print("[B64] BluetoothSerial GAP pairing diagnostics enabled in " + str(source_path))
