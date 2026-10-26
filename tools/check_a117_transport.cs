using System;
using System.Collections;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Text;
using MeshPDACE;
using MeshPDACE.Core;

// Synthetic protocol bytes only. This transport never opens a port or sends RF.
namespace MeshPDACE.Core
{
    internal sealed class TcpTransport
    {
        public static readonly ArrayList Writes = new ArrayList();
        public void WriteFrame(byte[] frame) { Writes.Add(frame); }
        public void Connect(string host, int port) { }
        public void Connect(SerialPort port) { }
        public void Close() { }
        public byte[] ReadFrame() { throw new InvalidOperationException("Synthetic transport"); }
    }
}

class CheckA117Transport
{
    static int checks;
    static void Check(bool value, string label) { checks++; if (!value) throw new Exception(label); }
    static object Get(object obj, string name) { return obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(obj); }
    static void Set(object obj, string name, object value) { obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(obj, value); }
    static void Call(object obj, string name, params object[] args) { obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, args); }
    static byte[] Join(params byte[][] parts) { MemoryStream s = new MemoryStream(); foreach (byte[] p in parts) s.Write(p, 0, p.Length); return s.ToArray(); }
    static void Var(Stream s, uint value) { while (value >= 128) { s.WriteByte((byte)(value | 128)); value >>= 7; } s.WriteByte((byte)value); }
    static byte[] Number(int field, uint value) { MemoryStream s = new MemoryStream(); Var(s, (uint)(field << 3)); Var(s, value); return s.ToArray(); }
    static byte[] BytesField(int field, byte[] value) { MemoryStream s = new MemoryStream(); Var(s, (uint)((field << 3) | 2)); Var(s, (uint)value.Length); s.Write(value, 0, value.Length); return s.ToArray(); }
    static byte[] Text(int field, string value) { return BytesField(field, Encoding.UTF8.GetBytes(value)); }
    static byte[] Bytes(byte[] raw, int wanted) { ProtoReader r = new ProtoReader(raw); int f, w; while (r.ReadTag(out f, out w)) { if (f == wanted && w == 2) return r.ReadBytes(); r.Skip(w); } return null; }
    static uint Value(byte[] raw, int wanted) { ProtoReader r = new ProtoReader(raw); int f, w; while (r.ReadTag(out f, out w)) { if (f == wanted && w == 0) return (uint)r.ReadVarint(); r.Skip(w); } return 0; }
    static byte[] Admin(int index) { return Bytes(Bytes(Bytes((byte[])TcpTransport.Writes[index], 1), 4), 2); }
    static RadioClient Ready()
    {
        TcpTransport.Writes.Clear(); RadioClient r = new RadioClient();
        object s = Activator.CreateInstance(typeof(RadioClient).GetNestedType("Session", BindingFlags.NonPublic), true);
        Set(s, "Id", 1); Set(r, "session", s); Set(r, "generation", 1); Set(r, "localNodeNumber", 22u); return r;
    }
    static FromRadioItem Config(int field, byte[] raw) { return MeshtasticCodec.DecodeFromRadio(BytesField(5, BytesField(field, raw))); }
    static void Snapshot(RadioClient r, string name, string shortName, int role, int region, int preset, int hops)
    {
        NodeInfo node = new NodeInfo(); node.Number = 22; node.LongName = name; node.ShortName = shortName;
        node.RawUser = Join(Text(1, "!00000016"), Text(2, name), Text(3, shortName), Number(6, 1), Number(9, 1), BytesField(20, new byte[] { 42 }));
        FromRadioItem owner = new FromRadioItem(); owner.Kind = FromRadioKind.Node; owner.Node = node; Call(r, "CacheNodeSettingsSnapshot", owner);
        Call(r, "CacheNodeSettingsSnapshot", Config(1, Join(Number(1, (uint)role), Number(7, 123), BytesField(20, new byte[] { 7 }))));
        Call(r, "CacheNodeSettingsSnapshot", Config(6, Join(Number(1, 1), Number(2, (uint)preset), Number(7, (uint)region), Number(8, (uint)hops), Number(9, 1), Number(10, 17), BytesField(23, new byte[] { 8 }))));
    }
    static FromRadioItem Channel(RadioClient r, int index, bool key)
    {
        FromRadioItem i = new FromRadioItem(); i.Kind = FromRadioKind.AdminChannel; i.Number = i.ToNode = 22;
        object plan = Get(r, "pendingNodeSettings"); i.RequestId = plan == null ? (uint)Get(r, "channelReadRequestId") : (uint)Get(plan, "ReadId");
        i.Channel = new ChannelInfo(); i.Channel.Index = index; i.Channel.Role = 2; i.Channel.Name = "demo";
        i.Channel.RawChannelBytes = Join(Number(1, (uint)index), BytesField(2, Join(BytesField(2, new byte[] { 1 }), Text(3, "demo"))), Number(3, 2));
        i.Channel.Psk = new byte[] { 1 }; if (key) i.SessionPasskey = new byte[] { 11, 12, 13 }; return i;
    }
    static void Complete(RadioClient r) { Set(r, "configRequestPending", false); Call(r, "ObserveNodeSettingsOperation", new FromRadioItem(), true); }
    static void Main()
    {
        Check(MeshtasticCodec.EncodeTextMessage(33, 1, new string('x', 233)).Length > 233, "233-byte text is valid despite protobuf overhead");
        bool tooLong = false; try { MeshtasticCodec.EncodeTextMessage(33, 1, new string('x', 234)); } catch (ArgumentException) { tooLong = true; }
        Check(tooLong, "234-byte ASCII text is rejected before transport writes");
        tooLong = false; try { MeshtasticCodec.EncodeTextMessage(33, 1, new string('\u00e9', 117)); } catch (ArgumentException) { tooLong = true; }
        Check(tooLong, "UTF-8 bytes, not UTF-16 character count, enforce the radio limit");
        RadioClient invalid = Ready(); tooLong = false;
        try { invalid.ApplyNodeSettings(new string('\u00e9', 13), "OK", 0, 3, 0, 3); } catch (ArgumentException) { tooLong = true; }
        Check(tooLong && TcpTransport.Writes.Count == 0 && invalid.CanReadLocalConfig, "Overlong UTF-8 owner name is rejected before any transport operation"); invalid.Stop();
        invalid = Ready(); tooLong = false;
        try { invalid.ApplyNodeSettings("Valid", new string('\u00e9', 3), 0, 3, 0, 3); } catch (ArgumentException) { tooLong = true; }
        Check(tooLong && TcpTransport.Writes.Count == 0 && invalid.CanReadLocalConfig, "Four-character UI limit cannot bypass four-byte short-name limit"); invalid.Stop();
        MeshtasticCodec.ValidateOwnerNames(new string('\u00e9', 12), new string('\u00e9', 2));
        Check(true, "Exact UTF-8 owner-name boundaries remain supported");
        RadioClient timedConfig = Ready(); timedConfig.RequestConfig();
        Set(timedConfig, "configRequestTick", unchecked(Environment.TickCount - 61000)); timedConfig.PollAdminOperationTimeout();
        Check(!timedConfig.IsConnected && !timedConfig.CanReadLocalConfig && Get(timedConfig, "adminOperationDeadline") == null, "Missing configuration completion retires the partial session and disposes its watchdog");
        bool disconnectedSend = false; try { timedConfig.SendText(33, "must not transmit"); } catch (InvalidOperationException) { disconnectedSend = true; }
        Check(disconnectedSend && TcpTransport.Writes.Count == 1, "A timed-out snapshot cannot release the text-send guard"); timedConfig.Stop();
        FromRadioItem compressed = MeshtasticCodec.DecodeFromRadio(BytesField(2, BytesField(4, Join(Number(1, 7), BytesField(2, new byte[] { 255, 0, 128, 112, 105, 110, 103 })))));
        Check(compressed.Kind == FromRadioKind.UnsupportedText && compressed.PortNum == 7 && compressed.Text.IndexOf("not supported") >= 0, "Compressed bytes are an explicit unsupported message, never chat or auto-reply text");
        RadioConfigInfo zero = Config(1, new byte[0]).Config;
        Check(zero.HasRole && zero.Role == 0 && zero.RawDeviceConfig != null, "Complete empty Device message means CLIENT, not unknown");
        zero = Config(6, new byte[0]).Config;
        Check(zero.HasRegion && zero.HasModemPreset && zero.HasHopLimit && zero.Region == 0 && zero.ModemPreset == 0 && zero.HopLimit == 0, "Complete empty LoRa message resets proto3 zero defaults");

        RadioClient r = Ready(); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4);
        Check(TcpTransport.Writes.Count == 1 && !r.CanReadLocalConfig, "Settings starts with fresh read, not writes");
        Snapshot(r, "Old", "OLD", 2, 1, 7, 3); Complete(r);
        FromRadioItem auth = Channel(r, 0, true); auth.Number = 99;
        Call(r, "ObserveNodeSettingsOperation", auth, false); Check(TcpTransport.Writes.Count == 2, "Remote admin response cannot authorize local changes");
        auth = Channel(r, 0, true); Call(r, "ObserveNodeSettingsOperation", auth, false);
        Check(TcpTransport.Writes.Count == 8, "One full owner/device/LoRa transaction plus readback");
        for (int i = 2; i <= 6; i++) Check(ChannelKey.Same(Bytes(Admin(i), 101), new byte[] { 11, 12, 13 }), "Every transaction command carries the session passkey");
        byte[] ownerRaw = Bytes(Admin(3), 32), device = Bytes(Bytes(Admin(4), 34), 1), lora = Bytes(Bytes(Admin(5), 34), 6);
        Check(Value(ownerRaw, 6) == 1 && Value(ownerRaw, 9) == 1 && Bytes(ownerRaw, 20)[0] == 42, "Owner edit keeps license, unmessagable and future fields");
        Check(Value(device, 1) == 0 && Value(device, 7) == 123 && Bytes(device, 20)[0] == 7, "Role edit keeps unrelated device fields");
        Check(Value(lora, 7) == 3 && Value(lora, 8) == 4 && Value(lora, 2) == 0 && Value(lora, 9) == 1 && Value(lora, 10) == 17 && Bytes(lora, 23)[0] == 8, "Region/preset/hops are merged once, keeping TX settings and future fields");
        Check(r.Status.IndexOf("awaiting readback") >= 0, "Transmission alone never claims settings verified");
        Snapshot(r, "New", "NEW", 0, 3, 0, 4); Complete(r);
        Check(r.Status.IndexOf("verified by fresh") >= 0 && r.CanReadLocalConfig, "Matching fresh settings readback completes operation"); r.Stop();

        r = Ready(); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4); Complete(r);
        Check(TcpTransport.Writes.Count == 1 && r.CanReadLocalConfig && r.Status.IndexOf("incomplete") >= 0, "Incomplete fresh snapshot writes nothing and releases operation"); r.Stop();
        r = Ready(); Snapshot(r, "Old", "OLD", 2, 1, 7, 3); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4); Complete(r);
        Check(TcpTransport.Writes.Count == 1 && r.Status.IndexOf("incomplete") >= 0, "A stale cached snapshot cannot substitute for the fresh read"); r.Stop();
        r = Ready(); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4); Snapshot(r, "Old", "OLD", 2, 1, 7, 3); Complete(r);
        Call(r, "ObserveNodeSettingsOperation", Channel(r, 0, false), false);
        Check(TcpTransport.Writes.Count == 2 && r.CanReadLocalConfig && r.Status.IndexOf("missing secure") >= 0, "Missing authorization key prevents every settings write"); r.Stop();
        r = Ready(); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4); Snapshot(r, "Old", "OLD", 2, 1, 7, 3); Complete(r);
        Call(r, "ObserveNodeSettingsOperation", Channel(r, 0, true), false); Snapshot(r, "Old", "OLD", 2, 1, 7, 3); Complete(r);
        Check(r.CanReadLocalConfig && r.Status.IndexOf("mismatch") >= 0, "A mismatching settings readback never reports success"); r.Stop();
        r = Ready(); r.ApplyNodeSettings("New", "NEW", 0, 3, 0, 4); Set(Get(r, "pendingNodeSettings"), "Tick", unchecked(Environment.TickCount - 61000)); r.PollAdminOperationTimeout();
        Check(r.CanReadLocalConfig && r.Status.IndexOf("timed out") >= 0, "Settings timeout releases busy state even without incoming traffic"); r.Stop();

        r = Ready(); r.UpdateMeshtasticChannel(1, "demo", new byte[] { 1 }); Set(r, "channelOperationTick", unchecked(Environment.TickCount - 61000)); r.PollAdminOperationTimeout();
        Check(r.CanReadLocalConfig && r.Status.IndexOf("timed out") >= 0, "Missing channel response times out"); r.RequestConfig(); r.Stop();
        r = Ready(); r.UpdateMeshtasticChannel(1, "demo", new byte[] { 1 });
        FromRadioItem failed = new FromRadioItem(); failed.Kind = FromRadioKind.Routing; failed.Number = failed.ToNode = 22; failed.HasRoutingError = true; failed.RoutingError = 33; failed.RequestId = 123;
        Call(r, "ObserveChannelOperationFailure", failed); Check(!r.CanReadLocalConfig, "Unrelated NAK cannot cancel channel operation");
        failed.RequestId = (uint)Get(r, "channelReadRequestId"); Call(r, "ObserveChannelOperationFailure", failed);
        Check(r.CanReadLocalConfig && r.Status.IndexOf("rejected") >= 0, "Correlated NAK releases channel operation"); r.Stop();
        r = Ready(); r.UpdateMeshtasticChannel(1, "demo", new byte[] { 1 }); failed = new FromRadioItem();
        failed.Kind = FromRadioKind.QueueStatus; failed.PacketId = (uint)Get(r, "channelReadRequestId"); failed.QueueResult = 1;
        Call(r, "ObserveChannelOperationFailure", failed);
        Check(r.CanReadLocalConfig, "Correlated queue rejection also releases channel operation"); r.Stop();
        r = Ready(); r.UpdateMeshtasticChannel(1, "demo", new byte[] { 1 }); auth = Channel(r, 1, true); auth.RequestId++;
        Call(r, "ApplyPendingMeshtasticChannelWrite", auth); Check(TcpTransport.Writes.Count == 1, "Unrelated channel response cannot cause a write");
        auth = Channel(r, 1, true); Call(r, "ApplyPendingMeshtasticChannelWrite", auth);
        Check(TcpTransport.Writes.Count == 5, "Channel write waits for correlated fresh readback");
        Set(r, "channelOperationTick", unchecked(Environment.TickCount - 61000)); r.PollAdminOperationTimeout();
        Check(r.CanReadLocalConfig, "Missing channel verification also releases operation"); r.Stop();
        r = Ready(); r.UpdateMeshtasticChannel(1, "demo", new byte[] { 1 }); Call(r, "ApplyPendingMeshtasticChannelWrite", Channel(r, 1, true));
        Call(r, "VerifyPendingMeshtasticChannelWrite", Channel(r, 1, false));
        Check(r.CanReadLocalConfig && r.Status.IndexOf("verified on node") >= 0 && Get(r, "adminOperationDeadline") == null, "Verified channel readback disposes the deadline and releases configuration"); r.Stop();
        Console.WriteLine("A117 synthetic transport checks passed: " + checks);
    }
}
