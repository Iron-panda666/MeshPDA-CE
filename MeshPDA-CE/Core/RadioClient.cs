using System;
using System.Collections;
using System.IO.Ports;
using System.Threading;

namespace MeshPDACE.Core
{
    internal sealed class BridgeHealthEventArgs : EventArgs
    {
        public readonly byte[] Payload; public readonly int SessionId;
        public BridgeHealthEventArgs(byte[] payload,int sessionId) {Payload=payload;SessionId=sessionId;}
    }
    internal sealed class FromRadioEventArgs : EventArgs
    {
        public readonly FromRadioItem Item;
        public readonly int SessionId;
        public readonly int PayloadLength;
        public FromRadioEventArgs(FromRadioItem item, int sessionId, int payloadLength)
        { Item = item; SessionId = sessionId; PayloadLength = payloadLength; }
    }

    internal sealed class RadioStatusEventArgs : EventArgs
    {
        public readonly int SessionId;
        public readonly string Status;
        public RadioStatusEventArgs(int sessionId, string status) { SessionId = sessionId; Status = status; }
    }

    internal sealed partial class RadioClient
    {
        private TcpTransport transport = new TcpTransport();
        private sealed class Session
        {
            public readonly TcpTransport Transport = new TcpTransport();
            public string Host;
            public int Port, Id;
            public SerialPort Serial;
            public bool AutoReconnect = true;
            public volatile bool Stopped;
            public volatile string Stage = "created";
            public volatile int FramesReceived;
        }
        private Session session;
        private int generation;
        private Thread worker;
        private uint nonce;
        private uint localNodeNumber;
        private uint packetCounter;
        private readonly object sendLock = new object();
        private bool configRequestPending;
        private int configRequestTick;
        private int pendingPositionPrecision = -1;
        private readonly ArrayList pendingPrecisionChannels = new ArrayList();
        private bool pendingPrecisionVerify;
        private int positionOperationTick;
        private byte[] latestPositionConfig;
        private byte[] latestDeviceConfig, latestLoraConfig, latestOwner;
        private string latestOwnerLongName, latestOwnerShortName;
        private int latestDeviceRole, latestRegion, latestPreset, latestHops;
        private NodeSettingsPlan pendingNodeSettings;
        private sealed class NodeSettingsPlan
        {
            public uint Node, ReadId;
            public int Session, Stage, Tick, Role, Region, Preset, Hops;
            public string LongName, ShortName;
            public readonly ArrayList Requests = new ArrayList();
        }
        private Timer adminOperationDeadline;
        private int channelOperationTick;
        private uint channelReadRequestId;
        private readonly ArrayList channelOperationRequests = new ArrayList();
        private PositionWritePlan pendingPositionPlan,expectedPositionReadback;
        private RadioConfigInfo positionReadbackConfig;
        private sealed class PositionWritePlan
        {
            public int Broadcast,GpsMode,GpsInterval,Altitude;
            public bool Smart,Fixed,SetFixed;
            public double Latitude,Longitude;
            public byte[] Original,Passkey;
        }
        private int pendingChannelWriteIndex = -1;
        private bool pendingChannelWriteDelete;
        private bool pendingChannelWriteCreate;
        private string pendingChannelWriteName = "";
        private byte[] pendingChannelWritePsk;
        private int pendingChannelVerifyIndex = -1;
        private bool pendingChannelVerifyDelete;
        private string pendingChannelVerifyName = "";
        private byte[] pendingChannelVerifyPsk;

        public event EventHandler StatusChanged;
        public event EventHandler ItemReceived;
        public event EventHandler BridgeHealthReceived;
        public string Status = "Disconnected";
        public uint LocalNodeNumber { get { return localNodeNumber; } }
        public int SessionId { get { return generation; } }
        public uint ConfigurationNonce { get { return nonce; } }
        public bool IsConnected { get { return session!=null && !session.Stopped && localNodeNumber!=0; } }
        public bool CanReadLocalConfig { get { return session!=null && !session.Stopped && localNodeNumber!=0 && !configRequestPending && nodeCleanupPhase==0 && pendingPositionPrecision<0 && pendingChannelWriteIndex<0 && pendingChannelVerifyIndex<0 && expectedPositionReadback==null && pendingNodeSettings==null; } }
        public string Diagnostics
        {
            get
            {
                Session current = session;
                return current == null ? "none" : "session=" + current.Id.ToString() +
                    " stage=" + current.Stage + " rx_frames=" + current.FramesReceived.ToString();
            }
        }

        public void Start(string host, int port)
        { Start(host, port, true); }

        public void Start(string host, int port, bool autoReconnect)
        {
            Stop();
            Session next = new Session();
            next.Host = host; next.Port = port;
            next.AutoReconnect = autoReconnect;
            StartSession(next);
        }

        public void StartSerial(SerialPort port)
        {
            Stop();
            Session next = new Session();
            next.Serial = port;
            StartSession(next);
        }

