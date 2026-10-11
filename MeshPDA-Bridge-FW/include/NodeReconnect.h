#pragma once
#include <stdint.h>

// Unsigned elapsed time remains valid across millis() rollover.
struct NodeReconnect
{
    bool wanted = false;
    bool pending = false;
    uint8_t attempt = 0;
    uint32_t since = 0;
    uint32_t delay = 3000;

    void cancel() { wanted = pending = false; attempt = 0; }
    void arm() { wanted = true; }
    void lost(uint32_t now)
    {
        if (!wanted || pending) return;
        pending = true; attempt = 0; since = now; delay = 3000;
    }
    bool due(uint32_t now) const
    { return wanted && pending && uint32_t(now - since) >= delay; }
    void failed(uint32_t now)
    {
        if (attempt < 3) ++attempt;
        delay = attempt == 1 ? 5000 : attempt == 2 ? 10000 : 30000;
        since = now;
    }
    void connected() { pending = false; attempt = 0; }
};
