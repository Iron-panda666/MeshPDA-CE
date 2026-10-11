using System;
using System.Collections;
using MeshPDACE.Core;

class CheckBridgeNodeState
{
    static void Check(bool condition, string name)
    { if (!condition) throw new Exception(name); }
    static byte[] Status(byte state, uint epoch)
    {
        byte[] frame = { 0xF0, 80, 77, 66, 1, state, 0, 0, 0, 0 };
        Array.Copy(BitConverter.GetBytes(epoch), 0, frame, 6, 4);
        return frame;
    }
    static void Main()
    {
        BridgeNodeState node = new BridgeNodeState(); bool changed;
        Check(!node.Expired(100000), "Legacy bridge remains supported without heartbeat");
        Check(node.Observe(Status(2, 1), 100, out changed) && !changed, "Initial READY");
        Check(!node.Observe(new byte[] { 0, 1 }, 500, out changed), "Companion ACK is not heartbeat");
        Check(node.LastTick == 100, "Ordinary traffic cannot hide dead bridge");
        Check(node.Observe(Status(1, 2), 600, out changed) && changed && node.State == 1, "Node loss");
        Check(node.Observe(Status(1, 2), 700, out changed) && !changed, "Long wait does not restart handshake");
        Check(node.Observe(Status(2, 2), 800, out changed) && changed, "Recovery requires handshake");
        Check(node.Observe(Status(2, 3), 900, out changed) && changed, "Missed WAIT still invalidates session");
        Check(node.Observe(Status(2, 3), 1000, out changed) && !changed, "Heartbeat does not repeat handshake");
        Check(!node.Expired(46000) && node.Expired(46001), "Bridge timeout boundary");
        byte[] bad = Status(3, 3);
        Check(!node.Observe(bad, 47000, out changed), "Unknown state rejected");
        bad = Status(2, 3); bad[4] = 2;
        Check(!node.Observe(bad, 47000, out changed), "Unknown schema rejected");
        Check(node.Observe(Status(0, uint.MaxValue), 47000, out changed) && node.State == 0 && node.Epoch == uint.MaxValue, "Explicit OFF and full-width epoch");
        node.Observe(Status(1, 4), int.MaxValue - 100, out changed);
        Check(!node.Expired(int.MinValue + 100), "Tick rollover");
        node.Reset();
        Check(!node.Supported && !node.Expired(100000), "New transport discards previous heartbeat");

        // Exercise the actual stream decoder with a fragmented WAIT packet.
        ArrayList bytes = new ArrayList(); byte[] wait = Status(1, 7); byte[] decoded;
        bytes.Add((byte)'>'); bytes.Add((byte)10); bytes.Add((byte)0);
        for (int i = 0; i < 9; i++) bytes.Add(wait[i]);
        Check(!MeshCoreProtocol.TryReadFrame(bytes, out decoded), "Partial heartbeat remains buffered");
        bytes.Add(wait[9]);
        Check(MeshCoreProtocol.TryReadFrame(bytes, out decoded) && node.Observe(decoded, 100, out changed), "Fragmented heartbeat decoded");
        Console.WriteLine("Bridge node state checks passed");
    }
}
