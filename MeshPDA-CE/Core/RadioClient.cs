using System;
using System.Collections;
using System.Threading;

namespace MeshPDACE.Core
{
    internal sealed class FromRadioEventArgs : EventArgs
    {
        public readonly FromRadioItem Item;
        public FromRadioEventArgs(FromRadioItem item) { Item = item; }
    }

    internal sealed class RadioClient
    {
        private readonly TcpTransport transport = new TcpTransport();
        private Thread worker;
        private volatile bool stopping;
        private string host;
        private int port;
        private uint nonce;
        private uint localNodeNumber;
        private uint packetCounter;
        private readonly object sendLock = new object();
        private bool configRequestPending;
        private int pendingPositionPrecision = -1;
        private readonly ArrayList pendingPrecisionChannels = new ArrayList();
        private bool positionPrecisionTransactionStarted;

        public event EventHandler StatusChanged;
        public event EventHandler ItemReceived;
        public string Status = "Disconnected";
        public uint LocalNodeNumber { get { return localNodeNumber; } }

        public void Start(string host, int port)
        {
            Stop();
            this.host = host;
            this.port = port;
            stopping = false;
            worker = new Thread(new ThreadStart(Run));
            // Do not set Thread.IsBackground here.  Some WM 5/6 .NET CF 3.5
            // runtimes (notably Dolphin-class devices) do not expose it and
            // throw MissingMethodException before the transport can start.
            worker.Start();
        }

        public void Stop()
        {
            stopping = true;
            transport.Close();
            if (worker != null && worker != Thread.CurrentThread)
            {
                worker.Join(1500);
                worker = null;
            }
        }

