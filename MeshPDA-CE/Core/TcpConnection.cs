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
            // Put a deadline on shared-stream writes, including bridge heartbeats.
            // If a frame times out, its transport retires it without sending it again.
            try { client.SendTimeout = 5000; } catch { }

            IPAddress address = null;
            try { address = IPAddress.Parse(host); }
            catch (FormatException) { }

            // .NET CF 3.5 Connect(string, int) asks DNS even for numeric addresses.
            // On the bridge AP that reverse lookup can eat about 12 seconds;
            // our connection deadline is six. Use the IPAddress overload for IPs
            // and leave DNS for real hostnames. CF has Parse, but no TryParse.
            if (address != null) client.Connect(address, port);
            else client.Connect(host, port);
        }
    }
}
