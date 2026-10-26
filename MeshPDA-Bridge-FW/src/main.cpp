#include <Arduino.h>

#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
#include <M5Unified.h>
#elif defined(MESH_PDA_BOARD_M5STICKC_PLUS)
#include <M5StickCPlus.h>
#else
#include <M5StickC.h>
#endif

#include "BridgeConfig.h"
#include "BridgeWifiCodec.h"
#include "NodeReconnect.h"
#include "BridgeHealth.h"
#include "SppSession.h"
#include "BridgeGattTiming.h"

#if BRIDGE_ENABLE_BT_SPP
#include <BluetoothSerial.h>
#include <esp_bt.h>
#include <BLEDevice.h>
#include <BLESecurity.h>
#else
#include <NimBLEDevice.h>
#include <NimBLEUtils.h>
#include <freertos/queue.h>
#endif
#include <Preferences.h>
#include <WiFi.h>
#include <Wire.h>
#include <string.h>
#include <errno.h>
#include <time.h>
#include <esp_system.h>
#include <lwip/sockets.h>
#include <freertos/FreeRTOS.h>
#include <esp_heap_caps.h>

#if BRIDGE_ENABLE_BT_SPP
using NimBLEClient = BLEClient;
using NimBLERemoteCharacteristic = BLERemoteCharacteristic;
using NimBLERemoteService = BLERemoteService;
using NimBLEAddress = BLEAddress;
#define NimBLEDevice BLEDevice
#define BLE_ADDR_PUBLIC BLE_ADDR_TYPE_PUBLIC
#endif

#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
#include <esp_system.h>
#endif

extern "C" {
#include <esp_wifi.h>
}

#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
#define BRIDGE_LCD M5.Display
#else
#define BRIDGE_LCD M5.Lcd
#endif

static WiFiServer pdaDataServer(BRIDGE_DATA_PORT);
static WiFiServer commandServer(BRIDGE_COMMAND_PORT);
static WiFiClient pdaWifiClient;
static WiFiClient commandClient;
static unsigned long commandClientOpenedAt = 0;
static WiFiClient meshTcpClient;
#if BRIDGE_ENABLE_BT_SPP
static BluetoothSerial SerialBT;
#endif
static Preferences prefs;

// BM8563 keeps a backup of UTC. It does not get to set the node's clock.
static bool backupRtcPresent = false;
static bool backupRtcValid = false;
static uint32_t backupRtcUtc = 0;
static uint32_t backupRtcSyncCount = 0;
static unsigned long backupRtcLastRead = 0;
static const char *backupRtcSource = "unset";
static const char *backupRtcError = "none";
static const char *backupRtcSyncError = "none";

static bool rtcLeapYear(int year)
{
    return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}

static void refreshBackupRtc(bool force = false)
{
    if (!force && millis() - backupRtcLastRead < 1000) return;
    backupRtcLastRead = millis();
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    backupRtcPresent = M5.Rtc.isEnabled();
    m5::rtc_datetime_t value;
    backupRtcValid = false;
    backupRtcUtc = 0;
    if (!backupRtcPresent) { backupRtcError = "not_present"; return; }
    if (!M5.Rtc.getDateTime(&value)) { backupRtcError = "read_failed"; return; }
    if (M5.Rtc.getVoltLow()) { backupRtcError = "voltage_low"; return; }
    int year = value.date.year, month = value.date.month, day = value.date.date;
    static const int monthDays[] = {31,28,31,30,31,30,31,31,30,31,30,31};
    if (year < 2020 || year > 2099 || month < 1 || month > 12 || day < 1 ||
        day > monthDays[month - 1] + ((month == 2 && rtcLeapYear(year)) ? 1 : 0) ||
        value.time.hours < 0 || value.time.hours > 23 || value.time.minutes < 0 || value.time.minutes > 59 ||
        value.time.seconds < 0 || value.time.seconds > 59)
    { backupRtcError = "invalid_date"; return; }
    uint32_t days = day - 1;
    for (int y = 1970; y < year; ++y) days += rtcLeapYear(y) ? 366 : 365;
    for (int m = 1; m < month; ++m) days += monthDays[m - 1] + ((m == 2 && rtcLeapYear(year)) ? 1 : 0);
    backupRtcUtc = days * 86400UL + value.time.hours * 3600UL + value.time.minutes * 60UL + value.time.seconds;
    backupRtcValid = true;
    backupRtcError = "none";
    if (strcmp(backupRtcSource, "unset") == 0) backupRtcSource = "retained";
#endif
}

static void mirrorPdaUtcToBackupRtc(const uint8_t *data, size_t length)
{
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    if (length != 5 || data[0] != 0x06) return;
    uint32_t epoch = (uint32_t)data[1] | ((uint32_t)data[2] << 8) |
                     ((uint32_t)data[3] << 16) | ((uint32_t)data[4] << 24);
    if (epoch < 1577836800UL || epoch >= 4102444800UL) { backupRtcSyncError = "pda_date_invalid"; return; }
    if (!M5.Rtc.isEnabled()) { backupRtcSyncError = "not_present"; return; }
    // Convert UTC directly, also on SDKs whose time_t ends in 2038.
    struct tm calendar = {};
    uint32_t days = epoch / 86400UL, remaining = days;
    int year = 1970;
    while (remaining >= (rtcLeapYear(year) ? 366U : 365U))
    { remaining -= rtcLeapYear(year) ? 366U : 365U; ++year; }
    static const int monthDays[] = {31,28,31,30,31,30,31,31,30,31,30,31};
    int month = 0;
    while (remaining >= (uint32_t)(monthDays[month] + ((month == 1 && rtcLeapYear(year)) ? 1 : 0)))
    { remaining -= monthDays[month] + ((month == 1 && rtcLeapYear(year)) ? 1 : 0); ++month; }
    calendar.tm_year = year - 1900; calendar.tm_mon = month; calendar.tm_mday = remaining + 1;
    calendar.tm_wday = (days + 4) % 7;
    calendar.tm_hour = epoch % 86400UL / 3600UL;
    calendar.tm_min = epoch % 3600UL / 60UL; calendar.tm_sec = epoch % 60UL;
    M5.Rtc.setDateTime(&calendar);
    refreshBackupRtc(true);
    if (backupRtcValid && backupRtcUtc >= epoch && backupRtcUtc - epoch <= 2)
    {
        backupRtcSource = "pda";
        backupRtcSyncError = "none";
        backupRtcSyncCount++;
        Serial.printf("RTC backup synchronized from PDA utc=%lu count=%lu\n",
                      (unsigned long)backupRtcUtc, (unsigned long)backupRtcSyncCount);
    }
    else { backupRtcSyncError = "write_unverified"; }
#endif
}

static BridgeMode bridgeMode = BRIDGE_MODE_WIFI_TCP;
static String targetIp = BRIDGE_DEFAULT_TARGET_IP;
static uint16_t targetPort = BRIDGE_DEFAULT_TARGET_PORT;
static String staSsid = BRIDGE_DEFAULT_STA_SSID;
static String staPassword = BRIDGE_DEFAULT_STA_PASSWORD;

static bool btSppStarted = false;
static bool btRawTunnelActive = false;
static String btCommandLine = "";
static bool lastBtClientConnected = false;
static uint32_t bytesBtControlRx = 0;
static uint32_t btAuthSuccessCount = 0;
static uint32_t btAuthFailureCount = 0;
static bool btAuthResultSeen = false;
static bool btLastAuthSucceeded = false;
// BT callbacks have their own task; diagnostics that allocate can wait for loop().
static volatile bool btAuthDiagPending = false;
static volatile bool btSppOpenDiagPending = false;
static volatile bool btSppCloseDiagPending = false;
static volatile int btSppOpenStatus = 0;
static volatile int btSppCloseStatus = 0;
#if BRIDGE_ENABLE_BT_SPP
static SppSession btCallbackSession;
static portMUX_TYPE btSessionMux = portMUX_INITIALIZER_UNLOCKED;
static uint32_t btObservedGeneration = 0;

// The guarded BluetoothSerial worker keeps this same owner on queued TX.
extern "C" size_t meshPdaSppWrite(uint32_t generation, uint32_t handle,
                                 const uint8_t *data, size_t length);

static SppSession snapshotBtSession()
{
    portENTER_CRITICAL(&btSessionMux);
    SppSession current = btCallbackSession;
    portEXIT_CRITICAL(&btSessionMux);
    return current;
}

class BtSessionStream : public Stream
{
    SppSession owner;
public:
    BtSessionStream() : owner() { setTimeout(2); }
    void bind(const SppSession &session) { owner = session; }
    bool isCurrent() const { return owner.matches(snapshotBtSession()); }
    int available() override { return isCurrent() ? SerialBT.available() : 0; }
    int read() override { return isCurrent() ? SerialBT.read() : -1; }
    int peek() override { return isCurrent() ? SerialBT.peek() : -1; }
    void flush() override { if (isCurrent()) SerialBT.flush(); }
    size_t write(uint8_t value) override { return write(&value, 1); }
    size_t write(const uint8_t *data, size_t length) override
    { return meshPdaSppWrite(owner.generation, owner.handle, data, length); }
};
static BtSessionStream btSessionStream;
#endif
static bool pdaWifiAssociated = false;
static bool pdaConnected = false;
static bool meshConnected = false;
// The LCD flags are only a snapshot. A peer can disappear after forwarding
// but before the next refresh, so track session ownership separately.
static bool tcpTargetSessionActive = false;
static bool pdaWifiSessionActive = false;
static bool bleReady = false;
static NodeReconnect nodeReconnect;
static String reconnectAddress;
static String reconnectProfile;
static uint32_t nodeLinkEpoch = 0;
static unsigned long nodeStatusAt = 0;
static uint8_t nodeStatusLast = 255;
static bool nodeReconnectScanPending = false;
static bool nodePdaHandshakeRequired = false;
static bool bleStackStarted = false;
static unsigned long lastLcdUpdate = 0;
static unsigned long lastTargetAttempt = 0;
static unsigned long lastStaAttempt = 0;
static unsigned long lastSerialStatus = 0;
static unsigned long lastBtBridgeHeartbeat = 0;
static unsigned long lastBleScan = 0;
static unsigned long lastApStationPoll = 0;
static String lastLcdSignature = "";
static bool forceLcdRedraw = true;
static bool lcdStaticFrameDrawn = false;
static int lcdStaticFrameWidth = 0;
static int lcdStaticFrameHeight = 0;
static bool restartChordArmed = false;
// Lock the buttons, not the bridge: PDA commands and forwarding keep working.
// Boot unlocked; an accidental button press does not need a permanent NVS entry.
static bool controlsLocked = false;
static bool lockHoldHandled = false;
static const uint32_t BUTTON_LOCK_HOLD_MS = 3000;

// Optional M5StickC Joystick HAT (U073), on Grove I2C.
// No HAT? The bridge still does its day job.
static const uint8_t JOYSTICK_HAT_I2C_ADDRESS = 0x38;
static const int JOYSTICK_HAT_SDA_PIN = 0;
static const int JOYSTICK_HAT_SCL_PIN = 26;
static bool joystickHatPresent = false;
static bool joystickHatAxisLatched = false;
static unsigned long lastJoystickPoll = 0;
static unsigned long lastJoystickAction = 0;

static uint32_t bytesPdaToMesh = 0;
static uint32_t bytesMeshToPda = 0;
static uint32_t bytesBleTx = 0;
static uint32_t bytesBleRx = 0;
static uint32_t bleNotifyCount = 0;
static uint32_t bleWriteFailCount = 0;
static unsigned long lastBleTxAt = 0;
static unsigned long lastBleRxAt = 0;
static unsigned long lastPdaRxAt = 0;
static unsigned long lastPdaTxAt = 0;
static String lastCommandText = "";
static String lastResponseText = "";
static uint8_t apStationCount = 0;
static AppHealth appHealth;
static String pdaDataProfile;
static bool healthFramePending = false;
static uint8_t healthFrame[28];
static unsigned long healthFrameAt = 0, forwardErrorAt = 0, nodeConnectErrorAt = 0;
static bool nodeConnecting = false, healthScanKnown = false, healthScanFound = false;
static unsigned long healthScanAt = 0;
static bool lastHealthDataOutput = false;
static char bridgeBuffer[192];
static String serialCommandLine = "";
static volatile bool bleScanAsyncRunning = false;
static volatile bool bleScanAsyncDone = false;
static bool bleScanAsyncFound = false;
static uint8_t bleScanAsyncSeconds = 5;
static unsigned long bleScanAsyncStartedAt = 0;
static unsigned long bleScanAsyncFinishedAt = 0;
// BLEScan calls back from the ESP32 BLE task. Touching the LCD, Wi-Fi sockets
// or M5 state there raced the main loop and could reboot the bridge mid-scan.
// Just raise a flag here; the main loop will collect the results.
static volatile bool bleScanAsyncCallbackPending = false;
static BLEScan *bleScanAsyncInstance = nullptr;

static const char *MESHTASTIC_BLE_SERVICE_UUID = "6ba1b218-15a8-461f-9fa8-5dcae273eafd";
static const char *MESHTASTIC_TORADIO_UUID = "f75c76d2-129e-4dad-a1dd-7866124401e7";
static const char *MESHTASTIC_FROMRADIO_UUID = "2c55e69e-4993-11ed-b878-0242ac120002";
static const char *MESHTASTIC_FROMNUM_UUID = "ed9da18c-a800-4f66-a670-aa7547e34453";
static const char *MESHCORE_BLE_SERVICE_UUID = "6e400001-b5a3-f393-e0a9-e50e24dcca9e";
static const char *NUS_RX_UUID = "6e400002-b5a3-f393-e0a9-e50e24dcca9e";
static const char *NUS_TX_UUID = "6e400003-b5a3-f393-e0a9-e50e24dcca9e";
static volatile uint32_t meshCoreBlePasskey = 123456; // Runtime PIN, never logged or written to NVS.
static const size_t MESHCORE_MAX_FRAME_SIZE = 176;
// A standard contact reply needs 148 bytes. ESP32 MeshCore offers MTU 176
// (173 payload bytes), which is enough; its whole 176-byte buffer need not fit.
static const uint16_t MESHCORE_MIN_ATT_MTU = 148 + 3;
static const uint16_t MESHCORE_REQUESTED_ATT_MTU = 517;

static int bleDeviceCount = 0;
static int bleBestRssi = -999;
static bool bleMeshtasticSeen = false;
static bool bleMeshCoreSeen = false;
static bool bleConnected = false;
static bool bleGattReady = false;
static volatile bool bleSecurityRequested = false;
static volatile bool bleSecurityOk = false;
static volatile bool bleSecurityAuthenticated = false;
static volatile bool bleSecurityBonded = false;
#if BRIDGE_ENABLE_BT_SPP
static volatile uint8_t bleSecurityAuthMode = 0;
static volatile uint8_t bleSecurityFailReason = 0;
static volatile int bleLinkDisconnectReason = -1;
static volatile unsigned long bleLinkDisconnectAt = 0;
static volatile unsigned int blePasskeyRequests = 0;
static volatile unsigned int bleSecurityRequests = 0;
static volatile int bleBondRemoveStatus = -1;
static volatile unsigned int bleConnParamUpdates = 0;
static volatile int bleConnParamStatus = -1;
static volatile uint16_t bleConnParamInterval = 0;
static volatile uint16_t bleConnParamLatency = 0;
static volatile uint16_t bleConnParamTimeout = 0;
static volatile bool bleMtuComplete = false;
static volatile uint16_t bleNegotiatedMtu = 23;
static volatile int bleMtuStatus = -1;
static volatile bool meshCoreWritePending = false;
static volatile bool meshCoreWriteComplete = false;
static volatile uint16_t meshCoreWriteHandle = 0;
static volatile int meshCoreWriteStatus = -1;
#endif
static uint32_t meshCoreMtuRejectedFrames = 0;
static uint32_t meshCoreLocalErrors = 0;
static uint32_t meshCoreLocalErrorDrops = 0;
static volatile bool bleAuthDiagPending = false;
static volatile bool bleDisconnectDiagPending = false;
#if !BRIDGE_ENABLE_BT_SPP
// Save the GAP error before connection cleanup can wipe it away.
// Queue plain POD values on the BLE task; leave Strings and UART logs to loop().
struct BleGapDiagnostic
{
    unsigned long at;
    uint8_t event;
    uint16_t handle;
    int status;
    uint16_t detail;
    uint16_t interval;
    uint16_t latency;
    uint16_t supervisionTimeout;
    uint8_t encrypted;
    uint8_t authenticated;
    uint8_t bonded;
};
static QueueHandle_t bleGapDiagnosticQueue = nullptr;
static volatile uint32_t bleGapDiagnosticDropped = 0;
static int bleGapConnectStatus = -1;
static int bleGapEncryptionStatus = -1;
static int bleGapDisconnectReason = -1;
static int bleSecureCallStatus = -1;
#endif
static bool meshCoreProbeOk = false;
static bool meshCoreProbeAttempted = false;
static String bridgeBleProfile = "AUTO";
static String bleBestName = "";
static String bleBestAddress = "";
static String bleBestServices = "";
static String bleBestProfile = "";
static String bleLastError = "";
static String bleConnectedName = "";
static String bleConnectedProfile = "";
static String bleConnectedAddress = "";
static String meshCoreProbeStatus = "idle";
static String bleMeshtasticName = "";
static String bleMeshtasticAddress = "";
static String bleMeshCoreName = "";
static String bleMeshCoreAddress = "";
static int bleMeshtasticRssi = -999;
static int bleMeshCoreRssi = -999;
static uint8_t bleBestAddressType = BLE_ADDR_PUBLIC;
static uint8_t bleMeshtasticAddressType = BLE_ADDR_PUBLIC;
static uint8_t bleMeshCoreAddressType = BLE_ADDR_PUBLIC;

static const int BLE_SCAN_LIST_MAX = 12;
struct BleScanItem
{
    String name;
    String address;
    String profile;
    String services;
    int rssi;
    uint8_t addressType;
};

static BleScanItem bleScanItems[BLE_SCAN_LIST_MAX];
static int bleScanItemCount = 0;
static int bleSelectedIndex = -1;
static String bleSelectedName = "";
static String bleSelectedAddress = "";
static String bleSelectedProfile = "";
static int bleSelectedRssi = -999;
static uint8_t bleSelectedAddressType = BLE_ADDR_PUBLIC;

static NimBLEClient *bleClient = nullptr;
static NimBLERemoteCharacteristic *bleToRadio = nullptr;
static NimBLERemoteCharacteristic *bleFromRadio = nullptr;
static NimBLERemoteCharacteristic *bleFromNum = nullptr;
static NimBLERemoteCharacteristic *bleNusRx = nullptr;
static NimBLERemoteCharacteristic *bleNusTx = nullptr;

static const uint8_t MESHTASTIC_STREAM_MAGIC_0 = 0x94;
static const uint8_t MESHTASTIC_STREAM_MAGIC_1 = 0xC3;
static const size_t MESHTASTIC_PACKET_MAX = 512;
// Reading Meshtastic removes a frame from the node's queue. Reserve room here
// first, and stop reading when the PDA cannot take any more. No room, no read.
struct MeshtasticRxPacket { uint8_t data[MESHTASTIC_PACKET_MAX]; uint16_t length; };
static MeshtasticRxPacket *meshtasticRxQueue = nullptr;
static const uint8_t MESHTASTIC_RX_CAPACITY = 8;
static uint8_t meshtasticRxHead = 0, meshtasticRxTail = 0, meshtasticRxCount = 0;
static portMUX_TYPE meshtasticMux = portMUX_INITIALIZER_UNLOCKED;
static volatile uint32_t meshtasticNotifySequence = 0;
static uint32_t meshtasticReadSequence = 0;
static bool meshtasticDrainNeeded = false;
static unsigned long meshtasticPollAt = 0;
enum MeshtasticGattOperation { MT_IDLE, MT_READ, MT_WRITE };
static volatile MeshtasticGattOperation meshtasticOperation = MT_IDLE;
static volatile bool meshtasticOperationComplete = false;
static volatile int meshtasticOperationStatus = -1;
static unsigned long meshtasticOperationAt = 0;
static uint16_t meshtasticWriteLength = 0;
static uint32_t meshtasticReadBytes = 0;
static void resetMeshtasticSession();
static void serviceMeshtasticGatt();
static bool hasPdaDataOutput();
#if BRIDGE_ENABLE_BT_SPP
static void onMeshtasticGattEvent(esp_gattc_cb_event_t event, esp_gatt_if_t gattcIf,
                                  esp_ble_gattc_cb_param_t *param);
#endif
// Put the large contact queue in the PLUS2's PSRAM. Wi-Fi and BT still need
// the internal heap, and neither likes being squeezed out by a contact burst.
// Boards without PSRAM use the smaller 32-frame queue.
// The anthill is full. Nobody told the queen about RAM limits.
struct BleRxPacket
{
    uint8_t data[256];
    uint16_t length;
    bool localResponse;
};
static BleRxPacket *bleRxQueue = nullptr;
static uint16_t bleRxQueueCapacity = 0;
static bool bleRxQueueInPsram = false;
static uint16_t bleRxQueueHead = 0;
static uint16_t bleRxQueueTail = 0;
static uint16_t bleRxQueueCount = 0;
static portMUX_TYPE bleRxQueueMux = portMUX_INITIALIZER_UNLOCKED;
static uint32_t bleRxDroppedFrames = 0;
static uint32_t bleRxOversizedFrames = 0;
static uint32_t bleRxClearedFrames = 0;
static uint16_t bleRxQueuePeak = 0;
static unsigned long lastBleRxTraceAt = 0;

struct BleRxQueueStats
{
    uint32_t bytes;
    uint32_t notifications;
    uint32_t dropped;
    uint32_t oversized;
    uint32_t cleared;
    uint16_t count;
    uint16_t peak;
};

// Keep ownership of a frame until the transport accepts every byte.
// A new PDA connection must start with a whole frame, not someone else's tail.
// One packet at a time. The tunnel is narrow.
static uint8_t blePdaFrame[MESHTASTIC_PACKET_MAX + 4];
static size_t blePdaFrameLength = 0;
static bool blePdaIsHealth = false;
static size_t blePdaFrameOffset = 0;
static unsigned long blePdaLastProgressAt = 0;
static unsigned long blePdaRetryAt = 0;
static unsigned long blePdaStallDiagAt = 0;
static int blePdaLastWriteError = 0;
static const unsigned long PDA_FRAME_WRITE_TIMEOUT_MS = 5000;
static uint32_t pdaForwardedFrames = 0;
static uint32_t pdaPartialWrites = 0;
static uint32_t pdaWriteRetries = 0;
static uint32_t pdaWriteFailures = 0;
static uint32_t pdaAbortedFrames = 0;

static uint8_t tcpFrameBuffer[512];
static uint16_t tcpFrameLength = 0;
static uint16_t tcpFrameIndex = 0;
static uint8_t tcpFrameState = 0;
struct TcpTunnelPending
{
    uint8_t data[512];
    size_t length = 0, offset = 0;
    unsigned long progressAt = 0;
};
static TcpTunnelPending tcpToNodePending, tcpToPdaPending;
static bool tcpTunnelFailed = false;
static void resetTcpTunnelPending();

static void drawStatus();
static void requestStatusRedraw();
static void cycleMode();
static void cycleModeBack();
static void changeMode(BridgeMode nextMode, const char *source);
static void setupBluetooth();
static void configureClassicAvailability();
static void serviceBleScanAsync();
static void cancelBleScanAsync(const char *reason);
static void resetAppHealth();
static bool consumeAppHealth(const uint8_t *data, size_t length, bool meshtastic);
static void serviceBridgeHealth();
static void processBleToPda();
static void deriveBridgeHealth(uint8_t &pda, uint8_t &link, uint8_t &node);
static void serviceBtSessionBoundary();
static String healthPdaText(uint8_t code);
static String healthLinkText(uint8_t code);
static String healthNodeText(uint8_t code);
static String bridgeModeToken();

static void b64Diag(const char *event, const String &detail = String())
{
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    Serial.printf("[BT-BRIDGE] ms=%lu event=%s mode=%s heap=%u heap_min=%u psram=%u psram_min=%u",
                  (unsigned long)millis(),
                  event == nullptr ? "-" : event,
                  bridgeModeToken(),
                  (unsigned int)ESP.getFreeHeap(),
                  (unsigned int)esp_get_minimum_free_heap_size(),
                  (unsigned int)heap_caps_get_free_size(MALLOC_CAP_SPIRAM),
                  (unsigned int)heap_caps_get_minimum_free_size(MALLOC_CAP_SPIRAM));
    if (detail.length() > 0)
    {
        Serial.print(" detail=");
        Serial.print(detail);
    }
    Serial.println();
    Serial.flush();
#else
    (void)event;
    (void)detail;
#endif
}

#if BRIDGE_ENABLE_BT_SPP
static void onBtAuthComplete(boolean success)
{
    btAuthResultSeen = true;
    btLastAuthSucceeded = success;
    if (success) ++btAuthSuccessCount;
    else ++btAuthFailureCount;
    // Avoid heap statistics and temporary Strings in the Bluedroid callback.
    btAuthDiagPending = true;
}

static void onBtSppEvent(esp_spp_cb_event_t event, esp_spp_cb_param_t *param)
{
    if (param == nullptr) return;
    switch (event)
    {
    case ESP_SPP_START_EVT:
        break;
    case ESP_SPP_SRV_OPEN_EVT:
        if (param->srv_open.status == ESP_SPP_SUCCESS)
        {
            portENTER_CRITICAL(&btSessionMux);
            btCallbackSession.open(param->srv_open.handle);
            portEXIT_CRITICAL(&btSessionMux);
        }
        btSppOpenStatus = (int)param->srv_open.status;
        btSppOpenDiagPending = true;
        break;
    case ESP_SPP_CLOSE_EVT:
        if ((!param->close.async && param->close.status == ESP_SPP_SUCCESS) || param->close.async)
        {
            portENTER_CRITICAL(&btSessionMux);
            btCallbackSession.close(param->close.handle);
            portEXIT_CRITICAL(&btSessionMux);
        }
        btSppCloseStatus = (int)param->close.status;
        btSppCloseDiagPending = true;
        break;
    default:
        break;
    }
}
#endif

