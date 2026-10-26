#pragma once
#include <stdint.h>

// A connected flag misses CLOSE + OPEN between two loop passes. Carry the
// generation with the bytes instead; a new visitor does not inherit the mail.
struct SppSession
{
    uint32_t generation;
    uint32_t handle;

    void advance()
    {
        if (++generation == 0) ++generation;
    }
    bool open(uint32_t openedHandle)
    {
        if (handle || !openedHandle) return false;
        advance(); handle = openedHandle; return true;
    }
    bool close(uint32_t closedHandle)
    {
        if (!handle || handle != closedHandle) return false;
        advance(); handle = 0; return true;
    }
    bool matches(const SppSession &other) const
    {
        return handle && generation == other.generation && handle == other.handle;
    }
};
