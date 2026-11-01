using System;
using System.Collections;
using System.Text;

namespace MeshPDACE.Core
{
    internal static class MeshCoreProtocol
    {
        public const byte CommandAppStart = 0x01;
        public const byte CommandSendTextMessage = 0x02;
        public const byte CommandSendChannelTextMessage = 0x03;
        public const byte CommandGetContacts = 0x04;
        public const byte CommandGetDeviceTime = 0x05;
        public const byte CommandSetDeviceTime = 0x06;
        public const byte CommandSendSelfAdvert = 0x07;
        public const byte CommandAddUpdateContact = 0x09;
        public const byte CommandSyncNextMessage = 0x0A;
        public const byte CommandRemoveContact = 0x0F;
        public const byte CommandImportContact = 0x12;
        public const byte CommandGetBatteryAndStorage = 0x14;
        public const byte CommandDeviceQuery = 0x16;
        public const byte CommandSendLogin = 0x1A;
        public const byte CommandLogout = 0x1D;
        public const byte CommandSendBinaryRequest = 0x32;
        public const byte CommandSendTelemetryRequest = 0x27;
        public const byte CommandGetChannel = 0x1F;
        public const byte CommandGetContactByKey = 0x1E;
        public const byte CommandSetChannel = 0x20;
        public const byte CommandSendTracePath = 0x24;
        public const byte CommandGetStats = 0x38;
        public const byte CommandSendPathDiscoveryRequest = 0x34;

        public const byte ResponseOk = 0x00;
        public const byte ResponseError = 0x01;
        public const byte ResponseContactsStart = 0x02;
        public const byte ResponseContact = 0x03;
        public const byte ResponseEndOfContacts = 0x04;
        public const byte ResponseSelfInfo = 0x05;
        public const byte ResponseExportContact = 0x0B;
        public const byte ResponseSent = 0x06;
        public const byte ResponseContactMessage = 0x07;
        public const byte ResponseChannelMessage = 0x08;
        public const byte ResponseCurrentTime = 0x09;
        public const byte ResponseNoMoreMessages = 0x0A;
        public const byte ResponseBatteryAndStorage = 0x0C;
        public const byte ResponseDeviceInfo = 0x0D;
        public const byte ResponseContactMessageV3 = 0x10;
        public const byte ResponseChannelMessageV3 = 0x11;
        public const byte ResponseChannelInfo = 0x12;
        public const byte ResponseStats = 0x18;
        public const byte ResponseChannelDataReceive = 0x1B;

        public const byte PushAdvert = 0x80;
        public const byte PushPathUpdated = 0x81;
        public const byte PushSendConfirmed = 0x82;
        public const byte PushMessageWaiting = 0x83;
        public const byte PushRawData = 0x84;
        public const byte PushLoginSuccess = 0x85;
        public const byte PushLoginFail = 0x86;
        public const byte PushStatusResponse = 0x87;
        public const byte PushLogData = 0x88;
        public const byte PushTraceData = 0x89;
        public const byte PushNewAdvert = 0x8A;
        public const byte PushTelemetryResponse = 0x8B;
        public const byte PushBinaryResponse = 0x8C;
        public const byte PushPathDiscoveryResponse = 0x8D;
        public const byte PushControlData = 0x8E;
        public const byte PushContactDeleted = 0x8F;
        public const byte PushContactsFull = 0x90;

        public const byte StatsCore = 0x00;
        public const byte StatsRadio = 0x01;
        public const byte StatsPackets = 0x02;
        public const byte TextTypePlain = 0x00;
        public const int ProtocolVersion = 3;
        public const int ChannelReadLimit = 256;
        public const int PublicChannelIndex = 0;

        private const int ContactPubKeyOffset = 1;
        private const int ContactNameOffset = 100;
        private const int ContactNameLength = 32;

        public static byte[] CreateAppStart(string appName)
        {
            byte[] name = Encoding.ASCII.GetBytes(appName == null ? "MeshPDA" : appName);
            byte[] payload = new byte[8 + name.Length];
            payload[0] = CommandAppStart;
            payload[1] = ProtocolVersion;
            int i;
            for (i = 2; i < 8; i++) payload[i] = (byte)' ';
            Array.Copy(name, 0, payload, 8, name.Length);
            return payload;
        }

        public static byte[] CreateDeviceQuery()
        {
            return new byte[] { CommandDeviceQuery, ProtocolVersion };
        }