static void setupJoystickHat()
{
    Wire.begin(JOYSTICK_HAT_SDA_PIN, JOYSTICK_HAT_SCL_PIN);
    Wire.beginTransmission(JOYSTICK_HAT_I2C_ADDRESS);
    joystickHatPresent = (Wire.endTransmission() == 0);
    Serial.println(joystickHatPresent ? "Joystick HAT detected" : "Joystick HAT not detected");
}

static bool readJoystickHat(int8_t &x, int8_t &y, uint8_t &button)
{
    // U073 data starts at register 0x02: signed X, signed Y, button.
    Wire.beginTransmission(JOYSTICK_HAT_I2C_ADDRESS);
    Wire.write((uint8_t)0x02);
    if (Wire.endTransmission(false) != 0) return false;

    int received = Wire.requestFrom(JOYSTICK_HAT_I2C_ADDRESS, (uint8_t)3);
    if (received < 3) return false;
    x = (int8_t)Wire.read();
    y = (int8_t)Wire.read();
    button = (uint8_t)Wire.read();
    return true;
}

#if !BRIDGE_ENABLE_BT_SPP
class MeshPdaBleClientCallbacks : public NimBLEClientCallbacks
{
public:
    void onDisconnect(NimBLEClient *client)
    {
        (void)client;
        // Do not race connect/cleanup String assignments on the Arduino task.
        bleDisconnectDiagPending = true;
    }

    uint32_t onPassKeyRequest()
    {
        bleSecurityRequested = true;
        return meshCoreBlePasskey;
    }

    bool onConfirmPIN(uint32_t pin)
    {
        bleSecurityRequested = true;
        (void)pin;
        return true;
    }

    void onAuthenticationComplete(ble_gap_conn_desc *desc)
    {
        bleSecurityOk = desc && desc->sec_state.encrypted != 0;
        bleSecurityAuthenticated = desc && desc->sec_state.authenticated != 0;
        bleSecurityBonded = desc && desc->sec_state.bonded != 0;
    }
};
#else
class MeshPdaBleClientCallbacks : public BLEClientCallbacks
{
public:
    void onConnect(BLEClient *client) { (void)client; }
    void onDisconnect(BLEClient *client)
    {
        (void)client;
        bleDisconnectDiagPending = true;
    }
};
#endif

#if BRIDGE_ENABLE_BT_SPP
class MeshPdaBluedroidSecurityCallbacks : public BLESecurityCallbacks
{
public:
    uint32_t onPassKeyRequest() { ++blePasskeyRequests; return meshCoreBlePasskey; }
    void onPassKeyNotify(uint32_t pass_key) { (void)pass_key; }
    bool onSecurityRequest() { ++bleSecurityRequests; return true; }
    bool onConfirmPIN(uint32_t pin) { (void)pin; return true; }
    void onAuthenticationComplete(esp_ble_auth_cmpl_t result)
    {
        bleSecurityOk = result.success;
        bleSecurityAuthMode = result.auth_mode;
        bleSecurityFailReason = result.fail_reason;
        bleSecurityAuthenticated = result.success && (result.auth_mode & ESP_LE_AUTH_REQ_MITM) != 0;
        bleSecurityBonded = result.success && (result.auth_mode & ESP_LE_AUTH_BOND) != 0;
        bleAuthDiagPending = true;
    }
};
static MeshPdaBluedroidSecurityCallbacks bleSecurityCallbacks;
static MeshPdaBleClientCallbacks bleClientCallbacks;
#else
static MeshPdaBleClientCallbacks bleClientCallbacks;
#endif

#if !BRIDGE_ENABLE_BT_SPP
static int onNimbleGapDiagnostic(ble_gap_event *event, void *arg)
{
    (void)arg;
    if (!event || !bleGapDiagnosticQueue) return 0;
    BleGapDiagnostic record = {};
    record.at = millis();
    record.event = event->type;
    ble_gap_conn_desc desc = {};
    bool haveDesc = false;
    switch (event->type)
    {
    case BLE_GAP_EVENT_CONNECT:
        record.handle = event->connect.conn_handle;
        record.status = event->connect.status;
        haveDesc = record.status == 0 && ble_gap_conn_find(record.handle, &desc) == 0;
        break;
    case BLE_GAP_EVENT_ENC_CHANGE:
        record.handle = event->enc_change.conn_handle;
        record.status = event->enc_change.status;
        haveDesc = ble_gap_conn_find(record.handle, &desc) == 0;
        break;
    case BLE_GAP_EVENT_DISCONNECT:
        record.handle = event->disconnect.conn.conn_handle;
        record.status = event->disconnect.reason;
        desc = event->disconnect.conn;
        haveDesc = true;
        break;
    case BLE_GAP_EVENT_PASSKEY_ACTION:
        record.handle = event->passkey.conn_handle;
        record.detail = event->passkey.params.action; // Never record the PIN.
        break;
    case BLE_GAP_EVENT_MTU:
        record.handle = event->mtu.conn_handle;
        record.detail = event->mtu.value;
        break;
    case BLE_GAP_EVENT_CONN_UPDATE:
        record.handle = event->conn_update.conn_handle;
        record.status = event->conn_update.status;
        haveDesc = ble_gap_conn_find(record.handle, &desc) == 0;
        break;
    case BLE_GAP_EVENT_CONN_UPDATE_REQ:
    case BLE_GAP_EVENT_L2CAP_UPDATE_REQ:
        record.handle = event->conn_update_req.conn_handle;
        if (event->conn_update_req.peer_params)
        {
            record.interval = event->conn_update_req.peer_params->itvl_min;
            record.detail = event->conn_update_req.peer_params->itvl_max;
            record.latency = event->conn_update_req.peer_params->latency;
            record.supervisionTimeout = event->conn_update_req.peer_params->supervision_timeout;
        }
        break;
    default:
        return 0;
    }
    if (haveDesc)
    {
        record.encrypted = desc.sec_state.encrypted;
        record.authenticated = desc.sec_state.authenticated;
        record.bonded = desc.sec_state.bonded;
        record.interval = desc.conn_itvl;
        record.latency = desc.conn_latency;
        record.supervisionTimeout = desc.supervision_timeout;
    }
    if (xQueueSend(bleGapDiagnosticQueue, &record, 0) != pdTRUE)
        ++bleGapDiagnosticDropped;
    // We are only listening here. NimBLEClient still takes care of pairing.
    return 0;
}

static void drainNimbleGapDiagnostics()
{
    if (!bleGapDiagnosticQueue) return;
    BleGapDiagnostic record;
    while (xQueueReceive(bleGapDiagnosticQueue, &record, 0) == pdTRUE)
    {
        const char *name = "unknown";
        switch (record.event)
        {
        case BLE_GAP_EVENT_CONNECT:
            name = "connect"; bleGapConnectStatus = record.status; break;
        case BLE_GAP_EVENT_ENC_CHANGE:
            name = "encryption"; bleGapEncryptionStatus = record.status; break;
        case BLE_GAP_EVENT_DISCONNECT:
            name = "disconnect"; bleGapDisconnectReason = record.status; break;
        case BLE_GAP_EVENT_PASSKEY_ACTION: name = "passkey_action"; break;
        case BLE_GAP_EVENT_MTU: name = "mtu"; break;
        case BLE_GAP_EVENT_CONN_UPDATE: name = "conn_update"; break;
        case BLE_GAP_EVENT_CONN_UPDATE_REQ: name = "conn_update_req"; break;
        case BLE_GAP_EVENT_L2CAP_UPDATE_REQ: name = "l2cap_update_req"; break;
        }
        Serial.printf("[BLE-GAP] ms=%lu event=%s handle=%u status=%d hex=0x%x detail=%u sec=%u auth=%u bond=%u interval=%u latency=%u supervision_ms=%u code=%s\n",
                      record.at, name, record.handle, record.status, record.status,
                      record.detail, record.encrypted, record.authenticated,
                      record.bonded, record.interval, record.latency,
                      (unsigned int)record.supervisionTimeout * 10,
                      NimBLEUtils::returnCodeToString(record.status));
    }
}
#else
static void drainNimbleGapDiagnostics() {}
#endif

static const char *apSecurityText()
{
    return "WPA-PSK/TKIP";
}

static uint32_t currentBootCount = 0;

static uint32_t nextBootSplashCounter()
{
    Preferences bootPrefs;
    uint32_t count = 0;
    if (bootPrefs.begin("pmb_boot", false))
    {
        count = bootPrefs.getUInt("count", 0);
        bootPrefs.putUInt("count", count + 1);
        bootPrefs.end();
    }
    return count;
}

static int textPixelWidth(const char *text, int textSize)
{
    if (text == nullptr) return 0;
    return (int)strlen(text) * 6 * textSize;
}

static void drawCenteredText(const char *text, int y, int textSize, uint16_t color)
{
    int w = BRIDGE_LCD.width();
    int x = (w - textPixelWidth(text, textSize)) / 2;
    if (x < 2) x = 2;
    BRIDGE_LCD.setTextSize(textSize);
    BRIDGE_LCD.setTextColor(color, BLACK);
    BRIDGE_LCD.setCursor(x, y);
    BRIDGE_LCD.print(text);
}

static const char *bootQuote(uint32_t count)
{
    switch (count % 3)
    {
    case 0: return "Welcome to the real world Neo";
    case 1: return "You're afraid of change";
    default: return "I don't know the future";
    }
}

static void drawBootSplash()
{
    uint32_t count = nextBootSplashCounter();
    currentBootCount = count;
    const char *quote = bootQuote(count);
    int w = BRIDGE_LCD.width();
    int h = BRIDGE_LCD.height();
    int titleSize = w >= 200 ? 2 : 1;
    int titleY = h >= 120 ? 20 : 12;
    int bridgeY = titleY + (titleSize == 2 ? 22 : 14);
    int versionY = bridgeY + 16;
    int quoteY = h - 30;
    if (quoteY < versionY + 14) quoteY = versionY + 14;

    BRIDGE_LCD.fillScreen(BLACK);
    BRIDGE_LCD.drawRect(0, 0, w, h, DARKGREY);
    BRIDGE_LCD.drawLine(6, 8, w - 7, 8, GREEN);
    BRIDGE_LCD.drawLine(6, h - 9, w - 7, h - 9, GREEN);
    BRIDGE_LCD.drawCircle(16, 18, 5, GREEN);
    BRIDGE_LCD.drawCircle(w - 17, 18, 5, CYAN);
    drawCenteredText("MeshPDA", titleY, titleSize, GREEN);
    drawCenteredText("Bridge", bridgeY, titleSize, WHITE);
    drawCenteredText(MESH_PDA_BRIDGE_FW_VERSION, versionY, 1, CYAN);

    for (int dots = 0; dots < 4; dots++)
    {
        BRIDGE_LCD.fillRect(2, quoteY - 2, w - 4, 16, BLACK);
        int x = (w - textPixelWidth(quote, 1) - (dots * 6)) / 2;
        if (x < 2) x = 2;
        BRIDGE_LCD.setTextSize(1);
        BRIDGE_LCD.setTextColor(GREEN, BLACK);
        BRIDGE_LCD.setCursor(x, quoteY);
        BRIDGE_LCD.print(quote);
        for (int i = 0; i < dots; i++) BRIDGE_LCD.print(".");
        delay(420);
    }
}

static void setupM5Hardware()
{
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    auto cfg = M5.config();
    cfg.clear_display = true;
    cfg.output_power = true;
    M5.begin(cfg);
#else
    M5.begin();
#endif

#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    Serial.print("M5 board=");
    Serial.print((int)M5.getBoard());
    Serial.print(" display_board=");
    Serial.print((int)BRIDGE_LCD.getBoard());
    Serial.print(" display_count=");
    Serial.print((int)M5.getDisplayCount());
    Serial.print(" size=");
    Serial.print(BRIDGE_LCD.width());
    Serial.print("x");
    Serial.println(BRIDGE_LCD.height());
#endif

    BRIDGE_LCD.setRotation(1);
    if (BRIDGE_LCD.width() < BRIDGE_LCD.height())
    {
        BRIDGE_LCD.setRotation(BRIDGE_LCD.getRotation() ^ 1);
    }
    BRIDGE_LCD.wakeup();
    BRIDGE_LCD.setBrightness(255);
    setupJoystickHat();
    drawBootSplash();
    lcdStaticFrameDrawn = false;
    lcdStaticFrameWidth = 0;
    lcdStaticFrameHeight = 0;
}

static const char *modeText()
{
    switch (bridgeMode)
    {
    case BRIDGE_MODE_WIFI_TCP: return "WiFi>Bridge>TCP";
    case BRIDGE_MODE_BT_TCP: return "BT>Bridge>TCP";
    case BRIDGE_MODE_WIFI_BLE: return "WiFi>Bridge>BLE";
    case BRIDGE_MODE_BT_BLE: return "BT>Bridge>BLE";
    default: return "?";
    }
}

static const char *modeShortText()
{
    switch (bridgeMode)
    {
    case BRIDGE_MODE_WIFI_TCP: return "WiFi>TCP";
    case BRIDGE_MODE_BT_TCP: return "BT>TCP";
    case BRIDGE_MODE_WIFI_BLE: return "WiFi>BLE";
    case BRIDGE_MODE_BT_BLE: return "BT>BLE";
    }
    return "?";
}

static bool modeUsesTcpTarget()
{
    return bridgeMode == BRIDGE_MODE_WIFI_TCP || bridgeMode == BRIDGE_MODE_BT_TCP;
}

static bool modeUsesBleTarget()
{
    return bridgeMode == BRIDGE_MODE_WIFI_BLE || bridgeMode == BRIDGE_MODE_BT_BLE;
}

static bool modeUsesWifiPda()
{
    return bridgeMode == BRIDGE_MODE_WIFI_TCP || bridgeMode == BRIDGE_MODE_WIFI_BLE;
}

static bool modeUsesBtPda()
{
    return bridgeMode == BRIDGE_MODE_BT_TCP || bridgeMode == BRIDGE_MODE_BT_BLE;
}

static void configureWifiCoexistence(bool startingBluetooth = false)
{
    if (WiFi.getMode() == WIFI_MODE_NULL) return;
    // A route change may start Bluetooth long after Wi-Fi was initialized.
    // Once the shared controller is up, keep the coexistence policy enabled.
    bool needsModemSleep = startingBluetooth || bleStackStarted || btSppStarted ||
                           modeUsesBleTarget() || modeUsesBtPda();
    WiFi.setSleep(needsModemSleep);
    esp_wifi_set_ps(needsModemSleep ? WIFI_PS_MIN_MODEM : WIFI_PS_NONE);
}

static String bridgeModeToken()
{
    switch (bridgeMode)
    {
    case BRIDGE_MODE_WIFI_TCP: return "WIFI_TCP";
    case BRIDGE_MODE_BT_TCP: return "BT_TCP";
    case BRIDGE_MODE_WIFI_BLE: return "WIFI_BLE";
    case BRIDGE_MODE_BT_BLE: return "BT_BLE";
    default: return "UNKNOWN";
    }
}

static bool containsIgnoreCase(const String &text, const String &needle)
{
    String haystack = text;
    String pin = needle;
    haystack.toUpperCase();
    pin.toUpperCase();
    return haystack.indexOf(pin) >= 0;
}

static String compactForStatus(String value, int maxLen)
{
    value.replace(" ", "_");
    value.replace("\r", "");
    value.replace("\n", "");
    if (value.length() > maxLen) value = value.substring(0, maxLen);
    return value;
}

static void requestStatusRedraw()
{
    forceLcdRedraw = true;
}

static String ageSecondsText(unsigned long stamp)
{
    if (stamp == 0) return "-";
    return String((millis() - stamp) / 1000UL) + "s";
}

static void rememberResponse(const String &response)
{
    lastResponseText = compactForStatus(response, 64);
}

static void printShort(String value, int maxLen)
{
    if (value.length() > maxLen) value = value.substring(0, maxLen - 1) + "~";
    BRIDGE_LCD.print(value);
}

static void saveConfig()
{
    prefs.begin("meshpda", false);
    prefs.putUInt("mode", (uint32_t)bridgeMode);
    prefs.putString("targetIp", targetIp);
    prefs.putUShort("targetPort", targetPort);
    prefs.putString("staSsid", staSsid);
    prefs.putString("staPass", staPassword);
    prefs.putString("bleProfile", bridgeBleProfile);
    prefs.putString("bleAddr", bleSelectedAddress);
    prefs.putString("bleName", bleSelectedName);
    prefs.putString("bleSelProf", bleSelectedProfile);
    prefs.putUInt("bleAddrType", bleSelectedAddressType);
    prefs.end();
}

static void loadConfig()
{
    prefs.begin("meshpda", false);
    uint32_t savedMode = prefs.getUInt("mode", (uint32_t)BRIDGE_MODE_WIFI_BLE);
    if (savedMode <= (uint32_t)BRIDGE_MODE_BT_BLE) bridgeMode = (BridgeMode)savedMode;
    targetIp = prefs.isKey("targetIp") ? prefs.getString("targetIp") : String(BRIDGE_DEFAULT_TARGET_IP);
    targetPort = prefs.getUShort("targetPort", BRIDGE_DEFAULT_TARGET_PORT);
    staSsid = prefs.isKey("staSsid") ? prefs.getString("staSsid") : String(BRIDGE_DEFAULT_STA_SSID);
    staPassword = prefs.isKey("staPass") ? prefs.getString("staPass") : String(BRIDGE_DEFAULT_STA_PASSWORD);
    bridgeBleProfile = prefs.isKey("bleProfile") ? prefs.getString("bleProfile") : String("AUTO");
    bridgeBleProfile.toUpperCase();
    if (bridgeBleProfile != "MESHTASTIC" && bridgeBleProfile != "MESHCORE") bridgeBleProfile = "AUTO";
    bleSelectedAddress = prefs.isKey("bleAddr") ? prefs.getString("bleAddr") : String("");
    bleSelectedName = prefs.isKey("bleName") ? prefs.getString("bleName") : String("");
    bleSelectedProfile = prefs.isKey("bleSelProf") ? prefs.getString("bleSelProf") : String("");
    bleSelectedProfile.toUpperCase();
    bleSelectedAddressType = (uint8_t)prefs.getUInt("bleAddrType", BLE_ADDR_PUBLIC);
    prefs.end();
}

static void drawBox(int x, int y, int w, int h, const char *label, bool ok, uint16_t outline)
{
    uint16_t fill = ok ? 0x0320 : 0x3000;
    uint16_t text = ok ? GREEN : RED;
    BRIDGE_LCD.fillRoundRect(x, y, w, h, 5, fill);
    BRIDGE_LCD.drawRoundRect(x, y, w, h, 5, outline);
    BRIDGE_LCD.setTextColor(text, fill);
    BRIDGE_LCD.setTextSize(1);
    BRIDGE_LCD.setCursor(x + 5, y + 5);
    BRIDGE_LCD.print(label);
    BRIDGE_LCD.setCursor(x + 5, y + 18);
    BRIDGE_LCD.print(ok ? "OK" : "X");
}

static void drawArrow(int x, int y, bool ok)
{
    uint16_t color = ok ? GREEN : DARKGREY;
    BRIDGE_LCD.drawLine(x, y, x + 18, y, color);
    BRIDGE_LCD.drawLine(x + 18, y, x + 13, y - 4, color);
    BRIDGE_LCD.drawLine(x + 18, y, x + 13, y + 4, color);
}

static String bytesCompact(uint32_t value)
{
    if (value >= 1000000UL) return String(value / 1000000UL) + "M";
    if (value >= 1000UL) return String(value / 1000UL) + "k";
    return String(value);
}

static String selectedBleDisplayName()
{
    if (bleConnectedName.length() > 0) return bleConnectedName;
    if (bridgeBleProfile != "AUTO" && bleSelectedAddress.length() > 0 && bleSelectedProfile.length() > 0 && bleSelectedProfile != bridgeBleProfile)
    {
        if (bleBestProfile == bridgeBleProfile && bleBestName.length() > 0) return bleBestName;
        if (bridgeBleProfile == "MESHTASTIC" && bleMeshtasticName.length() > 0) return bleMeshtasticName;
        if (bridgeBleProfile == "MESHCORE" && bleMeshCoreName.length() > 0) return bleMeshCoreName;
        return String("select ") + bridgeBleProfile;
    }
    if (bleSelectedName.length() > 0) return bleSelectedName;
    if (bleBestName.length() > 0) return bleBestName;
    if (bleSelectedAddress.length() > 0) return bleSelectedAddress;
    return String("-");
}

static String selectedBleDisplayAddress()
{
    if (bleConnectedAddress.length() > 0) return bleConnectedAddress;
    if (bridgeBleProfile != "AUTO" && bleSelectedAddress.length() > 0 && bleSelectedProfile.length() > 0 && bleSelectedProfile != bridgeBleProfile)
    {
        if (bleBestProfile == bridgeBleProfile && bleBestAddress.length() > 0) return bleBestAddress;
        if (bridgeBleProfile == "MESHTASTIC" && bleMeshtasticAddress.length() > 0) return bleMeshtasticAddress;
        if (bridgeBleProfile == "MESHCORE" && bleMeshCoreAddress.length() > 0) return bleMeshCoreAddress;
        return String("-");
    }
    if (bleSelectedAddress.length() > 0) return bleSelectedAddress;
    if (bleBestAddress.length() > 0) return bleBestAddress;
    return String("-");
}

static int selectedBleDisplayRssi()
{
    if (bridgeBleProfile != "AUTO" && bleSelectedAddress.length() > 0 && bleSelectedProfile.length() > 0 && bleSelectedProfile != bridgeBleProfile)
    {
        if (bleBestProfile == bridgeBleProfile) return bleBestRssi;
        if (bridgeBleProfile == "MESHTASTIC") return bleMeshtasticRssi;
        if (bridgeBleProfile == "MESHCORE") return bleMeshCoreRssi;
    }
    if (bleSelectedRssi > -999) return bleSelectedRssi;
    return bleBestRssi;
}

static uint16_t statusDotColor(bool ok, bool warn)
{
    if (ok) return GREEN;
    if (warn) return YELLOW;
    return RED;
}

static void drawStatusRow(int y, const char *label, bool ok, bool warn, const String &state, const String &detail)
{
    int w = BRIDGE_LCD.width();
    uint16_t color = statusDotColor(ok, warn);
    BRIDGE_LCD.fillRect(3, y + 1, w - 6, 17, BLACK);
    BRIDGE_LCD.drawLine(4, y + 18, w - 5, y + 18, 0x2104);
    BRIDGE_LCD.setTextSize(1);
    BRIDGE_LCD.setTextColor(WHITE, BLACK);
    BRIDGE_LCD.setCursor(8, y + 5);
    BRIDGE_LCD.print(label);
    BRIDGE_LCD.fillCircle(50, y + 8, 4, color);
    BRIDGE_LCD.setTextColor(color, BLACK);
    BRIDGE_LCD.setCursor(62, y + 5);
    printShort(state, 10);
    BRIDGE_LCD.setTextColor(DARKGREY, BLACK);
    BRIDGE_LCD.setCursor(122, y + 5);
    int detailChars = w >= 220 ? (strcmp(label, "LINK") == 0 ? 15 : 18) : 10;
    printShort(detail, detailChars);
}

static int bridgeBatteryLevel()
{
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    int level = M5.Power.getBatteryLevel();
    if (level < 0) return -1;
    if (level > 100) level = 100;
    return level;
#else
    return -1;
#endif
}

static bool bridgeIsCharging()
{
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    return ((int)M5.Power.isCharging()) == 1;
#else
    return false;
#endif
}

static int bridgeBatteryMinutesEstimate()
{
#if defined(MESH_PDA_BOARD_M5STICKC_PLUS2)
    int level = bridgeBatteryLevel();
    int32_t current = M5.Power.getBatteryCurrent();
    if (level < 0 || current >= -10) return -1;
    int dischargeMa = (int)(-current);
    if (dischargeMa <= 0) return -1;
    const int nominalMah = 200;
    return (nominalMah * level * 60) / (100 * dischargeMa);
#else
    return -1;
#endif
}

static String bridgeBatteryText()
{
    int level = bridgeBatteryLevel();
    if (level < 0) return String("BAT --");
    String text = String("BAT ") + String(level) + "%";
    if (bridgeIsCharging()) return text + " USB";
    int minutes = bridgeBatteryMinutesEstimate();
    if (minutes > 0) text += String(" ~") + String(minutes) + "m";
    return text;
}

static String advertisedServices(BLEAdvertisedDevice &device)
{
    String services = "";
    int count = device.getServiceUUIDCount();
    for (int i = 0; i < count; i++)
    {
        if (i > 0) services += ",";
        services += device.getServiceUUID(i).toString().c_str();
    }
    return services;
}

#if BRIDGE_ENABLE_BT_SPP
static void onBridgeGapEvent(esp_gap_ble_cb_event_t event, esp_ble_gap_cb_param_t *param)
{
    if (param && event == ESP_GAP_BLE_REMOVE_BOND_DEV_COMPLETE_EVT)
    {
        bleBondRemoveStatus = (int)param->remove_bond_dev_cmpl.status;
        return;
    }
    if (!param || !bleClient || event != ESP_GAP_BLE_UPDATE_CONN_PARAMS_EVT) return;
    if (memcmp(param->update_conn_params.bda, *bleClient->getPeerAddress().getNative(), 6) != 0) return;
    // Copy the fields and leave. Logging, allocation and drawing belong in
    // the main loop; the Bluetooth host callback needs to stay quick.
    bleConnParamStatus = (int)param->update_conn_params.status;
    bleConnParamInterval = param->update_conn_params.conn_int;
    bleConnParamLatency = param->update_conn_params.latency;
    bleConnParamTimeout = param->update_conn_params.timeout;
    ++bleConnParamUpdates;
}

