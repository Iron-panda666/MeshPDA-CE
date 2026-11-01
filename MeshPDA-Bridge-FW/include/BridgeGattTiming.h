#pragma once
#include <stdint.h>

inline uint32_t meshtasticGattTimeoutMs(bool reading)
{
    // Stock ESP32 firmware can wait about 20 seconds for initial config data.
    // Give that read room to finish; uncertain writes keep their shorter limit.
    return reading ? 25000U : 10000U;
}

inline bool meshtasticGattExpired(bool reading, uint32_t started, uint32_t now)
{
    return uint32_t(now - started) >= meshtasticGattTimeoutMs(reading);
}
