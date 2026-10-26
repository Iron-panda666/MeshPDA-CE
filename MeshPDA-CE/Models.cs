using System;
using System.Collections;

namespace MeshPDACE
{
    public sealed class MeshCoreContactInfo
    {
        public string ContactId = "";
        public string Alias = "";
        public string Note = "";
        public string RawPayload = "";
        public string RouteStatus = "unknown";
        public string PathSummary = "";
        public string HardwareStatus = "pending";
        public DateTime ImportedAt = DateTime.MinValue;
        public uint LastAdvert;
        public uint LastModified;
        public int LatitudeI;
        public int LongitudeI;
        public bool HasPosition;
        public int AdvertType;
        public int PathLength = -1;
        public bool Favorite;
        public DateTime LastAck = DateTime.MinValue;
        public DateTime LastFailure = DateTime.MinValue;
        public DateTime FirstSeen = DateTime.MinValue;
        public DateTime LastSeen = DateTime.MinValue;
        public int TimesSeen;
        public int UnreadCount;
        public DateTime LastMessageAt = DateTime.MinValue;
        public DateTime LastTelemetryAt = DateTime.MinValue;
        public DateTime TelemetryRequestedAt = DateTime.MinValue;

        public string DisplayName
        {
            get
            {
                if (Alias != null && Alias.Length > 0) return Alias;
                if (ContactId != null && ContactId.Length > 0) return ContactId;
                return "MeshCore contact";
            }
        }
    }

    public sealed class ContactRow
    {
        public uint NodeNumber;
        public string ContactId = "";
        public string Name = "";
        public string ShortId = "";
        public string Kind = "";
        public string Route = "";
        public string Path = "";
        public string Battery = "";
        public string Position = "";
        public string SearchText = "";
        public bool Favorite;
        public bool HasPosition;
        public bool HasUnread;
        public int UnreadCount;
        public int TimesSeen;
        public DateTime FirstSeen = DateTime.MinValue;
        public DateTime LastSeen = DateTime.MinValue;
        public DateTime LastMessageAt = DateTime.MinValue;
        public DateTime LastTelemetryAt = DateTime.MinValue;
        public DateTime TelemetryRequestedAt = DateTime.MinValue;
    }

    public sealed class NodeInfo
    {
        // Keep the original User message in RAM for safe local edits, never in exports.
        public byte[] RawUser;
        public bool IsNodeFavorite, HasNodeFavorite;
        public uint Number;
        public string Id = "";
        public string LongName = "";
        public string ShortName = "";
        public float Snr;
        public bool HasSnr;
        public uint LastHeard;
        public uint HopsAway;
        public bool HasHopsAway;
        public int LatitudeI;
        public int LongitudeI;
        public bool HasPosition;
        public int BatteryLevel;
        public bool HasBatteryLevel;
        public float Voltage;
        public bool HasVoltage;

        public string DisplayName
        {
            get
            {
                string name = LongName.Length > 0 ? LongName : (ShortName.Length > 0 ? ShortName : Id);
                if (name.Length == 0) name = "!" + Number.ToString("x8");
                return name;
            }
        }

        public string NumberText
        {
            get { return "!" + Number.ToString("x8"); }
        }

        public string SignalText
        {
            get { return HasSnr ? Snr.ToString("0.0") + " dB" : "-"; }
        }

        public string HopsText
        {
            get { return HasHopsAway ? HopsAway.ToString() : "-"; }
        }

        public string LastHeardText
        {
            get
            {
                if (LastHeard == 0) return "-";
                try
                {
                    DateTime epoch = new DateTime(1970, 1, 1);
                    DateTime heard = epoch.AddSeconds(LastHeard).ToLocalTime();
                    return heard.ToString("HH:mm");
                }
                catch
                {
                    return LastHeard.ToString();
                }
            }
        }

        public string PositionText
        {
            get
            {
                if (!HasPosition) return "-";
                double lat = LatitudeI / 10000000.0;
                double lon = LongitudeI / 10000000.0;
                return lat.ToString("0.0000") + "," + lon.ToString("0.0000");
            }
        }