static void onBridgeGattcEvent(esp_gattc_cb_event_t event, esp_gatt_if_t gattcIf,
                              esp_ble_gattc_cb_param_t *param)
{
    if (!param || !bleClient) return;
    onMeshtasticGattEvent(event, gattcIf, param);
    // BLEClient gets here first and clears its GATT interface. Match by
    // connection and peer, since the interface has already left the building.
    if (event == ESP_GATTC_DISCONNECT_EVT &&
        param->disconnect.conn_id == bleClient->getConnId() &&
        memcmp(param->disconnect.remote_bda, *bleClient->getPeerAddress().getNative(), 6) == 0)
    {
        bleLinkDisconnectReason = (int)param->disconnect.reason;
        bleLinkDisconnectAt = millis();
        return;
    }
    if (event == ESP_GATTC_WRITE_CHAR_EVT && meshCoreWritePending &&
        gattcIf == bleClient->getGattcIf() &&
        param->write.conn_id == bleClient->getConnId() &&
        param->write.handle == meshCoreWriteHandle)
    {
        meshCoreWriteStatus = (int)param->write.status;
        meshCoreWriteComplete = true;
        return;
    }
    if (event != ESP_GATTC_CFG_MTU_EVT) return;
    if (gattcIf != bleClient->getGattcIf() || param->cfg_mtu.conn_id != bleClient->getConnId()) return;
    // BLEClient::setMTU() tells us what we asked for. Record what the peer
    // actually agreed to. LCD, Strings and transport work still belong in loop().
    bleNegotiatedMtu = param->cfg_mtu.mtu;
    bleMtuStatus = (int)param->cfg_mtu.status;
    bleMtuComplete = true;
}

static bool negotiateBleMtu(bool meshCore)
{
    // OPEN has completed, so we finally have a real connection ID.
    // Our build-guarded framework patch disables the racy CONNECT auto-request;
    // do one MTU exchange here, before security, GATT discovery and probing.
    esp_err_t request = esp_ble_gattc_send_mtu_req(bleClient->getGattcIf(), bleClient->getConnId());
    unsigned long started = millis();
    while (request == ESP_OK && !bleMtuComplete && bleClient->isConnected() && millis() - started < 3000) delay(10);
    Serial.printf("%s BLE MTU requested=%u request_rc=%d completed=%d status=%d mtu=%u payload=%u\n",
                  meshCore ? "MeshCore" : "Meshtastic", MESHCORE_REQUESTED_ATT_MTU,
                  (int)request, bleMtuComplete ? 1 : 0, bleMtuStatus,
                  (unsigned int)bleNegotiatedMtu, (unsigned int)(bleNegotiatedMtu - 3));
    if (request != ESP_OK || !bleMtuComplete || bleMtuStatus != ESP_GATT_OK ||
        bleNegotiatedMtu < (meshCore ? MESHCORE_MIN_ATT_MTU : 23))
    {
        bleLastError = request != ESP_OK ? "meshcore_mtu_request_failed" : !bleMtuComplete ? "meshcore_mtu_timeout" :
                       (bleMtuStatus != ESP_GATT_OK ? "meshcore_mtu_exchange_failed" : "meshcore_mtu_too_small");
        if (!meshCore) bleLastError.replace("meshcore_", "meshtastic_");
        return false;
    }
    if (meshCore && bleNegotiatedMtu < MESHCORE_MAX_FRAME_SIZE + 3)
        Serial.println("MeshCore BLE peer payload below maximum frame; per-frame TX limit active");
    return true;
}
#endif

static size_t meshCoreBlePayloadLimit()
{
#if BRIDGE_ENABLE_BT_SPP
    uint16_t mtu = bleNegotiatedMtu;
#else
    uint16_t mtu = bleClient ? bleClient->getMTU() : 23;
#endif
    size_t capacity = mtu > 3 ? mtu - 3 : 0;
    return capacity < MESHCORE_MAX_FRAME_SIZE ? capacity : MESHCORE_MAX_FRAME_SIZE;
}

static bool allocateBleRxQueue()
{
    if (bleRxQueue) return true;
    if (psramFound())
    {
        bleRxQueue = (BleRxPacket *)heap_caps_malloc(512 * sizeof(BleRxPacket), MALLOC_CAP_SPIRAM | MALLOC_CAP_8BIT);
        if (bleRxQueue)
        {
            bleRxQueueCapacity = 512;
            bleRxQueueInPsram = true;
        }
    }
    if (!bleRxQueue)
    {
        bleRxQueue = (BleRxPacket *)heap_caps_malloc(32 * sizeof(BleRxPacket), MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT);
        if (bleRxQueue) bleRxQueueCapacity = 32;
    }
    if (!bleRxQueue)
    {
        bleLastError = "ble_rx_queue_allocation_failed";
        return false;
    }
    Serial.printf("BLE RX queue capacity=%u memory=%s bytes=%u\n", bleRxQueueCapacity,
                  bleRxQueueInPsram ? "psram" : "internal", (unsigned int)(bleRxQueueCapacity * sizeof(BleRxPacket)));
    return true;
}

static bool startBleStack()
{
    if (bleStackStarted) return true;
    if (!allocateBleRxQueue()) return false;

    configureWifiCoexistence(true);

    b64Diag("ble_stack", "init begin");
    Serial.println("BLE init");
#if !BRIDGE_ENABLE_BT_SPP
    bleGapDiagnosticQueue = xQueueCreate(16, sizeof(BleGapDiagnostic));
    if (!bleGapDiagnosticQueue)
    {
        bleLastError = "ble_gap_diagnostic_queue_failed";
        return false;
    }
#endif
    BLEDevice::init(BRIDGE_NAME);
    BLEDevice::setPower(ESP_PWR_LVL_P9);
#if BRIDGE_ENABLE_BT_SPP
    static BLESecurity security;
    // setStaticPIN() in Arduino 2.0.17 also changes IO to display-only and
    // authentication to SC-only. Call it first, then restore input/MITM bonding
    // for the central. MeshCore needs that policy for its authenticated CCCD write.
    // The ants have requested a meeting with Bluetooth.
    security.setStaticPIN(meshCoreBlePasskey);
    security.setAuthenticationMode(ESP_LE_AUTH_REQ_SC_MITM_BOND);
    security.setCapability(ESP_IO_CAP_IN);
    security.setInitEncryptionKey(ESP_BLE_ENC_KEY_MASK | ESP_BLE_ID_KEY_MASK);
    security.setRespEncryptionKey(ESP_BLE_ENC_KEY_MASK | ESP_BLE_ID_KEY_MASK);
    BLEDevice::setSecurityCallbacks(&bleSecurityCallbacks);
    BLEDevice::setCustomGapHandler(onBridgeGapEvent);
    BLEDevice::setCustomGattcHandler(onBridgeGattcEvent);
    Serial.printf("MeshCore BLE security config auth=0x%02x io=input keys=enc+id\n", ESP_LE_AUTH_REQ_SC_MITM_BOND);
#else
    BLEDevice::setCustomGapHandler(onNimbleGapDiagnostic);
    BLEDevice::setSecurityAuth(true, true, true);
    BLEDevice::setSecurityIOCap(ESP_IO_CAP_IN);
    BLEDevice::setSecurityPasskey(meshCoreBlePasskey);
    BLEDevice::setSecurityInitKey(BLE_SM_PAIR_KEY_DIST_ENC | BLE_SM_PAIR_KEY_DIST_ID);
    BLEDevice::setSecurityRespKey(BLE_SM_PAIR_KEY_DIST_ENC | BLE_SM_PAIR_KEY_DIST_ID);
#endif
    bleStackStarted = true;
    b64Diag("ble_stack", "init complete");
    return true;
}

static String profileFromBleDevice(const String &name, const String &services)
{
    if (containsIgnoreCase(services, MESHCORE_BLE_SERVICE_UUID) ||
        containsIgnoreCase(name, "meshcore"))
    {
        return "MESHCORE";
    }

    if (containsIgnoreCase(services, MESHTASTIC_BLE_SERVICE_UUID) ||
        containsIgnoreCase(name, "meshtastic") ||
        containsIgnoreCase(name, "sensecap") ||
        containsIgnoreCase(name, "t1000"))
    {
        return "MESHTASTIC";
    }

    return "";
}

static bool profileAllowed(const String &profile)
{
    return bridgeBleProfile == "AUTO" || profile == bridgeBleProfile;
}

static void addBleScanItem(const String &name, const String &address, uint8_t addressType, const String &profile, int rssi, const String &services)
{
    if (profile.length() == 0) return;
    for (int i = 0; i < bleScanItemCount; i++)
    {
        if (bleScanItems[i].address == address)
        {
            // The name may arrive in a weaker scan response. Once we know it,
            // keep it even if a stronger advert from the same peer has no name.
            if (name.length() > 0) bleScanItems[i].name = name;
            if (rssi > bleScanItems[i].rssi)
            {
                bleScanItems[i].profile = profile;
                bleScanItems[i].rssi = rssi;
                bleScanItems[i].services = services;
                bleScanItems[i].addressType = addressType;
            }
            return;
        }
    }

    if (bleScanItemCount >= BLE_SCAN_LIST_MAX) return;
    bleScanItems[bleScanItemCount].name = name.length() > 0 ? name : String("(no name)");
    bleScanItems[bleScanItemCount].address = address;
    bleScanItems[bleScanItemCount].profile = profile;
    bleScanItems[bleScanItemCount].services = services;
    bleScanItems[bleScanItemCount].rssi = rssi;
    bleScanItems[bleScanItemCount].addressType = addressType;
    bleScanItemCount++;
}

static String bleScanItemLine(int index)
{
    if (index < 0 || index >= bleScanItemCount) return "PMB BLEDEV invalid";
    String line = "PMB BLEDEV idx=";
    line += String(index);
    line += " profile=";
    line += bleScanItems[index].profile;
    line += " rssi=";
    line += String(bleScanItems[index].rssi);
    line += " addr=";
    line += bleScanItems[index].address;
    line += " type=";
    line += String((int)bleScanItems[index].addressType);
    line += " name=";
    line += compactForStatus(bleScanItems[index].name, 30);
    return line;
}

static bool isNumericToken(const String &token)
{
    if (token.length() == 0) return false;
    for (int i = 0; i < token.length(); i++)
    {
        char c = token.charAt(i);
        if (c < '0' || c > '9') return false;
    }
    return true;
}

static void clearBleScanResult()
{
    bleDeviceCount = 0;
    bleBestRssi = -999;
    bleMeshtasticSeen = false;
    bleMeshCoreSeen = false;
    bleBestName = "";
    bleBestAddress = "";
    bleBestServices = "";
    bleBestProfile = "";
    bleMeshtasticName = "";
    bleMeshtasticAddress = "";
    bleMeshCoreName = "";
    bleMeshCoreAddress = "";
    bleMeshtasticRssi = -999;
    bleMeshCoreRssi = -999;
    bleScanItemCount = 0;
    bleBestAddressType = BLE_ADDR_PUBLIC;
    bleMeshtasticAddressType = BLE_ADDR_PUBLIC;
    bleMeshCoreAddressType = BLE_ADDR_PUBLIC;
    bleLastError = "";
    bleReady = bleConnected && bleGattReady && (bleConnectedProfile != "MESHCORE" || meshCoreProbeOk);
}

static String bleSummary()
{
    drainNimbleGapDiagnostics();
    String response = "PMB BLE count=";
    response += String(bleDeviceCount);
    response += " ready=";
    response += bleReady ? "1" : "0";
    response += " connected=";
    response += bleConnected ? "1" : "0";
    response += " gatt=";
    response += bleGattReady ? "1" : "0";
    response += " sec=";
    response += bleSecurityOk ? "1" : "0";
    response += " auth=";
    response += bleSecurityAuthenticated ? "1" : "0";
    response += " bond=";
    response += bleSecurityBonded ? "1" : "0";
#if BRIDGE_ENABLE_BT_SPP
    response += " mtu=";
    response += String(bleNegotiatedMtu);
    response += " mc_payload=";
    response += String((unsigned int)meshCoreBlePayloadLimit());
    response += " gap_disc=";
    response += String(bleLinkDisconnectReason);
    response += " passkey_req=";
    response += String(blePasskeyRequests);
#else
    response += " gap_diag=2 gap_conn=";
    response += String(bleGapConnectStatus);
    response += " gap_sec=";
    response += String(bleGapEncryptionStatus);
    response += " gap_disc=";
    response += String(bleGapDisconnectReason);
    response += " secure_rc=";
    response += String(bleSecureCallStatus);
    response += " gap_drop=";
    response += String((unsigned long)bleGapDiagnosticDropped);
#endif
    response += " mc_probe=";
    response += meshCoreProbeStatus.length() > 0 ? compactForStatus(meshCoreProbeStatus, 24) : "-";
    response += " mc_ready=";
    response += meshCoreProbeOk ? "1" : "0";
    response += " profile=";
    response += bleConnectedProfile.length() > 0 ? bleConnectedProfile : (bleBestProfile.length() > 0 ? bleBestProfile : "UNKNOWN");
    response += " wanted=";
    response += bridgeBleProfile;
    response += " selected=";
    response += bleSelectedProfile.length() > 0 ? bleSelectedProfile : "-";
    response += " name=";
    response += compactForStatus(selectedBleDisplayName(), 28);
    response += " addr=";
    response += selectedBleDisplayAddress();
    response += " rssi=";
    response += String(selectedBleDisplayRssi());
    response += " services=";
    response += compactForStatus(bleBestServices.length() > 0 ? bleBestServices : "-", 80);
    if (bleLastError.length() > 0)
    {
        response += " err=";
        response += compactForStatus(bleLastError, 48);
    }
    return response;
}

static bool processBleScanResults(BLEScanResults &results)
{
    clearBleScanResult();
    lastBleScan = millis();
    bleDeviceCount = results.getCount();

    bool bestIsCandidate = false;
    for (int i = 0; i < bleDeviceCount; i++)
    {
        BLEAdvertisedDevice device = results.getDevice(i);
        String name = device.haveName() ? String(device.getName().c_str()) : String("");
        String address = String(device.getAddress().toString().c_str());
#if BRIDGE_ENABLE_BT_SPP
        uint8_t addressType = (uint8_t)device.getAddressType();
#else
        uint8_t addressType = device.getAddress().getType();
#endif
        String services = advertisedServices(device);
        int rssi = device.getRSSI();
        String profile = profileFromBleDevice(name, services);
        // A saved name is valid only for the same BLE address and address type.
        // Prefer a newly advertised name so device renames remain visible.
        if (name.length() == 0 && address == bleSelectedAddress &&
            addressType == bleSelectedAddressType && bleSelectedName.length() > 0 &&
            bleSelectedName != "(no name)") name = bleSelectedName;
        if (name.length() > 0 && address == bleSelectedAddress && addressType == bleSelectedAddressType)
            bleSelectedName = name;
        bool isCandidate = profile.length() > 0;
        addBleScanItem(name, address, addressType, profile, rssi, services);

        if (profile == "MESHTASTIC") bleMeshtasticSeen = true;
        if (profile == "MESHCORE") bleMeshCoreSeen = true;

        if (profile == "MESHTASTIC" && rssi > bleMeshtasticRssi)
        {
            bleMeshtasticRssi = rssi;
            bleMeshtasticName = name.length() > 0 ? name : String("(no name)");
            bleMeshtasticAddress = address;
            bleMeshtasticAddressType = addressType;
        }
        else if (profile == "MESHCORE" && rssi > bleMeshCoreRssi)
        {
            bleMeshCoreRssi = rssi;
            bleMeshCoreName = name.length() > 0 ? name : String("(no name)");
            bleMeshCoreAddress = address;
            bleMeshCoreAddressType = addressType;
        }

        Serial.print("BLE dev ");
        Serial.print(i);
        Serial.print(" rssi=");
        Serial.print(rssi);
        Serial.print(" addr=");
        Serial.print(address);
        Serial.print(" name=");
        Serial.print(name.length() > 0 ? name : "-");
        Serial.print(" profile=");
        Serial.print(profile.length() > 0 ? profile : "-");
        Serial.print(" services=");
        Serial.println(services.length() > 0 ? services : "-");

        bool allowedCandidate = isCandidate && profileAllowed(profile);
        if ((allowedCandidate && !bestIsCandidate) ||
            (allowedCandidate == bestIsCandidate && rssi > bleBestRssi) ||
            (bleBestAddress.length() == 0 && bridgeBleProfile == "AUTO"))
        {
            bestIsCandidate = allowedCandidate;
            bleBestRssi = rssi;
            bleBestName = name.length() > 0 ? name : String("(no name)");
            bleBestAddress = address;
            bleBestAddressType = addressType;
            bleBestServices = services;
            bleBestProfile = profile;
        }
    }

    bool candidateFound = bleBestProfile.length() > 0;
    if (candidateFound &&
        (bleSelectedAddress.length() == 0 ||
         (bridgeBleProfile != "AUTO" && bleSelectedProfile != bridgeBleProfile)))
    {
        bleSelectedIndex = -1;
        for (int i = 0; i < bleScanItemCount; i++)
        {
            if (bleScanItems[i].address == bleBestAddress)
            {
                bleSelectedIndex = i;
                break;
            }
        }
        bleSelectedName = bleBestName;
        bleSelectedAddress = bleBestAddress;
        bleSelectedProfile = bleBestProfile;
        bleSelectedRssi = bleBestRssi;
        bleSelectedAddressType = bleBestAddressType;
    }
    else if (!candidateFound && bridgeBleProfile != "AUTO" && bleSelectedProfile != bridgeBleProfile)
    {
        bleSelectedIndex = -1;
        bleSelectedName = "";
        bleSelectedAddress = "";
        bleSelectedProfile = "";
        bleSelectedRssi = -999;
        bleSelectedAddressType = BLE_ADDR_PUBLIC;
    }
    healthScanKnown = bleLastError != "ble_scan_timeout";
    healthScanAt = millis();
    healthScanFound = false;
    String sought = nodeReconnect.wanted ? reconnectAddress : bleSelectedAddress;
    for (int i = 0; i < bleScanItemCount; ++i)
        if ((sought.length() == 0 || bleScanItems[i].address.equalsIgnoreCase(sought)) &&
            profileAllowed(bleScanItems[i].profile)) healthScanFound = true;
    bleReady = bleConnected && bleGattReady;
    return candidateFound || bleReady;
}

static bool performBleScan(uint8_t seconds)
{
    if (seconds < 2) seconds = 2;
    if (seconds > 15) seconds = 15;
    if (bleConnected || bleGattReady)
    {
        bleLastError = "ble_scan_blocked_connected";
        return false;
    }
    if (!startBleStack())
    {
        bleLastError = "ble_init_failed";
        Serial.println(bleSummary());
        drawStatus();
        return false;
    }

    BLEScan *scan = BLEDevice::getScan();
    scan->setActiveScan(true);
    scan->setInterval(100);
    scan->setWindow(80);
    Serial.print("BLE scan start seconds=");
    Serial.println(seconds);
    BLEScanResults results = scan->start(seconds, false);
    bool found = processBleScanResults(results);
    scan->clearResults();
    Serial.println(bleSummary());
    drawStatus();
    return found;
}

static String bleScanAsyncStatusLine()
{
    String response = "PMB BLESCAN status=";
    if (bleScanAsyncRunning) response += "scanning";
    else if (bleScanAsyncDone) response += "done";
    else response += "idle";
    response += " running=";
    response += bleScanAsyncRunning ? "1" : "0";
    response += " done=";
    response += bleScanAsyncDone ? "1" : "0";
    response += " found=";
    response += bleScanAsyncFound ? "1" : "0";
    response += " count=";
    response += String(bleScanItemCount);
    response += " profile=";
    response += bridgeBleProfile;
    response += " seconds=";
    response += String(bleScanAsyncSeconds);
    response += " age_ms=";
    unsigned long now = millis();
    if (bleScanAsyncRunning) response += String(now - bleScanAsyncStartedAt);
    else if (bleScanAsyncFinishedAt > 0) response += String(now - bleScanAsyncFinishedAt);
    else response += "0";
    if (bleLastError.length() > 0)
    {
        response += " err=";
        response += compactForStatus(bleLastError, 48);
    }
    return response;
}

static void bleScanAsyncComplete(BLEScanResults results)
{
    // Keep this callback small. It runs outside the M5 loop; processing results
    // and drawing here caused occasional resets with the old hardware scan controls.
    (void)results;
    bleScanAsyncCallbackPending = true;
}

static bool startBleScanAsync(uint8_t seconds)
{
    if (seconds < 2) seconds = 2;
    if (seconds > 15) seconds = 15;
    if (bleScanAsyncRunning) return false;
    if (bleConnected || bleGattReady)
    {
        bleLastError = "ble_scan_blocked_connected";
        return false;
    }
    if (!startBleStack())
    {
        bleLastError = "ble_init_failed";
        return false;
    }

    BLEScan *scan = BLEDevice::getScan();
    if (!scan)
    {
        bleLastError = "ble_scan_unavailable";
        return false;
    }

    bleScanAsyncSeconds = seconds;
    healthScanKnown = false;
    bleScanAsyncFound = false;
    bleScanAsyncDone = false;
    bleScanAsyncStartedAt = millis();
    bleScanAsyncFinishedAt = 0;
    bleScanAsyncRunning = true;
    bleScanAsyncCallbackPending = false;
    bleScanAsyncInstance = scan;
    clearBleScanResult();
    lastBleScan = bleScanAsyncStartedAt;
    scan->setActiveScan(true);
    scan->setInterval(100);
    scan->setWindow(80);
    if (!scan->start(seconds, bleScanAsyncComplete, false))
    {
        bleScanAsyncRunning = false;
        bleScanAsyncDone = true;
        bleScanAsyncFound = false;
        bleScanAsyncInstance = nullptr;
        bleLastError = "ble_scan_start_failed";
        return false;
    }
    b64Diag("ble_scan", String("async start seconds=") + String(seconds));
    Serial.print("BLE async scan start seconds=");
    Serial.println(seconds);
    return true;
}

static void cancelBleScanAsync(const char *reason)
{
    if (!bleScanAsyncRunning) return;
    if (bleScanAsyncInstance)
    {
        bleScanAsyncInstance->stop();
        bleScanAsyncInstance->clearResults();
    }
    bleScanAsyncInstance = nullptr;
    bleScanAsyncCallbackPending = false;
    bleScanAsyncRunning = false;
    bleScanAsyncDone = true;
    bleScanAsyncFound = false;
    bleScanAsyncFinishedAt = millis();
    bleLastError = String("ble_scan_cancelled_") + (reason ? reason : "unknown");
    Serial.println(bleLastError);
}

static void serviceBleScanAsync()
{
    if (!bleScanAsyncRunning) return;

    // Normally the callback ends the scan on time. If its BLE event goes missing,
    // rescue the UI from an eternal "still scanning" shift.
    unsigned long elapsed = millis() - bleScanAsyncStartedAt;
    if (!bleScanAsyncCallbackPending && elapsed > ((unsigned long)bleScanAsyncSeconds * 1000UL + 4000UL))
    {
        if (bleScanAsyncInstance) bleScanAsyncInstance->stop();
        bleLastError = "ble_scan_timeout";
        bleScanAsyncCallbackPending = true;
    }
    if (!bleScanAsyncCallbackPending) return;

    BLEScan *scan = bleScanAsyncInstance;
    bleScanAsyncCallbackPending = false;
    bleScanAsyncRunning = false;
    bleScanAsyncDone = true;
    bleScanAsyncFinishedAt = millis();
    bleScanAsyncInstance = nullptr;
    if (scan)
    {
        BLEScanResults results = scan->getResults();
        bleScanAsyncFound = processBleScanResults(results);
        scan->clearResults();
    }
    else
    {
        bleScanAsyncFound = false;
        bleLastError = "ble_scan_result_missing";
    }
    b64Diag("ble_scan", String("async complete found=") + (bleScanAsyncFound ? "1" : "0") +
            " count=" + String(bleScanItemCount) + " err=" + bleLastError);
    Serial.println(bleSummary());
    requestStatusRedraw();
}

static bool enqueueBleRx(const uint8_t *data, size_t length, bool localResponse = false)
{
    if (!data || length == 0) return false;
    unsigned long receivedAt = millis();
    portENTER_CRITICAL(&bleRxQueueMux);
    if (!localResponse)
    {
        bytesBleRx += (uint32_t)length;
        bleNotifyCount++;
        lastBleRxAt = receivedAt;
    }
    if (length > sizeof(BleRxPacket::data))
    {
        // A truncated notification is not a valid Companion frame.
        if (localResponse) meshCoreLocalErrorDrops++;
        else { bleRxOversizedFrames++; bleRxDroppedFrames++; }
        portEXIT_CRITICAL(&bleRxQueueMux);
        return false;
    }
    if (!bleRxQueue || bleRxQueueCount >= bleRxQueueCapacity)
    {
        if (localResponse) meshCoreLocalErrorDrops++;
        else bleRxDroppedFrames++;
        portEXIT_CRITICAL(&bleRxQueueMux);
        return false;
    }
    memcpy(bleRxQueue[bleRxQueueHead].data, data, length);
    bleRxQueue[bleRxQueueHead].length = (uint16_t)length;
    bleRxQueue[bleRxQueueHead].localResponse = localResponse;
    bleRxQueueHead = (bleRxQueueHead + 1) % bleRxQueueCapacity;
    bleRxQueueCount++;
    if (bleRxQueueCount > bleRxQueuePeak) bleRxQueuePeak = bleRxQueueCount;
    portEXIT_CRITICAL(&bleRxQueueMux);
    return true;
}

static bool dequeueBleRx(uint8_t *data, size_t *length, bool *localResponse = nullptr)
{
    if (!data || !length) return false;
    portENTER_CRITICAL(&bleRxQueueMux);
    if (bleRxQueueCount == 0)
    {
        portEXIT_CRITICAL(&bleRxQueueMux);
        return false;
    }
    size_t len = bleRxQueue[bleRxQueueTail].length;
    memcpy(data, bleRxQueue[bleRxQueueTail].data, len);
    *length = len;
    if (localResponse) *localResponse = bleRxQueue[bleRxQueueTail].localResponse;
    bleRxQueueTail = (bleRxQueueTail + 1) % bleRxQueueCapacity;
    bleRxQueueCount--;
    portEXIT_CRITICAL(&bleRxQueueMux);
    return true;
}

static BleRxQueueStats snapshotBleRxQueue()
{
    BleRxQueueStats stats;
    portENTER_CRITICAL(&bleRxQueueMux);
    stats.bytes = bytesBleRx;
    stats.notifications = bleNotifyCount;
    stats.dropped = bleRxDroppedFrames;
    stats.oversized = bleRxOversizedFrames;
    stats.cleared = bleRxClearedFrames;
    stats.count = bleRxQueueCount;
    stats.peak = bleRxQueuePeak;
    portEXIT_CRITICAL(&bleRxQueueMux);
    return stats;
}

