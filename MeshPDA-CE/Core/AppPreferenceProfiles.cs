using System;
using System.Collections;
using System.IO;

namespace MeshPDACE.Core
{
    public static class AppPreferenceProfiles
    {
        private const string ProtocolKeys = "|Host|Port|BridgeIP|BridgePort|Route|BLEProfile|COM|Baud|TargetIP|TargetPort|Expert|AutoAdvertMode|DefaultChat|PrivateView|Unread|ShowPosition|SharePosition|MapRefresh|GPSInterval|PositionPrecision|BroadcastInterval|Latitude|Longitude|AltitudeMeters|PositionEnabled|PositionSource|SmartPosition|";
        public static bool IsProtocolKey(string key) { return ProtocolKeys.IndexOf("|" + key + "|") >= 0; }
        public static string ProfilePath(string folder, string protocol)
        {
            if (protocol != "meshcore" && protocol != "meshtastic") throw new ArgumentException("Unknown profile.");
            return Path.Combine(folder, "app-settings-" + protocol + ".ini");
        }
        public static Hashtable Shared(Hashtable legacy)
        {
            Hashtable values = new Hashtable();
            foreach (DictionaryEntry item in legacy) if (!IsProtocolKey((string)item.Key)) values[item.Key] = item.Value;
            return values;
        }
        public static Hashtable Load(string folder, string protocol, Hashtable legacy)
        {
            string path = ProfilePath(folder, protocol);
            if (AppPreferenceStore.HasValidSnapshot(path)) return AppPreferenceStore.Load(path);
            Hashtable values = new Hashtable();
            // An unchosen profile is seeded from the old file, never from the
            // other protocol's newly edited controls. Legacy keys stay intact
            // in the shared snapshot so migration/rollback remains recoverable.
            foreach (DictionaryEntry item in legacy) if (IsProtocolKey((string)item.Key)) values[item.Key] = item.Value;
            return values;
        }
        public static void Save(string folder, string protocol, Hashtable legacy, Hashtable current)
        {
            Hashtable profile = new Hashtable(), shared = new Hashtable(legacy);
            foreach (DictionaryEntry item in current)
            {
                if (IsProtocolKey((string)item.Key)) profile[item.Key] = item.Value;
                else shared[item.Key] = item.Value;
            }
            // Each file has independent checksum/new/backup recovery. A failed
            // save cannot overwrite the inactive profile; no credentials enter
            // any of these files.
            AppPreferenceStore.Save(ProfilePath(folder, protocol), profile);
            AppPreferenceStore.Save(Path.Combine(folder, "app-settings.ini"), shared);
        }
    }
}
