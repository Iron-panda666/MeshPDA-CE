using System;
using System.Collections;
using System.IO;
using System.Text;

namespace MeshPDACE.Core
{
    internal enum FromRadioKind { Unknown, MyInfo, Node, UserInfo, Position, Channel, Config, ConfigComplete, Telemetry, TextMessage, AdminChannel, TelemetryRequest, Routing, QueueStatus, UnsupportedText }

    internal sealed class FromRadioItem
    {
        public FromRadioKind Kind;
        public string FromRadioVariant = "unknown";
        public int PortNum = -1;
        public uint PacketId;
        public uint RequestId;
        public uint ReplyId;
        public bool WantResponse;
        public bool HasRoutingError;
        public int RoutingError;
        public int QueueResult;
        public uint Number;
        public uint ExpectedNodeCount;
        public uint ToNode;
        public int ChannelIndex;
        public bool HasChannelIndex;
        public NodeInfo Node;
        public ChannelInfo Channel;
        public RadioConfigInfo Config;
        public TelemetryInfo Telemetry;
        public string Text;
        public byte[] SessionPasskey;
        public bool HasRssi;
        public int Rssi;
        public bool HasSnr;
        public float Snr;
    }

    internal static class MeshtasticCodec
    {
        public const int MaxTextPayloadBytes = 233;
        public static byte[] EncodeWantConfig(uint nonce)
        {
            MemoryStream stream = new MemoryStream(8);
            WriteVarint(stream, (3u << 3) | 0u);
            WriteVarint(stream, nonce);
            return stream.ToArray();
        }