static void resetPendingPdaFrame()
{
    if (blePdaFrameLength != 0) pdaAbortedFrames++;
    blePdaFrameLength = 0;
    blePdaFrameOffset = 0;
    blePdaLastProgressAt = 0;
    blePdaRetryAt = 0;
}

static void resetBleRxQueue(bool preservePartialFrame = false)
{
    // Connection/session resets are explicit discards, distinct from overflow.
    portENTER_CRITICAL(&bleRxQueueMux);
    bleRxClearedFrames += bleRxQueueCount;
    bleRxQueueHead = 0;
    bleRxQueueTail = 0;
    bleRxQueueCount = 0;
    portEXIT_CRITICAL(&bleRxQueueMux);
    // Finish the current PDA frame before sending WAIT. Otherwise its missing
    // tail gets filled with the next header, and neither packet makes sense.
    if (!preservePartialFrame) resetPendingPdaFrame();
}

static bool isCharacteristic(NimBLERemoteCharacteristic *characteristic, NimBLERemoteCharacteristic *expected)
{
    if (!characteristic || !expected) return false;
    if (characteristic == expected) return true;
    return characteristic->getUUID().equals(expected->getUUID());
}

static void onBleNotify(NimBLERemoteCharacteristic *characteristic, uint8_t *data, size_t length, bool isNotify)
{
    (void)isNotify;
    if (bleConnectedProfile == "MESHTASTIC" && isCharacteristic(characteristic, bleFromNum))
    {
        // Never start a GATT operation from the Bluetooth host callback.
        portENTER_CRITICAL(&meshtasticMux);
        ++meshtasticNotifySequence;
        portEXIT_CRITICAL(&meshtasticMux);
    }
    else
    {
        // MeshCore callbacks only copy and count. UART output blocks Bluedroid
        // while incoming notifications keep using internal heap. Log the bounded
        // metadata later, when loop() takes the frame off the queue.
        enqueueBleRx(data, length);
    }
}

static void resetBleConnectionState()
{
    resetMeshtasticSession();
    bleConnected = false;
    bleGattReady = false;
    bleSecurityRequested = false;
    bleSecurityOk = false;
    bleSecurityAuthenticated = false;
    bleSecurityBonded = false;
#if BRIDGE_ENABLE_BT_SPP
    bleMtuComplete = false;
    bleNegotiatedMtu = 23;
    bleMtuStatus = -1;
    meshCoreWritePending = false;
    meshCoreWriteComplete = false;
    meshCoreWriteHandle = 0;
    meshCoreWriteStatus = -1;
#endif
    meshCoreProbeOk = false;
    meshCoreProbeAttempted = false;
    meshCoreProbeStatus = "idle";
    bleConnectedName = "";
    bleConnectedProfile = "";
    bleConnectedAddress = "";
    bleToRadio = nullptr;
    bleFromRadio = nullptr;
    bleFromNum = nullptr;
    bleNusRx = nullptr;
    bleNusTx = nullptr;
    resetBleRxQueue();
}

static void disconnectBle()
{
    if (bleClient && bleClient->isConnected())
    {
        bleClient->disconnect();
    }
    resetBleConnectionState();
    bleReady = false;
    tcpFrameState = 0;
    tcpFrameLength = 0;
    tcpFrameIndex = 0;
}

static bool subscribeBle(NimBLERemoteCharacteristic *characteristic, const char *label)
{
    if (!characteristic)
    {
        bleLastError = String(label) + "_missing";
        return false;
    }
#if BRIDGE_ENABLE_BT_SPP
    if (characteristic->canNotify())
    {
        BLERemoteDescriptor *cccd = characteristic->getDescriptor(BLEUUID((uint16_t)0x2902));
        if (!cccd)
        {
            bleLastError = String(label) + "_cccd_missing";
            Serial.println("MeshCore BLE TX has no CCCD descriptor");
            return false;
        }
        // MeshCore peers can require an authenticated write on the CCCD even
        // after link encryption succeeds. Request MITM for this descriptor
        // operation so Bluedroid can satisfy the peer's ATT security check.
        cccd->setAuth(ESP_GATT_AUTH_REQ_MITM);
        Serial.printf("MeshCore BLE TX CCCD handle=%u auth=MITM\n", cccd->getHandle());
        characteristic->registerForNotify(onBleNotify, true);
        // registerForNotify() hides the ATT write result in this Bluedroid API.
        // Read the CCCD back before declaring success: asking for notifications
        // and actually getting them are two different milestones.
        std::string cccdValue = cccd->readValue();
        bool notificationsEnabled = cccdValue.size() >= 2 &&
                                    (uint8_t)cccdValue[0] == 0x01 &&
                                    (uint8_t)cccdValue[1] == 0x00;
        Serial.printf("MeshCore BLE TX CCCD readback len=%u value=", (unsigned)cccdValue.size());
        for (size_t i = 0; i < cccdValue.size(); i++)
        {
            if ((uint8_t)cccdValue[i] < 16) Serial.print('0');
            Serial.print((uint8_t)cccdValue[i], HEX);
        }
        Serial.printf(" notify=%u\n", notificationsEnabled ? 1 : 0);
        if (!notificationsEnabled)
        {
            bleLastError = String(label) + "_cccd_not_enabled";
            return false;
        }
        return true;
    }
    if (characteristic->canIndicate())
    {
        characteristic->registerForNotify(onBleNotify, false);
        return true;
    }
#else
    if (characteristic->canNotify() && characteristic->subscribe(true, onBleNotify)) return true;
    if (characteristic->canIndicate() && characteristic->subscribe(false, onBleNotify)) return true;
#endif
    bleLastError = String(label) + "_subscribe_failed";
    return false;
}

#if BRIDGE_ENABLE_BT_SPP
static bool writeMeshCoreGatt(NimBLERemoteCharacteristic *characteristic, const uint8_t *data, size_t length)
{
    if (!bleClient || !bleClient->isConnected() || !characteristic->canWrite()) return false;
    meshCoreWriteComplete = false;
    meshCoreWriteStatus = -1;
    meshCoreWriteHandle = characteristic->getHandle();
    meshCoreWritePending = true;
    // The Arduino wrapper returns void, so the ATT result gets lost.
    // Send one complete frame and wait for its matching completion ourselves.
    esp_err_t submitted = esp_ble_gattc_write_char(bleClient->getGattcIf(), bleClient->getConnId(),
        meshCoreWriteHandle, (uint16_t)length, const_cast<uint8_t *>(data),
        ESP_GATT_WRITE_TYPE_RSP, ESP_GATT_AUTH_REQ_NONE);
    unsigned long started = millis();
    if (submitted == ESP_OK)
        while (!meshCoreWriteComplete && bleClient->isConnected() && millis() - started < 5000) delay(1);
    bool completed = meshCoreWriteComplete;
    int status = meshCoreWriteStatus;
    meshCoreWritePending = false;
    if (submitted == ESP_OK && completed && status == ESP_GATT_OK) return true;
    Serial.printf("MeshCore BLE write failed submit=%d completed=%d status=%d len=%u\n",
                  (int)submitted, completed ? 1 : 0, status, (unsigned int)length);
    if (submitted == ESP_OK && !completed && bleClient->isConnected())
    {
        // Retire a timed-out session so a late completion cannot acknowledge
        // the next command on the same characteristic. Never retry a TX here.
        bleClient->disconnect();
    }
    bleLastError = completed ? "meshcore_ble_write_rejected" : "meshcore_ble_write_incomplete";
    return false;
}
#endif

static bool writeBle(NimBLERemoteCharacteristic *characteristic, const uint8_t *data, size_t length, const char *label, bool preferWriteResponse = false)
{
    if (!characteristic || !data || length == 0) return false;
    if (bleConnectedProfile == "MESHCORE" && length > meshCoreBlePayloadLimit())
    {
        meshCoreMtuRejectedFrames++;
        bleWriteFailCount++;
        bleLastError = "meshcore_frame_exceeds_mtu";
        Serial.printf("MeshCore BLE TX rejected len=%u payload_limit=%u cmd=%02x\n",
                      (unsigned int)length, (unsigned int)meshCoreBlePayloadLimit(), data[0]);
        return false;
    }
    bool ok = false;
#if BRIDGE_ENABLE_BT_SPP
    if (bleConnectedProfile == "MESHCORE")
        ok = writeMeshCoreGatt(characteristic, data, length);
    else
#endif
    if (preferWriteResponse && characteristic->canWrite())
#if BRIDGE_ENABLE_BT_SPP
    {
        characteristic->writeValue(const_cast<uint8_t *>(data), length, true);
        ok = true;
    }
#else
        ok = characteristic->writeValue(data, length, true);
#endif
    else if (characteristic->canWriteNoResponse())
#if BRIDGE_ENABLE_BT_SPP
    {
        characteristic->writeValue(const_cast<uint8_t *>(data), length, false);
        ok = true;
    }
#else
        ok = characteristic->writeValue(data, length, false);
#endif
    else if (characteristic->canWrite())
#if BRIDGE_ENABLE_BT_SPP
    {
        characteristic->writeValue(const_cast<uint8_t *>(data), length, true);
        ok = true;
    }
#else
        ok = characteristic->writeValue(data, length, true);
#endif
    else
        bleLastError = String(label) + "_not_writable";

    if (ok)
    {
        if (bleConnectedProfile == "MESHCORE") mirrorPdaUtcToBackupRtc(data, length);
        bytesBleTx += (uint32_t)length;
        lastBleTxAt = millis();
        return true;
    }

    bleWriteFailCount++;
    if (bleLastError.length() == 0) bleLastError = String(label) + "_write_failed";
    return false;
}

static bool secureMeshCoreConnection()
{
    if (!bleClient || !bleClient->isConnected()) return false;
    bleSecurityRequested = true;
    bleSecurityOk = false;
    bleSecurityAuthenticated = false;
    bleSecurityBonded = false;
    meshCoreProbeStatus = "securing";

#if BRIDGE_ENABLE_BT_SPP
    bleAuthDiagPending = false;
    bleSecurityAuthMode = 0;
    bleSecurityFailReason = 0;
    BLEAddress peer = bleClient->getPeerAddress();
    // Look at the security database without changing bonds or exposing keys.
    // A timeout alone is not enough evidence to blame an old bond.
    esp_gap_conn_params_t connParams = {};
    esp_err_t connParamsResult = esp_ble_get_current_conn_params(*peer.getNative(), &connParams);
    int bondCount = esp_ble_get_bond_device_num();
    int listedBonds = bondCount;
    int peerBond = -1;
    esp_err_t bondListResult = ESP_OK;
    if (bondCount == 0) peerBond = 0;
    else if (bondCount > 0 && bondCount <= 32)
    {
        esp_ble_bond_dev_t *bonds = (esp_ble_bond_dev_t *)calloc(bondCount, sizeof(esp_ble_bond_dev_t));
        if (bonds)
        {
            bondListResult = esp_ble_get_bond_device_list(&listedBonds, bonds);
            if (bondListResult == ESP_OK)
            {
                peerBond = 0;
                for (int i = 0; i < listedBonds; ++i)
                    if (memcmp(bonds[i].bd_addr, *peer.getNative(), 6) == 0) peerBond = 1;
            }
            memset(bonds, 0, bondCount * sizeof(esp_ble_bond_dev_t));
            free(bonds);
        }
        else bondListResult = ESP_ERR_NO_MEM;
    }
    Serial.printf("[BLE-SEC] bonds=%d peer_bond=%d list_rc=%d params_rc=%d interval=%u latency=%u supervision_ms=%u classic_started=%u classic_client=%u\n",
                  bondCount, peerBond, (int)bondListResult, (int)connParamsResult,
                  connParams.interval, connParams.latency, connParams.timeout * 10U,
                  btSppStarted ? 1U : 0U, SerialBT.hasClient() ? 1U : 0U);
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    Serial.printf("[BLE-SEC] phase=before internal_free=%u internal_largest=%u internal_min=%u\n",
                  (unsigned int)heap_caps_get_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_largest_free_block(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_minimum_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT));
#endif
    esp_err_t requestResult = esp_ble_set_encryption(*peer.getNative(), ESP_BLE_SEC_ENCRYPT_MITM);
    unsigned long started = millis();
    // Allow pairing to finish before the local readiness deadline expires.
    while (requestResult == ESP_OK && !bleAuthDiagPending &&
           bleClient->isConnected() && millis() - started < 30000UL) delay(25);
    bool authCompleted = bleAuthDiagPending;
    Serial.printf("[BLE-SEC] phase=after security_requests=%u param_updates=%u param_status=%d interval=%u latency=%u supervision_ms=%u\n",
                  bleSecurityRequests, bleConnParamUpdates, bleConnParamStatus,
                  bleConnParamInterval, bleConnParamLatency, bleConnParamTimeout * 10U);
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    Serial.printf("[BLE-SEC] phase=after internal_free=%u internal_largest=%u internal_min=%u\n",
                  (unsigned int)heap_caps_get_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_largest_free_block(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_minimum_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT));
#endif
    Serial.printf("MeshCore BLE security request=%d completed=%u success=%u auth_mode=0x%02x mitm=%u bond=%u reason=0x%02x elapsed_ms=%lu link_disconnect=%d disconnect_ms=%lu passkey_req=%u\n",
                  requestResult, authCompleted ? 1 : 0, bleSecurityOk ? 1 : 0,
                  bleSecurityAuthMode, bleSecurityAuthenticated ? 1 : 0,
                  bleSecurityBonded ? 1 : 0, bleSecurityFailReason,
                  (unsigned long)(millis() - started), bleLinkDisconnectReason,
                  bleLinkDisconnectAt, blePasskeyRequests);
    bool ok = (requestResult == ESP_OK) && authCompleted && bleSecurityOk && bleSecurityAuthenticated;
    bleAuthDiagPending = false;
    if (!ok)
    {
        if (requestResult != ESP_OK) bleLastError = "meshcore_secure_request_failed";
        else if (!authCompleted && !bleClient->isConnected()) bleLastError = "meshcore_secure_disconnected";
        else if (!authCompleted) bleLastError = "meshcore_secure_timeout";
        else if (!bleSecurityOk) bleLastError = "meshcore_secure_failed";
        else bleLastError = "meshcore_secure_not_authenticated";
        meshCoreProbeStatus = "secure_failed";
        return false;
    }
#else
    // Read the same peer identity/LTK metadata used by security_initiate().
    // Do not print key material or delete bonds as part of this diagnostic.
    ble_gap_conn_desc securityDesc = {};
    int descriptorResult = ble_gap_conn_find(bleClient->getConnId(), &securityDesc);
    ble_store_key_sec securityKey = {};
    ble_store_value_sec securityValue = {};
    int storedKeyResult = BLE_HS_ENOTCONN;
    if (descriptorResult == 0)
    {
        securityKey.peer_addr = securityDesc.peer_id_addr;
        storedKeyResult = ble_store_read_peer_sec(&securityKey, &securityValue);
    }
    Serial.printf("[BLE-SEC] ms=%lu stored_bonds=%d desc_rc=%d key_rc=%d ltk_present=%u key_size=%u stored_auth=%u stored_sc=%u interval=%u latency=%u supervision_ms=%u\n",
                  (unsigned long)millis(), NimBLEDevice::getNumBonds(),
                  descriptorResult, storedKeyResult, securityValue.ltk_present,
                  securityValue.key_size, securityValue.authenticated, securityValue.sc,
                  securityDesc.conn_itvl, securityDesc.conn_latency,
                  (unsigned int)securityDesc.supervision_timeout * 10);
    memset(&securityValue, 0, sizeof(securityValue));
    bool ok = bleClient->secureConnection();
    bleSecureCallStatus = ok ? 0 : bleClient->getLastError();
    drainNimbleGapDiagnostics();
#endif
    if (!ok)
    {
        bleLastError = "meshcore_secure_failed";
        meshCoreProbeStatus = "secure_failed";
#if !BRIDGE_ENABLE_BT_SPP
        Serial.print("MeshCore secureConnection failed err=");
        Serial.println(bleSecureCallStatus);
#endif
        return false;
    }

    bleSecurityOk = true;
    if (meshCoreProbeStatus == "securing") meshCoreProbeStatus = "secure_ok";
    Serial.println("MeshCore BLE secureConnection OK");
    return true;
}

static bool runMeshCoreCompanionProbe()
{
    meshCoreProbeAttempted = true;
    meshCoreProbeOk = false;
    meshCoreProbeStatus = "probe";

    if (!bleNusRx || !bleNusTx || !bleConnected || !bleGattReady)
    {
        bleLastError = "meshcore_probe_not_ready";
        meshCoreProbeStatus = "probe_not_ready";
        return false;
    }

    static const uint8_t appStartProbe[] = {
        // Keep this byte-for-byte aligned with MeshCoreProtocol.CreateAppStart
        // in the PDA client: command, protocol version, six reserved spaces, name.
        0x01, 0x03, ' ', ' ', ' ', ' ', ' ', ' ',
        'M', 'e', 's', 'h', 'P', 'D', 'A'
    };

    resetBleRxQueue();
    Serial.print("MeshCore AppStart probe write with response bytes=");
    for (size_t i = 0; i < sizeof(appStartProbe); i++)
    {
        if (appStartProbe[i] < 16) Serial.print('0');
        Serial.print(appStartProbe[i], HEX);
    }
    Serial.println();
    if (!writeBle(bleNusRx, appStartProbe, sizeof(appStartProbe), "meshcore_probe", true))
    {
        bleLastError = "meshcore_probe_write_failed";
        meshCoreProbeStatus = "probe_write_failed";
        return false;
    }

    unsigned long endAt = millis() + 5000;
    while ((long)(millis() - endAt) < 0)
    {
        uint8_t data[256];
        size_t length = 0;
        if (dequeueBleRx(data, &length))
        {
            Serial.print("MeshCore probe rx len=");
            Serial.print((int)length);
            Serial.print(" first=");
            if (length > 0)
            {
                if (data[0] < 16) Serial.print('0');
                Serial.println(data[0], HEX);
            }
            else
            {
                Serial.println("--");
            }

            if (length > 0 && data[0] == 0x05)
            {
                meshCoreProbeOk = true;
                meshCoreProbeStatus = "ready";
                bleLastError = "";
                return true;
            }

            if (length > 0)
            {
                meshCoreProbeStatus = "unexpected_0x";
                if (data[0] < 16) meshCoreProbeStatus += "0";
                meshCoreProbeStatus += String(data[0], HEX);
            }
        }
        delay(25);
    }

    bleLastError = bleSecurityRequested && !bleSecurityOk ? "meshcore_secure_timeout" : "meshcore_probe_timeout";
    meshCoreProbeStatus = bleSecurityRequested && !bleSecurityOk ? "secure_timeout" : "probe_timeout";
    return false;
}

static bool chooseBleTarget(String requested, String &profile, String &address, uint8_t &addressType)
{
    requested.trim();
    requested.toUpperCase();
    if (requested.length() == 0) requested = "AUTO";

    if (requested == "LAST" || (requested == "AUTO" && bleSelectedAddress.length() > 0 && profileAllowed(bleSelectedProfile)))
    {
        profile = bleSelectedProfile;
        address = bleSelectedAddress;
        addressType = bleSelectedAddressType;
        return profile.length() > 0 && address.length() > 0;
    }

    if (requested == "MESHTASTIC")
    {
        profile = "MESHTASTIC";
        address = bleMeshtasticAddress;
        addressType = bleMeshtasticAddressType;
        return address.length() > 0;
    }

    if (requested == "MESHCORE")
    {
        profile = "MESHCORE";
        address = bleMeshCoreAddress;
        addressType = bleMeshCoreAddressType;
        return address.length() > 0;
    }

    if (isNumericToken(requested))
    {
        int index = requested.toInt();
        if (index >= 0 && index < bleScanItemCount)
        {
            profile = bleScanItems[index].profile;
            address = bleScanItems[index].address;
            addressType = bleScanItems[index].addressType;
            return profile.length() > 0 && address.length() > 0;
        }
        return false;
    }

    if (requested == "AUTO")
    {
        if (bridgeBleProfile == "MESHTASTIC")
        {
            profile = "MESHTASTIC";
            address = bleMeshtasticAddress;
            addressType = bleMeshtasticAddressType;
            return address.length() > 0;
        }
        if (bridgeBleProfile == "MESHCORE")
        {
            profile = "MESHCORE";
            address = bleMeshCoreAddress;
            addressType = bleMeshCoreAddressType;
            return address.length() > 0;
        }
        profile = bleBestProfile;
        address = bleBestAddress;
        addressType = bleBestAddressType;
        return profile.length() > 0 && address.length() > 0;
    }

    if (requested.indexOf(':') > 0)
    {
        address = requested;
        address.toLowerCase();
        profile = "";
        addressType = bleBestAddressType;
        for (int i = 0; i < bleScanItemCount; i++)
        {
            String itemAddr = bleScanItems[i].address;
            itemAddr.toLowerCase();
            if (itemAddr == address)
            {
                profile = bleScanItems[i].profile;
                addressType = bleScanItems[i].addressType;
                break;
            }
        }
        if (profile.length() == 0) profile = bridgeBleProfile != "AUTO" ? bridgeBleProfile : (bleBestProfile.length() > 0 ? bleBestProfile : "UNKNOWN");
        return true;
    }

    return false;
}

static bool selectBleTarget(String requested)
{
    String profile;
    String address;
    uint8_t addressType = BLE_ADDR_PUBLIC;
    if (!chooseBleTarget(requested, profile, address, addressType)) return false;

    String retainedName = bleSelectedAddress.equalsIgnoreCase(address) &&
        bleSelectedAddressType == addressType ? bleSelectedName : String("");
    bleSelectedProfile = profile;
    bleSelectedAddress = address;
    bleSelectedAddressType = addressType;
    bleSelectedName = "";
    bleSelectedRssi = -999;

    for (int i = 0; i < bleScanItemCount; i++)
    {
        String itemAddr = bleScanItems[i].address;
        itemAddr.toLowerCase();
        String selectedAddr = address;
        selectedAddr.toLowerCase();
        if (itemAddr == selectedAddr)
        {
            bleSelectedIndex = i;
            bleSelectedName = bleScanItems[i].name;
            bleSelectedRssi = bleScanItems[i].rssi;
            break;
        }
    }

    if (bleSelectedName.length() == 0)
    {
        // LAST may survive a rescan that did not hear this peer. A familiar
        // protocol is no reason to borrow a different node's name.
        bleSelectedName = retainedName.length() ? retainedName : address;
    }
    saveConfig();
    drawStatus();
    return true;
}

static bool prepareMeshtasticGatt()
{
    NimBLERemoteService *service = bleClient->getService(MESHTASTIC_BLE_SERVICE_UUID);
    if (!service)
    {
        bleLastError = "meshtastic_service_missing";
        return false;
    }

    bleToRadio = service->getCharacteristic(MESHTASTIC_TORADIO_UUID);
    bleFromRadio = service->getCharacteristic(MESHTASTIC_FROMRADIO_UUID);
    bleFromNum = service->getCharacteristic(MESHTASTIC_FROMNUM_UUID);

    if (!bleToRadio || !bleFromRadio || !bleFromNum || !bleToRadio->canWrite() ||
        !bleFromRadio->canRead() || !bleFromNum->canNotify())
    {
        bleLastError = "meshtastic_chars_missing";
        return false;
    }

    if (!meshtasticRxQueue)
    {
        meshtasticRxQueue = (MeshtasticRxPacket *)heap_caps_malloc(
            MESHTASTIC_RX_CAPACITY * sizeof(MeshtasticRxPacket),
            psramFound() ? MALLOC_CAP_SPIRAM | MALLOC_CAP_8BIT : MALLOC_CAP_8BIT);
        if (!meshtasticRxQueue) { bleLastError = "meshtastic_queue_no_memory"; return false; }
    }
    resetMeshtasticSession();
    // FromRadio is read-only; FromNum is the doorbell telling us to look for frames.
#if BRIDGE_ENABLE_BT_SPP
    BLERemoteDescriptor *cccd = bleFromNum->getDescriptor(BLEUUID((uint16_t)0x2902));
    if (!cccd) { bleLastError = "meshtastic_fromnum_cccd_missing"; return false; }
    // Let the server require encryption when appropriate, including NO_PIN
    // peers. MeshCore keeps its separate, explicit MITM descriptor policy.
    cccd->setAuth(ESP_GATT_AUTH_REQ_NONE);
    bleFromNum->registerForNotify(onBleNotify, true);
    std::string enabled = cccd->readValue();
    bool subOk = enabled.size() >= 2 && (uint8_t)enabled[0] == 1 && (uint8_t)enabled[1] == 0;
    if (!subOk && bleClient->isConnected())
    {
        // Protected peers may reject the initial unencrypted descriptor
        // write. Ask the stack for encryption; its configured keyboard/PIN
        // callback handles fixed/random PIN peers. Do not weaken MeshCore.
        cccd->setAuth(ESP_GATT_AUTH_REQ_NO_MITM);
        uint8_t notifyOn[] = {1, 0};
        cccd->writeValue(notifyOn, sizeof(notifyOn), true);
        enabled = cccd->readValue();
        subOk = enabled.size() >= 2 && (uint8_t)enabled[0] == 1 && (uint8_t)enabled[1] == 0;
    }
#else
    bool subOk = bleFromNum->subscribe(true, onBleNotify);
#endif
    if (!subOk)
    {
        bleLastError = "meshtastic_subscribe_failed";
        return false;
    }

    return true;
}

static bool prepareMeshCoreGatt()
{
    NimBLERemoteService *service = bleClient->getService(MESHCORE_BLE_SERVICE_UUID);
    if (!service)
    {
        bleLastError = "meshcore_nus_service_missing";
        return false;
    }

    bleNusRx = service->getCharacteristic(NUS_RX_UUID);
    bleNusTx = service->getCharacteristic(NUS_TX_UUID);
    if (!bleNusRx || !bleNusTx)
    {
        bleLastError = "meshcore_nus_chars_missing";
        return false;
    }

    Serial.printf("MeshCore GATT RX write=%d no_rsp=%d; TX notify=%d indicate=%d\n",
                  bleNusRx->canWrite() ? 1 : 0,
                  bleNusRx->canWriteNoResponse() ? 1 : 0,
                  bleNusTx->canNotify() ? 1 : 0,
                  bleNusTx->canIndicate() ? 1 : 0);

    if (!subscribeBle(bleNusTx, "meshcore_nus_tx"))
        return false;

    Serial.println("MeshCore GATT TX subscription configured");

    return true;
}

