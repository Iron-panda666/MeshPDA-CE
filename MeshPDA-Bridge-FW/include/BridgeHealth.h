#pragma once
#include <stdint.h>

// These wire values are also consumed by the PDA BridgeHealth class.
enum HealthNode : uint8_t { HN_OFF, HN_SCAN, HN_FOUND, HN_CONNECT, HN_WAIT, HN_MISSING, HN_READY, HN_ERROR };
constexpr uint8_t healthPda(bool transport, bool associated, bool app, bool leased, uint32_t age)
{ return !transport ? (associated ? 1 : 0) : (app && (!leased || age <= 20000U) ? 2 : 1); }
constexpr uint8_t healthLink(uint8_t pda, bool appNodeVerified, bool nodeReady, bool error)
{ return error ? 2 : (pda == 2 && appNodeVerified && nodeReady ? 1 : 0); }
constexpr uint8_t healthNode(bool ready, bool connecting, bool scanning, bool scanned, bool found, uint32_t age, bool retry, bool error)
{ return ready ? HN_READY : connecting ? HN_CONNECT : scanning ? HN_SCAN : error ? HN_ERROR : scanned && !found ? HN_MISSING : scanned && found && age <= 15000U ? HN_FOUND : retry ? HN_WAIT : HN_OFF; }

struct AppHealth {
    uint32_t token = 1;
    uint32_t pingAt = 0;
    bool app = false, leased = false, nodeVerified = false;
    void reset() { if (++token == 0) ++token; pingAt = 0; app = leased = nodeVerified = false; }
    bool ping(uint32_t session, bool verified, uint32_t now) {
        if (session != token) return false;
        app = leased = true; nodeVerified = verified; pingAt = now; return true;
    }
};
