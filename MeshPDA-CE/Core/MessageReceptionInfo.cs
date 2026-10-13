using System;
using System.Globalization;

namespace MeshPDACE.Core
{
    // Per-message facts from the inbox frame, never a contact's current route.
    internal sealed class MessageReceptionInfo
    {
        public int Path = -2;
        public int TextType = -1;
        public uint PacketId;
        public bool HasSnr, HasRssi;
        public float Snr;
        public int Rssi;
        public string ReceiptFingerprint = "";
        public int InboxObservations = 1;

        public void ObserveDuplicate(MeshCoreMessageFrame frame)
        {
            if (InboxObservations < 9999) InboxObservations++;
            // Keep the first route/signal observation. A richer replay may
            // supply SNR that the original v2 inbox envelope omitted.
            if (!HasSnr && frame.HasSnr) { HasSnr = true; Snr = frame.Snr; }
        }

        public static MessageReceptionInfo FromMeshCore(MeshCoreMessageFrame frame)
        {
            MessageReceptionInfo info = new MessageReceptionInfo();
            info.Path = frame.PathLength; info.TextType = frame.TextType;
            info.HasSnr = frame.HasSnr; info.Snr = frame.Snr; return info;
        }
        public static MessageReceptionInfo FromMeshtastic(FromRadioItem frame)
        {
            MessageReceptionInfo info = new MessageReceptionInfo();
            info.PacketId = frame.PacketId; info.HasSnr = frame.HasSnr; info.Snr = frame.Snr;
            info.HasRssi = frame.HasRssi; info.Rssi = frame.Rssi; return info;
        }
        public string RouteText
        {
            get
            {
                if (Path == -2) return "Not supplied";
                if (Path == -1) return "Direct / non-flood; repeaters not supplied";
                if (Path < 0 || Path > 191) return "Unknown path encoding";
                return "Flood; " + (Path & 63).ToString() + " hops; " + ((Path >> 6) + 1).ToString() + "B hashes";
            }
        }
        public string Store()
        {
            return Path.ToString(CultureInfo.InvariantCulture) + "|" + TextType.ToString(CultureInfo.InvariantCulture) + "|" +
                PacketId.ToString(CultureInfo.InvariantCulture) + "|" + (HasSnr ? "1" : "0") + "|" +
                Snr.ToString("R", CultureInfo.InvariantCulture) + "|" + (HasRssi ? "1" : "0") + "|" + Rssi.ToString(CultureInfo.InvariantCulture) + "|" +
                ReceiptFingerprint + "|" + InboxObservations.ToString(CultureInfo.InvariantCulture);
        }
        public static MessageReceptionInfo Restore(string value)
        {
            try
            {
                string[] f = value.Split('|'); if ((f.Length != 7 && f.Length != 9) || (f[3] != "0" && f[3] != "1") || (f[5] != "0" && f[5] != "1")) return null;
                MessageReceptionInfo info = new MessageReceptionInfo();
                info.Path = int.Parse(f[0], CultureInfo.InvariantCulture); info.TextType = int.Parse(f[1], CultureInfo.InvariantCulture);
                info.PacketId = uint.Parse(f[2], NumberStyles.Integer);
                info.HasSnr = f[3] == "1"; info.Snr = float.Parse(f[4], CultureInfo.InvariantCulture);
                info.HasRssi = f[5] == "1"; info.Rssi = int.Parse(f[6], CultureInfo.InvariantCulture);
                if (f.Length == 9)
                {
                    info.ReceiptFingerprint = f[7]; info.InboxObservations = int.Parse(f[8], CultureInfo.InvariantCulture);
                    if (info.InboxObservations < 1 || info.InboxObservations > 9999 || (f[7].Length != 0 && f[7].Length != 64)) return null;
                    foreach (char c in f[7]) if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f'))) return null;
                }
                if (info.Path < -2 || info.Path > 255 || info.TextType < -1 || info.TextType > 255 || float.IsNaN(info.Snr) || float.IsInfinity(info.Snr)) return null;
                return info;
            }
            catch { return null; }
        }
        public static DateTime LatestHeard(DateTime advert, DateTime message, DateTime telemetry)
        { return advert > message ? (advert > telemetry ? advert : telemetry) : (message > telemetry ? message : telemetry); }
    }
}