static bool connectBleTarget(String requested)
{
    struct ConnectPaint {
        ConnectPaint() { nodeConnecting = true; forceLcdRedraw = true; drawStatus(); }
        ~ConnectPaint() { nodeConnecting = false; if (!bleReady) nodeConnectErrorAt = millis(); forceLcdRedraw = true; }
    } paint;
    String profile;
    String address;
    uint8_t addressType = BLE_ADDR_PUBLIC;

    if (!chooseBleTarget(requested, profile, address, addressType))
    {
        bleLastError = "ble_target_not_selected";
        b64Diag("ble_connect", "target not selected");
        Serial.println(bleSummary());
        drawStatus();
        return false;
    }

    selectBleTarget(requested);

    // Stick with the peer the user selected. AUTO or a nearby scan result is no substitute.
    if (profile == "MESHCORE")
    {
        if (reconnectAddress.length() > 0 && reconnectAddress != address) ++nodeLinkEpoch;
        reconnectAddress = address;
        reconnectProfile = profile;
        nodeReconnect.arm();
    }
    else
    {
        nodeReconnect.cancel();
        reconnectProfile = "";
        nodePdaHandshakeRequired = false;
        nodeReconnectScanPending = false;
    }

    if (!startBleStack()) return false;

    if (bleClient && bleClient->isConnected())
    {
        if (bleConnectedAddress == address && bleConnectedProfile == profile && bleGattReady && (profile != "MESHCORE" || meshCoreProbeOk))
        {
            nodeReconnect.connected();
            return true;
        }
        disconnectBle();
    }

    if (!bleClient)
    {
        bleClient = NimBLEDevice::createClient();
#if BRIDGE_ENABLE_BT_SPP
        bleClient->setClientCallbacks(&bleClientCallbacks);
#else
        bleClient->setClientCallbacks(&bleClientCallbacks, false);
#endif
    }

#if !BRIDGE_ENABLE_BT_SPP
    drainNimbleGapDiagnostics();
    bleGapConnectStatus = -1;
    bleGapEncryptionStatus = -1;
    bleGapDisconnectReason = -1;
    bleSecureCallStatus = -1;
#endif
    // The unified build uses BLEDevice (Bluedroid). Asking for MTU 517 still
    // leaves the peer free to agree on a smaller value; we must use that value.
    NimBLEDevice::setMTU(MESHCORE_REQUESTED_ATT_MTU);
#if BRIDGE_ENABLE_BT_SPP
    bleMtuComplete = false;
    bleNegotiatedMtu = 23;
    bleMtuStatus = -1;
    bleLinkDisconnectReason = -1;
    bleLinkDisconnectAt = 0;
    blePasskeyRequests = 0;
    bleSecurityRequests = 0;
    bleConnParamUpdates = 0;
    bleConnParamStatus = -1;
    bleConnParamInterval = 0;
    bleConnParamLatency = 0;
    bleConnParamTimeout = 0;
#endif
#if BRIDGE_ENABLE_BT_SPP
    NimBLEAddress nimAddress(std::string(address.c_str()));
#else
    NimBLEAddress nimAddress(std::string(address.c_str()), addressType);
#endif

    b64Diag("ble_connect", String("begin profile=") + profile + " addr_type=" + String(addressType));
    Serial.print("BLE connect profile=");
    Serial.print(profile);
    Serial.print(" addr=");
    Serial.print(address);
    Serial.print(" type=");
    Serial.println(addressType);

#if BRIDGE_ENABLE_BT_SPP
    if (!bleClient->connect(nimAddress, (esp_ble_addr_type_t)addressType))
#else
    if (!bleClient->connect(nimAddress))
#endif
    {
        bleLastError = "ble_connect_failed";
        b64Diag("ble_connect", "gatt link failed");
        resetBleConnectionState();
        Serial.println(bleSummary());
        drawStatus();
        return false;
    }

    bleConnected = true;
    bleConnectedName = bleSelectedName.length() ? bleSelectedName : address;
    bleConnectedProfile = profile;
    bleConnectedAddress = address;
    bleGattReady = false;

    bool ok = true;
#if BRIDGE_ENABLE_BT_SPP
    if (profile == "MESHCORE" || profile == "MESHTASTIC") ok = negotiateBleMtu(profile == "MESHCORE");
#endif
    if (profile == "MESHTASTIC")
    {
        if (ok) ok = prepareMeshtasticGatt();
        bleGattReady = ok;
        bleReady = ok;
    }
    else if (profile == "MESHCORE")
    {
        if (ok) ok = secureMeshCoreConnection();
        if (ok) ok = prepareMeshCoreGatt();
        bleGattReady = ok;
        if (ok) ok = runMeshCoreCompanionProbe();
        bleReady = ok && meshCoreProbeOk;
    }
    else
    {
        bleLastError = "unknown_profile";
        ok = false;
        bleReady = false;
    }

    if (!ok)
    {
        String failedError = bleLastError;
        String failedProbe = meshCoreProbeStatus;
        bool failedProbeAttempted = meshCoreProbeAttempted;
        if (bleClient && bleClient->isConnected()) bleClient->disconnect();
        resetBleConnectionState();
        bleLastError = failedError.length() > 0 ? failedError : "ble_connect_not_ready";
        meshCoreProbeStatus = failedProbe.length() > 0 ? failedProbe : "failed";
        meshCoreProbeAttempted = failedProbeAttempted;
    }

    b64Diag("ble_connect", String("complete ready=") + (bleReady ? "1" : "0") +
            " gatt=" + (bleGattReady ? "1" : "0") + " probe=" + meshCoreProbeStatus + " err=" + bleLastError);
    Serial.println(bleSummary());
    drawStatus();
    if (ok) nodeReconnect.connected();
    else nodeReconnect.lost(millis());
    return ok;
}

static String statusDisplaySignature()
{
    String sig;
    sig.reserve(220);
    sig += bridgeModeToken();
    sig += "|lock:";
    sig += controlsLocked ? "1" : "0";
    sig += "|pda:";
    sig += pdaConnected ? "1" : "0";
    sig += "|pw:";
    sig += pdaWifiAssociated ? "1" : "0";
    sig += "|apc:";
    sig += String(apStationCount);
    sig += "|mesh:";
    sig += meshConnected ? "1" : "0";
    sig += "|ble:";
    sig += bleReady ? "1" : "0";
    sig += "|bc:";
    sig += bleConnected ? "1" : "0";
    sig += "|bg:";
    sig += bleGattReady ? "1" : "0";
    sig += "|bp:";
    sig += bridgeBleProfile;
    sig += "|sel:";
    sig += compactForStatus(selectedBleDisplayName(), 24);
    sig += "|sr:";
    sig += String(bleSelectedRssi);
    sig += "|br:";
    sig += String(bleBestRssi);
    sig += "|target:";
    sig += targetIp;
    sig += ":";
    sig += String(targetPort);
    sig += "|sta:";
    sig += WiFi.status() == WL_CONNECTED ? WiFi.localIP().toString() : String("0");
    sig += "|ssid:";
    sig += staSsid;
    sig += "|bat:";
    sig += bridgeBatteryText();
    sig += "|tx:";
    sig += bytesCompact(bytesPdaToMesh);
    sig += "|rx:";
    sig += bytesCompact(bytesMeshToPda);
    sig += "|err:";
    sig += compactForStatus(bleLastError, 18);
    return sig;
}

static void drawStatus()
{
    uint8_t pda, link, node;
    deriveBridgeHealth(pda, link, node);
    bool pdaOk = pda == 2, pdaWarn = pda == 1;
    bool meshOk = node == HN_READY;
    bool meshWarn = node == HN_SCAN || node == HN_FOUND || node == HN_CONNECT || node == HN_WAIT;
    String signature = statusDisplaySignature();
    signature += "|health:" + String(pda) + ":" + String(link) + ":" + String(node);
    signature += "|age:" + ageSecondsText(lastPdaTxAt);
    signature += "|pulse:" + String(lastPdaRxAt && millis()-lastPdaRxAt < 700) + String(lastPdaTxAt && millis()-lastPdaTxAt < 700);
    if (!forceLcdRedraw && signature == lastLcdSignature)
    {
        return;
    }
    lastLcdSignature = signature;
    forceLcdRedraw = false;
    int w = BRIDGE_LCD.width();
    int h = BRIDGE_LCD.height();

    bool redrawFrame = !lcdStaticFrameDrawn || lcdStaticFrameWidth != w || lcdStaticFrameHeight != h;
    if (redrawFrame)
    {
        BRIDGE_LCD.fillScreen(BLACK);
        BRIDGE_LCD.drawRect(0, 0, w, h, 0x4208);
        lcdStaticFrameDrawn = true;
        lcdStaticFrameWidth = w;
        lcdStaticFrameHeight = h;
    }
    BRIDGE_LCD.setTextSize(1);
    BRIDGE_LCD.fillRect(1, 1, w - 2, 18, 0x0841);
    BRIDGE_LCD.setTextColor(CYAN, 0x0841);
    BRIDGE_LCD.setCursor(6, 5);
    BRIDGE_LCD.print("MESH");
    BRIDGE_LCD.setTextColor(GREEN, 0x0841);
    BRIDGE_LCD.print("PDA");
    if (w >= 200)
    {
        // The physical B button is on the upper edge of the M5StickC PLUS2.
        BRIDGE_LCD.setTextColor(WHITE, 0x0841);
        BRIDGE_LCD.setCursor(w / 2 - 10, 5);
        BRIDGE_LCD.print("B");
        if (controlsLocked)
        {
            BRIDGE_LCD.setTextColor(YELLOW, 0x0841);
            BRIDGE_LCD.print(" LOCK");
        }
    }
    BRIDGE_LCD.setTextColor(YELLOW, 0x0841);
    if (w >= 120)
    {
        int batteryLevel = bridgeBatteryLevel();
        String batteryLabel = batteryLevel < 0 ? String("BAT --") : String("BAT ") + String(batteryLevel) + "%";
        if (batteryLevel >= 0 && bridgeIsCharging()) batteryLabel += "+";
        BRIDGE_LCD.setCursor(w - 60, 5);
        printShort(batteryLabel, 10);
    }
    else
    {
        BRIDGE_LCD.setCursor(w - 84, 5);
        printShort(bridgeBatteryText(), 13);
    }

    BRIDGE_LCD.fillRect(3, 20, w - 6, 16, BLACK);
    BRIDGE_LCD.setTextColor(WHITE, BLACK);
    BRIDGE_LCD.setCursor(8, 23);
    if (modeUsesBtPda())
    {
        // The AP address is irrelevant in BT bridge modes; show the legacy
        // pairing credential where it is useful during PDA setup.
        BRIDGE_LCD.setTextColor(CYAN, BLACK);
        BRIDGE_LCD.print("BT SPP");
        BRIDGE_LCD.setTextColor(WHITE, BLACK);
        BRIDGE_LCD.print("  PIN ");
        BRIDGE_LCD.print(BRIDGE_BT_PIN);
    }
    else
    {
        BRIDGE_LCD.print("AP ");
        BRIDGE_LCD.setTextColor(CYAN, BLACK);
        BRIDGE_LCD.print(WiFi.softAPIP());
        BRIDGE_LCD.setTextColor(DARKGREY, BLACK);
        BRIDGE_LCD.print(" :");
        BRIDGE_LCD.print(BRIDGE_DATA_PORT);
    }

    BRIDGE_LCD.fillRoundRect(8, 38, w - 16, 18, 5, 0x0011);
    BRIDGE_LCD.drawRoundRect(8, 38, w - 16, 18, 5, CYAN);
    BRIDGE_LCD.setTextColor(YELLOW, 0x0011);
    BRIDGE_LCD.setCursor(16, 44);
    BRIDGE_LCD.print("MODE ");
    BRIDGE_LCD.setTextColor(WHITE, 0x0011);
    BRIDGE_LCD.print(w < 200 ? modeShortText() : modeText());
    String pdaState = healthPdaText(pda);
    String pdaDetail = modeUsesWifiPda() ? (String("AP C:") + String(apStationCount)) : String("BT COM");
    if (pdaConnected) pdaDetail += " TCP";
    drawStatusRow(60, "PDA", pdaOk, pdaWarn, pdaState, pdaDetail);

    String linkState = healthLinkText(link);
    String linkDetail = modeUsesWifiPda() ? String("CMD :") + String(BRIDGE_COMMAND_PORT) : String("SPP ") + String(BRIDGE_BT_NAME);
    drawStatusRow(79, "LINK", link == 1, link == 0, linkState, linkDetail);
    if (w >= 200)
    {
        // The physical A button is on the right face of the M5StickC PLUS2.
        BRIDGE_LCD.setTextColor(controlsLocked ? DARKGREY : WHITE, BLACK);
        BRIDGE_LCD.setCursor(w - 16, 84);
        BRIDGE_LCD.print("A");
    }

    String nodeState;
    String nodeDetail;
    if (modeUsesTcpTarget())
    {
        nodeState = meshOk ? String("TCP OK") : String("TCP WAIT");
        nodeDetail = targetIp + ":" + String(targetPort);
    }
    else
    {
        nodeState = healthNodeText(node);
        nodeDetail = selectedBleDisplayName();
        if (bleSelectedRssi > -999) nodeDetail += " " + String(bleSelectedRssi);
        else if (bleBestRssi > -999) nodeDetail += " " + String(bleBestRssi);
    }
    drawStatusRow(98, "NODE", meshOk, meshWarn, nodeState, nodeDetail);

    // Fit the button hints beside the counters in the same font.
    // The PLUS2 footer has no spare room for another row over NODE.
    BRIDGE_LCD.fillRect(1, h - 15, w - 2, 14, 0x0841);
    BRIDGE_LCD.setTextSize(1);
    BRIDGE_LCD.setTextColor(DARKGREY, 0x0841);
    BRIDGE_LCD.setCursor(8, h - 11);
    String counters = String("TX") + (lastPdaRxAt && millis()-lastPdaRxAt < 700 ? "* " : " ") + bytesCompact(bytesPdaToMesh) + " RX" + (lastPdaTxAt && millis()-lastPdaTxAt < 700 ? "* " : " ") + bytesCompact(bytesMeshToPda);
    String hints = String("RX age ") + (lastPdaTxAt ? ageSecondsText(lastPdaTxAt)+"s" : "--");
    int hintsWidth = BRIDGE_LCD.textWidth(hints.c_str());
    int hintsX = w - hintsWidth - 6;
    bool showHints = w >= 200 && BRIDGE_LCD.textWidth(counters.c_str()) + 16 <= hintsX;
    BRIDGE_LCD.print(counters);
    if (showHints)
    {
        BRIDGE_LCD.setTextColor(WHITE, 0x0841);
        BRIDGE_LCD.setCursor(hintsX, h - 11);
        BRIDGE_LCD.print(hints);
    }
}


// Wi-Fi provisioning stays on the command channel. Scans never run in callbacks.
static const int WIFI_SETUP_MAX_RESULTS=12;
struct WifiSetupNetwork { String ssid; int rssi; int auth; };
static WifiSetupNetwork wifiSetupNetworks[WIFI_SETUP_MAX_RESULTS];
static int wifiSetupCount=0;
static String wifiSetupState="idle";
static unsigned long wifiSetupStarted=0, wifiSetupApplyAt=0;
static bool wifiSetupPending=false;

static String wifiSetupHex(const String &value) {
    static const char digits[]="0123456789abcdef";
    String out; out.reserve(value.length()*2);
    for(size_t i=0;i<value.length();++i) { uint8_t b=(uint8_t)value[i]; out+=digits[b>>4];out+=digits[b&15]; }
    return out;
}
static bool wifiSetupBusy() { return hasPdaDataOutput() || appHealth.leased || bleScanAsyncRunning; }
static String wifiSetupAssociation() {
    if(WiFi.getMode()==WIFI_MODE_NULL) return "disabled";
    if(wifiSetupPending) return "applying";
    if(staSsid.length()==0) return "unconfigured";
    if(WiFi.status()==WL_CONNECTED && WiFi.SSID()==staSsid) return "connected";
    return WiFi.status()==WL_CONNECT_FAILED?"failed":"waiting";
}
static void serviceWifiSetup() {
    if(bridgeMode==BRIDGE_MODE_BT_BLE || WiFi.getMode()==WIFI_MODE_NULL) return;
    if(wifiSetupPending && (long)(millis()-wifiSetupApplyAt)>=0) {
        wifiSetupPending=false;
        WiFi.disconnect();
        lastStaAttempt=millis()-10000UL;
    }
    if(wifiSetupState!="running") return;
    int count=WiFi.scanComplete();
    if(count==WIFI_SCAN_RUNNING && millis()-wifiSetupStarted<15000UL) return;
    if(count==WIFI_SCAN_RUNNING) { esp_wifi_scan_stop();wifiSetupState="timeout"; }
    else if(count<0) wifiSetupState="failed";
    else {
        wifiSetupCount=0;
        for(int i=0;i<count && wifiSetupCount<WIFI_SETUP_MAX_RESULTS;i++) {
            String ssid=WiFi.SSID(i);
            if(!ssid.length()) continue;
            int existing=-1;
            for(int j=0;j<wifiSetupCount;j++) if(wifiSetupNetworks[j].ssid==ssid)existing=j;
            if(existing>=0) continue;
            WifiSetupNetwork &entry=wifiSetupNetworks[wifiSetupCount++];
            entry.ssid=ssid;entry.rssi=WiFi.RSSI(i);entry.auth=(int)WiFi.encryptionType(i);
        }
        wifiSetupState="done";
    }
    WiFi.scanDelete();
}
static bool handleWifiSetupCommand(const String &command, Print &client) {
    if(command.equalsIgnoreCase("PMB WIFISCAN STATUS")) {
        client.println("PMB OK wifi_scan="+wifiSetupState+" count="+String(wifiSetupCount));return true;
    }
    if(command.equalsIgnoreCase("PMB WIFISCAN CANCEL")) {
        if(wifiSetupState=="running")esp_wifi_scan_stop();
        WiFi.scanDelete();wifiSetupState="cancelled";wifiSetupCount=0;
        client.println("PMB OK wifi_scan=cancelled");return true;
    }
    if(command.equalsIgnoreCase("PMB WIFISCAN START")) {
        if(bridgeMode==BRIDGE_MODE_BT_BLE || WiFi.getMode()==WIFI_MODE_NULL) {client.println("PMB ERR wifi_disabled_in_bt_ble");return true;}
        if(wifiSetupBusy() || wifiSetupPending) {client.println("PMB ERR wifi_setup_busy");return true;}
        if(wifiSetupState=="running") {client.println("PMB OK wifi_scan=running");return true;}
        // A cancelled driver's completion event must drain before a fresh scan.
        // Otherwise scanNetworks() can report the old scan as the new request.
        if(WiFi.scanComplete()==WIFI_SCAN_RUNNING) {client.println("PMB ERR wifi_scan_busy");return true;}
        WiFi.scanDelete();wifiSetupCount=0;wifiSetupStarted=millis();
        int result=WiFi.scanNetworks(true,false,false,120);
        wifiSetupState=result==WIFI_SCAN_FAILED?"failed":"running";
        client.println("PMB OK wifi_scan="+wifiSetupState);return true;
    }
    if(command.equalsIgnoreCase("PMB WIFISCAN LIST")) {
        if(wifiSetupState!="done") {client.println("PMB ERR wifi_scan_not_done");return true;}
        client.println("PMB OK wifi_scan=done count="+String(wifiSetupCount));
        for(int i=0;i<wifiSetupCount;i++) {
            WifiSetupNetwork &entry=wifiSetupNetworks[i];
            client.println("PMB WIFINET rssi="+String(entry.rssi)+" auth="+String(entry.auth)+" ssid_hex="+wifiSetupHex(entry.ssid));
        }
        return true;
    }
    if(!command.startsWith("PMB WIFISET_HEX ")) return false;
    if(bridgeMode==BRIDGE_MODE_BT_BLE || WiFi.getMode()==WIFI_MODE_NULL) {client.println("PMB ERR wifi_disabled_in_bt_ble");return true;}
    if(wifiSetupBusy() || wifiSetupState=="running") {client.println("PMB ERR wifi_setup_busy");return true;}
    String fields=command.substring(16);int space=fields.indexOf(' ');
    char ssid[33]={0},password[65]={0};size_t sn=0,pn=0;
    bool valid=space>0 && BridgeWifiCodec::decode(fields.c_str(),space,ssid,sizeof(ssid),sn) &&
        BridgeWifiCodec::decode(fields.c_str()+space+1,fields.length()-space-1,password,sizeof(password),pn) &&
        BridgeWifiCodec::valid(ssid,sn,password,pn);
    if(!valid) {memset(password,0,sizeof(password));client.println("PMB ERR wifi_format");return true;}
    staSsid=String(ssid);staPassword=String(password);memset(password,0,sizeof(password));
    saveConfig();wifiSetupPending=true;wifiSetupApplyAt=millis()+300UL;
    client.println("PMB OK wifi_saved");return true;
}

static String statusResponse()
{
    BleRxQueueStats rxStats = snapshotBleRxQueue();
    String response = "PMB OK fw=";
    response += MESH_PDA_BRIDGE_FW_VERSION;
    uint8_t hp, hl, hn; deriveBridgeHealth(hp, hl, hn);
    response += " pda_state=" + healthPdaText(hp) + " link_state=" + healthLinkText(hl);
    String nodeLabel = healthNodeText(hn); nodeLabel.replace(" ", "_");
    response += " node_state=" + nodeLabel;
    response += " app_lease=" + String(appHealth.leased ? 1 : 0);
    response += " app_token=" + String(appHealth.token);
    response += " mode=";
    response += bridgeModeToken();
    response += " buttons_locked=";
    response += controlsLocked ? "1" : "0";
    response += " pda=";
    response += pdaConnected ? "1" : "0";
    response += " pda_wifi=";
    response += pdaWifiAssociated ? "1" : "0";
    response += " ap_clients=";
    response += String(apStationCount);
    response += " mesh=";
    response += meshConnected ? "1" : "0";
    response += " ble=";
    response += bleReady ? "1" : "0";
    response += " ap=";
    response += WiFi.getMode()==WIFI_MODE_NULL ? "0.0.0.0" : WiFi.softAPIP().toString();
    response += " apsec=";
    response += WiFi.getMode()==WIFI_MODE_NULL ? "off" : apSecurityText();
    response += " wifi_api=1 wifi_state="+wifiSetupAssociation();
    response += String(" wifi_radio=") + (WiFi.getMode()==WIFI_MODE_NULL ? "off" : "on");
    response += " boot_count=" + String(currentBootCount) + " uptime_ms=" + String(millis());
    response += " heap_internal=" + String(heap_caps_get_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT));
    response += " heap_largest=" + String(heap_caps_get_largest_free_block(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT));
    response += " psram_free=" + String(heap_caps_get_free_size(MALLOC_CAP_SPIRAM));
    response += " sta=";
    response += wifiSetupAssociation()=="connected" ? WiFi.localIP().toString() : "0.0.0.0";
    response += " target=";
    response += targetIp;
    response += ":";
    response += String(targetPort);
    response += " data_port=";
    response += String(BRIDGE_DATA_PORT);
    response += " cmd_port=";
    response += String(BRIDGE_COMMAND_PORT);
    response += " bat=";
    response += String(bridgeBatteryLevel());
    response += " chg=";
    response += bridgeIsCharging() ? "1" : "0";
    response += " bat_min=";
    response += String(bridgeBatteryMinutesEstimate());
    response += " bt=";
    response += btSppStarted ? "1" : "0";
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS && BRIDGE_ENABLE_BT_SPP
    response += " bt_client=";
    response += btSppStarted && SerialBT.hasClient() ? "1" : "0";
    response += " bt_data=";
    response += btRawTunnelActive ? "1" : "0";
    response += " bt_auth_ok=";
    response += String(btAuthSuccessCount);
    response += " bt_auth_fail=";
    response += String(btAuthFailureCount);
    response += " bt_auth_last=";
    response += !btAuthResultSeen ? "none" : (btLastAuthSucceeded ? "success" : "failed");
#endif
    response += " pda_tx=";
    response += String(bytesPdaToMesh);
    response += " pda_rx=";
    response += String(bytesMeshToPda);
    response += " ble_tx=";
    response += String(bytesBleTx);
    response += " ble_rx=";
    response += String(rxStats.bytes);
    response += " ble_notify=";
    response += String(rxStats.notifications);
    response += " ble_fail=";
    response += String(bleWriteFailCount);
    response += " ble_q=";
    response += String(rxStats.count);
    response += " recovery_state=";
    response += bleReady ? "ON" : nodeReconnect.wanted ? "WAIT" : "OFF";
    response += " node_epoch=";
    response += String(nodeLinkEpoch);
    response += " mt_q=";
    response += String(meshtasticRxCount);
    response += " mt_notify=";
    response += String(meshtasticNotifySequence);
    response += " mt_read=";
    response += String(meshtasticReadBytes);
    response += " mt_op=";
    response += String((int)meshtasticOperation);
    response += " ble_q_peak=";
    response += String(rxStats.peak);
    response += " ble_q_cap=";
    response += String(bleRxQueueCapacity);
    response += " ble_q_psram=";
    response += bleRxQueueInPsram ? "1" : "0";
    response += " ble_rx_drop=";
    response += String(rxStats.dropped);
    response += " ble_rx_large=";
    response += String(rxStats.oversized);
    response += " ble_rx_clear=";
    response += String(rxStats.cleared);
    response += " pda_frames=";
    response += String(pdaForwardedFrames);
    response += " rtc_present="; response += backupRtcPresent ? "1" : "0";
    response += " rtc_valid="; response += backupRtcValid ? "1" : "0";
    response += " rtc_utc="; response += String(backupRtcUtc);
    response += " rtc_source="; response += backupRtcSource;
    response += " rtc_sync="; response += String(backupRtcSyncCount);
    response += " rtc_error="; response += backupRtcError;
    response += " rtc_sync_error="; response += backupRtcSyncError;
    response += " pda_partial=";
    response += String(pdaPartialWrites);
    response += " pda_retry=";
    response += String(pdaWriteRetries);
    response += " pda_write_fail=";
    response += String(pdaWriteFailures);
    response += " pda_tx_abort=";
    response += String(pdaAbortedFrames);
    response += " pda_pending=";
    response += String(blePdaFrameLength - blePdaFrameOffset);
    response += " mc_mtu_reject=";
    response += String(meshCoreMtuRejectedFrames);
    response += " mc_local_err=";
    response += String(meshCoreLocalErrors);
    response += " mc_local_err_drop=";
    response += String(meshCoreLocalErrorDrops);
    response += " pda_tx_age=";
    response += ageSecondsText(lastPdaTxAt);
    response += " pda_rx_age=";
    response += ageSecondsText(lastPdaRxAt);
    response += " ble_tx_age=";
    response += ageSecondsText(lastBleTxAt);
    response += " ble_rx_age=";
    response += ageSecondsText(lastBleRxAt);
    if (lastCommandText.length() > 0)
    {
        response += " last_cmd=";
        response += compactForStatus(lastCommandText, 32);
    }
    if (lastResponseText.length() > 0)
    {
        response += " last_rsp=";
        response += compactForStatus(lastResponseText, 48);
    }
    response += " ";
    response += bleSummary();
    return response;
}

