using System;

namespace MeshPDACE.Core
{
    internal sealed class MeshtasticSendReceipt
    {
        public uint PacketId = 0, LocalNode = 0;
        public int Session = 0;
    }

    internal sealed class MeshtasticDelivery
    {
        public const int WaitMs = 300000;
        public readonly uint PacketId, LocalNode, PeerNode;
        public readonly int Session, StartedTick;
        public string Status = "SENT";
        public bool Pending { get { return Status == "SENT" || Status == "QUEUED" || Status == "LOCAL ACK"; } }

        public MeshtasticDelivery(MeshtasticSendReceipt receipt, uint peer, int tick)
        {
            if (receipt == null || receipt.PacketId == 0 || receipt.LocalNode == 0 || peer == 0 || peer == UInt32.MaxValue || peer == receipt.LocalNode)
                throw new ArgumentException("A private peer and current node/session are required.");
            PacketId = receipt.PacketId; LocalNode = receipt.LocalNode;
            PeerNode = peer; Session = receipt.Session; StartedTick = tick;
        }

        public bool Observe(FromRadioItem item, int session)
        {
            if (item == null || session != Session || Status == "DELIVERED" || Status == "UNKNOWN") return false;
            string next = Status;
            if (item.Kind == FromRadioKind.QueueStatus && item.PacketId == PacketId)
            {
                if (item.QueueResult != 0 && Pending) next = "QUEUE ERROR " + item.QueueResult;
                else if (item.QueueResult == 0 && Status == "SENT") next = "QUEUED";
            }
            else if (item.Kind == FromRadioKind.Routing && item.HasRoutingError &&
                item.RequestId == PacketId && item.ToNode == LocalNode)
            {
                // Our local ReliableRouter can report success after hearing a repeat.
                // Count delivery only when the ACK comes from the addressed peer.
                if (item.RoutingError == 0 && item.Number == PeerNode) next = "DELIVERED";
                else if (item.RoutingError == 0 && item.Number == LocalNode && Pending) next = "LOCAL ACK";
                // A relay can send this NAK too. It reports a failure, but tells
                // us nothing about whether the intended recipient got the message.
                else if (item.RoutingError != 0 && Pending) next = "ERROR " + ErrorName(item.RoutingError);
            }
            if (next == Status) return false;
            Status = next; return true;
        }

        public bool Expire(int tick)
        {
            if (!Pending || unchecked((uint)(tick - StartedTick)) < WaitMs) return false;
            Status = "NO ACK"; return true;
        }
        public bool EndSession()
        { if (!Pending) return false; Status = "UNKNOWN"; return true; }

        public static string RestoreStatus(string value)
        { return value == "OK" ? "UNCONFIRMED" : value == "SENT" || value == "QUEUED" || value == "LOCAL ACK" || value == "SENDING" ? "UNKNOWN" : value; }

        public static string ErrorName(int error)
        {
            string[] basic = { "NONE", "NO ROUTE", "NAK", "TIMEOUT", "NO INTERFACE", "MAX RETRANSMIT", "NO CHANNEL", "TOO LARGE", "NO RESPONSE", "DUTY CYCLE" };
            if (error >= 0 && error < basic.Length) return basic[error];
            switch (error) {
                case 32: return "BAD REQUEST"; case 33: return "NOT AUTHORIZED";
                case 34: return "PKI FAILED"; case 35: return "UNKNOWN PUBLIC KEY";
                case 36: return "BAD SESSION KEY"; case 37: return "ADMIN KEY UNAUTHORIZED";
                case 38: return "RATE LIMIT"; case 39: return "NO PEER KEY";
                default: return error.ToString();
            }
        }
    }
}