        public string BatteryText
        {
            get
            {
                if (!HasBatteryLevel) return "-";
                if (BatteryLevel > 100) return "USB";
                return BatteryLevel.ToString() + "%";
            }
        }

        public string VoltageText
        {
            get { return HasVoltage ? Voltage.ToString("0.00") + "V" : "-"; }
        }

        public string GetBatteryText(float lowVoltage)
        {
            if (HasBatteryLevel) return BatteryText;
            if (HasVoltage) return VoltageText;
            return "-";
        }

        public string BatteryBarsText
        {
            get
            {
                if (!HasBatteryLevel) return "[----]";
                if (BatteryLevel > 100) return "[USB]";
                if (BatteryLevel <= 4) return "[----]";
                if (BatteryLevel <= 15) return "[#---]";
                if (BatteryLevel <= 40) return "[##--]";
                if (BatteryLevel <= 70) return "[###-]";
                return "[####]";
            }
        }

        public string GetBatteryBarsText(float lowVoltage)
        {
            if (HasBatteryLevel) return BatteryBarsText;
            if (!HasVoltage) return "[----]";
            if (Voltage <= 3.20f) return "[----]";
            if (Voltage <= lowVoltage) return "[#---]";
            if (Voltage < 3.60f) return "[##--]";
            if (Voltage < 3.85f) return "[###-]";
            return "[####]";
        }

        public override string ToString()
        {
            return DisplayName + "  " + SignalText;
        }
    }

    public sealed class ChannelInfo
    {
        public bool IsCached;
        public int Index;
        public int Role;
        public string Name = "";
        public int PskLength = -1;
        public bool HasPskLength;
        // Kept in memory only for confirmed admin readback; protocol stores never serialize this key.
        public byte[] Psk;
        public bool UplinkEnabled;
        public bool HasUplinkEnabled;
        public bool DownlinkEnabled;
        public bool HasDownlinkEnabled;
        public int PositionPrecision;
        public bool HasPositionPrecision;
        public bool Muted;
        public bool HasMuted;
        // Keep the original protobuf intact so a precision change preserves the channel PSK.
        public byte[] RawChannelBytes;

        public string RoleText
        {
            get
            {
                if (Role == 1) return "PRIMARY";
                if (Role == 2) return "SECONDARY";
                return "DISABLED";
            }
        }

        public string KeyText
        {
            get
            {
                if (IsCached) return "Saved; sync required";
                if (!HasPskLength) return "Unknown";
                if (PskLength == 0) return "None";
                if (PskLength == 1) return "Default";
                if (PskLength == 16) return "AES128";
                if (PskLength == 32) return "AES256";
                return PskLength.ToString() + " bytes";
            }
        }

        public override string ToString()
        {
            return (Name.Length == 0 ? "Channel " + Index.ToString() : Name) + " [" + Index.ToString() + "]";
        }
    }

    public sealed class NodeRecord
    {
        public NodeInfo Node;
        public readonly TelemetryInfo Telemetry = new TelemetryInfo();
        public DateTime FirstSeen;
        public DateTime LastSeen;
        public int TimesSeen;
        public int BestRssi;
        public bool HasBestRssi;
        public float BestSnr;
        public bool HasBestSnr;
        public double BestDistanceMeters;
        public bool HasBestDistance;
        public MeshCoreContactInfo MeshCoreContact;
        public bool Favorite;
        public string EntityKind = "";
        public DateTime LastMessageAt = DateTime.MinValue;
        public ContactRow ContactRow;

        public void Update(NodeInfo node, NodeInfo localNode)
        {
            DateTime now = DateTime.Now;
            if (TimesSeen == 0) FirstSeen = now;
            LastSeen = now;
            TimesSeen++;
            Node = node;

            if (node.HasSnr && (!HasBestSnr || node.Snr > BestSnr))
            {
                BestSnr = node.Snr;
                HasBestSnr = true;
            }

            double distance;
            if (TryDistanceMeters(node, localNode, out distance) && (!HasBestDistance || distance < BestDistanceMeters))
            {
                BestDistanceMeters = distance;
                HasBestDistance = true;
            }
        }

