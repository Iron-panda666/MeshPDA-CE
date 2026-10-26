using System;
using MeshPDACE;
using MeshPDACE.Core;

class CheckA117MeshCore
{
    static int checks;
    static void Check(bool ok, string label)
    { checks++; if (!ok) throw new Exception(label); }

    static byte[] Discovery(byte outLength, byte[] outward, byte inLength, byte[] inward)
    {
        byte[] frame = new byte[10 + outward.Length + inward.Length];
        frame[0] = MeshCoreProtocol.PushPathDiscoveryResponse;
        for (int i = 0; i < 6; i++) frame[2 + i] = (byte)(i + 1);
        frame[8] = outLength;
        Array.Copy(outward, 0, frame, 9, outward.Length);
        frame[9 + outward.Length] = inLength;
        Array.Copy(inward, 0, frame, 10 + outward.Length, inward.Length);
        return frame;
    }

    static void Main()
    {
        // Synthetic positions are deliberately not real device records.
        MeshCoreContactInfo contact = new MeshCoreContactInfo();
        contact.ContactId = "mc:" + new string('1', 64);
        contact.Alias = "Synthetic"; contact.HasPosition = true;
        contact.LatitudeI = 123456789; contact.LongitudeI = -234567891;
        byte[] added = MeshCoreProtocol.CreateAddContact(contact);
        Check(added.Length == 144 && added[0] == MeshCoreProtocol.CommandAddUpdateContact, "AddContact wire layout");
        Check(MeshCoreProtocol.ReadInt32(added, 136) == 12345678, "Positive map units become MeshCore microdegrees");
        Check(MeshCoreProtocol.ReadInt32(added, 140) == -23456789, "Negative map units become MeshCore microdegrees");
        Check(added[35] == 255, "Imported contact starts with unknown route");
        contact.HasPosition = false;
        added = MeshCoreProtocol.CreateAddContact(contact);
        Check(MeshCoreProtocol.ReadInt32(added, 136) == 0 && MeshCoreProtocol.ReadInt32(added, 140) == 0, "Missing position stays absent");

        for (int width = 1; width <= 3; width++)
        {
            byte[] outward = new byte[2 * width], inward = new byte[width];
            for (int i = 0; i < outward.Length; i++) outward[i] = (byte)(i + 17);
            for (int i = 0; i < inward.Length; i++) inward[i] = (byte)(i + 49);
            byte packedOut = (byte)(((width - 1) << 6) | 2);
            byte packedIn = (byte)(((width - 1) << 6) | 1);
            byte[] frame = Discovery(packedOut, outward, packedIn, inward);
            MeshCorePathDiscoveryInfo parsed = MeshCoreProtocol.ParsePathDiscovery(frame);
            Check(parsed != null && parsed.OutPathLength == packedOut && parsed.InPathLength == packedIn, "Packed discovery width " + width);
            Check(parsed.OutPathHex == MeshCoreProtocol.Hex(outward, 0, outward.Length), "Complete outward hashes width " + width);
            Check(parsed.InPathHex == MeshCoreProtocol.Hex(inward, 0, inward.Length), "Correct return-path offset width " + width);
            Check(parsed.Summary.IndexOf("2 hops / " + width + "B") >= 0, "Discovery label uses hops and hash width " + width);
            byte[] shortFrame = new byte[frame.Length - 1]; Array.Copy(frame, shortFrame, shortFrame.Length);
            Check(MeshCoreProtocol.ParsePathDiscovery(shortFrame) == null, "Truncated return path rejected width " + width);
        }
        MeshCorePathDiscoveryInfo direct = MeshCoreProtocol.ParsePathDiscovery(Discovery(64, new byte[0], 128, new byte[0]));
        Check(direct != null && direct.Summary == "out direct / back direct", "Packed zero-hop paths consume zero bytes");
        Check(MeshCoreProtocol.ParsePathDiscovery(Discovery(192, new byte[0], 0, new byte[0])) == null, "Reserved four-byte hashes rejected");
        Check(MeshCoreProtocol.ParsePathDiscovery(Discovery(161, new byte[99], 0, new byte[0])) == null, "More than 64 path bytes rejected");
        Check(MeshCoreProtocol.BytePathText(64, "0102").StartsWith("64 bytes"), "Trace byte length is not interpreted as packed discovery length");

        Check(MeshCoreProtocol.IsContactStreamProgress(4, 2), "Contact stream start extends progress");
        Check(MeshCoreProtocol.IsContactStreamProgress(4, 3), "Contact stream rows extend progress");
        Check(MeshCoreProtocol.IsContactStreamProgress(4, 4), "Contact stream end is progress");
        Check(!MeshCoreProtocol.IsContactStreamProgress(4, 0x88), "Unrelated radio log never extends command deadline");
        Check(!MeshCoreProtocol.IsContactStreamProgress(4, 0x80), "Unrelated advert never extends command deadline");
        Check(!MeshCoreProtocol.IsContactStreamProgress(0x1E, 3), "Single-contact read is not an unbounded stream");
        Console.WriteLine("A117 synthetic MeshCore checks passed: " + checks);
    }
}