        public static byte[] CreateBatteryAndStorageQuery()
        {
            return new byte[] { CommandGetBatteryAndStorage };
        }

        public static byte[] CreateStatsQuery(byte statsType)
        {
            return new byte[] { CommandGetStats, statsType };
        }

        public static byte[] CreateContactsQuery()
        {
            return new byte[] { CommandGetContacts };
        }

        public static bool IsContactStreamProgress(byte command, byte response)
        {
            return command == CommandGetContacts &&
                (response == ResponseContactsStart || response == ResponseContact ||
                 response == ResponseEndOfContacts);
        }

        public static byte[] CreateSyncNextMessage()
        {
            return new byte[] { CommandSyncNextMessage };
        }

        public static byte[] CreateTelemetryRequest(string contactId)
        {
            byte[] key=FullPublicKey(contactId);
            if(key==null)throw new ArgumentException("A full contact public key is required.");
            byte[] payload=new byte[38];payload[0]=CommandSendBinaryRequest;Array.Copy(key,0,payload,1,32);
            payload[33]=3; // REQ_TYPE_GET_TELEMETRY_DATA
            payload[34]=0xFA; // inverse BASE|ENV: do not request location by default
            return payload;
        }
        public static byte[] CreateSelfTelemetryRequest()
        {return new byte[]{CommandSendTelemetryRequest,0,0,0};}

        public static byte[] CreateGetChannel(int index)
        {
            return new byte[] { CommandGetChannel, (byte)index };
        }

        public static byte[] CreatePublicText(string text, int channelIndex, uint timestamp)
        {
            byte[] message = Encoding.UTF8.GetBytes(text == null ? "" : text);
            byte[] payload = new byte[1 + 1 + 1 + 4 + message.Length];
            payload[0] = CommandSendChannelTextMessage;
            payload[1] = TextTypePlain;
            payload[2] = (byte)channelIndex;
            WriteUInt32(payload, 3, timestamp);
            Array.Copy(message, 0, payload, 7, message.Length);
            return payload;
        }

        public static byte[] CreateDirectText(byte[] pubKeyPrefix, string text, uint timestamp)
        {
            if (pubKeyPrefix == null || pubKeyPrefix.Length < 6) throw new ArgumentException("MeshCore contact prefix is missing.");
            byte[] message = Encoding.UTF8.GetBytes(text == null ? "" : text);
            byte[] payload = new byte[1 + 1 + 1 + 4 + 6 + message.Length];
            payload[0] = CommandSendTextMessage;
            payload[1] = TextTypePlain;
            payload[2] = 0x00;
            WriteUInt32(payload, 3, timestamp);
            Array.Copy(pubKeyPrefix, 0, payload, 7, 6);
            Array.Copy(message, 0, payload, 13, message.Length);
            return payload;
        }

        public static byte[] CreateSendSelfAdvert(bool flood)
        {
            return new byte[] { CommandSendSelfAdvert, flood ? (byte)1 : (byte)0 };
        }

        public static byte[] CreateSetChannel(int index, string name, byte[] key)
        {
            if (index <= 0 || index > 255) throw new ArgumentException("Public is protected; choose a free node slot.");
            ChannelKey.ValidateName(name);
            if (key == null || key.Length != 16) throw new ArgumentException("Channel key must be 16 bytes.");
            byte[] payload = new byte[50];payload[0]=CommandSetChannel;payload[1]=(byte)index;
            byte[] encoded=Encoding.UTF8.GetBytes(name);Array.Copy(encoded,0,payload,2,encoded.Length);
            Array.Copy(key,0,payload,34,16);return payload;
        }
        public static byte[] CreateLogout(byte[] key)
        {
            if(key==null||key.Length!=32)throw new ArgumentException("Full Room key is required.");
            byte[] payload=new byte[33];payload[0]=CommandLogout;Array.Copy(key,0,payload,1,32);return payload;
        }
        public static byte[] CreateRoomKeepAlive(byte[] key, uint since)
        {
            byte[] payload=new byte[38];payload[0]=CommandSendBinaryRequest;Array.Copy(key,0,payload,1,32);
            payload[33]=0x02;WriteUInt32(payload,34,since);return payload;
        }

