using System;
using System.Collections;

namespace MeshPDACE.Core
{
    // UI-thread owned. One pending request per full key, with a bounded backlog.
    // A fresh advert during an in-flight read can queue one subsequent refresh.
    internal sealed class AdvertRefreshQueue
    {
        internal const int Capacity = 128;
        private readonly ArrayList keys = new ArrayList();
        private readonly Hashtable pending = new Hashtable();
        private int lastStartTick;
        private int interval;
        internal int Dropped;
        internal int Count { get { return keys.Count; } }

        internal bool Add(string key)
        {
            if (pending.ContainsKey(key)) return true;
            if (keys.Count >= Capacity) { Dropped++; return false; }
            keys.Add(key);
            pending[key] = true;
            return true;
        }

        internal string Take(int tick)
        {
            if (keys.Count == 0 || (interval != 0 &&
                unchecked((uint)(tick - lastStartTick)) < (uint)interval)) return null;
            string key = (string)keys[0];
            keys.RemoveAt(0);
            pending.Remove(key);
            lastStartTick = tick;
            interval = 1000;
            return key;
        }

        internal void BackOff(int tick)
        {
            lastStartTick = tick;
            interval = 10000;
        }

        internal void Clear()
        {
            keys.Clear(); pending.Clear(); interval = 0; Dropped = 0;
        }
    }
}
