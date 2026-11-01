using System;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private bool SendMeshtasticChat(ChatMessage message, uint peer, string text)
        {
            SetChatMessageStatus(message, "SENDING");
            try {
                MeshtasticSendReceipt receipt = radio.SendText(peer, text, MeshtasticChatRoute.Index(message.ChannelTag) < 0 ? 0 : MeshtasticChatRoute.Index(message.ChannelTag));
                if (peer != 0 && peer != UInt32.MaxValue && peer != receipt.LocalNode) {
                    message.MtDelivery = new MeshtasticDelivery(receipt, peer, Environment.TickCount);
                    deliveryTimer.Enabled = true;
                }
                SetChatMessageStatus(message, "SENT");
                return true;
            } catch (ArgumentException ex) {
                // Local validation failed before any write, so delivery is not uncertain.
                SetChatMessageStatus(message, "NOT SENT");
                status.Text = ex.Message;
                AppendRawLog("MT text rejected locally: " + ex.Message);
                return false;
            } catch (Exception ex) {
                // A transport failure can happen after a partial write. Repeating
                // the operation here could produce another radio message.
                SetChatMessageStatus(message, "UNKNOWN");
                AppendRawLog("MT text submission failed; no automatic retry: " + SafeExceptionText(ex));
                status.Text = "Message submission unverified. Check connection before resending.";
                return false;
            }
        }

        private void ObserveMeshtasticDelivery(FromRadioItem item, int session)
        {
            if (item.Kind != FromRadioKind.Routing && item.Kind != FromRadioKind.QueueStatus) return;
            ChatMessage matched = null;
            uint id = item.Kind == FromRadioKind.Routing ? item.RequestId : item.PacketId;
            if (id == 0) return;
            foreach (ChatMessage message in chatHistory) {
                if (message.MtDelivery == null || message.MtDelivery.PacketId != id || message.MtDelivery.Session != session) continue;
                // Never resolve a packet-ID collision by choosing the newest bubble.
                if (matched != null) { AppendRawLog("MT delivery: ambiguous packet ID ignored"); return; }
                matched = message;
            }
            if (matched != null && matched.MtDelivery.Observe(item, session)) {
                SetChatMessageStatus(matched, matched.MtDelivery.Status);
                AddDevEvent("MT message " + id.ToString("x8") + ": " + matched.Status);
            }
        }

        private bool PollMeshtasticDelivery()
        {
            bool waiting = false;
            foreach (ChatMessage message in chatHistory) {
                MeshtasticDelivery delivery = message.MtDelivery;
                if (delivery == null) continue;
                if (activeProtocol != ProtocolMeshtastic || delivery.Session != radio.SessionId || !radio.IsConnected) {
                    if (delivery.EndSession()) SetChatMessageStatus(message, delivery.Status);
                } else if (delivery.Expire(Environment.TickCount)) SetChatMessageStatus(message, delivery.Status);
                if (delivery.Pending) waiting = true;
            }
            return waiting;
        }

        private void EndMeshtasticDelivery()
        {
            foreach (ChatMessage message in chatHistory)
                if (message.MtDelivery != null && message.MtDelivery.EndSession())
                    SetChatMessageStatus(message, message.MtDelivery.Status);
        }
    }
}