        public static byte[] CreateGetContactByKey(string contactId)
        {
            byte[] key = FullPublicKey(contactId);
            string id = contactId == null ? "" : contactId;
            if (id.StartsWith("mc:")) id = id.Substring(3);
            if (key == null || id.Length != 64) throw new ArgumentException("A complete 32-byte contact public key is required.");
            byte[] payload = new byte[33];
            payload[0] = CommandGetContactByKey;
            Array.Copy(key, 0, payload, 1, 32);
            return payload;
        }

        public static byte[] CreateAddContact(MeshCoreContactInfo contact)
        {
            if (contact == null) throw new ArgumentException("Contact is missing.");
            byte[] key = FullPublicKey(contact.ContactId);
            string id = contact.ContactId == null ? "" : contact.ContactId;
            if (id.StartsWith("mc:")) id = id.Substring(3);
            if (key == null || id.Length != 64) throw new ArgumentException("A complete 32-byte contact public key is required.");
            // Upstream AddUpdateContact layout, with GPS and without optional
            // lastmod: the receiving node supplies its own lastmod. Routes from
            // another companion are not portable; start with the flood sentinel.
            byte[] payload = new byte[144];
            payload[0] = CommandAddUpdateContact;
            Array.Copy(key, 0, payload, 1, 32);
            payload[33] = (byte)(contact.AdvertType >= 1 && contact.AdvertType <= 4 ? contact.AdvertType : 1);
            payload[34] = 0;
            payload[35] = 0xFF;
            string name = contact.DisplayName;
            byte[] encoded = Encoding.UTF8.GetBytes(name);
            while (encoded.Length > 31 && name.Length > 0)
            {
                name = name.Substring(0, name.Length - 1);
                encoded = Encoding.UTF8.GetBytes(name);
            }
            Array.Copy(encoded, 0, payload, 100, encoded.Length);
            WriteUInt32(payload, 132, contact.LastAdvert);
            // The shared map model uses 1e-7 degrees; MeshCore stores 1e-6.
            WriteUInt32(payload, 136, contact.HasPosition ? unchecked((uint)(contact.LatitudeI / 10)) : 0);
            WriteUInt32(payload, 140, contact.HasPosition ? unchecked((uint)(contact.LongitudeI / 10)) : 0);
            return payload;
        }

        public static byte[] CreateRemoveContact(string contactId)
        {
            byte[] key = FullPublicKey(contactId);
            if (key == null) throw new ArgumentException("A complete 32-byte contact public key is required.");
            byte[] payload = new byte[33];
            payload[0] = CommandRemoveContact;
            Array.Copy(key, 0, payload, 1, 32);
            return payload;
        }

        public static byte[] CreateImportContactPacket(byte[] packet)
        {
            if (packet == null || packet.Length < 1 || packet.Length > 240)
                throw new ArgumentException("Contact QR packet size is invalid.");
            byte[] payload = new byte[packet.Length + 1];
            payload[0] = CommandImportContact;
            Array.Copy(packet, 0, payload, 1, packet.Length);
            return payload;
        }

        public static byte[] CreateLogin(byte[] fullPublicKey, string password)
        {
            if (fullPublicKey == null || fullPublicKey.Length < 32) throw new ArgumentException("MeshCore public key is missing.");
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password == null ? "" : password);
            if (passwordBytes.Length > 15 || (password != null && password.IndexOf('\0') >= 0)) throw new ArgumentException("Room password must be at most 15 UTF-8 bytes.");
            byte[] payload = new byte[1 + 32 + passwordBytes.Length];
            payload[0] = CommandSendLogin;
            Array.Copy(fullPublicKey, 0, payload, 1, 32);
            Array.Copy(passwordBytes, 0, payload, 33, passwordBytes.Length);
            return payload;
        }

        public static byte[] BuildFrame(byte[] payload)
        {
            if (payload == null) payload = new byte[0];
            byte[] frame = new byte[payload.Length + 3];
            frame[0] = (byte)'<';
            frame[1] = (byte)(payload.Length & 0xFF);
            frame[2] = (byte)((payload.Length >> 8) & 0xFF);
            Array.Copy(payload, 0, frame, 3, payload.Length);
            return frame;
        }