        private void Run()
        {
            while (!stopping)
            {
                try
                {
                    SetStatus("Connecting " + host + ":" + port.ToString());
                    transport.Connect(host, port);
                    nonce = unchecked((uint)Environment.TickCount);
                    if (nonce == 0) nonce = 1;
                    transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                    configRequestPending = true;
                    SetStatus("Connected, loading configuration");
                    while (!stopping)
                    {
                        FromRadioItem item = MeshtasticCodec.DecodeFromRadio(transport.ReadFrame());
                        if (item.Kind != FromRadioKind.Unknown)
                        {
                            if (item.Kind == FromRadioKind.MyInfo) localNodeNumber = item.Number;
                            if (item.Kind == FromRadioKind.ConfigComplete && item.Number == nonce) configRequestPending = false;
                            if (item.Kind == FromRadioKind.AdminChannel) ApplyPendingPositionPrecision(item);
                            OnItemReceived(item);
                            if (item.Kind == FromRadioKind.ConfigComplete && item.Number == nonce)
                                SetStatus("Connected");
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!stopping) SetStatus("Connection failed: " + ex.Message);
                }
                finally
                {
                    transport.Close();
                    configRequestPending = false;
                    pendingPositionPrecision = -1;
                    pendingPrecisionChannels.Clear();
                    positionPrecisionTransactionStarted = false;
                }
                if (!stopping) Thread.Sleep(3000);
            }
            SetStatus("Disconnected");
        }

        public void ApplyNodeSettings(string longName, string shortName, int role, int region, int modemPreset, int hopLimit)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            lock (sendLock)
            {
                transport.WriteFrame(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber, NextPacketId()));
                transport.WriteFrame(MeshtasticCodec.EncodeSetOwner(localNodeNumber, NextPacketId(), longName, shortName));
                transport.WriteFrame(MeshtasticCodec.EncodeSetDeviceRole(localNodeNumber, NextPacketId(), role));
                transport.WriteFrame(MeshtasticCodec.EncodeSetLoraRegion(localNodeNumber, NextPacketId(), region));
                transport.WriteFrame(MeshtasticCodec.EncodeSetLoraModemPreset(localNodeNumber, NextPacketId(), modemPreset));
                transport.WriteFrame(MeshtasticCodec.EncodeSetLoraHopLimit(localNodeNumber, NextPacketId(), hopLimit));
                transport.WriteFrame(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber, NextPacketId()));
            }
            SetStatus("Settings sent to node");
        }

        public void RequestConfig()
        {
            lock (sendLock)
            {
                if (configRequestPending) return;
                nonce = unchecked((uint)Environment.TickCount);
                if (nonce == 0) nonce = 1;
                transport.WriteFrame(MeshtasticCodec.EncodeWantConfig(nonce));
                configRequestPending = true;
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
                pendingPrecisionChannels.Clear();
                positionPrecisionTransactionStarted = false;
                int i;
                for (i = 0; i < channelIndices.Length; i++)
                {
                    if (channelIndices[i] < 0 || channelIndices[i] > 7) throw new ArgumentOutOfRangeException("channelIndices");
                    pendingPrecisionChannels.Add(channelIndices[i]);
                }
                pendingPositionPrecision = precisionBits;
                RequestNextPositionPrecisionChannel();
            }
            SetStatus("Reading active-channel privacy settings");
        }

        private void RequestNextPositionPrecisionChannel()
        {
            if (pendingPrecisionChannels.Count == 0) { pendingPositionPrecision = -1; return; }
            int channelIndex = (int)pendingPrecisionChannels[0];
            transport.WriteFrame(MeshtasticCodec.EncodeGetChannel(localNodeNumber, NextPacketId(), channelIndex));
        }

        private void ApplyPendingPositionPrecision(FromRadioItem item)
        {
            lock (sendLock)
            {
                if (pendingPositionPrecision < 0 || item.Channel == null || pendingPrecisionChannels.Count == 0 || item.Channel.Index != (int)pendingPrecisionChannels[0]) return;
                if (item.SessionPasskey == null || item.SessionPasskey.Length == 0 || item.Channel.RawChannelBytes == null)
                {
                    pendingPositionPrecision = -1;
                    pendingPrecisionChannels.Clear();
                    SetStatus("Channel privacy update unavailable: no session key or channel data");
                    return;
                }
                byte[] updated;
                try { updated = MeshtasticCodec.SetChannelPositionPrecision(item.Channel.RawChannelBytes, pendingPositionPrecision); }
                catch (Exception ex)
                {
                    pendingPositionPrecision = -1;
                    pendingPrecisionChannels.Clear();
                    SetStatus("Channel privacy update failed: " + ex.Message);
                    return;
                }
                if (!positionPrecisionTransactionStarted)
                {
                    transport.WriteFrame(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber, NextPacketId()));
                    positionPrecisionTransactionStarted = true;
                }
                transport.WriteFrame(MeshtasticCodec.EncodeSetChannel(localNodeNumber, NextPacketId(), updated, item.SessionPasskey));
                pendingPrecisionChannels.RemoveAt(0);
                if (pendingPrecisionChannels.Count == 0)
                {
                    transport.WriteFrame(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber, NextPacketId()));
                    pendingPositionPrecision = -1;
                    positionPrecisionTransactionStarted = false;
                }
                else RequestNextPositionPrecisionChannel();
            }
            SetStatus(pendingPositionPrecision < 0 ? "Position privacy sent to all active channels" : "Position privacy sent; updating next channel");
        }

        public void ApplyPositionSettings(int broadcastSecs, bool smartEnabled, bool fixedPosition, int gpsMode, int gpsUpdateInterval, bool setFixedPosition, double lat, double lon, int alt)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (broadcastSecs < 0) broadcastSecs = 0;
            lock (sendLock)
            {
                transport.WriteFrame(MeshtasticCodec.EncodeBeginEditSettings(localNodeNumber, NextPacketId()));
                transport.WriteFrame(MeshtasticCodec.EncodeSetPositionConfig(localNodeNumber, NextPacketId(), broadcastSecs, smartEnabled, fixedPosition, gpsMode, gpsUpdateInterval));
                if (setFixedPosition)
                    transport.WriteFrame(MeshtasticCodec.EncodeSetFixedPosition(localNodeNumber, NextPacketId(), lat, lon, alt));
                else
                    transport.WriteFrame(MeshtasticCodec.EncodeRemoveFixedPosition(localNodeNumber, NextPacketId()));
                transport.WriteFrame(MeshtasticCodec.EncodeCommitEditSettings(localNodeNumber, NextPacketId()));
            }
            SetStatus("Position settings sent");
        }

        public void RebootRadio(int seconds)
        {
            if (localNodeNumber == 0) throw new InvalidOperationException("Connect first and wait for local node info.");
            if (seconds < 1) seconds = 1;
            lock (sendLock)
            {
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
                transport.WriteFrame(MeshtasticCodec.EncodeFactoryResetConfig(localNodeNumber, NextPacketId(), seconds));
            }
            SetStatus("Factory reset command sent");
        }

        public void SendText(uint toNode, string text)
        {
            if (text == null || text.Trim().Length == 0) throw new ArgumentException("Message is empty.");
            lock (sendLock)
            {
                transport.WriteFrame(MeshtasticCodec.EncodeTextMessage(toNode, NextPacketId(), text));
            }
            SetStatus(toNode == 0xffffffff ? "Channel message sent" : "Direct message sent");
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

        private uint NextPacketId()
        {
            if (packetCounter == 0) packetCounter = unchecked((uint)Environment.TickCount);
            packetCounter++;
            if (packetCounter == 0) packetCounter = 1;
            return packetCounter;
        }

        private void SetStatus(string value)
        {
            Status = value;
            EventHandler handler = StatusChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void OnItemReceived(FromRadioItem item)
        {
            EventHandler handler = ItemReceived;
            if (handler != null) handler(this, new FromRadioEventArgs(item));
        }
    }
}
