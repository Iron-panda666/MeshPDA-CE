namespace MeshPDACE.Core
{
    // Local bridge heartbeat is separate from MeshCore command responses.
    public sealed class BridgeNodeState
    {
        public bool Supported;
        public byte State;
        public uint Epoch;
        public int LastTick;

        public void Reset() { Supported = false; State = 0; Epoch = 0; LastTick = 0; }

        public bool Observe(byte[] frame, int now, out bool newSession)
        {
            newSession = false;
            if (frame == null || frame.Length != 10 || frame[0] != 0xF0 ||
                frame[1] != 'P' || frame[2] != 'M' || frame[3] != 'B' ||
                frame[4] != 1 || frame[5] > 2) return false;
            uint epoch = (uint)(frame[6] | frame[7] << 8 | frame[8] << 16 | frame[9] << 24);
            newSession = Supported && (epoch != Epoch || (State != 2 && frame[5] == 2));
            Supported = true; State = frame[5]; Epoch = epoch; LastTick = now;
            return true;
        }

        public bool Expired(int now)
        { return Supported && unchecked((uint)(now - LastTick)) > 45000U; }
    }
}
