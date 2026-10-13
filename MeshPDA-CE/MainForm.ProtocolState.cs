using System;
using System.Collections;
using System.Globalization;
using MeshPDACE.Core;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace MeshPDACE
{
    public partial class MainForm
    {
        private bool protocolChosen;
        private bool protocolStoreDirty;
        private bool meshtasticConfigurationLoaded;
        private readonly Timer protocolStoreTimer = new Timer();
        private StreamReader meshtasticStoreReader;
        private int meshtasticStoreRows;
        private bool meshtasticStoreLoadIncomplete;
        private const int SavedNodesLimit = 1024;
        private const long SavedFileLimit = 2 * 1024 * 1024;

        private void RestoreProtocolState()
        {
            if (protocolChosen) return;
            protocolChosen = true;
            // Startup diagnostics have their own file. Only the selected
            // protocol gets subsequent transport and application records.
            string bootstrap = devSessionLogFile;
            InitializeDevSessionLog();
            AppendRawLog("PROTOCOL selected " + ActiveProtocolName() + " bootstrap=" + bootstrap);
            LoadConnectionProfile();
            LoadRoutePreferences();
            LoadReceivedMessageReceipts();
            RestoreSavedChat();
            if (activeProtocol == ProtocolMeshCore)
            {
                EnsureDefaultMeshCoreHashtags();
                LoadMeshCoreHashtags();
                RefreshMeshCoreChannelList();
                MainFormShown(this, EventArgs.Empty);
            }
            else
            {
                LoadMeshtasticChannelCache();
                string file = ProtocolStorePath("nodes.tsv");
                try
                {
                    meshtasticStoreReader = OpenStoreReader(file, "MeshPDA nodes 1");
                    if (meshtasticStoreReader == null && File.Exists(file)) meshtasticStoreLoadIncomplete = true;
                }
                catch (Exception ex) { meshtasticStoreLoadIncomplete = true; LogStoreFailure("load nodes", ex); CloseMeshtasticStoreReader(); }
            }
            protocolStoreTimer.Interval = meshtasticStoreReader == null ? 5000 : 100;
            protocolStoreTimer.Tick += new EventHandler(ProtocolStoreTimerTick);
            protocolStoreTimer.Enabled = true;
            chatCanvas.Invalidate();
        }

        private string ProtocolStorePath(string name) { return Path.Combine(GetDataFolder(), name); }
        private static bool IsReadableStore(string file)
        { return File.Exists(file) && new FileInfo(file).Length <= SavedFileLimit; }

        // Base64 fields preserve tabs/newlines in messages. A complete .new
        // file is written first; .previous keeps the last complete snapshot.
        private void WriteStore(string file, string header, ArrayList rows)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using (StreamWriter writer = new StreamWriter(file + ".new", false, Encoding.UTF8))
            {
                writer.WriteLine(header);
                foreach (string row in rows) writer.WriteLine(row);
            }
            if (File.Exists(file))
            {
                if (File.Exists(file + ".previous")) File.Delete(file + ".previous");
                File.Move(file, file + ".previous");
            }
            File.Move(file + ".new", file);
        }

        private ArrayList ReadStore(string file, string header, int limit)
        {
            ArrayList rows = new ArrayList();
            using (StreamReader reader = OpenStoreReader(file, header))
            {
                if (reader == null) return rows;
                string line;
                while (rows.Count < limit && (line = reader.ReadLine()) != null)
                    if (line.Length <= 16384) rows.Add(line);
            }
            return rows;
        }

        private static StreamReader OpenStoreReader(string file, string header)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                string candidate = attempt == 0 ? file : file + ".previous";
                StreamReader reader = null;
                try
                {
                    if (!IsReadableStore(candidate)) continue;
                    reader = new StreamReader(candidate, Encoding.UTF8);
                    if (reader.ReadLine() == header) return reader;
                }
                catch { }
                if (reader != null) try { reader.Close(); } catch { }
            }
            return null;
        }

        private static string Fields(params string[] fields)
        {
            for (int i = 0; i < fields.Length; i++) fields[i] = EncodeStore(fields[i]);
            return String.Join("\t", fields);
        }
        private static string[] ReadFields(string row)
        {
            string[] fields = row.Split('\t');
            for (int i = 0; i < fields.Length; i++) fields[i] = DecodeStore(fields[i]);
            return fields;
        }
        private static string Flag(bool value) { return value ? "1" : "0"; }
        private static int StoreInt(string value) { return int.Parse(value, CultureInfo.InvariantCulture); }
        private static uint StoreUInt(string value) { return uint.Parse(value, NumberStyles.Integer); }

        private void LoadConnectionProfile()
        {
            // New preferences and legacy app-settings.ini are the user's most
            // recent editable settings. Do not overwrite them with the older
            // connection.tsv cache during protocol restore.
            if (AppPreferenceStore.HasValidSnapshot(AppPreferenceProfiles.ProfilePath(GetAppFolder(), activeProtocol == ProtocolMeshCore ? "meshcore" : "meshtastic")) || appLegacyPreferences["Host"] != null) return;
            try
            {
                foreach (string row in ReadStore(ProtocolStorePath("connection.tsv"), "MeshPDA connection 1", 1))
                {
                    string[] f = ReadFields(row);
                    if (f.Length != 11) continue;
                    int mode = StoreInt(f[0]);
                    if (mode < 0 || mode > 6) continue;
                    connectExpertBox.Checked = f[1] == "1";
                    SelectOption(connectModeBox, mode);
                    host.Text = f[2]; portBox.Text = f[3];
                    bridgeIp.Text = f[4]; bridgePort.Text = f[5];
                    bridgeTargetIp.Text = f[6]; bridgeTargetPort.Text = f[7];
                    for (int i = 0; i < bridgeComBox.Items.Count; i++)
                        if (bridgeComBox.Items[i].ToString() == f[8]) bridgeComBox.SelectedIndex = i;
                    selectedSerialComCache = f[8];
                    SelectOption(bridgeBaudBox, StoreInt(f[9]));
                    selectedSerialBaudCache = StoreInt(f[9]);
                    // Protocol chooses the profile; a cached choice never
                    // redirects the other protocol to an incompatible service.
                    SelectBridgeBleProfileForProtocol();
                }
            }
            catch (Exception ex) { LogStoreFailure("load connection", ex); }
        }

        private void FlushProtocolState()
        {
            if (!protocolChosen) return;
            try
            {
                ArrayList rows = new ArrayList();
                rows.Add(Fields(GetConnectMode().ToString(), Flag(connectExpertBox.Checked), host.Text,
                    portBox.Text, bridgeIp.Text, bridgePort.Text, bridgeTargetIp.Text, bridgeTargetPort.Text,
                    GetSelectedSerialCom(), GetSelectedSerialBaud().ToString(), ActiveProtocolName()));
                WriteStore(ProtocolStorePath("connection.tsv"), "MeshPDA connection 1", rows);
                rows.Clear();
                for (int i = Math.Max(0, chatHistory.Count - 500); i < chatHistory.Count; i++)
                {
                    ChatMessage m = (ChatMessage)chatHistory[i];
                    rows.Add(Fields(m.From, m.Text, DateToStore(m.Time), DateToStore(m.SenderTime),
                        Flag(m.Outgoing), Flag(m.Direct), Flag(m.HasPeerNode), m.PeerNode.ToString(), m.Status,
                        m.ChannelTag, m.MeshCoreChannelIndex.ToString(), m.MeshCoreAckHash.ToString(),
                        m.RoomId, m.SenderContactId, m.SenderKeyPrefix, m.SenderName));
                }
                WriteStore(ProtocolStorePath("chat-history.tsv"), "MeshPDA chat 1", rows);
                SaveMessageRouteHistory();
                SaveReceptionHistory();
                SaveReceivedMessageReceipts();
                if (activeProtocol == ProtocolMeshtastic && meshtasticStoreReader == null)
                {
                    rows.Clear();
                    foreach (ListViewItem item in nodes.Items)
                    {
                        NodeRecord record = item.Tag as NodeRecord;
                        if (record == null || record.Node == null) continue;
                        rows.Add(MeshtasticNodeStoreRow(record));
                        if (rows.Count >= SavedNodesLimit) break;
                    }
                    WriteStore(ProtocolStorePath("nodes.tsv"), "MeshPDA nodes 1", rows);
                    if (meshtasticConfigurationLoaded)
                    {
                        rows.Clear();
                        foreach (ChannelInfo channel in channelInfosByIndex.Values)
                            rows.Add(Fields(channel.Index.ToString(), channel.Role.ToString(), channel.Name,
                                Flag(channel.HasPskLength), channel.PskLength.ToString()));
                        // Cache only metadata. Never persist channel keys,
                        // session keys or configuration protobufs here.
                        WriteStore(ProtocolStorePath("channels.tsv"), "MeshPDA channels 1", rows);
                    }
                }
                protocolStoreDirty = false;
            }
            catch (Exception ex) { LogStoreFailure("save", ex); }
        }

        private void RestoreSavedChat()
        {
            try
            {
                foreach (string row in ReadStore(ProtocolStorePath("chat-history.tsv"), "MeshPDA chat 1", 500))
                {
                    string[] f = ReadFields(row);
                    if (f.Length != 16) continue;
                    try
                    {
                        ChatMessage m = new ChatMessage();
                        m.From = f[0]; m.Text = f[1]; m.Time = ParseDateOrMin(f[2]); m.SenderTime = ParseDateOrMin(f[3]);
                        m.Outgoing = f[4] == "1"; m.Direct = f[5] == "1"; m.HasPeerNode = f[6] == "1";
                        m.PeerNode = StoreUInt(f[7]); m.Status = f[8]; m.ChannelTag = f[9];
                        m.MeshCoreChannelIndex = StoreInt(f[10]); m.MeshCoreAckHash = StoreUInt(f[11]);
                        m.RoomId = f[12]; m.SenderContactId = f[13]; m.SenderKeyPrefix = f[14]; m.SenderName = f[15];
                        if(m.MeshCoreAckHash!=0 && m.Status=="SENT")m.Status="NO ACK";
                        m.MeshCoreAckHash=0;
                        chatHistory.Add(m);
                    }
                    catch { }
                }
                // Restoring messages never queues TX, ACK waiting, unread
                // notifications or radio configuration changes.
                TrimChatHistory();
                RestoreMessageRouteHistory();
                RestoreReceptionHistory();
                AppendRawLog("STORE restored chat=" + chatHistory.Count.ToString());
            }
            catch (Exception ex) { LogStoreFailure("load chat", ex); }
        }

        private void LoadMeshtasticChannelCache()
        {
            try
            {
                foreach (string row in ReadStore(ProtocolStorePath("channels.tsv"), "MeshPDA channels 1", 8))
                {
                    string[] f = ReadFields(row);
                    if (f.Length != 5) continue;
                    ChannelInfo channel = new ChannelInfo();
                    channel.Index = StoreInt(f[0]); channel.Role = StoreInt(f[1]); channel.Name = f[2];
                    channel.HasPskLength = f[3] == "1"; channel.PskLength = StoreInt(f[4]); channel.IsCached = true;
                    UpsertChannel(channel);
                }
            }
            catch (Exception ex) { LogStoreFailure("load channels", ex); }
        }

        private void ProtocolStoreTimerTick(object sender, EventArgs e)
        {
            if (meshtasticStoreReader != null)
            {
                try
                {
                    for (int i = 0; i < 24; i++)
                    {
                        string line = meshtasticStoreReader.ReadLine();
                        if (line == null) { CloseMeshtasticStoreReader(); break; }
                        if (meshtasticStoreRows++ >= SavedNodesLimit)
                        { meshtasticStoreLoadIncomplete = true; CloseMeshtasticStoreReader(); break; }
                        if (line.Length > 16384) { meshtasticStoreLoadIncomplete = true; continue; }
                        try
                        {
                            string[] f = ReadFields(line);
                            if (f.Length != 12 || (f[8] != "0" && f[8] != "1")) { meshtasticStoreLoadIncomplete = true; continue; }
                            uint number = StoreUInt(f[0]);
                            if (number == 0) { meshtasticStoreLoadIncomplete = true; continue; }
                            if (nodeItemsByNumber.Contains(number))
                            {
                                // Preserve the user's favorite even when the
                                // radio answered before this cache batch.
                                NodeRecord fresh = ((ListViewItem)nodeItemsByNumber[number]).Tag as NodeRecord;
                                if (fresh != null && f[8] == "1") fresh.Favorite = true;
                                continue; // fresh identity/position data wins
                            }
                            NodeInfo n = new NodeInfo();
                            n.Number = number; n.Id = f[1]; n.LongName = f[2]; n.ShortName = f[3];
                            n.HasPosition = f[4] == "1"; n.LatitudeI = StoreInt(f[5]); n.LongitudeI = StoreInt(f[6]);
                            n.LastHeard = StoreUInt(f[7]);
                            UpsertNode(n);
                            NodeRecord record = ((ListViewItem)nodeItemsByNumber[number]).Tag as NodeRecord;
                            record.Favorite = f[8] == "1"; record.FirstSeen = ParseDateOrMin(f[9]);
                            record.LastSeen = ParseDateOrMin(f[10]); record.TimesSeen = StoreInt(f[11]);
                        }
                        catch { meshtasticStoreLoadIncomplete = true; }
                    }
                }
                catch (Exception ex) { meshtasticStoreLoadIncomplete = true; LogStoreFailure("load nodes", ex); CloseMeshtasticStoreReader(); }
                if (meshtasticStoreReader == null) protocolStoreTimer.Interval = 5000;
                nodesCanvas.Invalidate();
                return;
            }
            if (protocolStoreDirty) FlushProtocolState();
        }

        private void CloseMeshtasticStoreReader()
        {
            if (meshtasticStoreReader != null) { try { meshtasticStoreReader.Close(); } catch { } }
            meshtasticStoreReader = null;
        }
        private void LogStoreFailure(string operation, Exception ex)
        { AppendRawLogFileOnly("STORE " + operation + " failed " + ex.GetType().Name); }

        private void BeginMeshtasticConfiguration()
        {
            meshtasticConfigurationLoaded = false;
            channelInfosByIndex.Clear();
            channelList.Items.Clear();
            chatMainTab.Text = "Main";
            chatAdminTab.Text = "Ch2";
            EnsureChannelRows();
            protocolStoreDirty = true;
        }

        private bool PrepareMeshtasticTcpBridge(int mode)
        {
            string commandIp = BridgeCommandIp();
            if (mode == 2)
            {
                string statusReply = SendBridgeBtCommand("PMB STATUS", 10000, true);
                if (statusReply.IndexOf("mode=BT_TCP") < 0)
                    throw new IOException("Select BT>Bridge>TCP on M5 with button A first.");
            }
            string reply = SendBridgeCommandForMode(mode, commandIp, "PMB PROFILE MESHTASTIC", 10000, true);
            if (reply.IndexOf("PMB OK profile=MESHTASTIC") < 0) return false;
            if (mode == 1)
            {
                reply = SendBridgeCommandForMode(mode, commandIp, "PMB MODE WIFI_TCP", 10000, true);
                if (reply.IndexOf("PMB OK") < 0) return false;
            }
            reply = SendBridgeCommandForMode(mode, commandIp, "PMB TARGET " + bridgeTargetIp.Text.Trim() + " " +
                ParsePortOrDefault(bridgeTargetPort.Text, 4403).ToString(), 10000, true);
            return reply.IndexOf("PMB OK target_set") >= 0;
        }

        private void ConnectMeshtasticBridgeSerial(int mode)
        {
            try
            {
                FlushProtocolState();
                if (mode == 6)
                {
                    if (!PrepareBridgeBleConnection()) throw new IOException(BridgeBleNotReadyText());
                }
                else
                {
                    if (!PrepareMeshtasticTcpBridge(mode)) throw new IOException("M5 TCP target could not be applied.");
                }
                string started = "";
                for (int attempt = 0; attempt < (mode == 2 ? 15 : 1); attempt++)
                {
                    // TCP connection attempts on M5 have their own bounded
                    // timeout. Do not time out the command before that loop
                    // can return and acknowledge DATA START.
                    started = SendBridgeBtCommand("PMB DATA START", mode == 2 ? 12000 : 3500, true);
                    if (started.IndexOf("PMB OK data_started") >= 0) break;
                    if (mode != 2 || started.IndexOf("target_not_ready") < 0) break;
                    System.Threading.Thread.Sleep(200);
                    Application.DoEvents();
                }
                if (started.IndexOf("PMB OK data_started") < 0)
                    throw new IOException("M5 data tunnel did not start: " + started);
                SerialPort port = bridgeBtCommandPort;
                bridgeBtCommandPort = null;
                radio.StartSerial(port);
                AppendRawLog("MESHTASTIC SPP binary session " + GetSelectedSerialCom());
                ShowPanel(devPanel);
            }
            catch (Exception ex)
            {
                radio.Stop();
                CloseBridgeBtCommandPort();
                AppendRawLog("MESHTASTIC SPP start failed " + SafeExceptionText(ex));
                MessageBox.Show("Bluetooth bridge connection failed:\r\n" + SafeExceptionText(ex), "MeshPDA-CE");
            }
        }
    }
}