        public static bool TryReadFrame(ArrayList rxBytes, out byte[] payload)
        {
            payload = null;
            if (rxBytes == null) return false;

            while (rxBytes.Count >= 3)
            {
                byte prefix = (byte)rxBytes[0];
                if (prefix != (byte)'<' && prefix != (byte)'>')
                {
                    rxBytes.RemoveAt(0);
                    continue;
                }

                int size = ((byte)rxBytes[1]) | (((byte)rxBytes[2]) << 8);
                if (size < 0 || size > 4096)
                {
                    rxBytes.RemoveAt(0);
                    continue;
                }
                if (rxBytes.Count < size + 3) return false;

                payload = new byte[size];
                int i;
                for (i = 0; i < size; i++) payload[i] = (byte)rxBytes[i + 3];
                rxBytes.RemoveRange(0, size + 3);
                return true;
            }

            return false;
        }

        public static bool IsContactReplyForKey(byte[] data, string contactId)
        {
            // A readback must contain the complete contact, not just a key.
            return data != null && data.Length >= 144 && data[0] == ResponseContact &&
                "mc:" + Hex(data, 1, 32) == contactId;
        }

        public static MeshCoreContactFrame ParseContact(byte[] data)
        {
            if (data == null || data.Length < 36) return null;
            MeshCoreContactFrame contact = new MeshCoreContactFrame();
            contact.ContactId = "mc:" + Hex(data, ContactPubKeyOffset, Math.Min(32, data.Length - ContactPubKeyOffset));
            contact.AdvertType = data.Length > 33 ? data[33] : 0;
            contact.Flags = data.Length > 34 ? data[34] : 0;
            contact.PathLength = data.Length > 35 && data[35]!=255 ? data[35] : -1;
            contact.Alias = data.Length >= ContactNameOffset + ContactNameLength ? ReadUtf8Z(data, ContactNameOffset, ContactNameLength) : "";
            contact.PathSummary = ContactPathSummary(data, contact.PathLength);
            contact.LastAdvert = data.Length >= 136 ? ReadUInt32(data, 132) : 0;
            contact.LastModified = data.Length >= 148 ? ReadUInt32(data, 144) : 0;
            if (data.Length >= 144)
            {
                contact.LatitudeI = ReadInt32(data, 136);
                contact.LongitudeI = ReadInt32(data, 140);
                contact.HasPosition = contact.LatitudeI != 0 || contact.LongitudeI != 0;
            }
            return contact;
        }

        public static MeshCoreDeviceInfo ParseDeviceInfo(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            MeshCoreDeviceInfo info = new MeshCoreDeviceInfo();
            info.FirmwareCode = data.Length > 1 ? data[1] : 0;
            info.ContactSlots = data.Length > 2 ? data[2] * 2 : 0;
            info.MaxChannels = data.Length > 3 ? data[3] : 0;
            // Companion DeviceInfo: 4 header bytes + 4 PIN bytes, then
            // build[12], manufacturer[40], version[20], repeat and hash mode.
            // Older replies may omit trailing fields; never infer a 1B default.
            info.Build = data.Length > 8 ? ReadUtf8Z(data, 8, Math.Min(12, data.Length - 8)) : "";
            info.Model = data.Length > 20 ? ReadUtf8Z(data, 20, Math.Min(40, data.Length - 20)) : "";
            info.Version = data.Length > 60 ? ReadUtf8Z(data, 60, Math.Min(20, data.Length - 60)) : "";
            info.ClientRepeat = data.Length > 80 ? data[80] : -1;
            info.PathHashMode = data.Length > 81 ? data[81] : -1;
            return info;
        }

        public static MeshCoreChannelDetails ParseChannelInfo(byte[] data)
        {
            if (data == null || data.Length < 50) return null;
            MeshCoreChannelDetails channel = new MeshCoreChannelDetails();
            channel.Index = data[1];
            channel.Name = ReadUtf8Z(data, 2, 32);
            channel.HasSecret = !IsAllZero(data, 34, 16);
            channel.SecretLength = channel.HasSecret ? 16 : 0;
            channel.Secret = new byte[16];Array.Copy(data,34,channel.Secret,0,16);
            return channel;
        }

        public static MeshCoreStatsFrame ParseStats(byte[] data)
        {
            if (data == null || data.Length < 2) return null;
            MeshCoreStatsFrame stats = new MeshCoreStatsFrame();
            stats.Subtype = data[1];
            if (stats.Subtype == StatsCore && data.Length >= 11)
            {
                stats.BatteryMillivolts = ReadUInt16(data, 2);
                stats.UptimeSeconds = ReadUInt32(data, 4);
                stats.QueueLength = data[10];
            }
            else if (stats.Subtype == StatsRadio && data.Length >= 14)
            {
                stats.NoiseFloor = unchecked((short)ReadUInt16(data, 2));
                stats.LastRssi = SignedByte(data[4]);
                stats.LastSnr = SignedByte(data[5]) / 4.0f;
            }
            return stats;
        }