static bool startsWithIgnoreCase(const String &text, const char *prefix)
{
    String upperText = text;
    String upperPrefix = prefix;
    upperText.toUpperCase();
    upperPrefix.toUpperCase();
    return upperText.startsWith(upperPrefix);
}

static void setBridgeModeFromToken(String token)
{
    token.trim();
    token.toUpperCase();
    if (token == "AP_TCP" || token == "WIFI_TCP") bridgeMode = BRIDGE_MODE_WIFI_TCP;
    else if (token == "BT_TCP") bridgeMode = BRIDGE_MODE_BT_TCP;
    else if (token == "AP_BLE" || token == "WIFI_BLE") bridgeMode = BRIDGE_MODE_WIFI_BLE;
    else if (token == "BT_BLE") bridgeMode = BRIDGE_MODE_BT_BLE;
}

static void closePdaClients()
{
    resetAppHealth();
    if (pdaWifiClient) pdaWifiClient.stop();
    pdaWifiSessionActive = false;
    resetTcpTunnelPending();
    resetPendingPdaFrame();
    pdaConnected = false;
}

static void disconnectTarget()
{
    if (meshTcpClient) meshTcpClient.stop();
    tcpTargetSessionActive = false;
    resetTcpTunnelPending();
    meshConnected = false;
}

