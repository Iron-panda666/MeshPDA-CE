using System;
using System.Net;
using System.Net.Sockets;

namespace MeshPDACE.Core
{
    internal static class TcpConnection
    {
        public static void Connect(TcpClient client, string host, int port)
        {
            if (client == null) throw new ArgumentNullException("client");
            if (host == null) throw new ArgumentNullException("host");
            host = host.Trim();
            // Bound shared-stream writes, including local bridge heartbeats.
            // A timed-out frame is retired by its owning transport, not replayed.
            try { client.SendTimeout = 5000; } catch { }

            IPAddress address = null;
            try { address = IPAddress.Parse(host); }
            catch (FormatException) { }

            // .NET CF 3.5 Connect(string, int) calls Dns.GetHostEntry even for
            // numeric addresses. Its reverse lookup can wait about 12 seconds
            // on the bridge AP, longer than our six-second connect deadline.
            // The IPAddress overload goes straight to the socket. Keep DNS for
            // actual hostnames and use Parse rather than unavailable TryParse.
            if (address != null) client.Connect(address, port);
            else client.Connect(host, port);
        }
    }
}