        public void UpdateTelemetry(TelemetryInfo telemetry, bool hasRssi, int rssi, bool hasSnr, float snr)
        {
            DateTime now = DateTime.Now;
            if (TimesSeen == 0) FirstSeen = now;
            LastSeen = now;
            TimesSeen++;
            if (telemetry != null) Telemetry.Merge(telemetry);
            if (hasRssi && (!HasBestRssi || rssi > BestRssi))
            {
                BestRssi = rssi;
                HasBestRssi = true;
            }
            if (hasSnr && (!HasBestSnr || snr > BestSnr))
            {
                BestSnr = snr;
                HasBestSnr = true;
            }
        }

        public static bool TryDistanceMeters(NodeInfo a, NodeInfo b, out double meters)
        {
            meters = 0;
            if (a == null || b == null || !a.HasPosition || !b.HasPosition) return false;
            double lat1 = a.LatitudeI / 10000000.0 * Math.PI / 180.0;
            double lat2 = b.LatitudeI / 10000000.0 * Math.PI / 180.0;
            double dlat = lat2 - lat1;
            double dlon = (b.LongitudeI - a.LongitudeI) / 10000000.0 * Math.PI / 180.0;
            double sinLat = Math.Sin(dlat / 2.0);
            double sinLon = Math.Sin(dlon / 2.0);
            double h = sinLat * sinLat + Math.Cos(lat1) * Math.Cos(lat2) * sinLon * sinLon;
            double c = 2.0 * Math.Atan2(Math.Sqrt(h), Math.Sqrt(1.0 - h));
            meters = 6371000.0 * c;
            return true;
        }
    }

    public sealed class TelemetryInfo
    {
        public DateTime LastTelemetry = DateTime.MinValue;
        public readonly Hashtable Values = new Hashtable();

        public bool HasAny { get { return Values.Count > 0; } }

        public void Set(string key, string value)
        {
            if (value == null || value.Length == 0) return;
            Values[key] = value;
            LastTelemetry = DateTime.Now;
        }

        public void Merge(TelemetryInfo other)
        {
            if (other == null) return;
            foreach (DictionaryEntry entry in other.Values) Values[entry.Key] = entry.Value;
            if (other.LastTelemetry > LastTelemetry) LastTelemetry = other.LastTelemetry;
        }

        public string Get(string key)
        {
            object value = Values[key];
            return value == null ? "" : value.ToString();
        }
    }

    public sealed class RadioSnapshot
    {
        public uint LocalNodeNumber;
        public uint ExpectedNodeCount;
        public bool ConfigurationComplete;
    }

    public sealed class RadioConfigInfo
    {
        // Whole protobuf snapshots preserve options that this UI does not edit.
        public byte[] RawDeviceConfig, RawLoraConfig;
        public byte[] RawPositionConfig;
        public bool HasRole;
        public int Role;
        public bool HasRegion;
        public int Region;
        public bool HasModemPreset;
        public int ModemPreset;
        public bool HasHopLimit;
        public int HopLimit;
        public bool HasPositionBroadcastSecs;
        public int PositionBroadcastSecs;
        public bool HasGpsUpdateInterval;
        public int GpsUpdateInterval;
        public bool HasSmartPosition;
        public bool SmartPosition;
        public bool HasFixedPosition;
        public bool FixedPosition;
        public bool HasGpsMode;
        public int GpsMode;

        public bool HasAny
        {
            get
            {
                return HasRole || HasRegion || HasModemPreset || HasHopLimit ||
                    HasPositionBroadcastSecs || HasGpsUpdateInterval || HasSmartPosition || HasFixedPosition || HasGpsMode;
            }
        }
    }
}