static void handleCommand(String command, Print &client)
{
    command.trim();
    if (command.length() == 0) return;
    bool commandHasCredentials = startsWithIgnoreCase(command, "PMB WIFI ") || startsWithIgnoreCase(command, "PMB WIFISET_HEX ") || startsWithIgnoreCase(command, "PMB BLEPIN");
    lastCommandText = commandHasCredentials ? (startsWithIgnoreCase(command, "PMB BLEPIN") ? String("PMB BLEPIN [redacted]") : String("PMB WIFI [redacted]")) : compactForStatus(command, 64);
    b64Diag("command", lastCommandText);
    rememberResponse("pending");

    if (handleWifiSetupCommand(command, client)) return;

    if (startsWithIgnoreCase(command, "PMB STATUS") || startsWithIgnoreCase(command, "STATUS"))
    {
        rememberResponse("status");
        client.println(statusResponse());
        return;
    }

    if (command.equalsIgnoreCase("PMB BLEPIN") || startsWithIgnoreCase(command, "PMB BLEPIN "))
    {
        String pin = command.substring(10);
        pin.trim();
        bool valid = pin.length() == 6;
        uint32_t value = 0;
        for (size_t i = 0; i < pin.length() && valid; ++i)
        {
            if (pin[i] < '0' || pin[i] > '9') valid = false;
            else value = value * 10 + (pin[i] - '0');
        }
        if (!valid) { rememberResponse("PMB ERR ble_pin_format"); client.println("PMB ERR ble_pin_format"); return; }
        if (value != meshCoreBlePasskey)
        {
            if (bleScanAsyncRunning || (bleClient && bleClient->isConnected()))
            { rememberResponse("PMB ERR ble_busy"); client.println("PMB ERR ble_busy"); return; }
            if (bleStackStarted)
            {
#if BRIDGE_ENABLE_BT_SPP
                // Leave setStaticPIN out of this path: it quietly resets IO/auth policy too.
                if (esp_ble_gap_set_security_param(ESP_BLE_SM_SET_STATIC_PASSKEY, &value, sizeof(value)) != ESP_OK)
                { rememberResponse("PMB ERR ble_pin_apply_failed"); client.println("PMB ERR ble_pin_apply_failed"); return; }
#else
                BLEDevice::setSecurityPasskey(value);
#endif
            }
            meshCoreBlePasskey = value;
        }
        rememberResponse("PMB OK ble_pin_set");
        client.println("PMB OK ble_pin_set");
        return;
    }

    if (command.equalsIgnoreCase("PMB BLEFORGET LAST"))
    {
        // Explicit USB maintenance only; never erase bonds on an ordinary
        // connect timeout or on a command received from the PDA/network.
        if (&client != &Serial)
        {
            client.println("PMB ERR usb_only");
            return;
        }
        if (bleScanAsyncRunning || (bleClient && bleClient->isConnected()))
        {
            client.println("PMB ERR ble_busy");
            return;
        }
        String profile, address;
        uint8_t addressType = BLE_ADDR_PUBLIC;
        if (!chooseBleTarget("LAST", profile, address, addressType) || profile != "MESHCORE")
        {
            client.println("PMB ERR meshcore_target_not_selected");
            return;
        }
        if (!startBleStack())
        {
            client.println("PMB ERR ble_init_failed");
            return;
        }
#if BRIDGE_ENABLE_BT_SPP
        BLEAddress peerAddress(std::string(address.c_str()));
        bleBondRemoveStatus = -1;
        esp_err_t request = esp_ble_remove_bond_device(*peerAddress.getNative());
        unsigned long started = millis();
        while (request == ESP_OK && bleBondRemoveStatus < 0 && millis() - started < 2000UL) delay(10);
        bool removed = request == ESP_OK && bleBondRemoveStatus == ESP_BT_STATUS_SUCCESS;
        Serial.printf("[BLE-SEC] selected_bond_remove request=%d completion=%d peer=%s\n",
                      (int)request, bleBondRemoveStatus, address.c_str());
#else
        NimBLEAddress peerAddress(std::string(address.c_str()), addressType);
        if (!NimBLEDevice::isBonded(peerAddress))
        {
            client.println("PMB OK selected_bond_absent");
            return;
        }
        bool removed = NimBLEDevice::deleteBond(peerAddress);
#endif
        rememberResponse(removed ? "PMB OK selected_bond_removed" : "PMB ERR selected_bond_remove_failed");
        client.println(lastResponseText);
        return;
    }

    if (startsWithIgnoreCase(command, "PMB DATA START"))
    {
#if BRIDGE_ENABLE_BT_SPP
        if (!modeUsesBtPda() || !btSppStarted || !SerialBT.hasClient())
        {
            rememberResponse("PMB ERR bt_client_missing");
            client.println("PMB ERR bt_client_missing");
            return;
        }
        bool targetReady = modeUsesBleTarget() ? (bleConnected && bleGattReady &&
            (bleConnectedProfile != "MESHCORE" || meshCoreProbeOk)) : meshTcpClient.connected();
        if (!targetReady)
        {
            rememberResponse("PMB ERR target_not_ready");
            client.println("PMB ERR target_not_ready");
            return;
        }
        // Control-plane probe responses do not belong to a new PDA session.
        if (modeUsesBleTarget() && bleConnectedProfile == "MESHCORE") resetBleRxQueue();
        client.println("PMB OK data_started");
        client.flush();
        if (&client == &btSessionStream && !btSessionStream.isCurrent()) return;
        btRawTunnelActive = true;
        resetAppHealth();
        btCommandLine = "";
        b64Diag("bt_data", String("tunnel start profile=") + bleConnectedProfile);
        return;
#else
        rememberResponse("PMB ERR spp_disabled");
        client.println("PMB ERR spp_disabled");
        return;
#endif
    }

    if (startsWithIgnoreCase(command, "PMB TARGET "))
    {
        String raw = command.substring(11);
        raw.trim();
        int spaceIndex = raw.indexOf(' ');
        if (spaceIndex > 0)
        {
            targetIp = raw.substring(0, spaceIndex);
            String portText = raw.substring(spaceIndex + 1);
            targetPort = (uint16_t)portText.toInt();
            if (targetPort == 0) targetPort = BRIDGE_DEFAULT_TARGET_PORT;
            saveConfig();
            disconnectTarget();
            rememberResponse("PMB OK target_set");
            client.println("PMB OK target_set");
            drawStatus();
            return;
        }
        rememberResponse("PMB ERR bad_target");
        client.println("PMB ERR bad_target");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB MODE "))
    {
        String token = command.substring(9);
        BridgeMode previousMode = bridgeMode;
        setBridgeModeFromToken(token);
        BridgeMode requestedMode = bridgeMode;
        bridgeMode = previousMode;
        // Reply while Classic SPP is still here. Switching transports can close
        // the very connection we need to send the answer on.
        client.print("PMB OK mode=");
        client.println(token);
        client.flush();
        changeMode(requestedMode, "mode_command");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB WIFI "))
    {
        if(bridgeMode==BRIDGE_MODE_BT_BLE || WiFi.getMode()==WIFI_MODE_NULL) {client.println("PMB ERR wifi_disabled_in_bt_ble");return;}
        String raw = command.substring(9);
        raw.trim();
        int spaceIndex = raw.indexOf(' ');
        if (spaceIndex > 0)
        {
            staSsid = raw.substring(0, spaceIndex);
            staPassword = raw.substring(spaceIndex + 1);
            saveConfig();
            WiFi.disconnect();
            lastStaAttempt = 0;
            rememberResponse("PMB OK wifi_set");
            client.println("PMB OK wifi_set");
            drawStatus();
            return;
        }
        rememberResponse("PMB ERR bad_wifi");
        client.println("PMB ERR bad_wifi");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB RECONNECT"))
    {
        disconnectTarget();
        lastTargetAttempt = 0;
        rememberResponse("PMB OK reconnect");
        client.println("PMB OK reconnect");
        drawStatus();
        return;
    }

    if (startsWithIgnoreCase(command, "PMB PROFILE"))
    {
        String token = "";
        int spaceIndex = command.lastIndexOf(' ');
        if (spaceIndex > 0) token = command.substring(spaceIndex + 1);
        token.trim();
        token.toUpperCase();
        if (token.length() == 0 || token == "PROFILE")
        {
            client.print("PMB OK profile=");
            client.println(bridgeBleProfile);
            rememberResponse(String("PMB OK profile=") + bridgeBleProfile);
            return;
        }
        if (token == "MESHTASTIC" || token == "MESHCORE" || token == "AUTO")
        {
            if (token != bridgeBleProfile)
            {
                if (nodeReconnectScanPending) cancelBleScanAsync("profile_change");
                nodeReconnectScanPending = false;
                nodeReconnect.cancel();
                reconnectProfile = "";
                closePdaClients();
                disconnectBle();
                tcpFrameState = 0;
                tcpFrameLength = tcpFrameIndex = 0;
            }
            bridgeBleProfile = token;
            saveConfig();
            client.print("PMB OK profile=");
            client.println(bridgeBleProfile);
            rememberResponse(String("PMB OK profile=") + bridgeBleProfile);
            drawStatus();
            return;
        }
        rememberResponse("PMB ERR bad_profile");
        client.println("PMB ERR bad_profile");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLESCAN STATUS") || startsWithIgnoreCase(command, "BLESCAN STATUS"))
    {
        String scanStatus = bleScanAsyncStatusLine();
        rememberResponse(scanStatus);
        client.println(scanStatus);
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLESCAN START") || startsWithIgnoreCase(command, "BLESCAN START"))
    {
        uint8_t seconds = 5;
        int spaceIndex = command.lastIndexOf(' ');
        if (spaceIndex > 0)
        {
            int requested = command.substring(spaceIndex + 1).toInt();
            if (requested > 0) seconds = (uint8_t)requested;
        }
        bool started = startBleScanAsync(seconds);
        String scanStatus = bleScanAsyncStatusLine();
        if (started)
        {
            rememberResponse("PMB OK ble_scan_started");
            client.println("PMB OK ble_scan_started");
            client.println(scanStatus);
        }
        else if (bleScanAsyncRunning)
        {
            rememberResponse("PMB WARN ble_scan_already_running");
            client.println("PMB WARN ble_scan_already_running");
            client.println(scanStatus);
        }
        else
        {
            rememberResponse("PMB ERR ble_scan_start_failed");
            client.println("PMB ERR ble_scan_start_failed");
            client.println(scanStatus);
        }
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLESCAN") || startsWithIgnoreCase(command, "BLESCAN"))
    {
        uint8_t seconds = 5;
        int spaceIndex = command.lastIndexOf(' ');
        if (spaceIndex > 0)
        {
            int requested = command.substring(spaceIndex + 1).toInt();
            if (requested > 0) seconds = (uint8_t)requested;
        }
        // Older clients expect PMB BLESCAN to block. A blocking scan stalls
        // Wi-Fi/LCD work and used to race the joystick worker. Start the same
        // asynchronous scan as BLESCAN START; clients can ask STATUS / LIST.
        bool started = startBleScanAsync(seconds);
        if (started)
        {
            rememberResponse("PMB OK ble_scan_started");
            client.println("PMB OK ble_scan_started");
        }
        else if (bleConnected || bleGattReady)
        {
            rememberResponse("PMB WARN ble_scan_blocked_connected");
            client.println("PMB WARN ble_scan_blocked_connected");
        }
        else if (bleScanAsyncRunning)
        {
            rememberResponse("PMB WARN ble_scan_already_running");
            client.println("PMB WARN ble_scan_already_running");
        }
        else
        {
            rememberResponse("PMB ERR ble_scan_start_failed");
            client.println("PMB ERR ble_scan_start_failed");
        }
        client.println(bleScanAsyncStatusLine());
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLELIST") || startsWithIgnoreCase(command, "BLELIST"))
    {
        client.print("PMB BLELIST count=");
        client.print(bleScanItemCount);
        client.print(" profile=");
        client.println(bridgeBleProfile);
        for (int i = 0; i < bleScanItemCount; i++) client.println(bleScanItemLine(i));
        client.println(bleSummary());
        rememberResponse("PMB OK ble_list");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLE STATUS") || startsWithIgnoreCase(command, "BLE STATUS"))
    {
        rememberResponse("PMB OK ble_status");
        client.println(bleSummary());
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLESELECT") || startsWithIgnoreCase(command, "BLESELECT"))
    {
        if (nodeReconnectScanPending) cancelBleScanAsync("manual_select");
        nodeReconnectScanPending = false;
        nodeReconnect.cancel();
        String requested = "";
        int spaceIndex = command.indexOf(' ');
        if (spaceIndex > 0)
        {
            requested = command.substring(spaceIndex + 1);
            requested.trim();
            if (requested.startsWith("BLESELECT"))
            {
                requested = requested.substring(9);
                requested.trim();
            }
        }
        bool ok = selectBleTarget(requested);
        client.println(bleSummary());
        rememberResponse(ok ? "PMB OK ble_selected" : "PMB ERR ble_select_failed");
        client.println(ok ? "PMB OK ble_selected" : "PMB ERR ble_select_failed");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLECONNECT") || startsWithIgnoreCase(command, "BLECONNECT"))
    {
        if (nodeReconnectScanPending) cancelBleScanAsync("manual_connect");
        nodeReconnectScanPending = false;
        String requested = "AUTO";
        int spaceIndex = command.indexOf(' ');
        if (spaceIndex > 0)
        {
            requested = command.substring(spaceIndex + 1);
            requested.trim();
            if (requested.startsWith("BLECONNECT"))
            {
                requested = requested.substring(10);
                requested.trim();
            }
        }
        bool ok = connectBleTarget(requested);
        client.println(bleSummary());
        rememberResponse(ok ? "PMB OK ble_connected" : "PMB ERR ble_connect_failed");
        client.println(ok ? "PMB OK ble_connected" : "PMB ERR ble_connect_failed");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB BLEDISCONNECT") || startsWithIgnoreCase(command, "BLEDISCONNECT"))
    {
        if (nodeReconnectScanPending) cancelBleScanAsync("manual_disconnect");
        nodeReconnectScanPending = false;
        nodeReconnect.cancel();
        disconnectBle();
        rememberResponse("PMB OK ble_disconnected");
        client.println("PMB OK ble_disconnected");
        client.println(bleSummary());
        drawStatus();
        return;
    }

    if (startsWithIgnoreCase(command, "PMB SAVE"))
    {
        saveConfig();
        rememberResponse("PMB OK saved");
        client.println("PMB OK saved");
        return;
    }

    if (startsWithIgnoreCase(command, "PMB HELP") || startsWithIgnoreCase(command, "HELP"))
    {
        rememberResponse("PMB OK help");
        client.println("PMB commands: STATUS, PMB MODE WIFI_TCP|BT_TCP|WIFI_BLE|BT_BLE, PMB TARGET <ip> <port>, PMB WIFI <ssid> <pass>, PMB PROFILE AUTO|MESHTASTIC|MESHCORE, PMB RECONNECT, PMB BLESCAN START [seconds], PMB BLESCAN STATUS, PMB BLESCAN [seconds], PMB BLELIST, PMB BLEPIN <6digits>, PMB BLESELECT <idx|addr|MESHTASTIC|MESHCORE|LAST>, PMB BLECONNECT [AUTO|LAST|MESHTASTIC|MESHCORE|idx|addr], PMB BLEDISCONNECT, PMB BLE STATUS");
        return;
    }

    rememberResponse("PMB ERR unknown_command");
    client.println("PMB ERR unknown_command");
}

static void pollCommandServer()
{
    if (!commandClient || !commandClient.connected())
    {
        if (commandClient) commandClient.stop();
        commandClient = commandServer.available();
        if (commandClient && commandClient.connected())
        {
            commandClientOpenedAt = millis();
            commandClient.setTimeout(250);
        }
    }
    else if (!commandClient.available() && millis() - commandClientOpenedAt > 4000)
    {
        commandClient.stop();
        commandClientOpenedAt = 0;
        return;
    }

    if (commandClient && commandClient.connected() && commandClient.available())
    {
        String command = commandClient.readStringUntil('\n');
        handleCommand(command, commandClient);
        delay(5);
        commandClient.stop();
        commandClientOpenedAt = 0;
    }
}

static void setupWifi()
{
    IPAddress apIp(BRIDGE_AP_IP_1, BRIDGE_AP_IP_2, BRIDGE_AP_IP_3, BRIDGE_AP_IP_4);
    IPAddress gateway(BRIDGE_AP_IP_1, BRIDGE_AP_IP_2, BRIDGE_AP_IP_3, BRIDGE_AP_IP_4);
    IPAddress subnet(255, 255, 255, 0);

    if (!WiFi.mode(WIFI_AP_STA)) { b64Diag("wifi", "radio_start_failed"); return; }
    configureWifiCoexistence();
    WiFi.softAPConfig(apIp, gateway, subnet);
    WiFi.softAP(BRIDGE_AP_SSID, nullptr, 1, 0, 2);
    wifi_config_t apConfig;
    memset(&apConfig, 0, sizeof(apConfig));
    strncpy((char *)apConfig.ap.ssid, BRIDGE_AP_SSID, sizeof(apConfig.ap.ssid) - 1);
    strncpy((char *)apConfig.ap.password, BRIDGE_AP_PASSWORD, sizeof(apConfig.ap.password) - 1);
    apConfig.ap.ssid_len = strlen(BRIDGE_AP_SSID);
    apConfig.ap.channel = 1;
    apConfig.ap.authmode = WIFI_AUTH_WPA_PSK;
    apConfig.ap.ssid_hidden = 0;
    apConfig.ap.max_connection = 2;
    apConfig.ap.beacon_interval = 100;
    apConfig.ap.pairwise_cipher = WIFI_CIPHER_TYPE_TKIP;
    esp_err_t apErr = esp_wifi_set_config(WIFI_IF_AP, &apConfig);
    Serial.print("AP security ");
    Serial.print(apSecurityText());
    Serial.print(" set=");
    Serial.println(apErr == ESP_OK ? "OK" : "ERR");
    esp_wifi_set_protocol(WIFI_IF_AP, WIFI_PROTOCOL_11B | WIFI_PROTOCOL_11G | WIFI_PROTOCOL_11N);
    // Keep Wi-Fi modem sleep enabled whenever Bluetooth is part of the
    // selected route. Calling esp_wifi_set_ps(WIFI_PS_NONE) before the
    // Bluedroid controller starts can abort in coex_core_enable() on ESP-IDF
    // 4.4 (notably BT_TCP, where the BLE target is not active).
    configureWifiCoexistence();

    pdaDataServer.begin();
    commandServer.begin();
    pdaDataServer.setNoDelay(true);
    commandServer.setNoDelay(true);
}

// Only BT>Bridge>BLE needs neither side of the Wi-Fi radio. Keep the
// shared Bluetooth controller alive; SerialBT.end() would also tear down BLE.
static void applyWifiForMode()
{
    if (bridgeMode != BRIDGE_MODE_BT_BLE)
    {
        if (WiFi.getMode() == WIFI_MODE_NULL) setupWifi();
        configureWifiCoexistence();
        lastStaAttempt = millis() - 10000UL;
        return;
    }
    if (wifiSetupState == "running") esp_wifi_scan_stop();
    WiFi.scanDelete();
    wifiSetupState = "cancelled";
    wifiSetupCount = 0;
    wifiSetupPending = false;
    commandClient.stop();
    commandClientOpenedAt = 0;

    commandServer.end();
    pdaDataServer.end();
    apStationCount = 0;
    pdaWifiAssociated = false;
    // mode(OFF) stops/deinitializes Wi-Fi without erasing saved credentials.
    // Background STA retries and scan commands must not re-enable it.
    if (!WiFi.mode(WIFI_OFF)) b64Diag("wifi", "radio_stop_failed");
}

static void pollStaWifi()
{
    if (bridgeMode == BRIDGE_MODE_BT_BLE || WiFi.getMode() == WIFI_MODE_NULL) return;
    if (staSsid.length() == 0) return;
    if (WiFi.status() == WL_CONNECTED) return;
    if (millis() - lastStaAttempt < 10000) return;
    lastStaAttempt = millis();
    WiFi.begin(staSsid.c_str(), staPassword.c_str());
}

static void setupBluetooth()
{
#if BRIDGE_ENABLE_BT_SPP
    if (btSppStarted)
    {
        b64Diag("bt_spp", "already started");
        return;
    }
    configureWifiCoexistence(true);
    b64Diag("bt_spp", "BluetoothSerial.begin begin");
    Serial.flush();
    SerialBT.onAuthComplete(onBtAuthComplete);
    SerialBT.register_callback(onBtSppEvent);
    btSppStarted = SerialBT.begin(BRIDGE_BT_NAME);
    if (btSppStarted)
    {
        // The ESP32 BT controller crashes in its PHY modem-sleep path on this
        // BT+BLE bridge configuration. Keep the controller awake; call only
        // after BluetoothSerial.begin() has enabled the controller.
        const esp_err_t btSleepDisableResult = esp_bt_sleep_disable();
        b64Diag("bt_spp", String("controller sleep disabled result=") + String((int)btSleepDisableResult));
        // On Arduino-ESP32 2.0.17 setPin() checks Bluetooth readiness; calling it before begin()
        // waits on an uninitialized event group and asserts. After begin(), it applies immediately.
        const bool btPinConfigured = SerialBT.setPin(BRIDGE_BT_PIN);
        b64Diag("bt_spp", String("legacy fixed PIN configured=") + (btPinConfigured ? "1" : "0"));
        b64Diag("bt_spp", "explicit legacy PIN enabled; GAP PIN requests are instrumented");
    }
    SerialBT.setTimeout(2);
    b64Diag("bt_spp", String("BluetoothSerial.begin complete started=") + (btSppStarted ? "1" : "0"));
#else
    btSppStarted = false;
#endif
}

static void configureClassicAvailability()
{
#if BRIDGE_ENABLE_BT_SPP
    // BluetoothSerial::end() takes the shared Bluedroid host/controller down too.
    // Keep it running; only gate Classic discovery and the PDA's SPP connection.
    if (!btSppStarted) return;
    if (!modeUsesBtPda() && SerialBT.hasClient()) SerialBT.disconnect();
    esp_err_t result = esp_bt_gap_set_scan_mode(
        modeUsesBtPda() ? ESP_BT_CONNECTABLE : ESP_BT_NON_CONNECTABLE,
        modeUsesBtPda() ? ESP_BT_GENERAL_DISCOVERABLE : ESP_BT_NON_DISCOVERABLE);
    b64Diag("classic_route", String("enabled=") + (modeUsesBtPda() ? "1" : "0") +
            " result=" + String((int)result));
#endif
}

static void acceptPdaWifiClient()
{
    if (!modeUsesWifiPda()) return;

    if (!pdaWifiClient || !pdaWifiClient.connected())
    {
        resetPendingPdaFrame();
        tcpFrameState = 0;
        tcpFrameLength = 0;
        tcpFrameIndex = 0;
        if (pdaWifiClient) pdaWifiClient.stop();
        if (pdaWifiSessionActive && bleConnectedProfile == "MESHTASTIC") disconnectBle();
        if (pdaWifiSessionActive && modeUsesTcpTarget()) disconnectTarget();
        pdaWifiSessionActive = false;
        pdaWifiClient = pdaDataServer.available();
        if (pdaWifiClient)
        {
            resetAppHealth();
            pdaWifiSessionActive = true;
            pdaWifiClient.setNoDelay(true);
            pdaWifiClient.setTimeout(2);
        }
    }
}

static void serviceBtSessionBoundary()
{
#if BRIDGE_ENABLE_BT_SPP
    SppSession current = snapshotBtSession();
    if (current.generation == btObservedGeneration) return;
    bool hadClient = lastBtClientConnected;
    btObservedGeneration = current.generation;
    lastBtClientConnected = current.handle != 0;
    btRawTunnelActive = false;
    btCommandLine = "";
    if (modeUsesBtPda())
    {
        resetPendingPdaFrame();
        resetTcpTunnelPending();
        resetAppHealth();
        // CLOSE and OPEN can both happen during one GATT wait. Retire the old
        // session even when hasClient() is already true again. The ants remember.
        if (hadClient)
        {
            if (bleConnectedProfile == "MESHTASTIC") disconnectBle();
            if (modeUsesTcpTarget()) disconnectTarget();
        }
    }
    btSessionStream.bind(current);
    b64Diag("bt_spp_session", current.handle ? "new command session" : "closed");
#endif
}

static void updateConnectionFlags()
{
    serviceBtSessionBoundary();
    drainNimbleGapDiagnostics();
    uint8_t oldStationCount = apStationCount;
    bool oldWifiAssociated = pdaWifiAssociated;
    bool oldPda = pdaConnected;
    bool oldMesh = meshConnected;

    // The SoftAP station query allocates internally. Poll only when Wi-Fi is
    // the selected PDA transport, and avoid doing it on every tight loop pass.
    if (modeUsesWifiPda())
    {
        if (millis() - lastApStationPoll >= 1000)
        {
            lastApStationPoll = millis();
            apStationCount = WiFi.softAPgetStationNum();
        }
        pdaWifiAssociated = apStationCount > 0;
    }
    else
    {
        apStationCount = 0;
        pdaWifiAssociated = false;
    }

    if (modeUsesWifiPda()) pdaConnected = pdaWifiClient && pdaWifiClient.connected();
#if BRIDGE_ENABLE_BT_SPP
    else if (modeUsesBtPda()) pdaConnected = btSppStarted && SerialBT.hasClient();
#else
    else if (modeUsesBtPda()) pdaConnected = false;
#endif
    else pdaConnected = false;

    meshConnected = meshTcpClient && meshTcpClient.connected();
    bleReady = modeUsesBleTarget() && bleConnected && bleGattReady &&
               (bleConnectedProfile != "MESHCORE" || meshCoreProbeOk);

    if (oldPda != pdaConnected ||
        oldMesh != meshConnected ||
        oldWifiAssociated != pdaWifiAssociated ||
        oldStationCount != apStationCount)
    {
        drawStatus();
    }
    if (oldPda != pdaConnected)
        b64Diag("pda_link", pdaConnected ? "connected" : "disconnected");
    if (oldWifiAssociated != pdaWifiAssociated || oldStationCount != apStationCount)
        b64Diag("wifi_ap", String("clients=") + String(apStationCount));
    if (oldMesh != meshConnected)
        b64Diag("tcp_target", meshConnected ? "connected" : "disconnected");

#if BRIDGE_ENABLE_BT_SPP
    if (btAuthDiagPending)
    {
        btAuthDiagPending = false;
        b64Diag("bt_auth", btLastAuthSucceeded ? "authentication success" : "authentication failed");
    }
    if (btSppOpenDiagPending)
    {
        btSppOpenDiagPending = false;
        b64Diag("bt_spp_open", String("incoming status=") + String((int)btSppOpenStatus));
    }
    if (btSppCloseDiagPending)
    {
        btSppCloseDiagPending = false;
        b64Diag("bt_spp_close", String("status=") + String((int)btSppCloseStatus));
    }
    if (bleAuthDiagPending)
    {
        bleAuthDiagPending = false;
        Serial.printf("%s BLE security event success=%u auth_mode=0x%02x mitm=%u bond=%u reason=0x%02x\n",
                      bleConnectedProfile == "MESHTASTIC" ? "Meshtastic" : "MeshCore", bleSecurityOk ? 1 : 0, bleSecurityAuthMode,
                      bleSecurityAuthenticated ? 1 : 0, bleSecurityBonded ? 1 : 0, bleSecurityFailReason);
        b64Diag("ble_security", bleSecurityOk ? "authentication success" : "authentication failed");
    }
#endif
    if (bleDisconnectDiagPending)
    {
        bleDisconnectDiagPending = false;
        // A delayed flag from the preceding connection cannot invalidate a
        // new live connection. A new disconnect makes isConnected() false.
        if (bleClient && bleClient->isConnected()) return;
        bool lostLiveConnection = bleConnected;
        if (lostLiveConnection && bleConnectedProfile == "MESHCORE")
        {
            ++nodeLinkEpoch;
            nodeReconnect.lost(millis());
            nodeStatusLast = 255;
            nodePdaHandshakeRequired = true;
        }
        if (bleConnectedProfile == "MESHTASTIC")
        {
            closePdaClients();
#if BRIDGE_ENABLE_BT_SPP
            btRawTunnelActive = false;
            if (btSppStarted && SerialBT.hasClient()) SerialBT.disconnect();
#endif
            resetMeshtasticSession();
        }
        bleConnected = false;
        bleGattReady = false;
        bleReady = false;
        meshCoreProbeOk = false;
        // Failed connect cleanup already preserved its precise error. Do not
        // replace it with the generic disconnect caused by that cleanup.
        if (lostLiveConnection)
        {
            meshCoreProbeStatus = "disconnected";
            bleLastError = "ble_disconnected";
        }
        bleConnectedName = "";
        bleConnectedProfile = "";
        bleConnectedAddress = "";
        tcpFrameState = 0;
        tcpFrameLength = 0;
        tcpFrameIndex = 0;
        resetBleRxQueue(reconnectProfile == "MESHCORE" && hasPdaDataOutput());
        b64Diag("ble_link", "disconnect");
    }
}

static void pollBtCommands()
{
#if BRIDGE_ENABLE_BT_SPP
    serviceBtSessionBoundary();
    if (!modeUsesBtPda() || !btSppStarted || !btSessionStream.isCurrent() || btRawTunnelActive) return;
    while (btSessionStream.available() > 0)
    {
        int value = btSessionStream.read();
        if (value < 0) return;
        char c = (char)value;
        bytesBtControlRx++;
        if (c == '\r') continue;
        if (c == '\n')
        {
            btCommandLine.trim();
            if (btCommandLine.length() > 0)
            {
                String command = btCommandLine;
                btCommandLine = "";
                bool secretCommand = startsWithIgnoreCase(command, "PMB WIFI ") || startsWithIgnoreCase(command, "PMB WIFISET_HEX ") || startsWithIgnoreCase(command, "PMB BLEPIN");
                b64Diag("bt_command", secretCommand ? "PMB credentials [redacted]" : compactForStatus(command, 56));
                handleCommand(command, btSessionStream);
                btSessionStream.flush();
                if (!btSessionStream.isCurrent()) return;
                if (btRawTunnelActive) return;
            }
            continue;
        }
        if (btCommandLine.length() < 256) btCommandLine += c;
        else
        {
            btCommandLine = "";
            btSessionStream.println("PMB ERR serial_line_too_long");
            b64Diag("bt_command", "line too long; discarded");
        }
    }
#endif
}

static void pollSerialCommands()
{
    while (Serial.available() > 0)
    {
        char c = (char)Serial.read();
        if (c == '\r') continue;
        if (c == '\n')
        {
            serialCommandLine.trim();
            if (serialCommandLine.length() > 0)
            {
                handleCommand(serialCommandLine, Serial);
                serialCommandLine = "";
            }
            continue;
        }

        if (serialCommandLine.length() < 256)
        {
            serialCommandLine += c;
        }
        else
        {
            serialCommandLine = "";
            Serial.println("PMB ERR serial_line_too_long");
        }
    }
}

static void ensureTargetTcp()
{
    if (!modeUsesTcpTarget()) return;
    if (tcpTargetSessionActive && !meshTcpClient.connected())
    {
        closePdaClients();
#if BRIDGE_ENABLE_BT_SPP
        btRawTunnelActive = false;
        if (btSppStarted && SerialBT.hasClient()) SerialBT.disconnect();
#endif
        disconnectTarget();
    }
    if (meshTcpClient && meshTcpClient.connected()) return;
    if (millis() - lastTargetAttempt < BRIDGE_TCP_RETRY_INTERVAL_MS) return;

    lastTargetAttempt = millis();
    if (meshTcpClient) meshTcpClient.stop();
    meshConnected = false;

    Serial.print("Connecting target ");
    Serial.print(targetIp);
    Serial.print(":");
    Serial.println(targetPort);

    if (meshTcpClient.connect(targetIp.c_str(), targetPort, BRIDGE_TCP_CONNECT_TIMEOUT_MS))
    {
        meshTcpClient.setNoDelay(true);
        meshTcpClient.setTimeout(2);
        tcpTargetSessionActive = true;
        meshConnected = true;
        Serial.println("Target connected");
        drawStatus();
    }
    else
    {
        meshConnected = false;
        Serial.println("Target connect failed");
    }
}

static void resetTcpTunnelPending()
{
    tcpToNodePending.length = tcpToNodePending.offset = 0;
    tcpToPdaPending.length = tcpToPdaPending.offset = 0;
    tcpTunnelFailed = false;
}

static size_t copyStream(Stream &src, Print &dst, TcpTunnelPending &pending, int socketFd = -1)
{
    if (pending.length == 0 && src.available() > 0)
    {
        int want = src.available();
        if (want > (int)sizeof(pending.data)) want = sizeof(pending.data);
        int got = src.readBytes(pending.data, want);
        if (got <= 0) return 0;
        pending.length = got;
        pending.offset = 0;
        pending.progressAt = millis();
    }
    if (!pending.length) return 0;
    size_t sent = 0;
    if (socketFd >= 0)
    {
        int written = send(socketFd, pending.data + pending.offset,
                           pending.length - pending.offset, MSG_DONTWAIT);
        if (written > 0) sent = (size_t)written;
        else if (written == 0 || (errno != EAGAIN && errno != EWOULDBLOCK &&
                 errno != EINTR && errno != ENOBUFS && errno != ENOMEM))
        { tcpTunnelFailed = true; return 0; }
    }
    else sent = dst.write(pending.data + pending.offset, pending.length - pending.offset);
    if (sent > pending.length - pending.offset) { tcpTunnelFailed = true; return 0; }
    pending.offset += sent;
    if (sent) pending.progressAt = millis();
    if (pending.offset == pending.length) pending.length = pending.offset = 0;
    else if (millis() - pending.progressAt >= PDA_FRAME_WRITE_TIMEOUT_MS) tcpTunnelFailed = true;
    return sent;
}

static void finishTcpTunnelPass()
{
    if (!tcpTunnelFailed) return;
    forwardErrorAt = millis();
    Serial.println("TCP tunnel write timeout/error; retiring data session");
    closePdaClients();
    disconnectTarget();
#if BRIDGE_ENABLE_BT_SPP
    btRawTunnelActive = false;
    if (btSppStarted && SerialBT.hasClient()) SerialBT.disconnect();
#endif
}

static void tunnelWifiToTcp()
{
    if (!(pdaWifiClient && pdaWifiClient.connected())) return;
    if (!(meshTcpClient && meshTcpClient.connected())) return;

    size_t a = copyStream(pdaWifiClient, meshTcpClient, tcpToNodePending, meshTcpClient.fd());
    size_t b = copyStream(meshTcpClient, pdaWifiClient, tcpToPdaPending, pdaWifiClient.fd());
    if (a > 0 || b > 0)
    {
        bytesPdaToMesh += (uint32_t)a;
        bytesMeshToPda += (uint32_t)b;
        if (a) lastPdaRxAt = millis(); if (b) lastPdaTxAt = millis();
        if (lastPdaRxAt && lastPdaTxAt) appHealth.app = appHealth.nodeVerified = true;
    }
    finishTcpTunnelPass();
}

static void tunnelBtToTcp()
{
#if BRIDGE_ENABLE_BT_SPP
    if (!btSppStarted || !btSessionStream.isCurrent() || !btRawTunnelActive) return;
    if (!(meshTcpClient && meshTcpClient.connected())) return;

    size_t a = copyStream(btSessionStream, meshTcpClient, tcpToNodePending, meshTcpClient.fd());
    size_t b = copyStream(meshTcpClient, btSessionStream, tcpToPdaPending);
    if (a > 0 || b > 0)
    {
        bytesPdaToMesh += (uint32_t)a;
        bytesMeshToPda += (uint32_t)b;
        if (a) lastPdaRxAt = millis(); if (b) lastPdaTxAt = millis();
        if (lastPdaRxAt && lastPdaTxAt) appHealth.app = appHealth.nodeVerified = true;
    }
    finishTcpTunnelPass();
#endif
}

static bool hasPdaDataOutput()
{
    if (modeUsesWifiPda() && pdaWifiClient && pdaWifiClient.connected()) return true;
#if BRIDGE_ENABLE_BT_SPP
    if (modeUsesBtPda() && btSppStarted && btSessionStream.isCurrent() && btRawTunnelActive) return true;
#endif
    return false;
}

static void resetAppHealth()
{
    appHealth.reset(); healthFramePending = false; healthFrameAt = 0;
    lastPdaRxAt = lastPdaTxAt = 0;
    tcpFrameState = 0; tcpFrameLength = tcpFrameIndex = 0;
    pdaDataProfile = bridgeBleProfile == "AUTO" ? bleSelectedProfile : bridgeBleProfile;
    if (bleConnectedProfile.length()) pdaDataProfile = bleConnectedProfile;
}

static String healthPdaText(uint8_t code) { return code == 2 ? "OK" : code == 1 ? "WAIT" : "OFF"; }
static String healthLinkText(uint8_t code) { return code == 1 ? "READY" : code == 2 ? "ERROR" : "WAIT"; }
static String healthNodeText(uint8_t code)
{
    static const char *labels[] = {"NO NODE","SCANNING","BLE FOUND","CONNECTING","WAIT NODE","NOT FOUND","BLE OK","ERROR"};
    if (modeUsesTcpTarget()) return code == HN_READY ? "TCP OK" : code == HN_ERROR ? "ERROR" : "TCP WAIT";
    return labels[code <= HN_ERROR ? code : HN_ERROR];
}

static void deriveBridgeHealth(uint8_t &pda, uint8_t &link, uint8_t &node)
{
    uint32_t now = millis();
    bool transport = modeUsesWifiPda() ? (pdaWifiClient && pdaWifiClient.connected()) :
#if BRIDGE_ENABLE_BT_SPP
        (btSppStarted && SerialBT.hasClient());
#else
        false;
#endif
    bool output = hasPdaDataOutput();
    pda = healthPda(transport, modeUsesWifiPda() && apStationCount > 0,
                    output && appHealth.app, appHealth.leased, uint32_t(now-appHealth.pingAt));
    bool ready = modeUsesTcpTarget() ? meshTcpClient.connected() : (bleReady && !nodeConnecting);
    bool error = forwardErrorAt && uint32_t(now-forwardErrorAt) < 5000U;
    bool nodeError = nodeConnectErrorAt && uint32_t(now-nodeConnectErrorAt) < 5000U;
    bool foundNow = healthScanFound;
    String sought = nodeReconnect.wanted ? reconnectAddress : bleSelectedAddress;
    if (healthScanKnown && sought.length())
    {
        foundNow = false;
        for (int i=0;i<bleScanItemCount;++i)
            if (bleScanItems[i].address.equalsIgnoreCase(sought) && profileAllowed(bleScanItems[i].profile)) foundNow=true;
    }
    node = modeUsesTcpTarget() ? (ready ? HN_READY : error ? HN_ERROR : HN_WAIT) :
        healthNode(ready, nodeConnecting || (bleConnected && !bleReady), bleScanAsyncRunning,
                   healthScanKnown, foundNow, uint32_t(now-healthScanAt), nodeReconnect.wanted, nodeError);
    link = healthLink(pda, appHealth.nodeVerified, ready, error);
}

static bool consumeAppHealth(const uint8_t *data, size_t length, bool meshtastic)
{
    if (meshtastic)
    {
        if (length < 8 || data[0] != 0xFA || data[1] != 0x7F) goto legacy;
        if (data[2] != length-3) return true;
        // Local protobuf field 2047 is never forwarded to the radio.
        data += 3; length -= 3;
    }
    if (length >= 5 && (data[0]==0xF1 || data[0]==0xF0) && data[1]=='P' && data[2]=='M' && data[3]=='B')
    {
        if (data[0]==0xF1 && length==14 && data[4]==2 && data[5]<=1)
        {
            uint32_t token = uint32_t(data[6]) | uint32_t(data[7])<<8 | uint32_t(data[8])<<16 | uint32_t(data[9])<<24;
            uint32_t epoch = uint32_t(data[10]) | uint32_t(data[11])<<8 | uint32_t(data[12])<<16 | uint32_t(data[13])<<24;
            if (appHealth.ping(token, data[5]==1 && epoch==nodeLinkEpoch && !nodePdaHandshakeRequired, millis())) { healthFrameAt=0; forceLcdRedraw=true; }
        }
        return true; // malformed or stale local frames must also stay local
    }
legacy:
    // Older clients may prove application activity by a protocol startup frame.
    // Once a leased client is seen, ordinary traffic cannot refresh its lease.
    if (!appHealth.leased && ((!meshtastic && length>=9 && data[0]==0x01) ||
        (meshtastic && length>=2 && length<=6 && data[0]==0x18))) appHealth.app=true;
    return false;
}

static void serviceBridgeHealth()
{
    bool output = hasPdaDataOutput();
    if (!output && lastHealthDataOutput) resetAppHealth();
    lastHealthDataOutput=output;
    if (!modeUsesBleTarget() || !output || (pdaDataProfile!="MESHCORE" && pdaDataProfile!="MESHTASTIC")) return;
    uint32_t now=millis();
    if (healthFrameAt && uint32_t(now-healthFrameAt)<2000U) return;
    uint8_t pda,link,node;deriveBridgeHealth(pda,link,node);
    uint8_t header[] = {0xF0,'P','M','B',2,pda,link,node};memcpy(healthFrame,header,8);
    for(int i=0;i<4;++i){healthFrame[8+i]=uint8_t(appHealth.token>>(8*i));healthFrame[12+i]=uint8_t(nodeLinkEpoch>>(8*i));}
    uint32_t rxAge = lastPdaTxAt ? uint32_t(now-lastPdaTxAt) : 0xffffffffU;
    for(int i=0;i<4;++i){healthFrame[16+i]=uint8_t(bytesPdaToMesh>>(8*i));healthFrame[20+i]=uint8_t(bytesMeshToPda>>(8*i));healthFrame[24+i]=uint8_t(rxAge>>(8*i));}
    healthFramePending=true;healthFrameAt=now;
    processBleToPda();
}

static void resetMeshtasticSession()
{
    portENTER_CRITICAL(&meshtasticMux);
    meshtasticOperation = MT_IDLE;
    meshtasticOperationComplete = false;
    meshtasticOperationStatus = -1;
    meshtasticNotifySequence = 0;
    meshtasticRxHead = meshtasticRxTail = meshtasticRxCount = 0;
    portEXIT_CRITICAL(&meshtasticMux);
    meshtasticReadSequence = 0;
    meshtasticDrainNeeded = true;
    meshtasticPollAt = 0;
    meshtasticWriteLength = 0;
}

#if BRIDGE_ENABLE_BT_SPP
static void onMeshtasticGattEvent(esp_gattc_cb_event_t event, esp_gatt_if_t gattcIf,
                                  esp_ble_gattc_cb_param_t *param)
{
    if (gattcIf != bleClient->getGattcIf()) return;
    portENTER_CRITICAL(&meshtasticMux);
    if (event == ESP_GATTC_READ_CHAR_EVT && meshtasticOperation == MT_READ &&
        bleFromRadio && param->read.conn_id == bleClient->getConnId() &&
        param->read.handle == bleFromRadio->getHandle())
    {
        meshtasticOperationStatus = (int)param->read.status;
        uint16_t length = param->read.value_len;
        if (length > MESHTASTIC_PACKET_MAX) meshtasticOperationStatus = ESP_GATT_INVALID_ATTR_LEN;
        MeshtasticRxPacket &slot = meshtasticRxQueue[meshtasticRxTail];
        slot.length = meshtasticOperationStatus == ESP_GATT_OK ? length : 0;
        if (slot.length) memcpy(slot.data, param->read.value, slot.length);
        meshtasticOperationComplete = true;
    }
    else if (event == ESP_GATTC_WRITE_CHAR_EVT && meshtasticOperation == MT_WRITE &&
        bleToRadio && param->write.conn_id == bleClient->getConnId() &&
        param->write.handle == bleToRadio->getHandle())
    {
        meshtasticOperationStatus = (int)param->write.status;
        meshtasticOperationComplete = true;
    }
    portEXIT_CRITICAL(&meshtasticMux);
}
#endif

static void failMeshtasticSession(const char *reason)
{
    forwardErrorAt = millis();
    Serial.printf("[MESHTASTIC] session failed op=%d status=%d reason=%s; no automatic write retry\n",
                  (int)meshtasticOperation, meshtasticOperationStatus, reason);
    // A timeout leaves us unsure whether the command arrived. Close the stream
    // so the PDA sees EOF/disconnect; quietly retrying could send it twice.
    closePdaClients();
#if BRIDGE_ENABLE_BT_SPP
    btRawTunnelActive = false;
    if (btSppStarted && SerialBT.hasClient()) SerialBT.disconnect();
#endif
    disconnectBle();
    bleLastError = String("meshtastic_") + reason;
}

static void serviceMeshtasticGatt()
{
    if (bleConnectedProfile != "MESHTASTIC" || !bleConnected || !bleGattReady) return;
    if (meshtasticOperation != MT_IDLE)
    {
        if (!meshtasticOperationComplete)
        {
            if (meshtasticGattExpired(meshtasticOperation == MT_READ, meshtasticOperationAt, millis()))
                failMeshtasticSession("gatt_timeout");
            return;
        }
        if (meshtasticOperationStatus != 0) { failMeshtasticSession("gatt_failed"); return; }
        if (meshtasticOperation == MT_READ)
        {
            uint16_t length = meshtasticRxQueue[meshtasticRxTail].length;
            if (length)
            {
                meshtasticRxTail = (meshtasticRxTail + 1) % MESHTASTIC_RX_CAPACITY;
                ++meshtasticRxCount;
                meshtasticReadBytes += length;
                meshtasticDrainNeeded = true;
                Serial.printf("[MESHTASTIC] read len=%u queue=%u mtu=%u\n", length, meshtasticRxCount,
                              (unsigned int)bleClient->getMTU());
            }
            else
            {
                // An empty read is normal. A notification arriving during
                // that read still schedules another drain pass.
                meshtasticDrainNeeded = meshtasticNotifySequence != meshtasticReadSequence;
                meshtasticPollAt = millis();
            }
        }
        else
        {
            bytesBleTx += meshtasticWriteLength;
            bytesPdaToMesh += meshtasticWriteLength;
            lastPdaRxAt = millis();
            meshtasticDrainNeeded = true;
            Serial.printf("[MESHTASTIC] write confirmed len=%u\n", meshtasticWriteLength);
        }
        meshtasticOperation = MT_IDLE;
        meshtasticOperationComplete = false;
        // Give transports and buttons a turn after each completion.
        // On the next pass, an incoming command can go ahead of another read.
        return;
    }
    if (!hasPdaDataOutput() || !meshtasticRxQueue || meshtasticRxCount >= MESHTASTIC_RX_CAPACITY) return;
    if (!meshtasticDrainNeeded && meshtasticNotifySequence == meshtasticReadSequence &&
        millis() - meshtasticPollAt < 5000) return;
    meshtasticReadSequence = meshtasticNotifySequence;
    meshtasticRxQueue[meshtasticRxTail].length = 0;
    meshtasticOperationComplete = false;
    meshtasticOperationStatus = -1;
    meshtasticOperationAt = millis();
    meshtasticOperation = MT_READ;
#if BRIDGE_ENABLE_BT_SPP
    // IDF 4.4 assembles Read/Read Blob and long Write/Prepare/Execute in its
    // GATT client. One operation transfers one complete protobuf (<=512).
    esp_err_t rc = esp_ble_gattc_read_char(bleClient->getGattcIf(), bleClient->getConnId(),
                                         bleFromRadio->getHandle(), ESP_GATT_AUTH_REQ_NONE);
    if (rc != ESP_OK) { meshtasticOperationStatus = (int)rc; meshtasticOperationComplete = true; }
#else
    // Legacy NimBLE builds also read from loop(), never from onBleNotify().
    std::string value = bleFromRadio->readValue();
    meshtasticOperationStatus = bleClient->isConnected() && value.size() <= MESHTASTIC_PACKET_MAX ? 0 : -1;
    if (!meshtasticOperationStatus)
    {
        meshtasticRxQueue[meshtasticRxTail].length = value.size();
        if (value.size()) memcpy(meshtasticRxQueue[meshtasticRxTail].data, value.data(), value.size());
    }
    meshtasticOperationComplete = true;
#endif
}

static bool dequeueMeshtasticRx(uint8_t *data, size_t *length)
{
    if (!meshtasticRxCount) return false;
    MeshtasticRxPacket &slot = meshtasticRxQueue[meshtasticRxHead];
    *length = slot.length;
    memcpy(data, slot.data, slot.length);
    meshtasticRxHead = (meshtasticRxHead + 1) % MESHTASTIC_RX_CAPACITY;
    --meshtasticRxCount;
    return true;
}

static size_t writePdaFrameChunk(const uint8_t *data, size_t length, bool &fatal, int &writeError)
{
    fatal = false;
    writeError = 0;
    if (modeUsesWifiPda())
    {
        int socketFd = pdaWifiClient.fd();
        if (socketFd < 0)
        {
            fatal = true;
            writeError = EBADF;
            return 0;
        }
        // WiFiClient::write can spend seconds retrying select/send internally.
        // Try one nonblocking send so BLE and control commands keep moving
        // while the PDA catches its breath.
        int written = send(socketFd, data, length, MSG_DONTWAIT);
        if (written > 0) return (size_t)written;
        if (written == 0)
        {
            fatal = true;
            return 0;
        }
        writeError = errno;
        fatal = writeError != EAGAIN && writeError != EWOULDBLOCK &&
                writeError != EINTR && writeError != ENOBUFS && writeError != ENOMEM;
        return 0;
    }
#if BRIDGE_ENABLE_BT_SPP
    if (modeUsesBtPda() && btSppStarted && btSessionStream.isCurrent() && btRawTunnelActive)
        return btSessionStream.write(data, length);
#endif
    fatal = true;
    return 0;
}

static void printPdaWriteStall(unsigned long now)
{
    if (now - blePdaLastProgressAt < 1000UL || now - blePdaStallDiagAt < 1000UL) return;
    blePdaStallDiagAt = now;
    int writable = -1;
    int readable = -1;
    int socketFd = modeUsesWifiPda() ? pdaWifiClient.fd() : -1;
    if (socketFd >= 0 && socketFd < FD_SETSIZE)
    {
        fd_set reads, writes;
        FD_ZERO(&reads);
        FD_ZERO(&writes);
        FD_SET(socketFd, &reads);
        FD_SET(socketFd, &writes);
        timeval immediate = {0, 0};
        int result = select(socketFd + 1, &reads, &writes, nullptr, &immediate);
        if (result >= 0)
        {
            readable = FD_ISSET(socketFd, &reads) ? 1 : 0;
            writable = FD_ISSET(socketFd, &writes) ? 1 : 0;
        }
    }
    // Rate-limited, main-loop only. Keep errno from the actual failed send:
    // the old timeout log always printed zero and hid the congestion reason.
    Serial.printf("[PDA-TCP] stalled_ms=%lu errno=%d accepted=%u total=%u write_ready=%d read_ready=%d ap_clients=%u ble=%u queue=%u\n",
                  now - blePdaLastProgressAt, blePdaLastWriteError,
                  (unsigned int)blePdaFrameOffset, (unsigned int)blePdaFrameLength,
                  writable, readable, apStationCount, bleConnected ? 1U : 0U,
                  (unsigned int)snapshotBleRxQueue().count);
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    Serial.printf("[PDA-TCP] internal_free=%u internal_largest=%u internal_min=%u\n",
                  (unsigned int)heap_caps_get_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_largest_free_block(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT),
                  (unsigned int)heap_caps_get_minimum_free_size(MALLOC_CAP_INTERNAL | MALLOC_CAP_8BIT));
#endif
}

static void failPdaFrameWrite(const char *reason, int writeError)
{
    forwardErrorAt = millis();
    pdaWriteFailures++;
    Serial.printf("PDA frame write failed reason=%s errno=%d accepted=%u total=%u\n",
                  reason, writeError, (unsigned int)blePdaFrameOffset,
                  (unsigned int)blePdaFrameLength);
    // End a damaged stream before the PDA mistakes the next packet for the
    // missing tail of this one. Do not replay it on a fresh connection.
    if (modeUsesWifiPda()) closePdaClients();
#if BRIDGE_ENABLE_BT_SPP
    if (modeUsesBtPda())
    {
        btRawTunnelActive = false;
        SerialBT.disconnect();
    }
#endif
    resetBleRxQueue();
    bleLastError = "pda_data_write_failed";
}

static void processBleToPda()
{
    if (!hasPdaDataOutput())
    {
        resetPendingPdaFrame();
        return;
    }

    // Bound work per pass; packet boundaries and partial offsets persist.
    for (unsigned int completed = 0; completed < 4; completed++)
    {
        if (blePdaFrameLength == 0)
        {
            uint8_t data[MESHTASTIC_PACKET_MAX];
            size_t length = 0;
            bool localResponse = false;
            bool meshtastic = pdaDataProfile == "MESHTASTIC";
            bool localHealth = healthFramePending;
            if (localHealth)
            {
                if (meshtastic) { data[0]=0xFA; data[1]=0x7F; data[2]=28; memcpy(data+3,healthFrame,28); length=31; }
                else { memcpy(data,healthFrame,28); length=28; }
                healthFramePending = false; localResponse = true;
            }
            else if (meshtastic)
            { if (!dequeueMeshtasticRx(data, &length)) return; }
            else if (!dequeueBleRx(data, &length, &localResponse)) return;
            blePdaIsHealth = localHealth || (length>=5 && data[0]==0xF0 && data[1]=='P' && data[2]=='M' && data[3]=='B');
            if(!blePdaIsHealth && !appHealth.leased && appHealth.app)appHealth.nodeVerified=true;
            unsigned long traceAt = millis();
            if (traceAt - lastBleRxTraceAt >= 250UL)
            {
                lastBleRxTraceAt = traceAt;
                Serial.printf("[%s] len=%u first=%02x queue=%u\n", localResponse ? "BRIDGE-LOCAL" : "BLE-RX", (unsigned int)length,
                              (unsigned int)data[0], (unsigned int)snapshotBleRxQueue().count);
            }
            size_t headerLength;
            if (meshtastic)
            {
                headerLength = 4;
                blePdaFrame[0] = MESHTASTIC_STREAM_MAGIC_0;
                blePdaFrame[1] = MESHTASTIC_STREAM_MAGIC_1;
                blePdaFrame[2] = (uint8_t)(length >> 8);
                blePdaFrame[3] = (uint8_t)(length & 0xFF);
            }
            else
            {
                headerLength = 3;
                blePdaFrame[0] = '>';
                blePdaFrame[1] = (uint8_t)(length & 0xFF);
                blePdaFrame[2] = (uint8_t)(length >> 8);
            }
            memcpy(blePdaFrame + headerLength, data, length);
            blePdaFrameLength = headerLength + length;
            blePdaFrameOffset = 0;
            blePdaLastProgressAt = millis();
            blePdaRetryAt = 0;
            blePdaStallDiagAt = 0;
            blePdaLastWriteError = 0;
        }

        unsigned long now = millis();
        printPdaWriteStall(now);
        if (now - blePdaLastProgressAt >= PDA_FRAME_WRITE_TIMEOUT_MS)
        {
            failPdaFrameWrite("timeout", blePdaLastWriteError);
            return;
        }
        if (blePdaRetryAt != 0 && (long)(now - blePdaRetryAt) < 0) return;

        bool fatal;
        int writeError;
        size_t remaining = blePdaFrameLength - blePdaFrameOffset;
        size_t written = writePdaFrameChunk(blePdaFrame + blePdaFrameOffset, remaining, fatal, writeError);
        if (fatal)
        {
            failPdaFrameWrite("transport", writeError);
            return;
        }
        if (written == 0)
        {
            blePdaLastWriteError = writeError;
            pdaWriteRetries++;
            blePdaRetryAt = millis() + 10;
            return;
        }

        blePdaFrameOffset += written;
        if(!blePdaIsHealth) {bytesMeshToPda += (uint32_t)written;lastPdaTxAt = millis();}
        blePdaLastProgressAt = millis();
        blePdaRetryAt = 0;
        if (blePdaFrameOffset < blePdaFrameLength)
        {
            pdaPartialWrites++;
            return;
        }
        pdaForwardedFrames++;
        blePdaFrameLength = 0;
        blePdaFrameOffset = 0;
    }
}

static void resetMeshtasticTcpParser()
{
    tcpFrameState = 0;
    tcpFrameLength = 0;
    tcpFrameIndex = 0;
}

static void resetMeshCoreTcpParser()
{
    tcpFrameState = 0;
    tcpFrameLength = 0;
    tcpFrameIndex = 0;
}

static void sendMeshtasticPayloadToBle(const uint8_t *data, size_t length)
{
    if (!bleToRadio || !bleConnected || !bleGattReady) return;
    if (length == 0) return;
    if (length > MESHTASTIC_PACKET_MAX)
    {
        bleLastError = "meshtastic_payload_too_large";
        Serial.print("BLE TX drop large meshtastic payload len=");
        Serial.println(length);
        return;
    }

    meshtasticWriteLength = length;
    meshtasticOperationComplete = false;
    meshtasticOperationStatus = -1;
    meshtasticOperationAt = millis();
    meshtasticOperation = MT_WRITE;
#if BRIDGE_ENABLE_BT_SPP
    esp_err_t rc = esp_ble_gattc_write_char(bleClient->getGattcIf(), bleClient->getConnId(),
        bleToRadio->getHandle(), length, const_cast<uint8_t *>(data),
        ESP_GATT_WRITE_TYPE_RSP, ESP_GATT_AUTH_REQ_NONE);
    if (rc != ESP_OK) { meshtasticOperationStatus = (int)rc; meshtasticOperationComplete = true; }
#else
    meshtasticOperationStatus = bleToRadio->writeValue(data, length, true) ? 0 : -1;
    meshtasticOperationComplete = true;
#endif
}

static void processPdaMeshtasticToBle(Stream &input)
{
    if (meshtasticOperation != MT_IDLE) return;
    // Let ATT keep this TX buffer until it finishes. Leave later bytes in
    // SPP/TCP so the sender slows down without us growing another queue.
    unsigned int budget = MESHTASTIC_PACKET_MAX + 4;
    while (budget-- && input.available() > 0)
    {
        uint8_t b = (uint8_t)input.read();
        switch (tcpFrameState)
        {
        case 0:
            tcpFrameState = (b == MESHTASTIC_STREAM_MAGIC_0) ? 1 : 0;
            break;
        case 1:
            tcpFrameState = (b == MESHTASTIC_STREAM_MAGIC_1) ? 2 : (b == MESHTASTIC_STREAM_MAGIC_0 ? 1 : 0);
            break;
        case 2:
            tcpFrameLength = ((uint16_t)b) << 8;
            tcpFrameState = 3;
            break;
        case 3:
            tcpFrameLength |= b;
            tcpFrameIndex = 0;
            if (tcpFrameLength == 0 || tcpFrameLength > sizeof(tcpFrameBuffer))
            {
                resetMeshtasticTcpParser();
                failMeshtasticSession("bad_frame_len");
                return;
            }
            else
            {
                tcpFrameState = 4;
            }
            break;
        case 4:
            tcpFrameBuffer[tcpFrameIndex++] = b;
            if (tcpFrameIndex >= tcpFrameLength)
            {
                if (!consumeAppHealth(tcpFrameBuffer, tcpFrameLength, true) && bleConnected && bleGattReady)
                    sendMeshtasticPayloadToBle(tcpFrameBuffer, tcpFrameLength);
                resetMeshtasticTcpParser();
                return;
            }
            break;
        default:
            resetMeshtasticTcpParser();
            break;
        }
    }
}

static void processPdaMeshCoreToBle(Stream &input)
{
    while (input.available() > 0)
    {
        uint8_t b = (uint8_t)input.read();
        switch (tcpFrameState)
        {
        case 0:
            tcpFrameState = (b == '<') ? 1 : 0;
            break;
        case 1:
            tcpFrameLength = b;
            tcpFrameState = 2;
            break;
        case 2:
            tcpFrameLength |= ((uint16_t)b) << 8;
            tcpFrameIndex = 0;
            if (tcpFrameLength == 0 || tcpFrameLength > sizeof(tcpFrameBuffer) || tcpFrameLength > MESHCORE_MAX_FRAME_SIZE)
            {
                bleLastError = "bad_meshcore_frame_len";
                resetMeshCoreTcpParser();
            }
            else
            {
                tcpFrameState = 3;
            }
            break;
        case 3:
            tcpFrameBuffer[tcpFrameIndex++] = b;
            if (tcpFrameIndex >= tcpFrameLength)
            {
                if (consumeAppHealth(tcpFrameBuffer, tcpFrameLength, false)) { resetMeshCoreTcpParser(); break; }
                if (!bleNusRx || !bleConnected || !bleGattReady || !meshCoreProbeOk) { resetMeshCoreTcpParser(); break; }
                if (nodePdaHandshakeRequired && tcpFrameBuffer[0] != 0x01)
                {
                    resetMeshCoreTcpParser();
                    break;
                }
                bool ok = false;
                ok = writeBle(bleNusRx, tcpFrameBuffer, tcpFrameLength, "meshcore_nus_rx", true);
                if (ok && tcpFrameBuffer[0] == 0x01) nodePdaHandshakeRequired = false;

                if (ok)
                {
                    bytesPdaToMesh += (uint32_t)(tcpFrameLength + 3);
                    lastPdaRxAt = millis();
                    Serial.print("BLE TX MeshCore frame len=");
                    Serial.print(tcpFrameLength);
                    Serial.print(" cmd=0x");
                    Serial.print(tcpFrameBuffer[0], HEX);
                    // Log routing metadata only; channel keys and message text stay out of UART.
                    if (tcpFrameBuffer[0] == 0x03 && tcpFrameLength >= 3)
                    {
                        Serial.print(" channel=");
                        Serial.print(tcpFrameBuffer[2]);
                    }
                    Serial.println();
                }
                else
                {
                    forwardErrorAt = millis();
                    Serial.println("BLE TX MeshCore failed (not retried)");
                    // Standard Companion ERR makes existing PDA commands fail
                    // promptly. It is locally generated, never a node ACK.
                    uint8_t error[] = {0x01, (uint8_t)(bleLastError == "meshcore_frame_exceeds_mtu" ? 6 : 1)};
                    if (enqueueBleRx(error, sizeof(error), true)) meshCoreLocalErrors++;
                    else
                    {
                        // A full queue must not hide the failed command.
                        if (pdaWifiClient) pdaWifiClient.stop();
#if BRIDGE_ENABLE_BT_SPP
                        btRawTunnelActive = false;
                        if (SerialBT.hasClient()) SerialBT.disconnect();
#endif
                    }
                }
                resetMeshCoreTcpParser();
            }
            break;
        default:
            resetMeshCoreTcpParser();
            break;
        }
    }
}

static void tunnelWifiToBle()
{
    if (!(pdaWifiClient && pdaWifiClient.connected())) return;
    if (pdaDataProfile == "MESHTASTIC") processPdaMeshtasticToBle(pdaWifiClient);
    else if (pdaDataProfile == "MESHCORE") processPdaMeshCoreToBle(pdaWifiClient);
    processBleToPda();
}

static void tunnelBtToBle()
{
#if BRIDGE_ENABLE_BT_SPP
    if (!btSppStarted || !btSessionStream.isCurrent() || !btRawTunnelActive) return;
    if (pdaDataProfile == "MESHTASTIC") processPdaMeshtasticToBle(btSessionStream);
    else if (pdaDataProfile == "MESHCORE") processPdaMeshCoreToBle(btSessionStream);
    processBleToPda();
#endif
}

static void changeMode(BridgeMode nextMode, const char *source)
{
    nodeReconnect.cancel();
    reconnectProfile = "";
    nodePdaHandshakeRequired = false;
    // A BLE scan owns the BLE controller while it is active.  Never carry it
    // into another mode, otherwise left/right on the joystick can race BLE
    // cleanup against an active scan.
    cancelBleScanAsync("mode_change");
    btRawTunnelActive = false;
    btCommandLine = "";
    closePdaClients();
    disconnectTarget();
    // No peer subscription or buffered frame may cross a route change.
    if (bleStackStarted) disconnectBle();
    bridgeMode = nextMode;
    applyWifiForMode();
    lastTargetAttempt = 0;
    saveConfig();
    b64Diag("mode", String("changed source=") + (source ? source : "unknown"));
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    if (modeUsesBleTarget() && !bleStackStarted) startBleStack();
#endif
    if (modeUsesBtPda()) setupBluetooth();
    configureClassicAvailability();
    rememberResponse(String(source) + " " + bridgeModeToken());
    requestStatusRedraw();
    drawStatus();
}

static void cycleMode()
{
    changeMode((BridgeMode)(((int)bridgeMode + 1) % 4), "mode_button");
}

static void cycleModeBack()
{
    changeMode((BridgeMode)(((int)bridgeMode + 3) % 4), "hat_prev");
}

static void showRestartAnimation()
{
    rememberResponse("button_restart");
    Serial.println("Restart requested by button hold");
    requestStatusRedraw();
    int w = BRIDGE_LCD.width();
    int h = BRIDGE_LCD.height();
    BRIDGE_LCD.fillScreen(BLACK);
    BRIDGE_LCD.drawRect(0, 0, w, h, 0x4208);
    BRIDGE_LCD.setTextSize(1);
    BRIDGE_LCD.setTextColor(CYAN, BLACK);
    BRIDGE_LCD.setCursor(8, 8);
    BRIDGE_LCD.print("MeshPDA Bridge");
    for (int dots = 0; dots < 4; dots++)
    {
        BRIDGE_LCD.fillRect(8, 38, w - 16, 34, BLACK);
        BRIDGE_LCD.setTextColor(YELLOW, BLACK);
        BRIDGE_LCD.setCursor(8, 44);
        BRIDGE_LCD.print("Restart");
        for (int i = 0; i < dots; i++) BRIDGE_LCD.print(".");
        delay(450);
    }
    ESP.restart();
}

static void handleButtons()
{
    if (!M5.BtnB.isPressed()) lockHoldHandled = false;

    if (M5.BtnPWR.wasHold())
    {
        showRestartAnimation();
        return;
    }

    bool chordPressed = M5.BtnA.isPressed() && M5.BtnB.isPressed();
    if (chordPressed)
    {
        // A chord cannot become an unlock gesture after A is released.
        lockHoldHandled = true;
        if (!controlsLocked && !restartChordArmed && M5.BtnA.pressedFor(1400) && M5.BtnB.pressedFor(1400))
        {
            restartChordArmed = true;
            showRestartAnimation();
        }
        return;
    }
    restartChordArmed = false;

    if (M5.BtnB.isPressed())
    {
        // Cover input changes between the HAT's 45 ms polls as well.
        joystickHatAxisLatched = true;
        // Watch the hold time without sleeping. Packets still need forwarding,
        // and one long press should toggle the lock once, until B is released.
        if (!lockHoldHandled && M5.BtnB.pressedFor(BUTTON_LOCK_HOLD_MS))
        {
            lockHoldHandled = true;
            controlsLocked = !controlsLocked;
            rememberResponse(controlsLocked ? "buttons_locked" : "buttons_unlocked");
            Serial.println(controlsLocked ? "Controls LOCK" : "Controls UNLOCK");
            requestStatusRedraw();
        }
        return;
    }
    if (!controlsLocked && M5.BtnA.wasPressed())
    {
        cycleMode();
    }
}

static void handleJoystickHat()
{
    if (!joystickHatPresent) return;
    if (millis() - lastJoystickPoll < 45) return;
    lastJoystickPoll = millis();

    int8_t x = 0;
    int8_t y = 0;
    uint8_t button = 1;
    if (!readJoystickHat(x, y, button))
    {
        joystickHatPresent = false;
        rememberResponse("joystick_hat_lost");
        requestStatusRedraw();
        return;
    }

    bool active = x < -70 || x > 70 || y < -70 || y > 70 || button == 0;
    if (!active)
    {
        joystickHatAxisLatched = false;
        return;
    }
    if (controlsLocked || M5.BtnB.isPressed())
    {
        // Require neutral before rearming, so a held direction cannot switch
        // modes immediately after unlocking or releasing B.
        joystickHatAxisLatched = true;
        return;
    }
    if (joystickHatAxisLatched || millis() - lastJoystickAction < 220) return;

    joystickHatAxisLatched = true;
    lastJoystickAction = millis();
    if (x < -70)
    {
        cycleModeBack();
    }
    else if (x > 70)
    {
        cycleMode();
    }
    // Up/down/push leave scanning and reconnect alone. The PDA handles scanning now.
}

static void printSerialStatus()
{
    if (millis() - lastSerialStatus < 5000) return;
    lastSerialStatus = millis();
    Serial.println(statusResponse());
}

static void printBtBridgeHeartbeat()
{
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    if (millis() - lastBtBridgeHeartbeat < 15000UL) return;
    lastBtBridgeHeartbeat = millis();
    BleRxQueueStats rxStats = snapshotBleRxQueue();
    String detail = String("pda=") + (pdaConnected ? "1" : "0") +
                    " ble=" + (bleConnected ? "1" : "0") +
                    " gatt=" + (bleGattReady ? "1" : "0") +
                    " profile=" + bleConnectedProfile +
                    " ap_clients=" + String(apStationCount) +
                    " ap_channel=" + String(WiFi.channel()) +
                    " pda_tx=" + String(bytesPdaToMesh) +
                    " pda_rx=" + String(bytesMeshToPda) +
                    " ble_tx=" + String(bytesBleTx) +
                    " ble_rx=" + String(rxStats.bytes) +
                    " ble_notify=" + String(rxStats.notifications) +
                    " ble_write_fail=" + String(bleWriteFailCount) +
                    " queue=" + String(rxStats.count) +
                    " mt_queue=" + String(meshtasticRxCount) +
                    " mt_read=" + String(meshtasticReadBytes) +
                    " ble_rx_drop=" + String(rxStats.dropped) +
                    " pda_write_fail=" + String(pdaWriteFailures) +
                    " bt_started=" + (btSppStarted ? "1" : "0") +
                    " bt_client=" + (btSppStarted && SerialBT.hasClient() ? "1" : "0") +
                    " bt_data=" + (btRawTunnelActive ? "1" : "0") +
                    " bt_auth_ok=" + String(btAuthSuccessCount) +
                    " bt_auth_fail=" + String(btAuthFailureCount) +
                    " bt_auth_last=" + (!btAuthResultSeen ? String("none") : (btLastAuthSucceeded ? String("success") : String("failed"))) +
                    " bt_cmd_rx=" + String(bytesBtControlRx) +
                    " battery=" + String(bridgeBatteryLevel()) +
                    " battery_min=" + String(bridgeBatteryMinutesEstimate()) +
                    " charging=" + (bridgeIsCharging() ? "1" : "0") +
                    " err=" + compactForStatus(bleLastError, 28) +
                    " last_cmd=" + compactForStatus(lastCommandText, 24) +
                    " last_rsp=" + compactForStatus(lastResponseText, 24);
    b64Diag("heartbeat", detail);
#endif
}

void setup()
{
    appHealth.token = esp_random() | 1U;
    Serial.begin(115200);
    delay(150);
#if MESH_PDA_BT_BRIDGE_DIAGNOSTICS
    b64Diag("boot", String("entry reset_reason=") + String((int)esp_reset_reason()));
#else
    b64Diag("boot", "entry");
#endif
    b64Diag("hardware", "initializing M5 display and buttons");
    setupM5Hardware();
    refreshBackupRtc(true);
    b64Diag("hardware", "M5 initialization complete");

    b64Diag("config", "preferences load begin");
    loadConfig();
    b64Diag("config", String("preferences load complete mode=") + bridgeModeToken());
    if (modeUsesBleTarget())
    {
        startBleStack();
    }
    b64Diag("wifi", "setup begin");
    applyWifiForMode();
    b64Diag("wifi", WiFi.getMode()==WIFI_MODE_NULL ? "disabled for BT_BLE" : "setup complete");
    if (modeUsesBtPda()) setupBluetooth();
    else b64Diag("bt_spp", "not started; WiFi is current PDA transport");
    configureClassicAvailability();
    drawStatus();

    Serial.println();
    Serial.println("MeshPDA-Bridge FW boot");
    b64Diag("boot", "setup complete");
    Serial.println(statusResponse());
}

static void serviceNodeReconnect()
{
    if (!modeUsesBleTarget() || reconnectProfile != "MESHCORE") return;
    bool ready = bleReady && bleConnected && bleGattReady && meshCoreProbeOk;
    if (!ready) nodeReconnect.lost(millis());
    uint8_t state = ready ? 2 : nodeReconnect.wanted ? 1 : 0;
    if (!hasPdaDataOutput()) nodeStatusLast = 255;
    // Local PMB status uses its own namespace, not a Companion ACK.
    // Epoch changes force a new PDA handshake even if WAIT was not observed.
    if (hasPdaDataOutput() &&
        (state != nodeStatusLast || millis() - nodeStatusAt >= 3000))
    {
        uint8_t frame[] = {0xF0, 'P', 'M', 'B', 1, state, 0, 0, 0, 0};
        memcpy(frame + 6, &nodeLinkEpoch, 4);
        if (enqueueBleRx(frame, sizeof(frame), true))
        { nodeStatusLast = state; nodeStatusAt = millis(); }
        processBleToPda();
    }
    if (!nodeReconnect.wanted) nodeReconnectScanPending = false;
    if (ready || bleScanAsyncRunning || !nodeReconnect.due(millis())) return;
    // Finish an already partially written packet before any blocking GATT work.
    if (blePdaFrameLength != 0) return;
    b64Diag("ble_reconnect", "retry pinned MeshCore node");
    // LAST retains both the selected address type and profile after a rescan.
    // An explicit selection change cancels retries rather than choosing a peer.
    if (bleSelectedAddress != reconnectAddress || bleSelectedProfile != reconnectProfile)
    { nodeReconnect.cancel(); return; }
    // Avoid a long direct-connect wait while a powered-off peer is absent.
    // Scanning is asynchronous, so PDA heartbeats and the display stay alive.
    if (!nodeReconnectScanPending)
    {
        nodeReconnectScanPending = startBleScanAsync(3);
        if (!nodeReconnectScanPending) nodeReconnect.failed(millis());
        return;
    }
    nodeReconnectScanPending = false;
    bool found = false;
    for (int i = 0; i < bleScanItemCount; ++i)
        if (bleScanItems[i].address.equalsIgnoreCase(reconnectAddress) &&
            bleScanItems[i].profile == reconnectProfile &&
            bleScanItems[i].addressType == bleSelectedAddressType) found = true;
    if (!found) { nodeReconnect.failed(millis()); return; }
    bool ok = connectBleTarget("LAST");
    if (ok) nodePdaHandshakeRequired = true;
    if (!ok) nodeReconnect.failed(millis());
    nodeStatusLast = 255;
}

void loop()
{
    M5.update();
    serviceBtSessionBoundary();
    refreshBackupRtc();
    // Completion is intentionally handled in the main loop.  The BLE callback
    // only sets a flag, so it never draws to the LCD or touches Wi-Fi state.
    serviceBleScanAsync();
    // Held or locked buttons still have to let SPP/TCP/BLE do their work.
    handleButtons();
    handleJoystickHat();

    pollSerialCommands();
    pollBtCommands();
    serviceWifiSetup();
    if(wifiSetupState!="running" && !wifiSetupPending) pollStaWifi();
    if (WiFi.getMode()!=WIFI_MODE_NULL) pollCommandServer();
    serviceBtSessionBoundary();
    acceptPdaWifiClient();
    ensureTargetTcp();
    serviceBtSessionBoundary();

    if (bridgeMode == BRIDGE_MODE_WIFI_TCP) tunnelWifiToTcp();
    else if (bridgeMode == BRIDGE_MODE_BT_TCP) tunnelBtToTcp();
    else if (bridgeMode == BRIDGE_MODE_WIFI_BLE) tunnelWifiToBle();
    else if (bridgeMode == BRIDGE_MODE_BT_BLE) tunnelBtToBle();

    serviceMeshtasticGatt();

    updateConnectionFlags();
    serviceBridgeHealth();
    serviceNodeReconnect();
    printSerialStatus();
    printBtBridgeHeartbeat();

    if (forceLcdRedraw || millis() - lastLcdUpdate > 250)
    {
        lastLcdUpdate = millis();
        drawStatus();
    }
}
