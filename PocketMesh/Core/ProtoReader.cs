using System;
using System.IO;
using System.Text;

namespace PocketMesh.Core
{
    internal sealed class ProtoReader
    {
        private readonly byte[] data;
        private readonly int end;
        private int position;

        public ProtoReader(byte[] data) : this(data, 0, data.Length) { }

        public ProtoReader(byte[] data, int offset, int length)
        {
            this.data = data;
            position = offset;
            end = offset + length;
            if (offset < 0 || length < 0 || end > data.Length) throw new ArgumentOutOfRangeException();
        }

        public bool End { get { return position >= end; } }

        public bool ReadTag(out int fieldNumber, out int wireType)
        {
            fieldNumber = 0;
            wireType = 0;
            if (End) return false;
            ulong tag = ReadVarint();
            fieldNumber = (int)(tag >> 3);
            wireType = (int)(tag & 7);
            if (fieldNumber == 0) throw new InvalidDataException("Invalid protobuf tag.");
            return true;
        }

        public ulong ReadVarint()
        {
            ulong result = 0;
            int shift = 0;
            while (shift < 64)
            {
                if (position >= end) throw new EndOfStreamException();
                byte b = data[position++];
                result |= ((ulong)(b & 0x7f)) << shift;
                if ((b & 0x80) == 0) return result;
                shift += 7;
            }
            throw new InvalidDataException("Protobuf varint is too long.");
        }

        public uint ReadFixed32()
        {
            Require(4);
            uint value = (uint)(data[position] | (data[position + 1] << 8) |
                (data[position + 2] << 16) | (data[position + 3] << 24));
            position += 4;
            return value;
        }

        public int ReadSFixed32() { return unchecked((int)ReadFixed32()); }

        public float ReadFloat()
        {
            byte[] bytes = new byte[4];
            uint value = ReadFixed32();
            bytes[0] = (byte)value;
            bytes[1] = (byte)(value >> 8);
            bytes[2] = (byte)(value >> 16);
            bytes[3] = (byte)(value >> 24);
            return BitConverter.ToSingle(bytes, 0);
        }

        public ProtoReader ReadMessage()
        {
            int length = checked((int)ReadVarint());
            Require(length);
            ProtoReader child = new ProtoReader(data, position, length);
            position += length;
            return child;
        }

        public string ReadString()
        {
            int length = checked((int)ReadVarint());
            Require(length);
            string value = Encoding.UTF8.GetString(data, position, length);
            position += length;
            return value;
        }

        public byte[] ReadBytes()
        {
            int length = checked((int)ReadVarint());
            Require(length);
            byte[] value = new byte[length];
            Buffer.BlockCopy(data, position, value, 0, length);
            position += length;
            return value;
        }

        public void Skip(int wireType)
        {
            switch (wireType)
            {
                case 0: ReadVarint(); break;
                case 1: Require(8); position += 8; break;
                case 2:
                    int length = checked((int)ReadVarint());
                    Require(length); position += length; break;
                case 5: Require(4); position += 4; break;
                default: throw new InvalidDataException("Unsupported protobuf wire type " + wireType.ToString());
            }
        }

        private void Require(int count)
        {
            if (count < 0 || position + count > end) throw new EndOfStreamException();
        }
    }
}
