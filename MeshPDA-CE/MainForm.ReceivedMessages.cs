using System;
using System.Collections;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly MeshCoreReceivedMessages receivedMessages=new MeshCoreReceivedMessages();
        private string acceptedReceiptFingerprint = "";
        private MessageReceptionInfo RecordMeshCoreReception(MeshCoreMessageFrame frame)
        {
            MessageReceptionInfo info = MessageReceptionInfo.FromMeshCore(frame);
            info.ReceiptFingerprint = acceptedReceiptFingerprint; return info;
        }
        private bool AcceptMeshCoreReceivedMessage(MeshCoreMessageFrame message)
        {
            string receiver=localNodeInfo!=null && localNodeInfo.Id.StartsWith("self:")?localNodeInfo.Id:"session:"+meshCoreRawSessionId.ToString();
            // Include known channel identity so reuse of a slot with a different
            // channel does not suppress its independent messages.
            if(message.IsChannel){ChannelInfo channel=GetLoadedMeshCoreChannel(message.ChannelIndex);byte[] channelKey=meshCoreRepeatKeys[message.ChannelIndex] as byte[];
                if(channel!=null)receiver+="|"+channel.Name+(channelKey==null?"":"|"+MeshCoreProtocol.Hex(ChannelKey.Hash(channelKey),0,16));
            }
            string key=MeshCoreReceivedMessages.Fingerprint(receiver,message);
            acceptedReceiptFingerprint = key;
            if(receivedMessages.Accept(key,Environment.TickCount,DateTime.UtcNow)){if(key.Length>0)protocolStoreDirty=true;return true;}
            foreach (ChatMessage stored in chatHistory)
                if (stored.Reception != null && stored.Reception.ReceiptFingerprint == key)
                { stored.Reception.ObserveDuplicate(message); protocolStoreDirty = true; break; }
            AppendRawLog("MESHCORE duplicate received message suppressed");return false;
        }
        private void LoadReceivedMessageReceipts()
        {
            if(activeProtocol!=ProtocolMeshCore)return;
            try{DateTime utc=DateTime.UtcNow;int tick=Environment.TickCount;
                foreach(string row in ReadStore(ProtocolStorePath("received-messages.tsv"),"MeshPDA received messages 1",MeshCoreReceivedMessages.Capacity)){
                    string[] f=ReadFields(row);if(f.Length==2)receivedMessages.Import(f[0],ParseDateOrMin(f[1]),tick,utc);
                }
            }catch(Exception ex){LogStoreFailure("load message receipts",ex);}
        }
        private void SaveReceivedMessageReceipts()
        {
            if(activeProtocol!=ProtocolMeshCore)return;
            ArrayList rows=new ArrayList();foreach(MeshCoreReceipt receipt in receivedMessages.Snapshot(Environment.TickCount))rows.Add(Fields(receipt.Fingerprint,DateToStore(receipt.SeenUtc)));
            WriteStore(ProtocolStorePath("received-messages.tsv"),"MeshPDA received messages 1",rows);
        }
    }
}
