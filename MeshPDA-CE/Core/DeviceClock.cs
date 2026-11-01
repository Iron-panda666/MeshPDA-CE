using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;

namespace MeshPDACE.Core
{
    // UTC throughout. The UI can deal with time zones when it draws the clock.
    internal static class DeviceClock
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct SystemTime
        {
            public ushort Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds;
        }

        [DllImport("coredll.dll")]
        private static extern void GetSystemTime(ref SystemTime value);
        [DllImport("coredll.dll", SetLastError = true)]
        private static extern bool SetSystemTime(ref SystemTime value);

        private static readonly DateTime Epoch = new DateTime(1970, 1, 1);
        private const double NtpEpochOffset = 2208988800.0;

        public static DateTime UtcNow()
        {
            SystemTime value = new SystemTime();
            GetSystemTime(ref value);
            return new DateTime(value.Year, value.Month, value.Day, value.Hour,
                value.Minute, value.Second, value.Milliseconds);
        }

        public static uint UnixNow()
        {
            DateTime utc = UtcNow();
            Validate(utc);
            return (uint)utc.Subtract(Epoch).TotalSeconds;
        }

        private static void Validate(DateTime utc)
        {
            if (utc.Year < 2020 || utc.Year > 2099)
                throw new InvalidOperationException("PDA UTC date must be between 2020 and 2099. Correct it in SET first.");
        }

        public static void SetUtc(DateTime utc)
        {
            Validate(utc);
            SystemTime value = new SystemTime();
            value.Year = (ushort)utc.Year; value.Month = (ushort)utc.Month;
            value.Day = (ushort)utc.Day; value.DayOfWeek = (ushort)utc.DayOfWeek;
            value.Hour = (ushort)utc.Hour; value.Minute = (ushort)utc.Minute;
            value.Second = (ushort)utc.Second; value.Milliseconds = (ushort)utc.Millisecond;
            if (!SetSystemTime(ref value))
                throw new InvalidOperationException("SetSystemTime failed: " + Marshal.GetLastWin32Error().ToString());
        }

        private static void WriteNtpTime(byte[] data, int offset, DateTime utc)
        {
            double seconds = utc.Subtract(Epoch).TotalSeconds + NtpEpochOffset;
            uint whole = (uint)(seconds % 4294967296.0);
            uint fraction = (uint)((seconds - Math.Floor(seconds)) * 4294967296.0);
            WriteBigEndian(data, offset, whole);
            WriteBigEndian(data, offset + 4, fraction);
        }

        private static void WriteBigEndian(byte[] data, int offset, uint value)
        {
            for (int i = 3; i >= 0; i--) { data[offset + i] = (byte)value; value >>= 8; }
        }

        private static double ReadNtpTime(byte[] data, int offset)
        {
            uint whole = 0, fraction = 0;
            for (int i = 0; i < 4; i++)
            {
                whole = (whole << 8) | data[offset + i];
                fraction = (fraction << 8) | data[offset + 4 + i];
            }
            if (whole == 0 && fraction == 0) throw new InvalidOperationException("SNTP returned an empty timestamp.");
            // The accepted 2020-2099 range straddles the NTP era rollover in 2036.
            double era = whole < NtpEpochOffset ? 4294967296.0 : 0.0;
            return whole + era - NtpEpochOffset + fraction / 4294967296.0;
        }

        // Called on a worker. No background polling and no automatic network writes.
        public static DateTime QuerySntp(string server, out string detail)
        {
            // CE's DNS lookup has no socket timeout, so limit how long we wait.
            // If DNS finishes late, it only updates this private result.
            IPHostEntry host = null;
            Exception dnsError = null;
            Thread resolver = new Thread(delegate()
            {
                try { host = Dns.GetHostEntry(server); }
                catch (Exception ex) { dnsError = ex; }
            });
            // Some deployed CF runtimes lack IsBackground. Use the plain thread,
            // just like RadioClient; the bounded Join still protects the caller.
            resolver.Start();
            if (!resolver.Join(5000)) throw new TimeoutException("SNTP DNS lookup timed out (5 seconds).");
            if (dnsError != null) throw dnsError;
            IPAddress address = null;
            foreach (IPAddress candidate in host.AddressList)
                if (candidate.AddressFamily == AddressFamily.InterNetwork) { address = candidate; break; }
            if (address == null) throw new InvalidOperationException("SNTP server has no IPv4 address.");
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            try
            {
                socket.Connect(new IPEndPoint(address, 123));
                byte[] request = new byte[48]; request[0] = 0x23;
                DateTime sent = UtcNow();
                WriteNtpTime(request, 40, sent);
                int started = Environment.TickCount;
                socket.Send(request);
                if (!socket.Poll(5000000, SelectMode.SelectRead)) throw new TimeoutException("SNTP reply timed out (5 seconds). Internet access is required.");
                byte[] reply = new byte[512];
                int length = socket.Receive(reply);
                uint elapsed = unchecked((uint)(Environment.TickCount - started));
                int version = (reply[0] >> 3) & 7;
                if (length < 48 || (reply[0] >> 6) == 3 || (version != 3 && version != 4) ||
                    (reply[0] & 7) != 4 || reply[1] < 1 || reply[1] > 15)
                    throw new InvalidOperationException("Invalid or unsynchronized SNTP server reply.");
                for (int i = 0; i < 8; i++)
                    if (reply[24 + i] != request[40 + i]) throw new InvalidOperationException("SNTP origin timestamp mismatch.");
                double t1 = sent.Subtract(Epoch).TotalSeconds;
                double t2 = ReadNtpTime(reply, 32), t3 = ReadNtpTime(reply, 40);
                double t4 = t1 + elapsed / 1000.0;
                double delay = (t4 - t1) - (t3 - t2);
                if (elapsed > 5500 || t3 < t2 || delay < -0.05 || delay > 5.5)
                    throw new InvalidOperationException("SNTP reply timing is inconsistent.");
                double offset = ((t2 - t1) + (t3 - t4)) / 2.0;
                DateTime result = Epoch.AddSeconds(t4 + offset);
                Validate(result);
                detail = server + " offset=" + offset.ToString("F3") + "s delay=" + delay.ToString("F3") + "s";
                return result;
            }
            finally { socket.Close(); }
        }
    }
}