        public static MeshCoreMessageFrame ParseMessage(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            int code = data[0];
            bool v3 = code == ResponseContactMessageV3 || code == ResponseChannelMessageV3;
            int offset = v3 ? 4 : 1;

            if (code == ResponseChannelMessage || code == ResponseChannelMessageV3)
            {
                if (data.Length <= offset + 7) return null;
                MeshCoreMessageFrame msg = new MeshCoreMessageFrame();
                msg.IsChannel = true;
                msg.ChannelIndex = data[offset];
                msg.PathLength = data[offset + 1] == 255 ? -1 : data[offset + 1];
                msg.TextType = data[offset + 2];
                msg.Timestamp = ReadUInt32(data, offset + 3);
                msg.Text = ReadUtf8Payload(data, offset + 7);
                if (v3)
                {
                    msg.HasSnr = true;
                    msg.Snr = SignedByte(data[1]) / 4.0f;
                }
                return msg;
            }

            if (code == ResponseContactMessage || code == ResponseContactMessageV3)
            {
                if (data.Length <= offset + 12) return null;
                MeshCoreMessageFrame msg = new MeshCoreMessageFrame();
                msg.IsChannel = false;
                msg.PublicKeyPrefix = Hex(data, offset, 6);
                msg.PathLength = data[offset + 6] == 255 ? -1 : data[offset + 6];
                msg.TextType = data[offset + 7];
                msg.Timestamp = ReadUInt32(data, offset + 8);
                int textOffset=offset+12;
                if(msg.TextType==2){
                    if(data.Length<=textOffset+4)return null;
                    msg.AuthorPrefix=Hex(data,textOffset,4);textOffset+=4;
                }
                msg.Text = ReadUtf8Payload(data, textOffset);
                if (v3)
                {
                    msg.HasSnr = true;
                    msg.Snr = SignedByte(data[1]) / 4.0f;
                }
                return msg;
            }

            return null;
        }

        public static MeshCorePathDiscoveryInfo ParsePathDiscovery(byte[] data)
        {
            if (data == null || data.Length < 10) return null;
            MeshCorePathDiscoveryInfo path = new MeshCorePathDiscoveryInfo();
            path.PublicKeyPrefix = Hex(data, 2, 6);
            int offset = 8;
            path.OutPathLength = data[offset++];
            int outBytes = PackedPathByteLength(path.OutPathLength);
            if (outBytes < 0 || offset + outBytes >= data.Length) return null;
            path.OutPathHex = Hex(data, offset, outBytes);
            offset += outBytes;
            if (offset >= data.Length) return null;
            path.InPathLength = data[offset++];
            int inBytes = PackedPathByteLength(path.InPathLength);
            if (inBytes < 0 || offset + inBytes != data.Length) return null;
            path.InPathHex = Hex(data, offset, inBytes);
            return path;
        }

        private static int PackedPathByteLength(int packed)
        {
            int hashBytes = (packed >> 6) + 1;
            int byteCount = (packed & 63) * hashBytes;
            return hashBytes <= 3 && byteCount <= 64 ? byteCount : -1;
        }

        public static MeshCoreTraceInfo ParseTraceData(byte[] data)
        {
            if (data == null || data.Length < 13) return null;
            MeshCoreTraceInfo trace = new MeshCoreTraceInfo();
            trace.PathLength = data[2];
            trace.Flags = data[3];
            trace.Tag = ReadUInt32(data, 4);
            trace.AuthCode = ReadUInt32(data, 8);
            int pathSizeShift = trace.Flags & 0x03;
            trace.HopSnrCount = trace.PathLength >> pathSizeShift;
            int offset = 12;
            if (offset + trace.PathLength + trace.HopSnrCount >= data.Length) return null;
            trace.PathHashesHex = Hex(data, offset, trace.PathLength);
            offset += trace.PathLength;
            trace.SnrsText = SnrList(data, offset, trace.HopSnrCount);
            offset += trace.HopSnrCount;
            trace.FinalSnrText = offset < data.Length ? (SignedByte(data[offset]) / 4.0).ToString("0.0") + "dB" : "-";
            return trace;
        }

