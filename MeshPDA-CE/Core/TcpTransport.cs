using System;
using System.IO;
using System.Net.Sockets;

namespace MeshPDACE.Core
{
    internal sealed class TcpTransport
    {
        private const int MaxPayload = 512;
        private TcpClient client;
        private NetworkStream stream;
        private readonly object writeLock = new object();

        public void Connect(string host, int port)
        {
            Close();
            client = new TcpClient();
            TcpConnection.Connect(client, host, port);
            stream = client.GetStream();
        }

        public void WriteFrame(byte[] payload)
        {
            if (payload == null || payload.Length > MaxPayload) throw new ArgumentException("Invalid payload length.");
            byte[] header = new byte[] { 0x94, 0xc3, (byte)(payload.Length >> 8), (byte)payload.Length };
            lock (writeLock)
            {
                if (stream == null) throw new IOException("Not connected.");
                stream.Write(header, 0, header.Length);
                stream.Write(payload, 0, payload.Length);
                stream.Flush();
            }
        }

        public byte[] ReadFrame()
        {
            int state = 0;
            while (true)
            {
                int value = stream.ReadByte();
                if (value < 0) throw new EndOfStreamException();
                if (state == 0) { if (value == 0x94) state = 1; }
                else if (state == 1) { state = value == 0xc3 ? 2 : (value == 0x94 ? 1 : 0); }
                else
                {
                    int high = value;
                    int low = stream.ReadByte();
                    if (low < 0) throw new EndOfStreamException();
                    int length = (high << 8) | low;
                    if (length > MaxPayload) { state = 0; continue; }
                    byte[] payload = new byte[length];
                    ReadExact(payload, length);
                    return payload;
                }
            }
        }

        private void ReadExact(byte[] buffer, int length)
        {
            int offset = 0;
            while (offset < length)
            {
                int read = stream.Read(buffer, offset, length - offset);
                if (read <= 0) throw new EndOfStreamException();
                offset += read;
            }
        }

        public void Close()
        {
            try { if (stream != null) stream.Close(); } catch { }
            try { if (client != null) client.Close(); } catch { }
            stream = null;
            client = null;
        }
    }
}
