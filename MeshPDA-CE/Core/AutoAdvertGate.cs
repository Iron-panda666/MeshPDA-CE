using System;

namespace MeshPDACE.Core
{
    // One opportunity per companion session. Consume before queueing so a
    // timeout, duplicate sync callback or reconnect cannot replay an advert.
    internal sealed class AutoAdvertGate
    {
        public const int CooldownSeconds = 600;
        private int session = -1;
        private bool consumed;
        private string lastIdentity = "";
        private int lastTick;
        private bool hasLastTick;

        public void Begin(int value)
        { if (session != value) { session = value; consumed = false; } }

        public bool Take(int value, string identity, int mode, bool complete, bool failed,
            int tick, DateTime now, DateTime lastRequest, out string reason)
        {
            reason = "";
            if (value != session || consumed || !complete || String.IsNullOrEmpty(identity)) return false;
            consumed = true;
            if (mode != 1 && mode != 2) return false;
            if (failed) { reason = "Synchronization failed; automatic advert skipped."; return false; }
            bool recentTick = hasLastTick && identity == lastIdentity &&
                unchecked((uint)(tick - lastTick)) < CooldownSeconds * 1000u;
            // A future persisted timestamp is also a cooldown, never permission
            // to flood after a backward wall-clock correction.
            bool recentHistory = lastRequest != DateTime.MinValue &&
                (now - lastRequest).TotalSeconds < CooldownSeconds;
            if (recentTick || recentHistory) { reason = "Automatic advert skipped: 10-minute node cooldown."; return false; }
            lastIdentity = identity; lastTick = tick; hasLastTick = true;
            return true;
        }
    }
}
