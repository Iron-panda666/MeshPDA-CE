using System;
using System.Text;
namespace MeshPDACE.Core
{
    internal static class MeshCoreRouting
    {
        public static int DeliveryWait(uint estimate){return (int)Math.Max(5000,Math.Min(300000,(long)estimate+2000));}
        public static bool DeliveryExpired(int now,int start,int wait){return unchecked((uint)(now-start))>=(uint)wait;}
        public static string PathLabel(int packed)
        {
            if(packed<0 || packed==255)return "Flood / unknown path";
            int size=(packed>>6)+1,count=packed&63;
            return "Direct / "+count+" hops / "+size+"B";
        }
        public static byte[] SetPath(byte[] contact,byte[] path,int hashBytes,bool flood)
        {
            if(contact==null || contact.Length<144 || contact[0]!=3)throw new ArgumentException("A complete node contact readback is required.");
            if(hashBytes<1 || hashBytes>3 || path==null || path.Length>64 || path.Length%hashBytes!=0 || path.Length/hashBytes>63)throw new ArgumentException("Invalid repeater path.");
            // Copy the full node snapshot, including favourite flags, GPS and name.
            // Do not rebuild it from the PDA cache or overwrite last-modified time.
            byte[] result=new byte[144];Array.Copy(contact,result,144);result[0]=9;
            result[35]=flood?(byte)255:(byte)(((hashBytes-1)<<6)|(path.Length/hashBytes));
            Array.Clear(result,36,64);if(!flood)Array.Copy(path,0,result,36,path.Length);
            return result;
        }
        public static bool PathMatches(byte[] readback,byte[] written)
        {
            if(readback==null || written==null || readback.Length<144 || written.Length!=144 || readback[0]!=3)return false;
            for(int i=1;i<144;i++)if(readback[i]!=written[i])return false;
            return true;
        }
        public static byte[] RepeaterPath(string[] keys,int hashBytes)
        {
            if(keys==null || hashBytes<1 || hashBytes>3 || keys.Length*hashBytes>64 || keys.Length>63)throw new ArgumentException("The route is too long.");
            byte[] path=new byte[keys.Length*hashBytes];
            for(int i=0;i<keys.Length;i++){
                byte[] key=MeshCoreProtocol.FullPublicKey(keys[i]);if(key==null)throw new ArgumentException("A repeater key is incomplete.");
                for(int j=0;j<i;j++){bool same=true;for(int k=0;k<hashBytes;k++)if(path[j*hashBytes+k]!=key[k])same=false;if(same)throw new ArgumentException("Repeated or ambiguous repeater hash in route.");}
                Array.Copy(key,0,path,i*hashBytes,hashBytes);
            }
            return path;
        }
        public static byte[] Scope(string name,int firmwareCode)
        {
            if(name==null || name.Length==0)return new byte[]{54,0};
            if(firmwareCode<8)throw new ArgumentException("This node does not support Flood regions.");
            if(name=="*"){if(firmwareCode<12)throw new ArgumentException("Explicit Unscoped needs companion API v12+.");return new byte[]{54,1};}
            if(!name.StartsWith("#"))throw new ArgumentException("A public region must begin with #.");
            byte[] key=ChannelKey.Hashtag(name),frame=new byte[18];frame[0]=54;frame[1]=0;Array.Copy(key,0,frame,2,16);return frame;
        }
        public static byte[] Radio(uint frequency,uint bandwidth,int sf,int cr,bool repeat)
        {
            if(frequency<150000 || frequency>2500000 || bandwidth<7000 || bandwidth>500000 || sf<5 || sf>12 || cr<5 || cr>8)throw new ArgumentException("Invalid radio parameters.");
            byte[] frame=new byte[12];frame[0]=11;Put(frame,1,frequency);Put(frame,5,bandwidth);frame[9]=(byte)sf;frame[10]=(byte)cr;frame[11]=repeat?(byte)1:(byte)0;return frame;
        }
        public static byte[] DefaultScope(string name)
        {
            if(name==null || name.Length==0)return new byte[]{63};
            byte[] scope=Scope(name,12),label=Encoding.UTF8.GetBytes(name.Substring(1));
            if(label.Length<1 || label.Length>30)throw new ArgumentException("Public region name must fit 30 UTF-8 bytes without #.");
            byte[] frame=new byte[48];frame[0]=63;Array.Copy(label,0,frame,1,label.Length);Array.Copy(scope,2,frame,32,16);return frame;
        }
        private static void Put(byte[] frame,int offset,uint value){for(int i=0;i<4;i++)frame[offset+i]=(byte)(value>>(i*8));}
    }
}
