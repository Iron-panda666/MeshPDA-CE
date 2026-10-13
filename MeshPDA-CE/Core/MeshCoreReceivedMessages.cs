using System;
using System.Collections;
using System.Text;
namespace MeshPDACE.Core
{
    internal sealed class MeshCoreReceipt
    {
        public string Fingerprint;
        public DateTime SeenUtc;
        public int Tick;
    }
    internal sealed class MeshCoreReceivedMessages
    {
        public const int Capacity=512,WindowMs=30*60*1000;
        private readonly ArrayList entries=new ArrayList();
        private readonly Hashtable byFingerprint=new Hashtable();
        public int Count {get{return entries.Count;}}
        public static string Fingerprint(string receiver,MeshCoreMessageFrame message)
        {
            // Arrival path, SNR and v2/v3 envelope are not message identity.
            // Missing timestamps cannot distinguish a retry from a new identical text.
            if(message==null || message.Timestamp==0 || receiver==null || receiver.Length==0)return "";
            StringBuilder text=new StringBuilder();
            Field(text,receiver);Field(text,message.IsChannel?"channel":"private");
            Field(text,message.IsChannel?message.ChannelIndex.ToString():message.PublicKeyPrefix);
            Field(text,message.AuthorPrefix);Field(text,message.Timestamp.ToString());
            Field(text,message.TextType.ToString());Field(text,message.Text);
            return MeshCoreProtocol.Hex(ChannelKey.Hash(Encoding.UTF8.GetBytes(text.ToString())),0,32);
        }
        private static void Field(StringBuilder text,string value)
        {value=value??"";text.Append(value.Length);text.Append(':');text.Append(value);}
        public bool Accept(string fingerprint,int tick,DateTime utc)
        {
            Expire(tick);if(fingerprint==null || fingerprint.Length==0)return true;
            if(byFingerprint.Contains(fingerprint))return false;
            Add(fingerprint,tick,utc);return true;
        }
        public void Import(string fingerprint,DateTime seenUtc,int tick,DateTime utc)
        {
            if(fingerprint==null || fingerprint.Length!=64 || byFingerprint.Contains(fingerprint))return;
            foreach(char c in fingerprint)if(!((c>='0'&&c<='9')||(c>='a'&&c<='f')))return;
            long age=(utc.Ticks-seenUtc.Ticks)/TimeSpan.TicksPerMillisecond;
            if(age<0 || age>=WindowMs)return;
            Add(fingerprint,unchecked(tick-(int)age),seenUtc);
        }
        private void Add(string fingerprint,int tick,DateTime utc)
        {
            if(entries.Count>=Capacity){MeshCoreReceipt old=(MeshCoreReceipt)entries[0];byFingerprint.Remove(old.Fingerprint);entries.RemoveAt(0);}
            MeshCoreReceipt receipt=new MeshCoreReceipt();receipt.Fingerprint=fingerprint;receipt.Tick=tick;receipt.SeenUtc=utc;
            entries.Add(receipt);byFingerprint[fingerprint]=receipt;
        }
        private void Expire(int tick)
        {
            for(int i=entries.Count-1;i>=0;i--){MeshCoreReceipt receipt=(MeshCoreReceipt)entries[i];
                if(unchecked((uint)(tick-receipt.Tick))>=WindowMs){entries.RemoveAt(i);byFingerprint.Remove(receipt.Fingerprint);}
            }
        }
        public ArrayList Snapshot(int tick){Expire(tick);return new ArrayList(entries);}
    }
}
