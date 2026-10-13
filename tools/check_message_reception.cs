using System;
using System.Globalization;
using MeshPDACE.Core;
class CheckMessageReception
{
    static int checks;
    static void Check(bool value, string label) { checks++; if (!value) throw new Exception(label); }
    static void Main()
    {
        MeshCoreMessageFrame frame = new MeshCoreMessageFrame(); frame.PathLength = 66; frame.TextType = 0; frame.HasSnr = true; frame.Snr = -3.25f;
        MessageReceptionInfo mc = MessageReceptionInfo.FromMeshCore(frame);
        Check(mc.RouteText == "Flood; 2 hops; 2B hashes", "packed two-byte hops");
        Check(!mc.HasRssi && mc.HasSnr && mc.Snr == -3.25f, "MC supplies SNR without invented RSSI");
        MeshCoreMessageFrame replay = new MeshCoreMessageFrame(); replay.HasSnr = true; replay.Snr = 4; replay.PathLength = 129;
        mc.ObserveDuplicate(replay);
        Check(mc.InboxObservations == 2 && mc.Path == 66 && mc.Snr == -3.25f, "replay keeps initial route/signal");
        MessageReceptionInfo v2 = new MessageReceptionInfo(); v2.ObserveDuplicate(replay);
        Check(v2.HasSnr && v2.Snr == 4 && v2.InboxObservations == 2, "richer replay supplies missing SNR");
        v2.InboxObservations = 9999; v2.ObserveDuplicate(replay); Check(v2.InboxObservations == 9999, "observation count bounded");
        mc.ReceiptFingerprint = new string('a',64);
        Check(MessageReceptionInfo.Restore(mc.Store()).ReceiptFingerprint == mc.ReceiptFingerprint, "identity recovery for replay enrichment");
        frame.PathLength = 128; Check(MessageReceptionInfo.FromMeshCore(frame).RouteText == "Flood; 0 hops; 3B hashes", "three-byte zero-hop flood");
        frame.PathLength = -1; Check(MessageReceptionInfo.FromMeshCore(frame).RouteText.StartsWith("Direct / non-flood"), "direct count unknown");
        frame.PathLength = 192; Check(MessageReceptionInfo.FromMeshCore(frame).RouteText == "Unknown path encoding", "reserved hash width");
        FromRadioItem item = new FromRadioItem(); item.PacketId = 0xabcdef12; item.HasRssi = true; item.Rssi = -91;
        MessageReceptionInfo mt = MessageReceptionInfo.FromMeshtastic(item);
        Check(mt.HasRssi && mt.Rssi == -91 && !mt.HasSnr && mt.PacketId == item.PacketId && mt.RouteText == "Not supplied", "MT supplied values and absent route");
        item.HasSnr = true; item.Snr = 0; Check(MessageReceptionInfo.FromMeshtastic(item).HasSnr, "zero SNR is present");
        CultureInfo saved = System.Threading.Thread.CurrentThread.CurrentCulture;
        try { System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("cs-CZ");
            Check(MessageReceptionInfo.Restore(mc.Store()).Store() == mc.Store(), "MC culture-independent sidecar roundtrip");
            Check(MessageReceptionInfo.Restore(mt.Store()).Store() == mt.Store(), "MT sidecar roundtrip");
        } finally { System.Threading.Thread.CurrentThread.CurrentCulture = saved; }
        Check(MessageReceptionInfo.Restore("-2|-1|0|0|NaN|0|0") == null, "NaN rejected");
        Check(MessageReceptionInfo.Restore("-2|-1|0|0|Infinity|0|0") == null, "infinity rejected");
        Check(MessageReceptionInfo.Restore("oops") == null, "malformed sidecar");
        Check(MessageReceptionInfo.Restore("999|-1|0|0|0|0|0") == null, "path range");
        DateTime advert = new DateTime(2026,10,13,9,0,0), message = advert.AddMinutes(4), telemetry = advert.AddMinutes(2);
        Check(MessageReceptionInfo.LatestHeard(advert,message,telemetry) == message, "received DM newer than advert");
        Check(MessageReceptionInfo.LatestHeard(message,advert,telemetry) == message, "later advert retained");
        Check(MessageReceptionInfo.LatestHeard(advert,DateTime.MinValue,message) == message, "telemetry reception");
        Check(MessageReceptionInfo.LatestHeard(DateTime.MinValue,DateTime.MinValue,DateTime.MinValue) == DateTime.MinValue, "unknown stays unknown");
        // V3 channel frames carry packed path bytes, including 3B values above 127.
        foreach (byte path in new byte[] { 0, 66, 128, 191, 255 })
        {
            byte[] wire = new byte[] { 17, 243, 0, 0, 1, path, 0, 1, 0, 0, 0, 65 };
            MeshCoreMessageFrame parsed = MeshCoreProtocol.ParseMessage(wire);
            Check(parsed != null && parsed.PathLength == (path == 255 ? -1 : path), "channel packed path " + path);
            Check(parsed.HasSnr && parsed.Snr == -3.25f, "signed SNR remains signed " + path);
            byte[] dm = new byte[] { 16, 243, 0, 0, 1,2,3,4,5,6, path, 0, 1,0,0,0,65 };
            Check(MeshCoreProtocol.ParseMessage(dm).PathLength == (path == 255 ? -1 : path), "private packed path " + path);
        }
        Console.WriteLine("Production message reception facts, packed paths, timestamps and recovery passed: " + checks);
    }
}
