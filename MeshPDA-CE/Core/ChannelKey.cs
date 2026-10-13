using System;
using System.Text;
using System.Security.Cryptography;

namespace MeshPDACE.Core
{
    // Channel names are at most 31 UTF-8 bytes. One SHA-256 block suffices;
    // this avoids SHA256Managed, which is absent on some CF devices.
    internal static class ChannelKey
    {
        private static readonly uint[] K = new uint[] {
            0x428a2f98,0x71374491,0xb5c0fbcf,0xe9b5dba5,0x3956c25b,0x59f111f1,0x923f82a4,0xab1c5ed5,
            0xd807aa98,0x12835b01,0x243185be,0x550c7dc3,0x72be5d74,0x80deb1fe,0x9bdc06a7,0xc19bf174,
            0xe49b69c1,0xefbe4786,0x0fc19dc6,0x240ca1cc,0x2de92c6f,0x4a7484aa,0x5cb0a9dc,0x76f988da,
            0x983e5152,0xa831c66d,0xb00327c8,0xbf597fc7,0xc6e00bf3,0xd5a79147,0x06ca6351,0x14292967,
            0x27b70a85,0x2e1b2138,0x4d2c6dfc,0x53380d13,0x650a7354,0x766a0abb,0x81c2c92e,0x92722c85,
            0xa2bfe8a1,0xa81a664b,0xc24b8b70,0xc76c51a3,0xd192e819,0xd6990624,0xf40e3585,0x106aa070,
            0x19a4c116,0x1e376c08,0x2748774c,0x34b0bcb5,0x391c0cb3,0x4ed8aa4a,0x5b9cca4f,0x682e6ff3,
            0x748f82ee,0x78a5636f,0x84c87814,0x8cc70208,0x90befffa,0xa4506ceb,0xbef9a3f7,0xc67178f2 };
        private static uint R(uint x, int n) { return (x >> n) | (x << (32 - n)); }

        public static byte[] Hashtag(string name)
        {
            ValidateName(name);
            if (!name.StartsWith("#") || name.Length < 2) throw new ArgumentException("Enter a hashtag including #, for example #test.");
            byte[] data = Encoding.UTF8.GetBytes(name);
            byte[] block = new byte[64];
            Array.Copy(data, block, data.Length); block[data.Length] = 0x80;
            block[62] = (byte)((data.Length * 8) >> 8); block[63] = (byte)(data.Length * 8);
            uint[] w = new uint[64];
            for (int i = 0; i < 16; i++) w[i] = ((uint)block[i*4] << 24) | ((uint)block[i*4+1] << 16) | ((uint)block[i*4+2] << 8) | block[i*4+3];
            unchecked {
                for (int i = 16; i < 64; i++) {
                    uint x = w[i-15], y = w[i-2];
                    w[i] = w[i-16] + (R(x,7)^R(x,18)^(x>>3)) + w[i-7] + (R(y,17)^R(y,19)^(y>>10));
                }
                uint a=0x6a09e667,b=0xbb67ae85,c=0x3c6ef372,d=0xa54ff53a,e=0x510e527f,f=0x9b05688c,g=0x1f83d9ab,h=0x5be0cd19;
                for (int i=0;i<64;i++) {
                    uint t1=h+(R(e,6)^R(e,11)^R(e,25))+((e&f)^(~e&g))+K[i]+w[i];
                    uint t2=(R(a,2)^R(a,13)^R(a,22))+((a&b)^(a&c)^(b&c));
                    h=g;g=f;f=e;e=d+t1;d=c;c=b;b=a;a=t1+t2;
                }
                uint[] hash = new uint[] {a+0x6a09e667,b+0xbb67ae85,c+0x3c6ef372,d+0xa54ff53a};
                byte[] key = new byte[16];
                for (int i=0;i<16;i++) key[i]=(byte)(hash[i/4] >> (24-(i%4)*8));
                return key;
            }
        }

