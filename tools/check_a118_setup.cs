using System;
using System.Collections;
using System.Text;
using MeshPDACE.Core;

internal static class SetupChecks
{
    static int checks;
    static void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
    static void Reject(Action action,string name){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,name);}
    static void RejectRoute(int tab,uint peer){bool failed=false;try{MeshtasticChatRoute.Target(tab,peer);}catch(InvalidOperationException){failed=true;}Check(failed,"read-only/missing target");}
    static uint Var(byte[] data,ref int pos){uint value=0;int shift=0;while(true){byte b=data[pos++];value|=(uint)(b&127)<<shift;if((b&128)==0)return value;shift+=7;}}
    static int PacketChannel(byte[] bytes)
    {
        int pos=0;Check(Var(bytes,ref pos)==10,"ToRadio packet field");int size=(int)Var(bytes,ref pos);int end=pos+size;int channel=0;
        while(pos<end){uint key=Var(bytes,ref pos);int field=(int)(key>>3),wire=(int)(key&7);if(wire==0){uint n=Var(bytes,ref pos);if(field==3)channel=(int)n;}else if(wire==5)pos+=4;else if(wire==2){int n=(int)Var(bytes,ref pos);pos+=n;}else throw new Exception("wire");}
        return channel;
    }
    public static int Main()
    {
        try {
            string ssid="Home mesh \u010d",password=" test pass ";
            string command=BridgeWifiProtocol.SaveCommand(ssid,password);
            Check(command.StartsWith("PMB WIFISET_HEX "),"new command namespace");
            Check(command.IndexOf(ssid)<0 && command.IndexOf(password)<0,"no plaintext command");
            Check(BridgeWifiProtocol.DecodeSsid(BridgeWifiProtocol.Hex(ssid))==ssid,"space/unicode SSID round trip");
            Check(command.EndsWith(BridgeWifiProtocol.Hex(password)),"preserve password spaces");
            Reject(delegate {BridgeWifiProtocol.SaveCommand("",password);},"empty ssid");
            Reject(delegate {BridgeWifiProtocol.SaveCommand(new string('x',33),password);},"long ssid");
            Reject(delegate {BridgeWifiProtocol.SaveCommand(new string('\u010d',17),password);},"ssid byte length");
            Reject(delegate {BridgeWifiProtocol.SaveCommand("x","short");},"short password");
            Reject(delegate {BridgeWifiProtocol.SaveCommand("x",new string('z',64));},"nonhex 64-byte password");
            Check(BridgeWifiProtocol.SaveCommand("x",new string('a',64)).Length>64,"raw PSK");
            Reject(delegate {BridgeWifiProtocol.Hex("a\u0000b");},"NUL");
            Reject(delegate {BridgeWifiProtocol.Hex("a\n");},"newline injection");
            Reject(delegate {BridgeWifiProtocol.Hex("\ud800");},"unpaired surrogate");
            Reject(delegate {BridgeWifiProtocol.DecodeSsid("c080");},"invalid UTF8");
            Reject(delegate {BridgeWifiProtocol.DecodeSsid("0");},"odd hex");
            Reject(delegate {BridgeWifiProtocol.DecodeSsid("xx");},"nonhex");
            Reject(delegate {BridgeWifiProtocol.DecodeSsid("00");},"encoded NUL");
            string scan="PMB OK wifi_scan=done count=1\nPMB WIFINET rssi=-54 auth=3 ssid_hex="+BridgeWifiProtocol.Hex(ssid)+"\n";
            ArrayList results=BridgeWifiProtocol.Networks(scan);Check(results.Count==1,"scan result count");
            BridgeWifiNetwork network=(BridgeWifiNetwork)results[0];Check(network.Ssid==ssid&&network.Rssi==-54&&network.Authentication==3,"scan fields");
            Check(BridgeWifiProtocol.Networks("PMB OK wifi_scan=done count=0").Count==0,"empty scan");
            Reject(delegate {BridgeWifiProtocol.Networks(new string('a',8193));},"response budget");
            Reject(delegate {BridgeWifiProtocol.Networks(scan.Replace("-54","7"));},"invalid RSSI");
            Check(BridgeWifiProtocol.Attribute("PMB OK wifi_api=1 sta=192.0.2.10","wifi_api")=="1","capability exact field");
            Check(BridgeWifiProtocol.Attribute("PMB OK old_wifi_api=1","wifi_api")=="","old firmware not capable");
            Check(MeshtasticChatRoute.Target(0,123)==UInt32.MaxValue,"stale DM cannot hijack channel");
            Check(MeshtasticChatRoute.Target(1,123)==123,"private exact target");RejectRoute(1,0);RejectRoute(1,UInt32.MaxValue);RejectRoute(2,123);
            for(int i=0;i<8;i++)Check(MeshtasticChatRoute.Index(MeshtasticChatRoute.Tag(i))==i,"channel tag round trip");
            Check(MeshtasticChatRoute.Index("")==-1,"legacy history stays unclassified");
            Check(MeshtasticChatRoute.Index("mt:99")==-1,"malformed channel tag");
            byte[] primary=MeshtasticCodec.EncodeTextMessage(UInt32.MaxValue,123,"hello");
            byte[] explicitPrimary=MeshtasticCodec.EncodeTextMessage(UInt32.MaxValue,123,"hello",0);
            Check(BitConverter.ToString(primary)==BitConverter.ToString(explicitPrimary),"primary wire compatibility");
            for(int i=0;i<8;i++)Check(PacketChannel(MeshtasticCodec.EncodeTextMessage(UInt32.MaxValue,123,"hello",i))==i,"actual outgoing packet channel");
            Reject(delegate {MeshtasticCodec.EncodeTextMessage(UInt32.MaxValue,123,"x",8);},"invalid channel rejected");
            Reject(delegate {MeshtasticCodec.EncodeTextMessage(UInt32.MaxValue,123,new string('x',234),1);},"payload budget preserved");
            Console.WriteLine("PASS: "+checks+" setup/channel checks; no hardware or RF operations.");return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