        public static byte[] ContactPrefix(string contactId)
        {
            if (contactId == null) return null;
            string id = contactId;
            if (id.StartsWith("mc:")) id = id.Substring(3);
            if (id.Length < 12) return null;
            byte[] result = new byte[6];
            int i;
            try
            {
                for (i = 0; i < 6; i++)
                    result[i] = byte.Parse(id.Substring(i * 2, 2), System.Globalization.NumberStyles.HexNumber);
                return result;
            }
            catch { return null; }
        }

        public static byte[] FullPublicKey(string contactId)
        {
            if (contactId == null) return null;
            string id = contactId;
            if (id.StartsWith("mc:")) id = id.Substring(3);
            if (id.Length < 64) return null;
            byte[] result = new byte[32];
            int i;
            try
            {
                for (i = 0; i < 32; i++)
                    result[i] = byte.Parse(id.Substring(i * 2, 2), System.Globalization.NumberStyles.HexNumber);
                return result;
            }
            catch { return null; }
        }

        public static string ContactRouteStatus(int pathLength)
        {
            if (pathLength < 0) return "Path unknown";
            return "Direct / " + (pathLength&63).ToString() + " hops / " + ((pathLength>>6)+1).ToString() + "B";
        }

        public static string MessageRouteStatus(int pathLength)
        {
            if (pathLength < 0) return "Direct/non-flood";
            // Packet path_len packs the hash width into the upper two bits.
            if (pathLength > 191) return "Flood path encoding unknown";
            if ((pathLength & 63) == 0) return "Flood direct";
            return "Flood hops " + (pathLength & 63).ToString();
        }

        public static string ContactPathSummary(byte[] data, int pathLength)
        {
            string route = ContactRouteStatus(pathLength);
            if (data == null || pathLength <= 0 || data.Length <= 36) return route;
            int available = Math.Min(64,data.Length - 36);
            int bytes=(pathLength&63)*((pathLength>>6)+1);
            int count = bytes < available ? bytes : available;
            if (count <= 0) return route;
            return route + " " + Hex(data, 36, count);
        }

        public static string PackedPathText(int pathLen, string pathHex)
        {
            if (pathLen < 0) return "unknown";
            int byteCount = PackedPathByteLength(pathLen);
            if (byteCount < 0) return "unknown path encoding";
            int hashes = pathLen & 63;
            if (hashes == 0) return "direct";
            string label = hashes.ToString() + " hops / " + ((pathLen >> 6) + 1).ToString() + "B";
            if (pathHex == null || pathHex.Length == 0) return label;
            return label + " " + Shorten(pathHex, 18);
        }

        public static string BytePathText(int byteCount, string pathHex)
        {
            if (byteCount < 0) return "unknown";
            if (byteCount == 0) return "direct";
            string label = byteCount.ToString() + " bytes";
            return String.IsNullOrEmpty(pathHex) ? label : label + " " + Shorten(pathHex, 18);
        }

        public static string AdvertTypeName(int type)
        {
            if (type == 2) return "repeater";
            if (type == 3) return "room-server";
            if (type == 4) return "sensor";
            if (type == 1) return "flood";
            return "user";
        }

        public static int SignedByte(byte value)
        {
            return value > 127 ? value - 256 : value;
        }

        public static ushort ReadUInt16(byte[] data, int offset)
        {
            if (data == null || offset + 2 > data.Length) return 0;
            return (ushort)(data[offset] | (data[offset + 1] << 8));
        }

        public static uint ReadUInt32(byte[] data, int offset)
        {
            if (data == null || offset + 4 > data.Length) return 0;
            return ((uint)data[offset]) | (((uint)data[offset + 1]) << 8) | (((uint)data[offset + 2]) << 16) | (((uint)data[offset + 3]) << 24);
        }

        public static int ReadInt32(byte[] data, int offset)
        {
            return unchecked((int)ReadUInt32(data, offset));
        }

