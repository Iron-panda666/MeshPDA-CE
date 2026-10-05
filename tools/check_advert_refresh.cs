using System;
using MeshPDACE.Core;

// Compile with AdvertRefreshQueue.cs, MeshCoreProtocol.cs, ChannelKey.cs and Models.cs.
internal static class CheckAdvertRefresh
{
    static void Require(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }
    static void Main()
    {
        AdvertRefreshQueue queue = new AdvertRefreshQueue();
        for (int i = 0; i < 10000; i++) queue.Add("same");
        Require(queue.Count == 1, "advert burst must coalesce");
        Require(queue.Take(Int32.MaxValue - 500) == "same", "first read");
        queue.Add("same"); // fresher advert while first request is in flight
        Require(queue.Take(unchecked(Int32.MinValue + 498)) == null, "rate limit across tick wrap");
        Require(queue.Take(unchecked(Int32.MinValue + 499)) == "same", "tick wrap expiry");
        for (int i = 0; i < AdvertRefreshQueue.Capacity; i++) Require(queue.Add(i.ToString()), "capacity");
        Require(!queue.Add("overflow") && queue.Dropped == 1, "bounded overflow");
        Require(queue.Add("0") && queue.Dropped == 1, "duplicate at capacity");
        queue.BackOff(100);
        Require(queue.Take(10099) == null && queue.Take(10100) == "0", "failure backoff and FIFO");
        queue.Clear();
        Require(queue.Count == 0 && queue.Dropped == 0, "session reset");
        queue.Add("next node");
        Require(queue.Take(10101) == "next node", "new session must not inherit throttle");

        byte[] contact = new byte[148]; contact[0] = MeshCoreProtocol.ResponseContact;
        for (int i = 1; i <= 32; i++) contact[i] = (byte)i;
        string key = "mc:" + MeshCoreProtocol.Hex(contact, 1, 32);
        byte[] request = MeshCoreProtocol.CreateGetContactByKey(key);
        Require(request.Length == 33 && request[0] == 0x1E, "read-only request framing");
        Require(MeshCoreProtocol.IsContactReplyForKey(contact, key), "full contact readback");
        contact[32] ^= 1; // identical prefix, different full public key
        Require(!MeshCoreProtocol.IsContactReplyForKey(contact, key), "must reject prefix collision");
        Require(!MeshCoreProtocol.IsContactReplyForKey(new byte[36], key), "truncated reply");
        Require(!MeshCoreProtocol.IsContactReplyForKey(null, key), "missing reply");
        Console.WriteLine("Advert refresh checks passed: bursts, bounds, wrap, backoff, sessions, full-key framing.");
    }
}