        private void StartSession(Session next)
        {
            lock (sendLock)
            {
                next.Id = ++generation;
                session = next;
                transport = next.Transport;
                localNodeNumber = 0;
                configRequestPending = false;
                pendingPositionPrecision = -1;
                ClearPositionOperation();latestPositionConfig=null;
                ClearNodeSettingsOperation(null); ClearSettingsSnapshot();
                pendingPrecisionChannels.Clear();
                ClearPendingChannelOperations();
            }
            worker = new Thread(new ThreadStart(delegate { Run(next); }));
            // Leave Thread.IsBackground alone. Some WM 5/6 .NET CF 3.5 runtimes,
            // including Dolphin devices, lack it and throw MissingMethodException
            // before the transport even gets started.
            worker.Start();
        }

        public void Stop()
        {
            lock (sendLock)
            {
                ++generation;
                if (session != null) session.Stopped = true;
                localNodeNumber = 0;
                ClearPositionOperation();latestPositionConfig=null;configRequestPending=false;
                ClearNodeSettingsOperation("Settings verification stopped with the session; reload before retrying."); ClearSettingsSnapshot();
                ClearPendingChannelOperations();
            }
            transport.Close();
            try { if (session != null && session.Serial != null) session.Serial.Close(); } catch { }
            if (worker != null && worker != Thread.CurrentThread)
            {
                worker.Join(1500);
                worker = null;
            }
            SetStatus("Disconnected");
        }

        private void Run(Session current)
        {
            current.Stage = "worker_started";
            bool firstAttempt = true;
            while (!current.Stopped)
            {
                try
                {
                    lock (sendLock)
                    {
                        if (current.Stopped || current.Id != generation) break;
                        // A TCP reconnect starts a new radio session too.
                        // Events already waiting for the UI keep their old ID.
                        if (!firstAttempt) current.Id = ++generation;
                        firstAttempt = false;
                        localNodeNumber = 0;
                    }
                    SetSessionStatus(current, "Connecting " + (current.Serial == null ? current.Host + ":" + current.Port.ToString() : "Bluetooth SPP"));
                    if (current.Serial == null) current.Transport.Connect(current.Host, current.Port);
                    else current.Transport.Connect(current.Serial);
                    lock (sendLock)
                    {
                        if (current.Stopped || current.Id != generation) break;
                        nonce = unchecked((uint)Environment.TickCount);
                        if (nonce == 0) nonce = 1;
                        current.Stage = "sending_config_request";
                        current.Transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                        configRequestPending = true; configRequestTick = Environment.TickCount;
                        StartAdminOperationDeadline();
                        SetSessionStatus(current, "Connected, loading configuration");
                    }
                    while (!current.Stopped)
                    {
                        current.Stage = "reading_frame";
                        byte[] payload = current.Transport.ReadFrame();
                        current.FramesReceived++;
                        BridgeHealth probe = new BridgeHealth();
                        PollPositionOperationTimeout();
                        PollNodeCleanupTimeout();
                        if (probe.Observe(payload,true,Environment.TickCount))
                        {
                            EventHandler healthHandler=BridgeHealthReceived;
                            if(!current.Stopped && current.Id==generation && healthHandler!=null)
                                healthHandler(this,new BridgeHealthEventArgs(payload,current.Id));
                            continue;
                        }
                        current.Stage = "decoding_frame";
                        FromRadioItem item = MeshtasticCodec.DecodeFromRadio(payload);
                        lock (sendLock)
                        {
                            if (current.Stopped || current.Id != generation) break;
                            if (item.Kind == FromRadioKind.MyInfo) localNodeNumber = item.Number;
                            CacheNodeSettingsSnapshot(item);
                            if(item.Kind==FromRadioKind.Config && item.Config!=null && item.Config.RawPositionConfig!=null){latestPositionConfig=CopyBytes(item.Config.RawPositionConfig);if(expectedPositionReadback!=null)positionReadbackConfig=item.Config;}
                            bool configComplete = item.Kind == FromRadioKind.ConfigComplete && item.Number == nonce;
                            if (configComplete) { configRequestPending = false; StopAdminOperationDeadlineIfIdle(); }
                            bool positionComplete=configComplete && expectedPositionReadback!=null;
                            if (item.Kind == FromRadioKind.AdminChannel)
                            {
                                ApplyPendingPositionPrecision(item);
                                bool writeHandled = ApplyPendingMeshtasticChannelWrite(item);
                                if (!writeHandled) VerifyPendingMeshtasticChannelWrite(item);
                            }
                            ObserveChannelOperationFailure(item);
                            OnItemReceived(item, current.Id, payload.Length);
                            ObserveNodeCleanup(item, payload, configComplete);
                            if (configComplete && nodeCleanupPhase == 0 && !Status.StartsWith("Node clear")) SetSessionStatus(current, "Connected");
                            // Keep the verified result visible after the transport's
                            // generic synchronization status has been delivered.
                            if(positionComplete)VerifyPositionReadback();
                            ObserveNodeSettingsOperation(item, configComplete);
                        }
                    }
                }
                catch (Exception ex)
                {
                    current.Stage = "failed:" + ex.GetType().Name + ":" + ex.Message;
                    if (!current.Stopped) SetSessionStatus(current, "Connection failed: " + ex.Message);
                }
                finally
                {
                    current.Transport.Close();
                    lock (sendLock)
                    {
                        if (current.Id == generation)
                        {
                            localNodeNumber = 0;
                            configRequestPending = false;
                            ClearPositionOperation();latestPositionConfig=null;
                            ClearNodeSettingsOperation("Settings readback interrupted; result unverified. Reconnect and reload."); ClearSettingsSnapshot();
                            ClearPendingChannelOperations();
                        }
                    }
                }
                // Reopening SPP needs another PMB handshake first. Let CONNECT
                // do that before handing the COM port back to the binary reader.
                if (current.Serial != null || !current.AutoReconnect) break;
                for (int wait = 0; wait < 12 && !current.Stopped; wait++) Thread.Sleep(250);
            }
        }