        public static void WriteUInt32(byte[] data, int offset, uint value)
        {
            if (data == null || offset + 4 > data.Length) return;
            data[offset] = (byte)(value & 0xFF);
            data[offset + 1] = (byte)((value >> 8) & 0xFF);
            data[offset + 2] = (byte)((value >> 16) & 0xFF);
            data[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        public static string Hex(byte[] data, int offset, int count)
        {
            if (data == null || offset < 0 || count <= 0 || offset >= data.Length) return "";
            if (offset + count > data.Length) count = data.Length - offset;
            string text = "";
            int i;
            for (i = 0; i < count; i++) text += data[offset + i].ToString("x2");
            return text;
        }

        public static bool IsAllZero(byte[] data, int offset, int count)
        {
            if (data == null || offset < 0 || count <= 0 || offset + count > data.Length) return true;
            int i;
            for (i = 0; i < count; i++)
                if (data[offset + i] != 0) return false;
            return true;
        }

        public static string ReadUtf8Z(byte[] data, int offset, int count)
        {
            if (data == null || offset < 0 || count <= 0 || offset >= data.Length) return "";
            if (offset + count > data.Length) count = data.Length - offset;
            int end = offset;
            while (end < offset + count && data[end] != 0) end++;
            if (end <= offset) return "";
            try { return Encoding.UTF8.GetString(data, offset, end - offset); }
            catch { return ""; }
        }

        public static string ReadUtf8Payload(byte[] data, int offset)
        {
            if (data == null || offset < 0 || offset >= data.Length) return "";
            try { return Encoding.UTF8.GetString(data, offset, data.Length - offset); }
            catch { return ""; }
        }

        public static string SnrList(byte[] data, int offset, int count)
        {
            if (data == null || count <= 0 || offset >= data.Length) return "-";
            string text = "";
            int i;
            for (i = 0; i < count && offset + i < data.Length; i++)
            {
                if (i > 0) text += ",";
                text += (SignedByte(data[offset + i]) / 4.0).ToString("0.0");
            }
            return text.Length == 0 ? "-" : text;
        }

        private static string Shorten(string text, int max)
        {
            if (text == null) return "";
            if (text.Length <= max) return text;
            return text.Substring(0, max);
        }
    }

    internal sealed class MeshCoreContactFrame
    {
        public string ContactId = "";
        public int AdvertType;
        public int Flags;
        public int PathLength = -1;
        public string PathSummary = "";
        public string Alias = "";
        public uint LastAdvert;
        public uint LastModified;
        public int LatitudeI;
        public int LongitudeI;
        public bool HasPosition;
    }

    internal sealed class MeshCoreDeviceInfo
    {
        public int FirmwareCode;
        public int ContactSlots;
        public int MaxChannels;
        public string Build = "";
        public string Model = "";
        public string Version = "";
        public int ClientRepeat = -1;
        public int PathHashMode = -1;
    }

    internal sealed class MeshCoreChannelDetails
    {
        public int Index;
        public string Name = "";
        public bool HasSecret;
        public int SecretLength;
        public byte[] Secret;
    }

    internal sealed class MeshCoreStatsFrame
    {
        public int Subtype;
        public int BatteryMillivolts;
        public uint UptimeSeconds;
        public int QueueLength;
        public int NoiseFloor;
        public int LastRssi;
        public float LastSnr;
    }

    internal sealed class MeshCoreMessageFrame
    {
        public bool IsChannel;
        public int ChannelIndex;
        public string PublicKeyPrefix = "";
        public string AuthorPrefix = "";
        public int PathLength = -1;
        public int TextType;
        public uint Timestamp;
        public string Text = "";
        public bool HasSnr;
        public float Snr;
    }

    internal sealed class MeshCorePathDiscoveryInfo
    {
        public string PublicKeyPrefix = "";
        public int OutPathLength;
        public string OutPathHex = "";
        public int InPathLength;
        public string InPathHex = "";

        public string Summary
        {
            get
            {
                return "out " + MeshCoreProtocol.PackedPathText(OutPathLength, OutPathHex) +
                    " / back " + MeshCoreProtocol.PackedPathText(InPathLength, InPathHex);
            }
        }
    }

    internal sealed class MeshCoreTraceInfo
    {
        public int PathLength;
        public int Flags;
        public uint Tag;
        public uint AuthCode;
        public int HopSnrCount;
        public string PathHashesHex = "";
        public string SnrsText = "-";
        public string FinalSnrText = "-";

        public string Summary
        {
            get
            {
                return "trace tag " + Tag.ToString("x8") +
                    " path " + MeshCoreProtocol.BytePathText(PathLength, PathHashesHex) +
                    " snr " + SnrsText + " final " + FinalSnrText;
            }
        }
    }
}
