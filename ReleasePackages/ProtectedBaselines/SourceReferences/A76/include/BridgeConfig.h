#pragma once

#include <Arduino.h>

#ifndef MESH_PDA_BRIDGE_FW_VERSION
#define MESH_PDA_BRIDGE_FW_VERSION "A76"
#endif

static const char *BRIDGE_NAME = "MeshPDA-Bridge";
static const char *BRIDGE_AP_SSID = "MeshPDA-Bridge";
static const char *BRIDGE_AP_PASSWORD = "meshpda123";
static const char *BRIDGE_BT_NAME = "MeshPDA-Bridge";
static const char *BRIDGE_BT_PIN = "1234";

#ifndef BRIDGE_ENABLE_BT_SPP
#define BRIDGE_ENABLE_BT_SPP 0
#endif

#ifndef MESH_PDA_BT_BRIDGE_DIAGNOSTICS
#define MESH_PDA_BT_BRIDGE_DIAGNOSTICS 0
#endif

static const uint8_t BRIDGE_AP_IP_1 = 192;
static const uint8_t BRIDGE_AP_IP_2 = 168;
static const uint8_t BRIDGE_AP_IP_3 = 77;
static const uint8_t BRIDGE_AP_IP_4 = 1;

static const uint16_t BRIDGE_DATA_PORT = 4403;
static const uint16_t BRIDGE_COMMAND_PORT = 4499;
static const uint16_t BRIDGE_DEFAULT_TARGET_PORT = 4403;
static const char *BRIDGE_DEFAULT_TARGET_IP = "192.168.77.2";
static const char *BRIDGE_DEFAULT_STA_SSID = "";
static const char *BRIDGE_DEFAULT_STA_PASSWORD = "";
static const unsigned long BRIDGE_TCP_RETRY_INTERVAL_MS = 8000;
static const int32_t BRIDGE_TCP_CONNECT_TIMEOUT_MS = 350;

enum BridgeMode
{
    BRIDGE_MODE_WIFI_TCP = 0,
    BRIDGE_MODE_BT_TCP = 1,
    BRIDGE_MODE_WIFI_BLE = 2,
    BRIDGE_MODE_BT_BLE = 3
};