        public static byte[] EncodeBeginEditSettings(uint toNode, uint packetId)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteBool(admin, 64, true);
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeCommitEditSettings(uint toNode, uint packetId)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteBool(admin, 65, true);
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeMergedOwner(uint toNode, uint packetId, byte[] original, string longName, string shortName)
        {
            if (original == null) throw new ArgumentException("Reload the node owner before editing settings.");
            ValidateOwnerNames(longName, shortName);
            MemoryStream name = new MemoryStream(); WriteString(name, 2, longName);
            byte[] user = ReplaceRawField(original, 2, name.ToArray());
            name = new MemoryStream(); WriteString(name, 3, shortName);
            user = ReplaceRawField(user, 3, name.ToArray());
            MemoryStream admin = new MemoryStream(); WriteBytes(admin, 32, user);
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static void ValidateOwnerNames(string longName, string shortName)
        {
            // These are UTF-8 byte limits, not the number of letters on screen.
            // A short accented name can still overflow the node's C string.
            if (String.IsNullOrEmpty(longName) || longName.Trim().Length == 0 || longName.IndexOf('\0') >= 0 ||
                Encoding.UTF8.GetByteCount(longName) > 24)
                throw new ArgumentException("Node long name must contain 1-24 UTF-8 bytes and no NUL characters.");
            if (String.IsNullOrEmpty(shortName) || shortName.Trim().Length == 0 || shortName.IndexOf('\0') >= 0 ||
                Encoding.UTF8.GetByteCount(shortName) > 4)
                throw new ArgumentException("Node short name must contain 1-4 UTF-8 bytes and no NUL characters.");
        }

        public static byte[] EncodeMergedDeviceConfig(uint toNode, uint packetId, byte[] original, int role)
        {
            if (original == null) throw new ArgumentException("Reload the node device configuration first.");
            byte[] device = ReplaceRawField(original, 1, EncodeRawVarintField(1, (uint)role));
            MemoryStream config = new MemoryStream(); WriteBytes(config, 1, device);
            MemoryStream admin = new MemoryStream(); WriteBytes(admin, 34, config.ToArray());
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeMergedLoraConfig(uint toNode, uint packetId, byte[] original, int region, int preset, int hops)
        {
            if (original == null) throw new ArgumentException("Reload the node LoRa configuration first.");
            if (hops < 1 || hops > 7) throw new ArgumentOutOfRangeException("hops");
            // Meshtastic replaces this whole message. Carry the untouched settings
            // along too; setting the hop count must not quietly unset the region.
            byte[] lora = ReplaceRawField(original, 1, EncodeRawVarintField(1, 1));
            lora = ReplaceRawField(lora, 2, EncodeRawVarintField(2, (uint)preset));
            lora = ReplaceRawField(lora, 7, EncodeRawVarintField(7, (uint)region));
            lora = ReplaceRawField(lora, 8, EncodeRawVarintField(8, (uint)hops));
            MemoryStream config = new MemoryStream(); WriteBytes(config, 6, lora);
            MemoryStream admin = new MemoryStream(); WriteBytes(admin, 34, config.ToArray());
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeSetPositionConfig(uint toNode, uint packetId, int broadcastSecs, bool smartEnabled, bool fixedPosition, int gpsMode, int gpsUpdateInterval)
        {
            MemoryStream position = new MemoryStream(24);
            WriteVarintField(position, 1, (uint)broadcastSecs); // PositionConfig.position_broadcast_secs
            WriteBool(position, 2, smartEnabled); // PositionConfig.position_broadcast_smart_enabled
            WriteBool(position, 3, fixedPosition); // PositionConfig.fixed_position
            WriteVarintField(position, 5, (uint)gpsUpdateInterval); // PositionConfig.gps_update_interval
            WriteVarintField(position, 13, (uint)gpsMode); // PositionConfig.gps_mode

            MemoryStream config = new MemoryStream(32);
            WriteBytes(config, 2, position.ToArray()); // Config.position

            MemoryStream admin = new MemoryStream(40);
            WriteBytes(admin, 34, config.ToArray());
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeMergedPositionConfig(uint toNode,uint packetId,byte[] original,int broadcastSecs,bool smartEnabled,bool fixedPosition,int gpsMode,int gpsUpdateInterval)
        {
            if(original==null)throw new ArgumentException("Reload the node position configuration first.");
            byte[] position=ReplaceRawField(original,1,EncodeRawVarintField(1,(uint)broadcastSecs));
            position=ReplaceRawField(position,2,EncodeRawVarintField(2,smartEnabled?1u:0u));
            position=ReplaceRawField(position,3,EncodeRawVarintField(3,fixedPosition?1u:0u));
            position=ReplaceRawField(position,5,EncodeRawVarintField(5,(uint)gpsUpdateInterval));
            position=ReplaceRawField(position,13,EncodeRawVarintField(13,(uint)gpsMode));
            MemoryStream config=new MemoryStream();WriteBytes(config,2,position);
            MemoryStream admin=new MemoryStream();WriteBytes(admin,34,config.ToArray());return EncodeAdminPacket(toNode,packetId,admin.ToArray());
        }
        public static byte[] WithSessionPasskey(byte[] packet,byte[] passkey)
        {
            if(passkey==null || passkey.Length==0)throw new ArgumentException("Missing admin session passkey.");
            byte[] mesh=GetBytesField(packet,1),data=GetBytesField(mesh,4),admin=GetBytesField(data,2);
            admin=ReplaceBytesField(admin,101,passkey);data=ReplaceBytesField(data,2,admin);mesh=ReplaceBytesField(mesh,4,data);return ReplaceBytesField(packet,1,mesh);
        }

        public static byte[] EncodeSetFixedPosition(uint toNode, uint packetId, double lat, double lon, int alt)
        {
            MemoryStream position = new MemoryStream(32);
            int latI = (int)Math.Round(lat * 10000000.0);
            int lonI = (int)Math.Round(lon * 10000000.0);
            WriteFixed32(position, 1, unchecked((uint)latI)); // Position.latitude_i
            WriteFixed32(position, 2, unchecked((uint)lonI)); // Position.longitude_i
            WriteVarintField(position, 3, unchecked((uint)alt)); // Position.altitude
            uint epoch = (uint)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
            WriteFixed32(position, 4, epoch); // Position.time
            WriteVarintField(position, 5, 1); // LOC_MANUAL
            WriteVarintField(position, 6, 1); // ALT_MANUAL

            MemoryStream admin = new MemoryStream(48);
            WriteBytes(admin, 41, position.ToArray()); // AdminMessage.set_fixed_position
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeRemoveFixedPosition(uint toNode, uint packetId)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteBool(admin, 42, true); // AdminMessage.remove_fixed_position
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeTextMessage(uint toNode, uint packetId, string text)
        { return EncodeTextMessage(toNode, packetId, text, 0); }

        public static byte[] EncodeTextMessage(uint toNode, uint packetId, string text, int channelIndex)
        {
            if (channelIndex < 0 || channelIndex > 7) throw new ArgumentOutOfRangeException("channelIndex");
            byte[] payload = Encoding.UTF8.GetBytes(text == null ? "" : text);
            if (payload.Length > MaxTextPayloadBytes)
                throw new ArgumentException("Meshtastic text is too long (maximum 233 UTF-8 bytes, including emoji).");
            bool direct = toNode != 0 && toNode != 0xffffffff;
            // Text needs a routing ACK, not an application response.
            return EncodeDataPacket(toNode, packetId, 1, payload, false, direct, channelIndex); // TEXT_MESSAGE_APP
        }

        public static byte[] EncodeRemoveNode(uint localNode, uint packetId, uint removeNode, byte[] key)
        {
            if (removeNode == 0 || removeNode == 0xffffffff || removeNode == localNode) throw new ArgumentException("Cannot remove the own/broadcast node.");
            if (key == null || key.Length == 0) throw new ArgumentException("Secure session key required.");
            MemoryStream admin = new MemoryStream(); WriteVarintField(admin, 38, removeNode); WriteBytes(admin, 101, key);
            return EncodeAdminPacket(localNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeGetChannel(uint toNode, uint packetId, int channelIndex)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteVarintField(admin, 1, (uint)(channelIndex + 1)); // get_channel_request uses index + 1.
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeSetChannel(uint toNode, uint packetId, byte[] rawChannel, byte[] sessionPasskey)
        {
            if (rawChannel == null || rawChannel.Length == 0) throw new ArgumentException("Channel data is unavailable.");
            if (sessionPasskey == null || sessionPasskey.Length == 0) throw new ArgumentException("Meshtastic session passkey is unavailable.");
            MemoryStream admin = new MemoryStream(rawChannel.Length + sessionPasskey.Length + 16);
            WriteBytes(admin, 33, rawChannel); // AdminMessage.set_channel
            WriteBytes(admin, 101, sessionPasskey); // Required anti-replay session key.
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        // New Meshtastic channels are secondary so adding one cannot change
        // the node's primary LoRa channel or modem preset.
        public static byte[] CreateSecondaryChannel(int index, string name, byte[] psk)
        {
            ValidateMeshtasticChannelName(name);
            if (index < 0 || index > 7) throw new ArgumentOutOfRangeException("index");
            if (!IsSupportedChannelPsk(psk))
                throw new ArgumentException("Meshtastic PSK must be empty, a supported one-byte key, 16-byte AES-128, or 32-byte AES-256.");

            MemoryStream settings = new MemoryStream(64);
            WriteBytes(settings, 2, psk);
            WriteString(settings, 3, name);
            WriteFixed32(settings, 4, CreateRandomChannelId()); // ChannelSettings.id

            MemoryStream channel = new MemoryStream(80);
            WriteVarintField(channel, 1, (uint)index);
            WriteBytes(channel, 2, settings.ToArray());
            WriteVarintField(channel, 3, 2); // Channel.Role.SECONDARY
            return channel.ToArray();
        }

        public static byte[] UpdateChannelIdentity(byte[] rawChannel, string name, byte[] psk, bool allowEmptyName)
        {
            if (rawChannel == null || rawChannel.Length == 0) throw new ArgumentException("Channel data is unavailable.");
            ValidateMeshtasticChannelName(name, allowEmptyName);
            if (!IsSupportedChannelPsk(psk))
                throw new ArgumentException("Meshtastic PSK must be empty, a supported one-byte key, 16-byte AES-128, or 32-byte AES-256.");
            byte[] settings = GetBytesField(rawChannel, 2);
            settings = ReplaceBytesField(settings, 2, psk);
            settings = ReplaceBytesField(settings, 3, Encoding.UTF8.GetBytes(name));
            // ChannelSettings.id participates in the globally unique name.id
            // value and must change when the wire-visible channel identity changes.
            settings = ReplaceRawField(settings, 4, EncodeRawFixed32Field(4, CreateRandomChannelId()));
            return ReplaceBytesField(rawChannel, 2, settings);
        }

        public static byte[] CreateDisabledChannel(int index)
        {
            if (index < 0 || index > 7) throw new ArgumentOutOfRangeException("index");
            MemoryStream channel = new MemoryStream(8);
            WriteVarintField(channel, 1, (uint)index);
            WriteVarintField(channel, 3, 0); // Channel.Role.DISABLED
            return channel.ToArray();
        }

        private static void ValidateMeshtasticChannelName(string name)
        {
            ValidateMeshtasticChannelName(name, false);
        }

        private static void ValidateMeshtasticChannelName(string name, bool allowEmpty)
        {
            if (name == null || (!allowEmpty && name.Length == 0) || name != name.Trim() || Encoding.UTF8.GetBytes(name).Length >= 12)
                throw new ArgumentException(allowEmpty ? "Meshtastic channel name must contain 0-11 UTF-8 bytes without leading or trailing spaces." : "Meshtastic channel name must contain 1-11 UTF-8 bytes without leading or trailing spaces.");
            for (int i = 0; i < name.Length; i++)
                if (Char.IsControl(name[i])) throw new ArgumentException("Channel name contains a control character.");
        }

        private static bool IsSupportedChannelPsk(byte[] psk)
        {
            if (psk == null) return false;
            if (psk.Length == 0 || psk.Length == 16 || psk.Length == 32) return true;
            // Meshtastic reserves one-byte values for no crypto, the default
            // key, and its simple-key variants.
            return psk.Length == 1 && psk[0] <= 10;
        }

        private static uint CreateRandomChannelId()
        {
            byte[] bytes = ChannelKey.GenerateBytes(4);
            uint id = (uint)bytes[0] | ((uint)bytes[1] << 8) | ((uint)bytes[2] << 16) | ((uint)bytes[3] << 24);
            Array.Clear(bytes, 0, bytes.Length);
            return id == 0 ? 1u : id;
        }

        public static byte[] SetChannelPositionPrecision(byte[] rawChannel, int precisionBits)
        {
            byte[] settings = GetBytesField(rawChannel, 2);
            byte[] modules = GetOptionalBytesField(settings, 7);
            modules = ReplaceRawField(modules, 1, EncodeRawVarintField(1, (uint)precisionBits));
            settings = ReplaceBytesField(settings, 7, modules);
            return ReplaceBytesField(rawChannel, 2, settings);
        }

        private static byte[] GetOptionalBytesField(byte[] message,int wantedField)
        {
            ProtoReader reader=new ProtoReader(message);int field,wire;
            while(reader.ReadTag(out field,out wire)){
                if(field==wantedField && wire==2)return reader.ReadBytes();
                reader.Skip(wire);
            }
            return new byte[0];
        }

        private static byte[] GetBytesField(byte[] message, int wantedField)
        {
            int offset = 0;
            while (offset < message.Length)
            {
                ulong tag = ReadRawVarint(message, ref offset);
                int field = (int)(tag >> 3), wire = (int)(tag & 7);
                if (wire == 2)
                {
                    int length = checked((int)ReadRawVarint(message, ref offset));
                    if (length < 0 || offset + length > message.Length) throw new InvalidOperationException("Truncated channel protobuf field.");
                    if (field == wantedField)
                    {
                        byte[] value = new byte[length];
                        Buffer.BlockCopy(message, offset, value, 0, length);
                        return value;
                    }
                    offset += length;
                }
                else SkipRawField(message, ref offset, wire);
            }
            throw new InvalidOperationException("Required channel protobuf field " + wantedField.ToString() + " is missing.");
        }

        private static byte[] ReplaceBytesField(byte[] message, int field, byte[] value)
        {
            MemoryStream encoded = new MemoryStream();
            WriteBytes(encoded, field, value);
            return ReplaceRawField(message, field, encoded.ToArray());
        }

        private static byte[] ReplaceRawField(byte[] message, int wantedField, byte[] replacement)
        {
            MemoryStream output = new MemoryStream(message.Length + replacement.Length + 8);
            int offset = 0;
            bool replaced = false;
            while (offset < message.Length)
            {
                int start = offset;
                ulong tag = ReadRawVarint(message, ref offset);
                int field = (int)(tag >> 3), wire = (int)(tag & 7);
                SkipRawField(message, ref offset, wire);
                if (field == wantedField)
                {
                    if (!replaced) { output.Write(replacement, 0, replacement.Length); replaced = true; }
                }
                else output.Write(message, start, offset - start);
            }
            if (!replaced) output.Write(replacement, 0, replacement.Length);
            return output.ToArray();
        }

        private static ulong ReadRawVarint(byte[] data, ref int offset)
        {
            ulong value = 0;
            int shift = 0;
            while (offset < data.Length && shift < 64)
            {
                byte next = data[offset++];
                value |= (ulong)(next & 0x7f) << shift;
                if ((next & 0x80) == 0) return value;
                shift += 7;
            }
            throw new InvalidOperationException("Malformed channel protobuf varint.");
        }

        private static void SkipRawField(byte[] data, ref int offset, int wire)
        {
            if (wire == 0) ReadRawVarint(data, ref offset);
            else if (wire == 1) offset += 8;
            else if (wire == 2)
            {
                // ReadRawVarint moves offset itself. A compound assignment
                // would reuse its old value and lose the length-prefix bytes.
                int length=checked((int)ReadRawVarint(data,ref offset));
                if(length>data.Length-offset)throw new InvalidOperationException("Truncated protobuf field.");
                offset+=length;
            }
            else if (wire == 5) offset += 4;
            else throw new InvalidOperationException("Unsupported channel protobuf wire type.");
            if (offset > data.Length) throw new InvalidOperationException("Truncated channel protobuf field.");
        }

        private static byte[] EncodeRawVarintField(int field, uint value)
        {
            MemoryStream stream = new MemoryStream(8);
            WriteVarintField(stream, field, value);
            return stream.ToArray();
        }

        private static byte[] EncodeRawFixed32Field(int field, uint value)
        {
            MemoryStream stream = new MemoryStream(8);
            WriteFixed32(stream, field, value);
            return stream.ToArray();
        }

        public static byte[] EncodePing(uint toNode, uint packetId)
        {
            byte[] payload = Encoding.ASCII.GetBytes("ping");
            return EncodeDataPacket(toNode, packetId, 32, payload, true); // PortNum.REPLY_APP
        }

        public static byte[] EncodeTelemetryRequest(uint toNode,uint packetId)
        {return EncodeTelemetryRequest(toNode,packetId,2);}
        public static byte[] EncodeTelemetryRequest(uint toNode,uint packetId,int variant)
        {
            if(toNode==0 || toNode==0xffffffff)throw new ArgumentException("Select one node.");
            if(variant<2 || variant>6)throw new ArgumentException("Unsupported telemetry request type.");
            return EncodeDataPacket(toNode,packetId,67,new byte[]{(byte)((variant<<3)|2),0},true);
        }

        public static byte[] EncodeReboot(uint toNode, uint packetId, int seconds)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteVarintField(admin, 97, (uint)seconds); // AdminMessage.reboot_seconds
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeShutdown(uint toNode, uint packetId, int seconds)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteVarintField(admin, 98, (uint)seconds); // AdminMessage.shutdown_seconds
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static byte[] EncodeFactoryResetConfig(uint toNode, uint packetId, int seconds)
        {
            MemoryStream admin = new MemoryStream(8);
            WriteVarintField(admin, 99, (uint)seconds); // AdminMessage.factory_reset_config
            return EncodeAdminPacket(toNode, packetId, admin.ToArray());
        }

        public static FromRadioItem DecodeFromRadio(byte[] payload)
        {
            ProtoReader reader = new ProtoReader(payload);
            FromRadioItem result = new FromRadioItem();
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 2 && wire == 2) { result = ParseMeshPacket(reader.ReadMessage()); result.FromRadioVariant = "packet"; return result; }
                if (field == 3 && wire == 2) { result = ParseMyInfo(reader.ReadMessage()); result.FromRadioVariant = "my_info"; return result; }
                if (field == 4 && wire == 2)
                {
                    result.Kind = FromRadioKind.Node;
                    result.FromRadioVariant = "node_info";
                    result.Node = ParseNode(reader.ReadMessage());
                    return result;
                }
                if (field == 5 && wire == 2)
                {
                    result.Kind = FromRadioKind.Config;
                    result.FromRadioVariant = "config";
                    result.Config = ParseConfig(reader.ReadMessage());
                    return result;
                }
                if (field == 7 && wire == 0)
                {
                    result.Kind = FromRadioKind.ConfigComplete;
                    result.FromRadioVariant = "config_complete_id";
                    result.Number = (uint)reader.ReadVarint();
                    return result;
                }
                if (field == 10 && wire == 2)
                {
                    result.Kind = FromRadioKind.Channel;
                    result.FromRadioVariant = "channel";
                    byte[] channelBytes = reader.ReadBytes();
                    result.Channel = ParseChannel(new ProtoReader(channelBytes));
                    result.Channel.RawChannelBytes = channelBytes;
                    return result;
                }
                if (field == 11 && wire == 2)
                {
                    result.Kind = FromRadioKind.QueueStatus; result.FromRadioVariant = "queueStatus";
                    ProtoReader queue = reader.ReadMessage(); int qfield, qwire;
                    while (queue.ReadTag(out qfield, out qwire)) {
                        if (qfield == 1 && qwire == 0) result.QueueResult = unchecked((int)queue.ReadVarint());
                        else if (qfield == 4 && qwire == 0) result.PacketId = (uint)queue.ReadVarint();
                        else queue.Skip(qwire);
                    }
                    return result;
                }
                result.FromRadioVariant = FromRadioVariantName(field);
                reader.Skip(wire);
            }
            return result;
        }

        private static string FromRadioVariantName(int field)
        {
            if (field == 1) return "id";
            if (field == 2) return "packet";
            if (field == 3) return "my_info";
            if (field == 4) return "node_info";
            if (field == 5) return "config";
            if (field == 6) return "log_record";
            if (field == 7) return "config_complete_id";
            if (field == 8) return "rebooted";
            if (field == 9) return "module_config";
            if (field == 10) return "channel";
            if (field == 11) return "queue_status";
            if (field == 12) return "xmodem_packet";
            if (field == 13) return "metadata";
            if (field == 14) return "mqtt_proxy";
            if (field == 15) return "file_info";
            return "field_" + field.ToString();
        }

        private static RadioConfigInfo ParseConfig(ProtoReader reader)
        {
            RadioConfigInfo config = new RadioConfigInfo();
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 2) {
                    config.RawDeviceConfig = reader.ReadBytes();
                    config.Role = 0; config.HasRole = true;
                    ParseDeviceConfig(new ProtoReader(config.RawDeviceConfig), config);
                }
                else if (field == 2 && wire == 2) {
                    config.RawPositionConfig=reader.ReadBytes();
                    config.HasPositionBroadcastSecs=config.HasSmartPosition=config.HasFixedPosition=config.HasGpsUpdateInterval=config.HasGpsMode=true;
                    ParsePositionConfig(new ProtoReader(config.RawPositionConfig),config);
                }
                else if (field == 6 && wire == 2) {
                    config.RawLoraConfig = reader.ReadBytes();
                    config.Region = config.ModemPreset = config.HopLimit = 0;
                    config.HasRegion = config.HasModemPreset = config.HasHopLimit = true;
                    ParseLoraConfig(new ProtoReader(config.RawLoraConfig), config);
                }
                else reader.Skip(wire);
            }
            return config;
        }

        private static void ParseDeviceConfig(ProtoReader reader, RadioConfigInfo config)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0)
                {
                    config.Role = (int)reader.ReadVarint();
                    config.HasRole = true;
                }
                else reader.Skip(wire);
            }
        }

        private static void ParsePositionConfig(ProtoReader reader, RadioConfigInfo config)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0)
                {
                    config.PositionBroadcastSecs = (int)reader.ReadVarint();
                    config.HasPositionBroadcastSecs = true;
                }
                else if (field == 2 && wire == 0)
                {
                    config.SmartPosition = reader.ReadVarint() != 0;
                    config.HasSmartPosition = true;
                }
                else if (field == 3 && wire == 0)
                {
                    config.FixedPosition = reader.ReadVarint() != 0;
                    config.HasFixedPosition = true;
                }
                else if (field == 5 && wire == 0)
                {
                    config.GpsUpdateInterval = (int)reader.ReadVarint();
                    config.HasGpsUpdateInterval = true;
                }
                else if (field == 13 && wire == 0)
                {
                    config.GpsMode = (int)reader.ReadVarint();
                    config.HasGpsMode = true;
                }
                else reader.Skip(wire);
            }
        }

        private static void ParseLoraConfig(ProtoReader reader, RadioConfigInfo config)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 2 && wire == 0)
                {
                    config.ModemPreset = (int)reader.ReadVarint();
                    config.HasModemPreset = true;
                }
                else if (field == 7 && wire == 0)
                {
                    config.Region = (int)reader.ReadVarint();
                    config.HasRegion = true;
                }
                else if (field == 8 && wire == 0)
                {
                    config.HopLimit = (int)reader.ReadVarint();
                    config.HasHopLimit = true;
                }
                else reader.Skip(wire);
            }
        }

        private static FromRadioItem ParseMeshPacket(ProtoReader reader)
        {
            FromRadioItem result = new FromRadioItem();
            uint from = 0;
            uint to = 0;
            PacketData packetData = null;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 5) from = reader.ReadFixed32();
                else if (field == 2 && wire == 5) to = reader.ReadFixed32();
                else if (field == 3 && wire == 0) { result.ChannelIndex = (int)reader.ReadVarint(); result.HasChannelIndex = true; }
                else if (field == 4 && wire == 2) packetData = ParsePacketData(reader.ReadMessage());
                else if (field == 6 && wire == 5) result.PacketId = reader.ReadFixed32();
                else if (field == 8 && wire == 5) { result.Snr = reader.ReadFloat(); result.HasSnr = true; }
                else if (field == 12 && wire == 0) { result.Rssi = unchecked((int)reader.ReadVarint()); result.HasRssi = true; }
                else reader.Skip(wire);
            }
            result.Number = from;
            result.ToNode = to;
            if (packetData != null) result.PortNum = packetData.PortNum;
            if(packetData!=null){result.RequestId=packetData.RequestId;result.ReplyId=packetData.ReplyId;result.WantResponse=packetData.WantResponse;}
            if (packetData != null && packetData.PortNum == 5)
            {
                result.Kind = FromRadioKind.Routing; result.HasRoutingError = packetData.HasRoutingError;
                result.RoutingError = packetData.RoutingError;
            }
            else if (packetData != null && packetData.Channel != null)
            {
                result.Kind = FromRadioKind.AdminChannel;
                result.Channel = packetData.Channel;
                result.SessionPasskey = packetData.SessionPasskey;
            }
            else if(packetData!=null && packetData.Telemetry!=null && !packetData.Telemetry.HasAny && packetData.WantResponse)
                result.Kind=FromRadioKind.TelemetryRequest;
            else if (packetData != null && packetData.Telemetry != null && packetData.Telemetry.HasAny)
            {
                result.Kind = FromRadioKind.Telemetry;
                if (!result.HasChannelIndex) result.ChannelIndex = 0;
                result.Telemetry = packetData.Telemetry;
            }
            else if (packetData != null && packetData.PortNum == 7)
            {
                // This payload is compressed data, not UTF-8. Keep it out of chat
                // and auto-reply matching until a real decoder is available.
                result.Kind = FromRadioKind.UnsupportedText;
                result.Text = "Compressed Meshtastic text received; decoding is not supported by this client.";
            }
            else if (packetData != null && packetData.Text != null)
            {
                result.Kind = FromRadioKind.TextMessage;
                if (!result.HasChannelIndex) result.ChannelIndex = 0;
                result.Text = packetData.Text;
            }
            else if (packetData != null && packetData.UserInfo != null)
            {
                result.Kind = FromRadioKind.UserInfo;
                packetData.UserInfo.Number = from;
                result.Node = packetData.UserInfo;
            }
            else if (packetData != null && packetData.Position != null && packetData.Position.HasPosition)
            {
                result.Kind = FromRadioKind.Position;
                packetData.Position.Number = from;
                result.Node = packetData.Position;
            }
            return result;
        }

        private sealed class PacketData
        {
            public bool HasRoutingError;
            public int RoutingError;
            public int PortNum = -1;
            public uint RequestId;
            public uint ReplyId;
            public bool WantResponse;
            public TelemetryInfo Telemetry;
            public string Text;
            public ChannelInfo Channel;
            public byte[] SessionPasskey;
            public NodeInfo UserInfo;
            public NodeInfo Position;
        }

        private static PacketData ParsePacketData(ProtoReader reader)
        {
            int portnum = 0;
            bool resultWantResponse=false;uint resultReplyId=0,resultRequestId=0;
            byte[] payload = null;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) portnum = (int)reader.ReadVarint();
                else if (field == 2 && wire == 2) payload = reader.ReadBytes();
                else if(field==3 && wire==0)resultWantResponse=reader.ReadVarint()!=0;
                else if(field==6 && wire==5)resultRequestId=reader.ReadFixed32();
                else if(field==7 && wire==5)resultReplyId=reader.ReadFixed32();
                else reader.Skip(wire);
            }
            PacketData result = new PacketData();
            result.PortNum = portnum;
            result.WantResponse=resultWantResponse;result.RequestId=resultRequestId;result.ReplyId=resultReplyId;
            if (payload == null) return result;
            if (portnum == 5) {
                ProtoReader routing = new ProtoReader(payload); int rfield, rwire;
                while (routing.ReadTag(out rfield, out rwire)) {
                    if (rfield == 3 && rwire == 0) { result.HasRoutingError = true; result.RoutingError = (int)routing.ReadVarint(); }
                    else routing.Skip(rwire);
                }
            }
            else if (portnum == 6) ParseAdminChannelResponse(payload, result); // ADMIN_APP
            else if (portnum == 67) result.Telemetry = ParseTelemetry(new ProtoReader(payload)); // TELEMETRY_APP
            else if (portnum == 3)
            {
                result.Position = new NodeInfo();
                ParsePosition(new ProtoReader(payload), result.Position);
                if (!result.Position.HasPosition) result.Position = null;
            }
            else if (portnum == 4)
            {
                result.UserInfo = new NodeInfo();
                ParseUser(new ProtoReader(payload), result.UserInfo);
                if (result.UserInfo.Id.Length == 0 && result.UserInfo.LongName.Length == 0 && result.UserInfo.ShortName.Length == 0)
                    result.UserInfo = null;
            }
            else if (portnum == 1 || portnum == 10 || portnum == 11 || portnum == 32)
                result.Text = Encoding.UTF8.GetString(payload, 0, payload.Length);
            return result;
        }

        public static string PortNumName(int portnum)
        {
            if (portnum == 0) return "UNKNOWN_APP";
            if (portnum == 1) return "TEXT_MESSAGE_APP";
            if (portnum == 3) return "POSITION_APP";
            if (portnum == 4) return "NODEINFO_APP";
            if (portnum == 5) return "ROUTING_APP";
            if (portnum == 6) return "ADMIN_APP";
            if (portnum == 7) return "TEXT_MESSAGE_COMPRESSED_APP";
            if (portnum == 10) return "DETECTION_SENSOR_APP";
            if (portnum == 11) return "ALERT_APP";
            if (portnum == 32) return "REPLY_APP";
            if (portnum == 67) return "TELEMETRY_APP";
            return "APP_" + portnum.ToString();
        }

        private static void ParseAdminChannelResponse(byte[] payload, PacketData result)
        {
            ProtoReader reader = new ProtoReader(payload);
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 2 && wire == 2)
                {
                    byte[] raw = reader.ReadBytes();
                    result.Channel = ParseChannel(new ProtoReader(raw));
                    result.Channel.RawChannelBytes = raw;
                }
                else if (field == 101 && wire == 2) result.SessionPasskey = reader.ReadBytes();
                else reader.Skip(wire);
            }
        }

        private static TelemetryInfo ParseTelemetry(ProtoReader reader)
        {
            TelemetryInfo telemetry = new TelemetryInfo();
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 5)
                {
                    uint time = reader.ReadFixed32();
                    if (time > 0)
                    {
                        try { telemetry.LastTelemetry = new DateTime(1970, 1, 1).AddSeconds(time).ToLocalTime(); }
                        catch { }
                    }
                }
                else if (field == 2 && wire == 2) ParseTelemetryDevice(reader.ReadMessage(), telemetry);
                else if (field == 3 && wire == 2) ParseTelemetryEnvironment(reader.ReadMessage(), telemetry);
                else if (field == 4 && wire == 2) ParseTelemetryAirQuality(reader.ReadMessage(), telemetry);
                else if (field == 5 && wire == 2) ParseTelemetryPower(reader.ReadMessage(), telemetry);
                else if (field == 6 && wire == 2) ParseTelemetryLocalStats(reader.ReadMessage(), telemetry);
                else if (field == 7 && wire == 2) ParseTelemetryHealth(reader.ReadMessage(), telemetry);
                else if (field == 8 && wire == 2) ParseTelemetryHost(reader.ReadMessage(), telemetry);
                else if (field == 9 && wire == 2) ParseTelemetryTraffic(reader.ReadMessage(), telemetry);
                else reader.Skip(wire);
            }
            if (telemetry.LastTelemetry == DateTime.MinValue && telemetry.HasAny) telemetry.LastTelemetry = DateTime.Now;
            return telemetry;
        }

        private static void ParseTelemetryDevice(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) telemetry.Set("Battery", ((uint)reader.ReadVarint()).ToString() + "%");
                else if (field == 2 && wire == 5) telemetry.Set("Voltage", reader.ReadFloat().ToString("0.00") + "V");
                else if (field == 3 && wire == 5) telemetry.Set("Channel", reader.ReadFloat().ToString("0.0") + "%");
                else if (field == 4 && wire == 5) telemetry.Set("Air TX", reader.ReadFloat().ToString("0.0") + "%");
                else if (field == 5 && wire == 0) telemetry.Set("Uptime", FormatUptime((uint)reader.ReadVarint()));
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryEnvironment(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            int oneWireIndex = 1;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 5) telemetry.Set("Temp", reader.ReadFloat().ToString("0.0") + "C");
                else if (field == 2 && wire == 5) telemetry.Set("Humidity", reader.ReadFloat().ToString("0.0") + "%");
                else if (field == 3 && wire == 5) telemetry.Set("Pressure", reader.ReadFloat().ToString("0.0") + "hPa");
                else if (field == 4 && wire == 5) telemetry.Set("Gas", reader.ReadFloat().ToString("0.00") + "MOhm");
                else if (field == 5 && wire == 5) telemetry.Set("Env Voltage", reader.ReadFloat().ToString("0.00") + "V");
                else if (field == 6 && wire == 5) telemetry.Set("Env Current", reader.ReadFloat().ToString("0.00") + "mA");
                else if (field == 7 && wire == 0) telemetry.Set("IAQ", ((uint)reader.ReadVarint()).ToString());
                else if (field == 8 && wire == 5) telemetry.Set("Distance", reader.ReadFloat().ToString("0") + "mm");
                else if (field == 9 && wire == 5) telemetry.Set("Lux", reader.ReadFloat().ToString("0") + "lx");
                else if (field == 10 && wire == 5) telemetry.Set("White Lux", reader.ReadFloat().ToString("0") + "lx");
                else if (field == 11 && wire == 5) telemetry.Set("IR Lux", reader.ReadFloat().ToString("0") + "lx");
                else if (field == 12 && wire == 5) telemetry.Set("UV Lux", reader.ReadFloat().ToString("0") + "lx");
                else if (field == 13 && wire == 0) telemetry.Set("Wind Dir", ((uint)reader.ReadVarint()).ToString() + "deg");
                else if (field == 14 && wire == 5) telemetry.Set("Wind", reader.ReadFloat().ToString("0.0") + "m/s");
                else if (field == 15 && wire == 5) telemetry.Set("Weight", reader.ReadFloat().ToString("0.00") + "kg");
                else if (field == 16 && wire == 5) telemetry.Set("Wind Gust", reader.ReadFloat().ToString("0.0") + "m/s");
                else if (field == 17 && wire == 5) telemetry.Set("Wind Lull", reader.ReadFloat().ToString("0.0") + "m/s");
                else if (field == 18 && wire == 5) telemetry.Set("Radiation", reader.ReadFloat().ToString("0.00") + "uR/h");
                else if (field == 19 && wire == 5) telemetry.Set("Rain 1h", reader.ReadFloat().ToString("0.0") + "mm");
                else if (field == 20 && wire == 5) telemetry.Set("Rain 24h", reader.ReadFloat().ToString("0.0") + "mm");
                else if (field == 21 && wire == 0) telemetry.Set("Soil Moist", ((uint)reader.ReadVarint()).ToString() + "%");
                else if (field == 22 && wire == 5) telemetry.Set("Soil Temp", reader.ReadFloat().ToString("0.0") + "C");
                else if (field == 23 && wire == 5) telemetry.Set("OneWire " + (oneWireIndex++).ToString(), reader.ReadFloat().ToString("0.0") + "C");
                else if (field == 23 && wire == 2)
                {
                    ProtoReader packed = reader.ReadMessage();
                    while (!packed.End) telemetry.Set("OneWire " + (oneWireIndex++).ToString(), packed.ReadFloat().ToString("0.0") + "C");
                }
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryAirQuality(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field >= 1 && field <= 13 && wire == 0) telemetry.Set(AirQualityName(field), ((uint)reader.ReadVarint()).ToString());
                else if (field >= 14 && field <= 18 && wire == 5) telemetry.Set(AirQualityName(field), reader.ReadFloat().ToString("0.0"));
                else if (field == 19 && wire == 0) telemetry.Set("PM4.0 std", ((uint)reader.ReadVarint()).ToString());
                else if (field == 20 && wire == 0) telemetry.Set("Particles 4.0", ((uint)reader.ReadVarint()).ToString());
                else if (field >= 21 && field <= 25 && wire == 5) telemetry.Set(AirQualityName(field), reader.ReadFloat().ToString("0.0"));
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryPower(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (wire == 5 && field >= 1 && field <= 16)
                {
                    int channel = ((field - 1) / 2) + 1;
                    // Upstream PowerTelemetry/INA sensors report current in
                    // milliamps, just like EnvironmentMetrics.current.
                    string kind = (field % 2) == 1 ? "V" : "mA";
                    telemetry.Set("CH" + channel.ToString() + " " + kind, reader.ReadFloat().ToString("0.00") + kind);
                }
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryLocalStats(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) telemetry.Set("Stats Uptime", FormatUptime((uint)reader.ReadVarint()));
                else if (field == 2 && wire == 5) telemetry.Set("Stats Channel", reader.ReadFloat().ToString("0.0") + "%");
                else if (field == 3 && wire == 5) telemetry.Set("Stats Air TX", reader.ReadFloat().ToString("0.0") + "%");
                else if (field >= 4 && field <= 14 && wire == 0) telemetry.Set(LocalStatsName(field), ((uint)reader.ReadVarint()).ToString());
                else if (field == 15 && wire == 0) telemetry.Set("Noise Floor", unchecked((int)reader.ReadVarint()).ToString() + "dBm");
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryHealth(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) telemetry.Set("Heart", ((uint)reader.ReadVarint()).ToString() + "bpm");
                else if (field == 2 && wire == 0) telemetry.Set("SpO2", ((uint)reader.ReadVarint()).ToString() + "%");
                else if (field == 3 && wire == 5) telemetry.Set("Body Temp", reader.ReadFloat().ToString("0.0") + "C");
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryHost(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) telemetry.Set("Host Uptime", FormatUptime((uint)reader.ReadVarint()));
                else if (field == 9 && wire == 2) telemetry.Set("Host Info", reader.ReadString());
                else if (wire == 0) telemetry.Set("Host " + field.ToString(), reader.ReadVarint().ToString());
                else reader.Skip(wire);
            }
        }

        private static void ParseTelemetryTraffic(ProtoReader reader, TelemetryInfo telemetry)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (wire == 0) telemetry.Set("Traffic " + field.ToString(), ((uint)reader.ReadVarint()).ToString());
                else reader.Skip(wire);
            }
        }

        private static string AirQualityName(int field)
        {
            string[] names = new string[] { "", "PM1 std", "PM2.5 std", "PM10 std", "PM1 env", "PM2.5 env", "PM10 env", "Particles 0.3", "Particles 0.5", "Particles 1.0", "Particles 2.5", "Particles 5.0", "Particles 10", "CO2", "CO2 Temp", "CO2 Hum", "Formaldehyde", "Form Hum", "Form Temp", "PM4.0 std", "Particles 4.0", "PM Temp", "PM Hum", "VOC", "NOx", "Particle Size" };
            return field >= 0 && field < names.Length ? names[field] : "Air " + field.ToString();
        }

        private static string LocalStatsName(int field)
        {
            string[] names = new string[] { "", "Stats Uptime", "Stats Channel", "Stats Air TX", "Packets TX", "Packets RX", "Bad RX", "Online Nodes", "Total Nodes", "RX Dupe", "TX Relay", "TX Relay Cancel", "Heap Total", "Heap Free", "TX Dropped" };
            return field >= 0 && field < names.Length ? names[field] : "Stats " + field.ToString();
        }

        private static string FormatUptime(uint seconds)
        {
            uint days = seconds / 86400;
            seconds %= 86400;
            uint hours = seconds / 3600;
            seconds %= 3600;
            uint minutes = seconds / 60;
            if (days > 0) return days.ToString() + "d " + hours.ToString() + "h";
            if (hours > 0) return hours.ToString() + "h " + minutes.ToString() + "m";
            return minutes.ToString() + "m";
        }

        private static FromRadioItem ParseMyInfo(ProtoReader reader)
        {
            FromRadioItem result = new FromRadioItem();
            result.Kind = FromRadioKind.MyInfo;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) result.Number = (uint)reader.ReadVarint();
                else if (field == 15 && wire == 0) result.ExpectedNodeCount = (uint)reader.ReadVarint();
                else reader.Skip(wire);
            }
            return result;
        }

        private static NodeInfo ParseNode(ProtoReader reader)
        {
            NodeInfo node = new NodeInfo(); node.HasNodeFavorite = true;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) node.Number = (uint)reader.ReadVarint();
                else if (field == 2 && wire == 2) { node.RawUser = reader.ReadBytes(); ParseUser(new ProtoReader(node.RawUser), node); }
                else if (field == 3 && wire == 2) ParsePosition(reader.ReadMessage(), node);
                else if (field == 4 && wire == 5) { node.Snr = reader.ReadFloat(); node.HasSnr = true; }
                else if (field == 5 && wire == 5) node.LastHeard = reader.ReadFixed32();
                else if (field == 6 && wire == 2) ParseDeviceMetrics(reader.ReadMessage(), node);
                else if (field == 10 && wire == 0) node.IsNodeFavorite = reader.ReadVarint() != 0;
                else if (field == 9 && wire == 0) { node.HopsAway = (uint)reader.ReadVarint(); node.HasHopsAway = true; }
                else reader.Skip(wire);
            }
            return node;
        }

        private static void ParseUser(ProtoReader reader, NodeInfo node)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (wire == 2 && field == 1) node.Id = reader.ReadString();
                else if (wire == 2 && field == 2) node.LongName = reader.ReadString();
                else if (wire == 2 && field == 3) node.ShortName = reader.ReadString();
                else reader.Skip(wire);
            }
        }

        private static void ParsePosition(ProtoReader reader, NodeInfo node)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 5) { node.LatitudeI = reader.ReadSFixed32(); node.HasPosition = true; }
                else if (field == 2 && wire == 5) { node.LongitudeI = reader.ReadSFixed32(); node.HasPosition = true; }
                else reader.Skip(wire);
            }
        }

        private static void ParseDeviceMetrics(ProtoReader reader, NodeInfo node)
        {
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0)
                {
                    node.BatteryLevel = unchecked((int)(uint)reader.ReadVarint());
                    node.HasBatteryLevel = true;
                }
                else if (field == 2 && wire == 5)
                {
                    node.Voltage = reader.ReadFloat();
                    node.HasVoltage = true;
                }
                else reader.Skip(wire);
            }
        }

        private static ChannelInfo ParseChannel(ProtoReader reader)
        {
            ChannelInfo channel = new ChannelInfo();
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) channel.Index = unchecked((int)(uint)reader.ReadVarint());
                else if (field == 2 && wire == 2) ParseChannelSettings(reader.ReadMessage(), channel);
                else if (field == 3 && wire == 0) channel.Role = (int)reader.ReadVarint();
                else reader.Skip(wire);
            }
            return channel;
        }

        private static void ParseChannelSettings(ProtoReader reader, ChannelInfo channel)
        {
            channel.PositionPrecision=0;channel.HasPositionPrecision=true;
            // Proto3 omits an empty bytes field. Treat a missing PSK as the
            // canonical no-encryption value so edit/readback remains usable.
            channel.Psk = new byte[0];
            channel.PskLength = 0;
            channel.HasPskLength = true;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 2 && wire == 2)
                {
                    byte[] psk = reader.ReadBytes();
                    if (psk != null && psk.Length == 1 && psk[0] == 0) psk = new byte[0];
                    channel.Psk = psk;
                    channel.PskLength = psk == null ? 0 : psk.Length;
                    channel.HasPskLength = true;
                }
                else if (field == 3 && wire == 2) channel.Name = reader.ReadString();
                else if (field == 5 && wire == 0) { channel.UplinkEnabled = reader.ReadVarint() != 0; channel.HasUplinkEnabled = true; }
                else if (field == 6 && wire == 0) { channel.DownlinkEnabled = reader.ReadVarint() != 0; channel.HasDownlinkEnabled = true; }
                else if (field == 7 && wire == 2) ParseChannelModuleSettings(reader.ReadMessage(), channel);
                else reader.Skip(wire);
            }
            // An omitted psk is the valid no-encryption form, not unknown data.
            if (!channel.HasPskLength)
            {
                channel.Psk = new byte[0];
                channel.PskLength = 0;
                channel.HasPskLength = true;
            }
        }

        private static void ParseChannelModuleSettings(ProtoReader reader, ChannelInfo channel)
        {
            // This is a complete protobuf message. Omitted precision is the
            // defined zero value, including when a radio reads OFF back as {}.
            channel.PositionPrecision=0;channel.HasPositionPrecision=true;
            int field, wire;
            while (reader.ReadTag(out field, out wire))
            {
                if (field == 1 && wire == 0) { channel.PositionPrecision = (int)reader.ReadVarint(); channel.HasPositionPrecision = true; }
                else if (field == 2 && wire == 0) { channel.Muted = reader.ReadVarint() != 0; channel.HasMuted = true; }
                else reader.Skip(wire);
            }
        }

        private static void WriteVarint(Stream stream, ulong value)
        {
            while (value >= 0x80)
            {
                stream.WriteByte((byte)(value | 0x80));
                value >>= 7;
            }
            stream.WriteByte((byte)value);
        }

        private static byte[] EncodeAdminPacket(uint toNode, uint packetId, byte[] adminPayload)
        {
            MemoryStream data = new MemoryStream(96);
            WriteVarintField(data, 1, 6); // PortNum.ADMIN_APP
            WriteBytes(data, 2, adminPayload);
            WriteBool(data, 3, true);

            MemoryStream packet = new MemoryStream(128);
            WriteFixed32(packet, 2, toNode);
            WriteBytes(packet, 4, data.ToArray());
            WriteFixed32(packet, 6, packetId);
            WriteBool(packet, 10, true);

            MemoryStream toRadio = new MemoryStream(140);
            WriteBytes(toRadio, 1, packet.ToArray());
            return toRadio.ToArray();
        }

        private static byte[] EncodeDataPacket(uint toNode, uint packetId, uint portNum, byte[] payload, bool wantResponse)
        { return EncodeDataPacket(toNode, packetId, portNum, payload, wantResponse, wantResponse); }

        private static byte[] EncodeDataPacket(uint toNode, uint packetId, uint portNum, byte[] payload, bool wantResponse, bool wantAck)
        { return EncodeDataPacket(toNode,packetId,portNum,payload,wantResponse,wantAck,0); }

        private static byte[] EncodeDataPacket(uint toNode, uint packetId, uint portNum, byte[] payload, bool wantResponse, bool wantAck, int channelIndex)
        {
            MemoryStream data = new MemoryStream(160);
            WriteVarintField(data, 1, portNum);
            WriteBytes(data, 2, payload);
            if (wantResponse) WriteBool(data, 3, true);

            MemoryStream packet = new MemoryStream(192);
            if (toNode != 0) WriteFixed32(packet, 2, toNode);
            if (channelIndex != 0) WriteVarintField(packet, 3, (uint)channelIndex);
            WriteBytes(packet, 4, data.ToArray());
            WriteFixed32(packet, 6, packetId);
            if (wantAck) WriteBool(packet, 10, true);

            MemoryStream toRadio = new MemoryStream(220);
            WriteBytes(toRadio, 1, packet.ToArray());
            return toRadio.ToArray();
        }

        private static void WriteVarintField(Stream stream, int field, uint value)
        {
            WriteVarint(stream, (uint)(field << 3));
            WriteVarint(stream, value);
        }

        private static void WriteBool(Stream stream, int field, bool value)
        {
            WriteVarintField(stream, field, value ? 1u : 0u);
        }

        private static void WriteBytes(Stream stream, int field, byte[] value)
        {
            if (value == null) value = new byte[0];
            WriteVarint(stream, (uint)((field << 3) | 2));
            WriteVarint(stream, (uint)value.Length);
            stream.Write(value, 0, value.Length);
        }

        private static void WriteString(Stream stream, int field, string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value == null ? "" : value);
            WriteBytes(stream, field, bytes);
        }

        private static void WriteFixed32(Stream stream, int field, uint value)
        {
            WriteVarint(stream, (uint)((field << 3) | 5));
            stream.WriteByte((byte)value);
            stream.WriteByte((byte)(value >> 8));
            stream.WriteByte((byte)(value >> 16));
            stream.WriteByte((byte)(value >> 24));
        }
    }
}