        public static byte[] Hash(byte[] data)
        {
            int padded=(data.Length+9+63)/64*64;byte[] blocks=new byte[padded];Array.Copy(data,blocks,data.Length);blocks[data.Length]=0x80;
            ulong bits=(ulong)data.Length*8;for(int i=0;i<8;i++)blocks[padded-1-i]=(byte)(bits>>(i*8));
            uint[] state=new uint[]{0x6a09e667,0xbb67ae85,0x3c6ef372,0xa54ff53a,0x510e527f,0x9b05688c,0x1f83d9ab,0x5be0cd19},w=new uint[64];
            unchecked{for(int offset=0;offset<padded;offset+=64){
                for(int i=0;i<16;i++){int p=offset+i*4;w[i]=((uint)blocks[p]<<24)|((uint)blocks[p+1]<<16)|((uint)blocks[p+2]<<8)|blocks[p+3];}
                for(int i=16;i<64;i++){uint x=w[i-15],y=w[i-2];w[i]=w[i-16]+(R(x,7)^R(x,18)^(x>>3))+w[i-7]+(R(y,17)^R(y,19)^(y>>10));}
                uint a=state[0],b=state[1],c=state[2],d=state[3],e=state[4],f=state[5],g=state[6],h=state[7];
                for(int i=0;i<64;i++){uint t1=h+(R(e,6)^R(e,11)^R(e,25))+((e&f)^(~e&g))+K[i]+w[i],t2=(R(a,2)^R(a,13)^R(a,22))+((a&b)^(a&c)^(b&c));h=g;g=f;f=e;e=d+t1;d=c;c=b;b=a;a=t1+t2;}
                state[0]+=a;state[1]+=b;state[2]+=c;state[3]+=d;state[4]+=e;state[5]+=f;state[6]+=g;state[7]+=h;
            }}
            byte[] result=new byte[32];for(int i=0;i<32;i++)result[i]=(byte)(state[i/4]>>(24-(i%4)*8));Array.Clear(blocks,0,blocks.Length);Array.Clear(w,0,w.Length);return result;
        }
        public static void ValidateName(string name)
        {
            if (name == null || name.Length == 0 || name != name.Trim() || Encoding.UTF8.GetBytes(name).Length > 31)
                throw new ArgumentException("Channel name: 1-31 UTF-8 bytes, without leading/trailing spaces.");
            for (int i=0;i<name.Length;i++) if (Char.IsControl(name[i])) throw new ArgumentException("Channel name contains a control character.");
        }
        public static byte[] Parse(string value)
        {
            return ParseHex(value, 16);
        }
        private static int Digit(char c) { if(c>='0'&&c<='9')return c-'0';if(c>='a'&&c<='f')return c-'a'+10;if(c>='A'&&c<='F')return c-'A'+10;return -1; }
        public static string Generate()
        {
            return MeshCoreProtocol.Hex(GenerateBytes(16),0,16);
        }
        public static string Generate(int byteCount)
        {
            byte[] key=GenerateBytes(byteCount);
            return MeshCoreProtocol.Hex(key,0,key.Length);
        }
        public static byte[] GenerateBytes(int byteCount)
        {
            if(byteCount!=4&&byteCount!=16&&byteCount!=32)throw new ArgumentOutOfRangeException("byteCount");
            byte[] key=new byte[byteCount];
            // Keep MeshCore private keys and Meshtastic AES PSKs on the same
            // Compact Framework-compatible cryptographic random source.
            // CF's provider is not IDisposable; its native handle is finalized.
            RNGCryptoServiceProvider rng=new RNGCryptoServiceProvider();rng.GetBytes(key);
            return key;
        }
        public static byte[] ParseMeshtastic(string value)
        {
            string hex=value==null?"":value.Trim();
            if(hex.Length!=32&&hex.Length!=64)throw new ArgumentException("Use 32 hexadecimal characters for AES-128 or 64 for AES-256.");
            byte[] key=ParseHex(hex,hex.Length/2);
            return key;
        }
        public static string Hex(byte[] value)
        {
            if(value==null)return "";
            return MeshCoreProtocol.Hex(value,0,value.Length);
        }
        private static byte[] ParseHex(string value,int byteCount)
        {
            string hex=value==null?"":value.Trim();
            if(hex.Length!=byteCount*2)throw new ArgumentException("Private key must contain exactly "+(byteCount*2).ToString()+" hexadecimal characters.");
            byte[] key=new byte[byteCount];int nonzero=0;
            for(int i=0;i<byteCount;i++){
                int a=Digit(hex[i*2]),b=Digit(hex[i*2+1]);
                if(a<0||b<0)throw new ArgumentException("Use hexadecimal characters 0-9, a-f only.");
                key[i]=(byte)((a<<4)|b);nonzero|=key[i];
            }
            if(nonzero==0)throw new ArgumentException("An all-zero channel key is not allowed.");
            return key;
        }
        public static bool Same(byte[] a, byte[] b)
        {
            if(a==null||b==null||a.Length!=b.Length)return false;
            int difference=0;for(int i=0;i<a.Length;i++)difference|=a[i]^b[i];return difference==0;
        }
    }
}
