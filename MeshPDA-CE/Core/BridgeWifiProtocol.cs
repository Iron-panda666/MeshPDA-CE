using System;
using System.Collections;
using System.Text;

namespace MeshPDACE.Core
{
    internal sealed class BridgeWifiNetwork
    {
        public string Ssid;
        public int Rssi;
        public int Authentication;
        public override string ToString() { return Ssid + " (" + Rssi.ToString() + " dBm, " + BridgeWifiProtocol.AuthenticationName(Authentication) + ")"; }
    }

    internal static class BridgeWifiProtocol
    {
        public static string Attribute(string response, string key)
        {
            if (response == null) return "";
            string marker=key+"=";
            string[] fields=response.Replace('\r',' ').Replace('\n',' ').Split(' ');
            for(int i=0;i<fields.Length;i++) if(fields[i].StartsWith(marker))return fields[i].Substring(marker.Length);
            return "";
        }
        public static string AuthenticationName(int value)
        {
            if(value==0)return "open";
            if(value==1)return "WEP";
            if(value==2)return "WPA";
            if(value==3)return "WPA2";
            if(value==4)return "WPA/WPA2";
            if(value==5)return "enterprise";
            if(value==6)return "WPA3";
            return "other";
        }
        private static void ValidateText(string text)
        {
            for(int i=0;i<text.Length;i++) {
                char c=text[i];
                if(c<32 || c==127)throw new ArgumentException("Control characters are not supported.");
                if(c>=0xd800 && c<=0xdbff) { if(++i>=text.Length || text[i]<0xdc00 || text[i]>0xdfff)throw new ArgumentException("Invalid Unicode text."); }
                else if(c>=0xdc00 && c<=0xdfff)throw new ArgumentException("Invalid Unicode text.");
            }
        }
        public static string Hex(string text)
        {
            ValidateText(text);
            byte[] bytes=Encoding.UTF8.GetBytes(text);StringBuilder result=new StringBuilder(bytes.Length*2);
            for(int i=0;i<bytes.Length;i++)result.Append(bytes[i].ToString("x2"));
            return result.ToString();
        }
        private static int Nibble(char c) { if(c>='0'&&c<='9')return c-'0';if(c>='a'&&c<='f')return c-'a'+10;if(c>='A'&&c<='F')return c-'A'+10;return -1; }
        public static string DecodeSsid(string hex)
        {
            if(hex==null || hex.Length==0 || hex.Length>64 || (hex.Length&1)!=0)throw new ArgumentException("Invalid Wi-Fi network name.");
            byte[] bytes=new byte[hex.Length/2];
            for(int i=0;i<bytes.Length;i++) {int a=Nibble(hex[i*2]),b=Nibble(hex[i*2+1]);if(a<0||b<0)throw new ArgumentException("Invalid Wi-Fi name encoding.");bytes[i]=(byte)((a<<4)|b);}
            string text=Encoding.UTF8.GetString(bytes,0,bytes.Length);ValidateText(text);
            if(Hex(text)!=hex.ToLower())throw new ArgumentException("Invalid UTF-8 network name.");
            return text;
        }
        public static string SaveCommand(string ssid,string password)
        {
            if(ssid==null)ssid="";if(password==null)password="";
            ValidateText(ssid);ValidateText(password);
            int sn=Encoding.UTF8.GetBytes(ssid).Length,pn=Encoding.UTF8.GetBytes(password).Length;
            if(sn<1 || sn>32)throw new ArgumentException("Network name must contain 1-32 UTF-8 bytes.");
            bool raw=pn==64;
            if(raw)for(int i=0;i<password.Length;i++)if(Nibble(password[i])<0)raw=false;
            if(!raw && (pn<8 || pn>63))throw new ArgumentException("Use a WPA/WPA2 password of 8-63 bytes, or a 64-digit hexadecimal PSK.");
            return "PMB WIFISET_HEX "+Hex(ssid)+" "+Hex(password);
        }
        public static ArrayList Networks(string response)
        {
            ArrayList result=new ArrayList();
            if(response==null || response.Length>8192)throw new ArgumentException("Invalid Wi-Fi response size.");
            string[] lines=response.Split('\n');
            for(int i=0;i<lines.Length;i++) {
                if(!lines[i].StartsWith("PMB WIFINET "))continue;
                if(result.Count>=12)throw new ArgumentException("Too many Wi-Fi results.");
                BridgeWifiNetwork entry=new BridgeWifiNetwork();entry.Ssid=DecodeSsid(Attribute(lines[i],"ssid_hex"));
                entry.Rssi=int.Parse(Attribute(lines[i],"rssi"));entry.Authentication=int.Parse(Attribute(lines[i],"auth"));
                if(entry.Rssi>0 || entry.Rssi < -127 || entry.Authentication<0 || entry.Authentication>16)throw new ArgumentException("Invalid Wi-Fi result.");
                result.Add(entry);
            }
            return result;
        }
    }
}
