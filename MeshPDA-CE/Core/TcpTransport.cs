using System;
using System.IO;
using System.IO.Ports;
using System.Net.Sockets;

namespace MeshPDACE.Core
{
    internal sealed class TcpTransport
    {
        private const int MaxPayload = 512;
        private TcpClient client;
        private Stream stream;
        private SerialPort serialPort;
        private readonly object writeLock = new object();

        public void Connect(string host, int port)
        {
            Close();
            client = new TcpClient();
            TcpConnection.Connect(client, host, port);
            stream = client.GetStream();
        }

        // The bridge command handshake must finish on this same open SPP
        // handle before ownership is transferred to the binary transport.
        public void Connect(SerialPort port)
        {
            Close();
            if (port == null || !port.IsOpen) throw new IOException("SPP port is not open.");
            serialPort = port;
            // Windows Mobile's Bluetooth SPP driver is more reliable when
            // reads are periodically released. Idle periods are normal for
            // Meshtastic, so the framing reader below treats these bounded
            // timeouts as an idle poll instead of closing the session.
            serialPort.ReadTimeout = 500;
            serialPort.WriteTimeout = 5000;
            stream = serialPort.BaseStream;
        }

        public void WriteFrame(byte[] payload)
        {
            if (payload == null || payload.Length > MaxPayload) throw new ArgumentException("Invalid payload length.");
            byte[] header = new byte[] { 0x94, 0xc3, (byte)(payload.Length >> 8), (byte)payload.Length };
            lock (writeLock)
            {
                if (stream == null) throw new IOException("Not connected.");
                try
                {
                    stream.Write(header, 0, header.Length);
                    stream.Write(payload, 0, payload.Length);
                    stream.Flush();
                }
                catch
                {
                    // A failed write may have sent a prefix. Never append a
                    // later frame to that uncertain packet or retry it here.
                    Close();
                    throw;
                }
            }
        }

        public byte[] ReadFrame()
        {
            int state = 0;
            while (true)
            {
                int value = ReadByteKeepingSerialSession();
                if (value < 0) throw new EndOfStreamException();
                if (state == 0) { if (value == 0x94) state = 1; }
                else if (state == 1) { state = value == 0xc3 ? 2 : (value == 0x94 ? 1 : 0); }
                else
                {
                    int high = value;
                    int low = ReadByteKeepingSerialSession();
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
                int read;
                try
                {
                    read = serialPort != null
                        ? serialPort.Read(buffer, offset, length - offset)
                        : stream.Read(buffer, offset, length - offset);
                }
                catch (TimeoutException)
                {
                    if (serialPort == null) throw;
                    continue;
                }
                if (read <= 0) throw new EndOfStreamException();
                offset += read;
            }
        }

        private int ReadByteKeepingSerialSession()
        {
            while (true)
            {
                try { return serialPort != null ? serialPort.ReadByte() : stream.ReadByte(); }
                catch (TimeoutException)
                {
                    if (serialPort == null) throw;
                    // Keep waiting for the next byte without losing the
                    // partially parsed 94 C3 frame header.
                }
            }
        }

        public void Close()
        {
            try { if (stream != null) stream.Close(); } catch { }
            try { if (client != null) client.Close(); } catch { }
            try { if (serialPort != null) serialPort.Close(); } catch { }
            stream = null;
            client = null;
            serialPort = null;
        }
    }
}
