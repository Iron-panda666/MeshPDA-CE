using System;
using System.Collections;
using System.Text;
namespace MeshPDACE.Core
{
    // Reconstruct only our own upstream v1 group payload, then compare exact
    // ciphertext from RF logs. This does not decrypt other users' traffic.
    public static class MeshCoreGroupFingerprint
    {
        private static byte Mul(byte a,byte b){int result=0;for(int i=0;i<8;i++){if((b&1)!=0)result^=a;int next=a<<1;if((a&128)!=0)next^=0x11b;a=(byte)next;b>>=1;}return(byte)result;}
        private static byte Rotate(byte value,int bits){return(byte)((value<<bits)|(value>>(8-bits)));}
        private static readonly byte[] Sbox=MakeSbox();
        private static byte[] MakeSbox(){byte[] result=new byte[256];for(int i=0;i<256;i++){byte x=1,b=(byte)i;int power=254;while(power>0){if((power&1)!=0)x=Mul(x,b);b=Mul(b,b);power>>=1;}if(i==0)x=0;result[i]=(byte)(x^Rotate(x,1)^Rotate(x,2)^Rotate(x,3)^Rotate(x,4)^0x63);}return result;}
        public static byte[] Encrypt(byte[] key,byte[] plain)
        {
            if(key==null || key.Length!=16 || plain.Length%16!=0)throw new ArgumentException("AES-128 block input required.");
            byte[] schedule=new byte[176];Array.Copy(key,schedule,16);int n=16;byte rcon=1;byte[] t=new byte[4];
            while(n<176){Array.Copy(schedule,n-4,t,0,4);if(n%16==0){byte first=t[0];t[0]=(byte)(Sbox[t[1]]^rcon);t[1]=Sbox[t[2]];t[2]=Sbox[t[3]];t[3]=Sbox[first];rcon=Mul(rcon,2);}for(int j=0;j<4;j++){schedule[n]=(byte)(schedule[n-16]^t[j]);n++;}}
            byte[] cipher=new byte[plain.Length],state=new byte[16],old=new byte[16];
            for(int block=0;block<plain.Length;block+=16){
                Array.Copy(plain,block,state,0,16);for(int i=0;i<16;i++)state[i]^=schedule[i];
                for(int round=1;round<=10;round++){
                    for(int i=0;i<16;i++)old[i]=Sbox[state[i]];
                    for(int col=0;col<4;col++)for(int row=0;row<4;row++)state[row+4*col]=old[row+4*((col+row)%4)];
                    if(round<10)for(int col=0;col<4;col++){int p=col*4;byte a=state[p],b=state[p+1],c=state[p+2],d=state[p+3];state[p]=(byte)(Mul(a,2)^Mul(b,3)^c^d);state[p+1]=(byte)(a^Mul(b,2)^Mul(c,3)^d);state[p+2]=(byte)(a^b^Mul(c,2)^Mul(d,3));state[p+3]=(byte)(Mul(a,3)^b^c^Mul(d,2));}
                    for(int i=0;i<16;i++)state[i]^=schedule[round*16+i];
                }
                Array.Copy(state,0,cipher,block,16);
            }
            Array.Clear(schedule,0,schedule.Length);Array.Clear(state,0,16);Array.Clear(old,0,16);Array.Clear(t,0,4);return cipher;
        }
        private static byte[] Hmac(byte[] key,byte[] bytes)
        {
            byte[] inner=new byte[64+bytes.Length],outer=new byte[96];for(int i=0;i<64;i++){byte k=i<key.Length?key[i]:(byte)0;inner[i]=(byte)(k^0x36);outer[i]=(byte)(k^0x5c);}Array.Copy(bytes,0,inner,64,bytes.Length);
            byte[] hash=ChannelKey.Hash(inner);Array.Copy(hash,0,outer,64,32);byte[] result=ChannelKey.Hash(outer);Array.Clear(inner,0,inner.Length);Array.Clear(outer,0,outer.Length);Array.Clear(hash,0,hash.Length);return result;
        }
        public static byte[] Payload(byte[] key,string sender,uint timestamp,string text)
        {
            if(key==null || key.Length!=16)return null;
            byte[] prefix=Encoding.UTF8.GetBytes((sender??"")+": "),message=Encoding.UTF8.GetBytes(text??"");
            if(prefix.Length>160)return null;int length=Math.Min(message.Length,160-prefix.Length);
            byte[] plain=new byte[((5+prefix.Length+length+15)/16)*16];for(int i=0;i<4;i++)plain[i]=(byte)(timestamp>>(i*8));
            Array.Copy(prefix,0,plain,5,prefix.Length);Array.Copy(message,0,plain,5+prefix.Length,length);
            byte[] cipher=Encrypt(key,plain),mac=Hmac(key,cipher),channel=ChannelKey.Hash(key),result=new byte[3+cipher.Length];
            result[0]=channel[0];result[1]=mac[0];result[2]=mac[1];Array.Copy(cipher,0,result,3,cipher.Length);
            Array.Clear(plain,0,plain.Length);Array.Clear(message,0,message.Length);Array.Clear(mac,0,mac.Length);return result;
        }
    }
    public sealed class MeshCoreRepeatCounter
    {
        public readonly byte[] Payload;
        public int Count;
        public string LastPath="";
        private readonly Hashtable paths=new Hashtable();
        public MeshCoreRepeatCounter(byte[] payload){Payload=payload;}
        public bool Observe(byte[] log)
        {
            if(log==null || log.Length<5 || log[0]!=0x88 || ((log[3]>>2)&15)!=5 || (log[3]>>6)!=0)return false;
            int index=4,route=log[3]&3;if(route==2 || route==3)return false; // Direct packets are not flood repeats.
            if(route==0 || route==3)index+=4;
            if(index>=log.Length)return false;int encoded=log[index++],count=encoded&63,size=(encoded>>6)+1,bytes=count*size;
            if(size>3 || count==0 || bytes>64 || index+bytes>log.Length || log.Length-index-bytes!=Payload.Length)return false;
            int difference=0;for(int i=0;i<Payload.Length;i++)difference|=Payload[i]^log[index+bytes+i];if(difference!=0)return false;
            string path=size.ToString()+":"+MeshCoreProtocol.Hex(log,index,bytes);
            if(paths.Contains(path) || paths.Count>=64)return false;
            paths[path]=true;LastPath=path;Count++;return true;
        }
    }
}