        private void SetSessionStatus(Session current, string value)
        {
            lock (sendLock)
            {
                if (current.Stopped || current.Id != generation) return;
                Status = value;
                EventHandler handler = StatusChanged;
                if (handler != null) handler(this, new RadioStatusEventArgs(current.Id, value));
            }
        }
        public void SendBridgeHealth(byte[] payload,int sessionId)
        {
            lock(sendLock)
            {
                if(session==null || session.Stopped || sessionId!=generation) return;
                transport.WriteFrame(payload);
            }
        }

        public void ApplyNodeSettings(string longName, string shortName, int role, int region, int modemPreset, int hopLimit)
        {
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                if (!CanReadLocalConfig) throw new InvalidOperationException("Finish node synchronization before editing settings.");
                MeshtasticCodec.ValidateOwnerNames(longName, shortName);
                if (hopLimit < 1 || hopLimit > 7) throw new ArgumentOutOfRangeException("hopLimit");
                NodeSettingsPlan plan = new NodeSettingsPlan();
                plan.Node = localNodeNumber; plan.Session = session.Id;
                plan.LongName = longName; plan.ShortName = shortName; plan.Role = role;
                plan.Region = region; plan.Preset = modemPreset; plan.Hops = hopLimit;
                plan.Stage = 1; plan.Tick = Environment.TickCount; pendingNodeSettings = plan;
                ClearSettingsSnapshot();
                try {
                    nonce = NextPacketId(); configRequestPending = true; configRequestTick = Environment.TickCount;
                    transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                    StartAdminOperationDeadline();
                } catch { ClearNodeSettingsOperation(null); configRequestPending = false; throw; }
            }
            SetStatus("Config requested");
            SetStatus("Settings update: reading a fresh owner/device/LoRa snapshot");
        }

        private void ClearSettingsSnapshot()
        {
            latestDeviceConfig = latestLoraConfig = latestOwner = null;
            latestOwnerLongName = latestOwnerShortName = null;
            latestDeviceRole = latestRegion = latestPreset = latestHops = -1;
        }

        private void CacheNodeSettingsSnapshot(FromRadioItem item)
        {
            if (item.Kind == FromRadioKind.Config && item.Config != null) {
                if (item.Config.RawDeviceConfig != null) {
                    latestDeviceConfig = CopyBytes(item.Config.RawDeviceConfig); latestDeviceRole = item.Config.Role;
                }
                if (item.Config.RawLoraConfig != null) {
                    latestLoraConfig = CopyBytes(item.Config.RawLoraConfig);
                    latestRegion = item.Config.Region; latestPreset = item.Config.ModemPreset; latestHops = item.Config.HopLimit;
                }
            }
            if ((item.Kind == FromRadioKind.Node || item.Kind == FromRadioKind.UserInfo) && item.Node != null &&
                item.Node.Number == localNodeNumber && item.Node.RawUser != null) {
                latestOwner = CopyBytes(item.Node.RawUser);
                latestOwnerLongName = item.Node.LongName; latestOwnerShortName = item.Node.ShortName;
            }
        }

