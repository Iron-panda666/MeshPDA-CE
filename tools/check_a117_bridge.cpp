#include <assert.h>
#include "../MeshPDA-Bridge-FW/include/SppSession.h"
#include "../MeshPDA-Bridge-FW/include/BridgeGattTiming.h"

// Synthetic handles only. This checks session ownership, not a Bluetooth radio.
int main()
{
    SppSession live = {0, 0};
    assert(!live.handle && !live.generation);
    assert(!live.open(0));
    assert(live.open(11));
    SppSession first = live;
    assert(first.matches(live));
    assert(!live.open(22)); // A second incoming peer is not the accepted client.
    assert(!live.close(22));
    assert(first.matches(live));

    // The main loop sees connected -> connected, but the generation changes.
    assert(live.close(11));
    assert(!first.matches(live));
    assert(live.open(12));
    SppSession second = live;
    assert(second.handle && !first.matches(second));
    assert(first.generation != second.generation);
    assert(!live.close(11)); // A late old CLOSE must not retire the new client.
    assert(second.matches(live));

    // Even a reused native handle cannot adopt an earlier queued packet.
    assert(live.close(12));
    assert(live.open(11));
    assert(!first.matches(live));
    assert(!second.matches(live));
    assert(live.matches(live));

    // Zero remains the never-bound sentinel when the counter rolls over.
    live.generation = 0xffffffffU;
    assert(live.close(11));
    assert(live.generation == 1 && !live.handle);
    assert(live.open(13));
    assert(live.generation == 2);

    assert(!meshtasticGattExpired(true, 100, 10100));
    assert(!meshtasticGattExpired(true, 100, 20100));
    assert(!meshtasticGattExpired(true, 100, 25099));
    assert(meshtasticGattExpired(true, 100, 25100));
    assert(!meshtasticGattExpired(false, 100, 10099));
    assert(meshtasticGattExpired(false, 100, 10100));
    assert(!meshtasticGattExpired(true, 0xfffffff0U, 0x00000010U));
    assert(meshtasticGattExpired(true, 0xfffffff0U, uint32_t(0xfffffff0U + 25000U)));
    return 0;
}
