namespace MeshPDACE.Core
{
    // PMB v2 is bridge-local. MT wraps it in unknown protobuf field 2047;
    // it must never be sent until that bridge advertises this capability.
    public sealed class BridgeHealth
    {
        public bool Supported;
        public byte Pda, Link, Node;
        public uint Token, Epoch;
        public uint TxBytes, RxBytes, DataRxAge;
        public int LastTick;
        public void Reset() { Supported = false; Token = 0; }
        public static byte[] Unwrap(byte[] payload, bool meshtastic)
        {
            if (!meshtastic) return payload;
            if (payload == null || payload.Length != 31 || payload[0] != 0xFA || payload[1] != 0x7F || payload[2] != 28) return null;
            byte[] body = new byte[28]; System.Array.Copy(payload,3,body,0,28); return body;
        }
        public bool Observe(byte[] payload, bool meshtastic, int now)
        {
            byte[] body=Unwrap(payload,meshtastic);
            if(body==null || body.Length!=28 || body[0]!=0xF0 || body[1]!='P' || body[2]!='M' || body[3]!='B' || body[4]!=2 || body[5]>2 || body[6]>2 || body[7]>7) return false;
            uint token=Read(body,8); if(token==0)return false;
            Pda=body[5];Link=body[6];Node=body[7];Token=token;Epoch=Read(body,12);TxBytes=Read(body,16);RxBytes=Read(body,20);DataRxAge=Read(body,24);LastTick=now;Supported=true;return true;
        }
        public static byte[] Ping(uint token, uint epoch, bool nodeVerified, bool meshtastic)
        {
            byte[] body=new byte[]{0xF1,(byte)'P',(byte)'M',(byte)'B',2,(byte)(nodeVerified?1:0),0,0,0,0,0,0,0,0};
            for(int i=0;i<4;i++){body[6+i]=(byte)(token>>(8*i));body[10+i]=(byte)(epoch>>(8*i));}
            if(!meshtastic)return body;
            byte[] wrapped=new byte[17];wrapped[0]=0xFA;wrapped[1]=0x7F;wrapped[2]=14;System.Array.Copy(body,0,wrapped,3,14);return wrapped;
        }
        private static uint Read(byte[] body,int offset)
        { return (uint)(body[offset]|body[offset+1]<<8|body[offset+2]<<16|body[offset+3]<<24); }
        public bool Expired(int now) { return Supported && unchecked((uint)(now-LastTick))>12000U; }
        public static string PdaText(byte code) {return code==2?"OK":code==1?"WAIT":"OFF";}
        public static string LinkText(byte code) {return code==1?"READY":code==2?"ERROR":"WAIT";}
        public static string NodeText(byte code)
        {string[] labels={"NO NODE","SCANNING","BLE FOUND","CONNECTING","WAIT NODE","NOT FOUND","BLE OK","ERROR"};return code<8?labels[code]:"ERROR";}
    }
}