        private void ObserveNodeSettingsOperation(FromRadioItem item, bool configComplete)
        {
            NodeSettingsPlan plan = pendingNodeSettings;
            if (plan == null) return;
            if (plan.Session != generation || (localNodeNumber != 0 && plan.Node != localNodeNumber)) {
                ClearNodeSettingsOperation("Settings update stopped: node/session changed; result unverified."); return;
            }
            if (IsFailedAdminReply(item, plan.Requests)) {
                ClearNodeSettingsOperation("Settings update rejected by node; partial changes may have applied. Reload before retrying."); return;
            }
            if (plan.Stage == 1 && configComplete) {
                if (latestOwner == null || latestDeviceConfig == null || latestLoraConfig == null) {
                    ClearNodeSettingsOperation("Settings update stopped: incomplete owner/device/LoRa snapshot; nothing written."); return;
                }
                plan.ReadId = NextPacketId(); plan.Requests.Add(plan.ReadId); plan.Stage = 2; plan.Tick = Environment.TickCount;
                transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(plan.Node, plan.ReadId, 0));
                SetStatus("Settings update: requesting local authorization");
            }
            else if (plan.Stage == 2 && item.Kind == FromRadioKind.AdminChannel && item.Channel != null &&
                item.Number == plan.Node && item.ToNode == plan.Node && item.RequestId == plan.ReadId && item.Channel.Index == 0) {
                byte[] key = item.SessionPasskey;
                if (key == null || key.Length == 0) {
                    ClearNodeSettingsOperation("Settings update stopped: missing secure session key; nothing written."); return;
                }
                try {
                    uint begin = NextPacketId(), owner = NextPacketId(), device = NextPacketId(), lora = NextPacketId(), commit = NextPacketId();
                    byte[][] frames = new byte[][] {
                        MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeBeginEditSettings(plan.Node, begin), key),
                        MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeMergedOwner(plan.Node, owner, latestOwner, plan.LongName, plan.ShortName), key),
                        MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeMergedDeviceConfig(plan.Node, device, latestDeviceConfig, plan.Role), key),
                        MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeMergedLoraConfig(plan.Node, lora, latestLoraConfig, plan.Region, plan.Preset, plan.Hops), key),
                        MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeCommitEditSettings(plan.Node, commit), key)
                    };
                    foreach (uint id in new uint[] { begin, owner, device, lora, commit }) plan.Requests.Add(id);
                    plan.Stage = 3;
                    foreach (byte[] frame in frames) transport.WriteFrame(frame);
                    // Commit may restart the node. Until a fresh readback arrives,
                    // this is a submitted update, never a verified success.
                    ClearSettingsSnapshot(); plan.Stage = 4; plan.Tick = Environment.TickCount;
                    nonce = NextPacketId(); configRequestPending = true; configRequestTick = Environment.TickCount;
                    transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                    SetStatus("Settings submitted; awaiting readback (a node restart may require reconnecting)");
                } catch (Exception ex) {
                    ClearNodeSettingsOperation("Settings write/readback interrupted; result unverified: " + ex.Message);
                } finally { Array.Clear(key, 0, key.Length); }
            }
            else if (plan.Stage == 4 && configComplete) {
                bool matches = latestOwner != null && latestDeviceConfig != null && latestLoraConfig != null &&
                    latestOwnerLongName == plan.LongName && latestOwnerShortName == plan.ShortName && latestDeviceRole == plan.Role &&
                    latestRegion == plan.Region && latestPreset == plan.Preset && latestHops == plan.Hops;
                ClearNodeSettingsOperation(matches ? "Node settings verified by fresh readback" :
                    "Node settings readback mismatch; result unverified. Reload before retrying.");
            }
        }

        private void ClearNodeSettingsOperation(string result)
        {
            bool active = pendingNodeSettings != null;
            pendingNodeSettings = null;
            if (active) configRequestPending = false;
            StopAdminOperationDeadlineIfIdle();
            if (active && result != null) SetStatus(result);
        }

        private bool IsFailedAdminReply(FromRadioItem item, ArrayList requests)
        {
            if (item.Kind == FromRadioKind.QueueStatus)
                return item.PacketId != 0 && requests.Contains(item.PacketId) && item.QueueResult != 0;
            return item.Kind == FromRadioKind.Routing && item.Number == localNodeNumber && item.ToNode == localNodeNumber &&
                item.RequestId != 0 && requests.Contains(item.RequestId) &&
                item.HasRoutingError && item.RoutingError != 0;
        }

        private void StartAdminOperationDeadline()
        {
            if (adminOperationDeadline != null) return;
            adminOperationDeadline = new Timer(delegate(object state) {
                try { PollAdminOperationTimeout(); } catch { /* The UI may already be closing. */ }
            }, null, 1000, 1000);
        }

        private void StopAdminOperationDeadlineIfIdle()
        {
            if (configRequestPending || pendingNodeSettings != null || pendingChannelWriteIndex >= 0 || pendingChannelVerifyIndex >= 0) return;
            if (adminOperationDeadline != null) { adminOperationDeadline.Dispose(); adminOperationDeadline = null; }
        }

        public void PollAdminOperationTimeout()
        {
            lock (sendLock) {
                int now = Environment.TickCount;
                if (pendingNodeSettings != null && unchecked((uint)(now - pendingNodeSettings.Tick)) >= 60000)
                    ClearNodeSettingsOperation("Settings update timed out; result unverified. Reload before retrying.");
                if ((pendingChannelWriteIndex >= 0 || pendingChannelVerifyIndex >= 0) && unchecked((uint)(now - channelOperationTick)) >= 60000) {
                    ClearPendingChannelOperations();
                    SetStatus("Channel update timed out; partial changes may have applied. Reload before retrying.");
                }
                if (configRequestPending && unchecked((uint)(now - configRequestTick)) >= 60000) {
                    // A partial snapshot is not a ready session. Retire this stream
                    // instead of clearing the guard and allowing sends through it.
                    configRequestPending = false; localNodeNumber = 0;
                    ClearPositionOperation(); ClearNodeSettingsOperation(null); ClearPendingChannelOperations();
                    transport.Close(); StopAdminOperationDeadlineIfIdle();
                    SetStatus("Connection failed: node configuration timed out; reconnect and reload. Some settings may be unverified.");
                }
            }
        }

        private void ObserveChannelOperationFailure(FromRadioItem item)
        {
            if ((pendingChannelWriteIndex < 0 && pendingChannelVerifyIndex < 0) || !IsFailedAdminReply(item, channelOperationRequests)) return;
            ClearPendingChannelOperations();
            SetStatus("Channel update rejected by node; partial changes may have applied. Reload before retrying.");
        }

        public void RequestConfig()
        {
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                if (configRequestPending) return;
                if (session == null || session.Stopped || localNodeNumber == 0) throw new InvalidOperationException("Connect to a node before requesting configuration.");
                nonce = unchecked((uint)Environment.TickCount);
                if (nonce == 0) nonce = 1;
                transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                configRequestPending = true; configRequestTick = Environment.TickCount;
                StartAdminOperationDeadline();
            }
            SetStatus("Config requested");
        }

        public void RequestPositionPrecisionUpdate(int[] channelIndices, int precisionBits)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (channelIndices == null || channelIndices.Length == 0) throw new ArgumentException("No active channels were found.");
            if (precisionBits < 0 || precisionBits > 32) throw new ArgumentOutOfRangeException("precisionBits");
            lock (sendLock)
            {
                // Channels and privacy settings share the node's admin transaction.
                // Finish one before starting the other.
                EnsureNoPendingChannelOperation();
                pendingPrecisionChannels.Clear();
                int i;
                for (i = 0; i < channelIndices.Length; i++)
                {
                    if (channelIndices[i] < 0 || channelIndices[i] > 7) throw new ArgumentOutOfRangeException("channelIndices");
                    pendingPrecisionChannels.Add(channelIndices[i]);
                }
                pendingPositionPrecision = precisionBits;
                pendingPrecisionVerify=false;positionOperationTick=Environment.TickCount;
                RequestNextPositionPrecisionChannel();
            }
            SetStatus("Reading active-channel privacy settings");
        }

        private void RequestNextPositionPrecisionChannel()
        {
            if (pendingPrecisionChannels.Count == 0) { pendingPositionPrecision = -1; return; }
            int channelIndex = (int)pendingPrecisionChannels[0];
            positionOperationTick=Environment.TickCount;
            transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(localNodeNumber, NextPacketId(), channelIndex));
        }

        private void ApplyPendingPositionPrecision(FromRadioItem item)
        {
            lock (sendLock)
            {
                if (pendingPositionPrecision < 0 || item.Channel == null || pendingPrecisionChannels.Count == 0 || item.Channel.Index != (int)pendingPrecisionChannels[0]) return;
                if(pendingPrecisionVerify){
                    if(!item.Channel.HasPositionPrecision || item.Channel.PositionPrecision!=pendingPositionPrecision){ClearPositionOperation();SetStatus("Position privacy readback mismatch; sharing state unverified. Reload before retrying.");return;}
                    pendingPrecisionChannels.RemoveAt(0);pendingPrecisionVerify=false;
                    if(pendingPrecisionChannels.Count==0){pendingPositionPrecision=-1;FinishPositionPrivacy();}
                    else RequestNextPositionPrecisionChannel();
                    return;
                }
                if (item.SessionPasskey == null || item.SessionPasskey.Length == 0 || item.Channel.RawChannelBytes == null)
                {
                    ClearPositionOperation();
                    SetStatus("Channel privacy update unavailable: no session key or channel data");
                    return;
                }
                byte[] updated;
                try { updated = MeshtasticCodec.SetChannelPositionPrecision(item.Channel.RawChannelBytes, pendingPositionPrecision); }
                catch (Exception ex)
                {
                    ClearPositionOperation();
                    SetStatus("Channel privacy update failed: " + ex.Message);
                    return;
                }
                if(pendingPositionPlan!=null){if(pendingPositionPlan.Passkey!=null)Array.Clear(pendingPositionPlan.Passkey,0,pendingPositionPlan.Passkey.Length);pendingPositionPlan.Passkey=CopyBytes(item.SessionPasskey);}
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber, NextPacketId()),item.SessionPasskey));
                transport.WriteFrame(MeshtasticCodec.EncodeSetChannel(localNodeNumber, NextPacketId(), updated, item.SessionPasskey));
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber, NextPacketId()),item.SessionPasskey));
                pendingPrecisionVerify=true;RequestNextPositionPrecisionChannel();
            }
            SetStatus("Position privacy written; awaiting channel readback");
        }

        public void AddMeshtasticChannel(int index, string name, byte[] psk)
        {
            RequestMeshtasticChannelWrite(index, name, psk, false, true);
        }

        public void UpdateMeshtasticChannel(int index, string name, byte[] psk)
        {
            RequestMeshtasticChannelWrite(index, name, psk, false, false);
        }

        public void DeleteMeshtasticChannel(int index)
        {
            RequestMeshtasticChannelWrite(index, "", new byte[0], true, false);
        }

        private void RequestMeshtasticChannelWrite(int index, string name, byte[] psk, bool delete, bool create)
        {
            if (index < 0 || index > 7) throw new ArgumentOutOfRangeException("index");
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect and wait for local node information before editing channels.");
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                pendingChannelWriteIndex = index;
                pendingChannelWriteDelete = delete;
                pendingChannelWriteCreate = create;
                pendingChannelWriteName = name == null ? "" : name;
                pendingChannelWritePsk = CopyBytes(psk);
                channelOperationTick = Environment.TickCount;
                channelOperationRequests.Clear(); channelReadRequestId = NextPacketId(); channelOperationRequests.Add(channelReadRequestId);
                try {
                    transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(localNodeNumber, channelReadRequestId, index));
                    StartAdminOperationDeadline();
                }
                catch { ClearPendingChannelOperations(); throw; }
            }
            SetStatus(delete ? "Reading channel before removal" : create ? "Reading free slot before channel creation" : "Reading channel before update");
        }

        // The channel reply includes the radio's session passkey. Edit the
        // original settings protobuf so unrelated options survive the round trip.
        private bool ApplyPendingMeshtasticChannelWrite(FromRadioItem item)
        {
            lock (sendLock)
            {
                if (pendingChannelWriteIndex < 0 || item == null || item.Channel == null ||
                    item.Number != localNodeNumber || item.ToNode != localNodeNumber || item.RequestId != channelReadRequestId ||
                    item.Channel.Index != pendingChannelWriteIndex) return false;
                if (item.SessionPasskey == null || item.SessionPasskey.Length == 0 || item.Channel.RawChannelBytes == null)
                {
                    ClearPendingChannelOperations();
                    SetStatus("Channel update failed: node did not provide a session passkey and channel data");
                    return true;
                }
                if (pendingChannelWriteCreate && item.Channel.Role != 0)
                {
                    ClearPendingChannelOperations();
                    SetStatus("Channel add cancelled: selected slot is no longer empty");
                    return true;
                }

                int index = pendingChannelWriteIndex;
                bool delete = pendingChannelWriteDelete;
                bool create = pendingChannelWriteCreate;
                string name = pendingChannelWriteName;
                byte[] psk = CopyBytes(pendingChannelWritePsk);
                try
                {
                    byte[] updated;
                    if (delete) updated = MeshtasticCodec.CreateDisabledChannel(index);
                    else if (create) updated = MeshtasticCodec.CreateSecondaryChannel(index, name, psk);
                    else updated = MeshtasticCodec.UpdateChannelIdentity(item.Channel.RawChannelBytes, name, psk, index == 0);

                    uint begin = NextPacketId(), set = NextPacketId(), commit = NextPacketId();
                    channelOperationRequests.Add(begin); channelOperationRequests.Add(set); channelOperationRequests.Add(commit);
                    transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber, begin), item.SessionPasskey));
                    transport.WriteFrame(MeshtasticCodec.EncodeSetChannel(localNodeNumber, set, updated, item.SessionPasskey));
                    transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber, commit), item.SessionPasskey));

                    pendingChannelVerifyIndex = index;
                    pendingChannelVerifyDelete = delete;
                    pendingChannelVerifyName = name;
                    pendingChannelVerifyPsk = CopyBytes(psk);
                    ClearPendingChannelWriteOnly();
                    // Read the settings back before telling the UI we succeeded.
                    // Sending a command is only half the conversation.
                    channelOperationTick = Environment.TickCount;
                    channelReadRequestId = NextPacketId(); channelOperationRequests.Add(channelReadRequestId);
                    transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(localNodeNumber, channelReadRequestId, index));
                }
                catch (Exception ex)
                {
                    ClearPendingChannelOperations();
                    SetStatus("Channel update failed: " + ex.Message);
                    return true;
                }
                finally { if (psk != null) Array.Clear(psk, 0, psk.Length); }
            }
            SetStatus("Channel command sent; checking node readback");
            return true;
        }

        private void VerifyPendingMeshtasticChannelWrite(FromRadioItem item)
        {
            lock (sendLock)
            {
                if (pendingChannelVerifyIndex < 0 || item == null || item.Channel == null ||
                    item.Number != localNodeNumber || item.ToNode != localNodeNumber || item.RequestId != channelReadRequestId ||
                    item.Channel.Index != pendingChannelVerifyIndex) return;
                bool matches;
                if (pendingChannelVerifyDelete) matches = item.Channel.Role == 0;
                else matches = item.Channel.Role != 0 && item.Channel.Name == pendingChannelVerifyName &&
                    ChannelKey.Same(item.Channel.Psk, pendingChannelVerifyPsk);
                int index = pendingChannelVerifyIndex;
                ClearPendingChannelVerifyOnly();
                channelReadRequestId = 0; channelOperationRequests.Clear(); StopAdminOperationDeadlineIfIdle();
                SetStatus(matches ? "Channel " + index.ToString() + " verified on node" :
                    "Channel " + index.ToString() + " readback did not match the requested settings");
            }
        }

        private static byte[] CopyBytes(byte[] source)
        {
            if (source == null) return null;
            byte[] copy = new byte[source.Length];
            if (source.Length > 0) Buffer.BlockCopy(source, 0, copy, 0, source.Length);
            return copy;
        }

        private void ClearPendingChannelWriteOnly()
        {
            if (pendingChannelWritePsk != null) Array.Clear(pendingChannelWritePsk, 0, pendingChannelWritePsk.Length);
            pendingChannelWriteIndex = -1; pendingChannelWriteDelete = false; pendingChannelWriteCreate = false;
            pendingChannelWriteName = ""; pendingChannelWritePsk = null;
        }

        private void ClearPendingChannelVerifyOnly()
        {
            if (pendingChannelVerifyPsk != null) Array.Clear(pendingChannelVerifyPsk, 0, pendingChannelVerifyPsk.Length);
            pendingChannelVerifyIndex = -1; pendingChannelVerifyDelete = false;
            pendingChannelVerifyName = ""; pendingChannelVerifyPsk = null;
        }

        private void ClearPendingChannelOperations()
        {
            ClearNodeCleanup();
            ClearPendingChannelWriteOnly();
            ClearPendingChannelVerifyOnly();
            channelReadRequestId = 0; channelOperationRequests.Clear(); StopAdminOperationDeadlineIfIdle();
        }

        private void EnsureNoPendingChannelOperation()
        {
            if (nodeCleanupPhase > 0 || pendingChannelWriteIndex >= 0 || pendingChannelVerifyIndex >= 0 || pendingPositionPrecision >= 0 || expectedPositionReadback!=null || pendingNodeSettings!=null)
                throw new InvalidOperationException("Wait for the current secure channel/privacy update to finish before starting another node configuration operation.");
        }

        public void ApplyPositionAndPrivacy(int[] channels,int precision,int broadcast,bool smart,bool fixedMode,int gpsMode,int gpsInterval,double latitude,double longitude,int altitude)
        {
            lock(sendLock){
                EnsureNoPendingChannelOperation();
                if(!CanReadLocalConfig || latestPositionConfig==null)throw new InvalidOperationException("Reload the node configuration before applying position settings.");
                PositionWritePlan plan=new PositionWritePlan();plan.Broadcast=broadcast;plan.Smart=smart;plan.Fixed=plan.SetFixed=fixedMode;plan.GpsMode=gpsMode;plan.GpsInterval=gpsInterval;plan.Latitude=latitude;plan.Longitude=longitude;plan.Altitude=altitude;plan.Original=CopyBytes(latestPositionConfig);
                pendingPositionPlan=plan;
                try{RequestPositionPrecisionUpdate(channels,precision);}catch{ClearPositionOperation();throw;}
            }
        }
        private void FinishPositionPrivacy()
        {
            PositionWritePlan plan=pendingPositionPlan;pendingPositionPlan=null;
            if(plan==null){SetStatus("Position privacy readback verified on all selected channels");return;}
            try{
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber,NextPacketId()),plan.Passkey));
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeMergedPositionConfig(localNodeNumber,NextPacketId(),plan.Original,plan.Broadcast,plan.Smart,plan.Fixed,plan.GpsMode,plan.GpsInterval),plan.Passkey));
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(plan.SetFixed?MeshtasticCodec.EncodeSetFixedPosition(localNodeNumber,NextPacketId(),plan.Latitude,plan.Longitude,plan.Altitude):MeshtasticCodec.EncodeRemoveFixedPosition(localNodeNumber,NextPacketId()),plan.Passkey));
                transport.WriteFrame(MeshtasticCodec.WithSessionPasskey(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber,NextPacketId()),plan.Passkey));
                Array.Clear(plan.Passkey,0,plan.Passkey.Length);plan.Passkey=null;
                expectedPositionReadback=plan;positionReadbackConfig=null;positionOperationTick=Environment.TickCount;
                nonce=NextPacketId();transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));configRequestPending=true;configRequestTick=Environment.TickCount;StartAdminOperationDeadline();
                SetStatus("Channel privacy verified; awaiting position configuration readback");
            }catch(Exception ex){if(plan.Passkey!=null)Array.Clear(plan.Passkey,0,plan.Passkey.Length);ClearPositionOperation();SetStatus("Position write incomplete: "+ex.Message+". Reload before retrying.");}
        }
        private void VerifyPositionReadback()
        {
            PositionWritePlan plan=expectedPositionReadback;RadioConfigInfo read=positionReadbackConfig;
            bool valid=read!=null && read.RawPositionConfig!=null && read.PositionBroadcastSecs==plan.Broadcast && read.SmartPosition==plan.Smart && read.FixedPosition==plan.Fixed && read.GpsMode==plan.GpsMode && read.GpsUpdateInterval==plan.GpsInterval;
            ClearPositionOperation();SetStatus(valid?"Position configuration and channel privacy readback verified":"Position readback mismatch; settings unverified. Reload before retrying.");
        }
        private void ClearPositionOperation()
        {
            if(pendingPositionPlan!=null && pendingPositionPlan.Passkey!=null)Array.Clear(pendingPositionPlan.Passkey,0,pendingPositionPlan.Passkey.Length);
            pendingPositionPlan=null;expectedPositionReadback=null;positionReadbackConfig=null;pendingPositionPrecision=-1;pendingPrecisionChannels.Clear();pendingPrecisionVerify=false;
        }
        public void PollPositionOperationTimeout()
        {
            lock(sendLock){if((pendingPositionPrecision>=0 || expectedPositionReadback!=null) && unchecked((uint)(Environment.TickCount-positionOperationTick))>60000){ClearPositionOperation();SetStatus("Position update timed out; some changes may have applied. Reload before retrying.");}}
        }

        public void RebootRadio(int seconds)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (seconds < 1) seconds = 1;
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                transport.WriteFrame(MeshtasticCodec.EncodeReboot(localNodeNumber, NextPacketId(), seconds));
            }
            SetStatus("Reboot command sent");
        }

        public void ShutdownRadio(int seconds)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (seconds < 1) seconds = 1;
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                transport.WriteFrame(MeshtasticCodec.EncodeShutdown(localNodeNumber, NextPacketId(), seconds));
            }
            SetStatus("Shutdown command sent");
        }

        public void FactoryResetConfig(int seconds)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (seconds < 1) seconds = 1;
            lock (sendLock)
            {
                EnsureNoPendingChannelOperation();
                transport.WriteFrame(MeshtasticCodec.EncodeFactoryResetConfig(localNodeNumber, NextPacketId(), seconds));
            }
            SetStatus("Factory reset command sent");
        }

        public MeshtasticSendReceipt SendText(uint toNode, string text)
        { return SendText(toNode,text,0); }

        public MeshtasticSendReceipt SendText(uint toNode, string text, int channelIndex)
        {
            if (text == null || text.Trim().Length == 0) throw new ArgumentException("Message is empty.");
            lock (sendLock)
            {
                if (session == null || session.Stopped || localNodeNumber == 0 || configRequestPending)
                    throw new InvalidOperationException("Wait for the node configuration to finish loading.");
                MeshtasticSendReceipt receipt = new MeshtasticSendReceipt();
                receipt.PacketId = NextPacketId(); receipt.LocalNode = localNodeNumber; receipt.Session = session.Id;
                transport.WriteFrame(MeshtasticCodec.EncodeTextMessage(toNode, receipt.PacketId, text, channelIndex));
                return receipt;
            }
        }

        public void SendPing(uint toNode)
        {
            if (toNode == 0 || toNode == 0xffffffff) throw new ArgumentException("Select a node first.");
            lock (sendLock)
            {
                transport.WriteFrame(MeshtasticCodec.EncodePing(toNode, NextPacketId()));
            }
            SetStatus("Ping sent");
        }

        public uint RequestTelemetry(uint toNode)
        {return RequestTelemetry(toNode,2);}
        public uint RequestTelemetry(uint toNode,int variant)
        {
            lock(sendLock){
                if(localNodeNumber==0 || configRequestPending || session==null || session.Stopped)throw new InvalidOperationException("Wait for a connected node and completed configuration.");
                uint packetId=NextPacketId();transport.WriteFrame(MeshtasticCodec.EncodeTelemetryRequest(toNode,packetId,variant));return packetId;
            }
        }

        private uint NextPacketId()
        {
            // Old ACKs may still be wandering around the mesh after an app restart.
            // Do not reuse the previous process's TickCount-based packet IDs.
            if (packetCounter == 0) {
                byte[] seed = ChannelKey.GenerateBytes(4);
                packetCounter = (uint)(seed[0] | seed[1] << 8 | seed[2] << 16 | seed[3] << 24);
                Array.Clear(seed, 0, seed.Length);
            }
            packetCounter++;
            if (packetCounter == 0) packetCounter = 1;
            return packetCounter;
        }

        private void SetStatus(string value)
        {
            Status = value;
            EventHandler handler = StatusChanged;
            if (handler != null) handler(this, new RadioStatusEventArgs(generation, value));
        }

        private void OnItemReceived(FromRadioItem item, int sessionId, int payloadLength)
        {
            EventHandler handler = ItemReceived;
            if (handler != null) handler(this, new FromRadioEventArgs(item, sessionId, payloadLength));
        }
    }
}
