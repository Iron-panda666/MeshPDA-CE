#include <Arduino.h>
#include <M5StickC.h>
#include <WiFi.h>
#include "BridgeConfig.h"

static WiFiServer commandServer(BRIDGE_TCP_PORT);
static WiFiClient activeClient;

static BridgeMode bridgeMode = BRIDGE_MODE_AP_TCP;
static String targetIp = BRIDGE_DEFAULT_TARGET_IP;
static uint16_t targetPort = BRIDGE_DEFAULT_TARGET_PORT;
static bool pdaConnected = false;
static bool meshConnected = false;
static unsigned long lastLcdUpdate = 0;
static unsigned long bootMillis = 0;

static String modeText()
{
    switch (bridgeMode)
    {
    case BRIDGE_MODE_AP_TCP: return "AP->TCP";
    case BRIDGE_MODE_BT_TCP: return "BT->TCP";
    case BRIDGE_MODE_AP_BLE: return "AP->BLE";
    case BRIDGE_MODE_BT_BLE: return "BT->BLE";
    default: return "?";
    }
}

static void drawStatus()
{
    M5.Lcd.fillScreen(BLACK);
    M5.Lcd.setCursor(0, 0);
    M5.Lcd.setTextColor(CYAN, BLACK);
    M5.Lcd.println("MeshPDA-Bridge");

    M5.Lcd.setTextColor(WHITE, BLACK);
    M5.Lcd.print("FW ");
    M5.Lcd.println(MESH_PDA_BRIDGE_FW_VERSION);

    M5.Lcd.setTextColor(pdaConnected ? GREEN : RED, BLACK);
    M5.Lcd.print("PDA ");
    M5.Lcd.print(pdaConnected ? "OK" : "X");

    M5.Lcd.setTextColor(WHITE, BLACK);
    M5.Lcd.print(" <-> ");

    M5.Lcd.setTextColor(meshConnected ? GREEN : RED, BLACK);
    M5.Lcd.print("MESH ");
    M5.Lcd.println(meshConnected ? "OK" : "X");

    M5.Lcd.setTextColor(YELLOW, BLACK);
    M5.Lcd.print("Mode: ");
    M5.Lcd.println(modeText());

    M5.Lcd.setTextColor(WHITE, BLACK);
    M5.Lcd.print("AP: ");
    M5.Lcd.println(WiFi.softAPIP());

    M5.Lcd.print("Target: ");
    M5.Lcd.print(targetIp);
    M5.Lcd.print(":");
    M5.Lcd.println(targetPort);
}

static String statusResponse()
{
    String response = "PMB OK fw=";
    response += MESH_PDA_BRIDGE_FW_VERSION;
    response += " mode=";
    response += modeText();
    response += " pda=";
    response += pdaConnected ? "1" : "0";
    response += " mesh=";
    response += meshConnected ? "1" : "0";
    response += " ap=";
    response += WiFi.softAPIP().toString();
    response += " target=";
    response += targetIp;
    response += ":";
    response += String(targetPort);
    return response;
}

static void handleCommand(String command, WiFiClient &client)
{
    command.trim();
    command.toUpperCase();

    if (command == "PMB STATUS" || command == "STATUS")
    {
        client.println(statusResponse());
        return;
    }

    if (command.startsWith("PMB TARGET "))
    {
        // Minimal parser for: PMB TARGET 192.168.1.50 4403
        String raw = command.substring(11);
        raw.trim();
        int spaceIndex = raw.indexOf(' ');
        if (spaceIndex > 0)
        {
            targetIp = raw.substring(0, spaceIndex);
            String portText = raw.substring(spaceIndex + 1);
            targetPort = (uint16_t)portText.toInt();
            if (targetPort == 0) targetPort = BRIDGE_DEFAULT_TARGET_PORT;
            client.println("PMB OK target_set");
            drawStatus();
            return;
        }
        client.println("PMB ERR bad_target");
        return;
    }

    if (command == "PMB MODE AP_TCP")
    {
        bridgeMode = BRIDGE_MODE_AP_TCP;
        client.println("PMB OK mode=AP_TCP");
        drawStatus();
        return;
    }

    client.println("PMB ERR unknown_command");
}

static void pollCommandServer()
{
    if (!activeClient || !activeClient.connected())
    {
        if (activeClient) activeClient.stop();
        activeClient = commandServer.available();
        pdaConnected = activeClient && activeClient.connected();
        return;
    }

    if (activeClient.available())
    {
        String command = activeClient.readStringUntil('\n');
        handleCommand(command, activeClient);
    }
}

static void setupWifiAp()
{
    IPAddress apIp(BRIDGE_AP_IP_1, BRIDGE_AP_IP_2, BRIDGE_AP_IP_3, BRIDGE_AP_IP_4);
    IPAddress gateway(BRIDGE_AP_IP_1, BRIDGE_AP_IP_2, BRIDGE_AP_IP_3, BRIDGE_AP_IP_4);
    IPAddress subnet(255, 255, 255, 0);

    WiFi.mode(WIFI_AP);
    WiFi.softAPConfig(apIp, gateway, subnet);

    // First development default is WPA2-PSK on ESP32. Legacy WPA/WPA2 behavior
    // must be verified on real hx4700 hardware before relying on it.
    WiFi.softAP(BRIDGE_AP_SSID, BRIDGE_AP_PASSWORD, 1, 0, 1);
    commandServer.begin();
}

void setup()
{
    M5.begin();
    Serial.begin(115200);
    bootMillis = millis();

    setupWifiAp();
    drawStatus();

    Serial.println();
    Serial.println("MeshPDA-Bridge FW boot");
    Serial.println(statusResponse());
}

void loop()
{
    M5.update();
    pollCommandServer();

    if (M5.BtnA.wasPressed())
    {
        int next = ((int)bridgeMode + 1) % 4;
        bridgeMode = (BridgeMode)next;
        drawStatus();
    }

    if (M5.BtnB.wasPressed())
    {
        drawStatus();
    }

    if (millis() - lastLcdUpdate > 2000)
    {
        lastLcdUpdate = millis();
        bool connectedNow = activeClient && activeClient.connected();
        if (connectedNow != pdaConnected)
        {
            pdaConnected = connectedNow;
            drawStatus();
        }
    }
}
