using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using MeshPDACE;
using MeshPDACE.Core;

// Uses production parsers/storage/crypto. Fixtures are synthetic; no node,
// personal contact, channel key or RF traffic is involved.
class CheckB110Features
{
    static int count;
    static void Check(bool condition,string name){count++;if(!condition)throw new Exception(name);}
    static byte[] Hex(string text){byte[] bytes=new byte[text.Length/2];for(int i=0;i<bytes.Length;i++)bytes[i]=Convert.ToByte(text.Substring(i*2,2),16);return bytes;}
    static bool Same(byte[] a,byte[] b){return ChannelKey.Same(a,b);}
    static byte[] Join(params byte[][] parts){MemoryStream stream=new MemoryStream();foreach(byte[] part in parts)stream.Write(part,0,part.Length);return stream.ToArray();}
    static byte[] Var(ulong value){MemoryStream stream=new MemoryStream();while(value>=128){stream.WriteByte((byte)(value|128));value>>=7;}stream.WriteByte((byte)value);return stream.ToArray();}
    static byte[] V(int field,ulong value){return Join(Var((uint)(field<<3)),Var(value));}
    static byte[] B(int field,byte[] value){return Join(Var((uint)((field<<3)|2)),Var((uint)value.Length),value);}
    static byte[] F(int field,uint value){return Join(Var((uint)((field<<3)|5)),BitConverter.GetBytes(value));}
    static byte[] Float(int field,float value){return Join(Var((uint)((field<<3)|5)),BitConverter.GetBytes(value));}
    static byte[] Bytes(byte[] raw,int requested){ProtoReader reader=new ProtoReader(raw);int f,w;while(reader.ReadTag(out f,out w)){if(f==requested && w==2)return reader.ReadBytes();reader.Skip(w);}return null;}
    static ulong Number(byte[] raw,int requested){ProtoReader reader=new ProtoReader(raw);int f,w;while(reader.ReadTag(out f,out w)){if(f==requested && w==0)return reader.ReadVarint();if(f==requested && w==5)return reader.ReadFixed32();reader.Skip(w);}return ulong.MaxValue;}
    static byte[] Admin(byte[] packet){return Bytes(Bytes(Bytes(packet,1),4),2);}
    static FromRadioItem RadioTelemetry(byte[] telemetry,uint reply,bool want){return MeshtasticCodec.DecodeFromRadio(B(2,Join(F(1,11),F(2,22),B(4,Join(V(1,67),B(2,telemetry),V(3,want?1u:0u),F(6,reply))),F(6,123))));}
    static void Profiles()
    {
        string folder=Path.Combine("tmp","b110-profiles-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
        try{
            Hashtable legacy=new Hashtable();legacy["Theme"]="2";legacy["Language"]="cs";legacy["Host"]="old.local";legacy["Route"]="3";
            AppPreferenceStore.Save(Path.Combine(folder,"app-settings.ini"),legacy);
            Check((string)AppPreferenceProfiles.Load(folder,"meshcore",legacy)["Host"]=="old.local","First MC load migrates legacy endpoint");
            Hashtable mc=new Hashtable();mc["Theme"]="2";mc["Host"]="mc.local";mc["Route"]="2";mc["SharePosition"]="false";
            AppPreferenceProfiles.Save(folder,"meshcore",legacy,mc);
            string mcPath=AppPreferenceProfiles.ProfilePath(folder,"meshcore");byte[] before=File.ReadAllBytes(mcPath);
            Check((string)AppPreferenceProfiles.Load(folder,"meshtastic",legacy)["Host"]=="old.local","Unchosen MT is seeded from legacy, never edited MC");
            Hashtable mt=new Hashtable();mt["Host"]="mt.local";mt["Route"]="0";mt["Theme"]="1";mt["GPSInterval"]="60";
            AppPreferenceProfiles.Save(folder,"meshtastic",legacy,mt);
            Check(Same(before,File.ReadAllBytes(mcPath)),"Saving MT cannot alter inactive MC bytes");
            Check((string)AppPreferenceProfiles.Load(folder,"meshcore",legacy)["Host"]=="mc.local","MC survives protocol switch/restart");
            Check((string)AppPreferenceProfiles.Load(folder,"meshtastic",legacy)["Host"]=="mt.local","MT keeps its own endpoint");
            Hashtable shared=AppPreferenceProfiles.Shared(AppPreferenceStore.Load(Path.Combine(folder,"app-settings.ini")));
            Check(!shared.Contains("Host") && (string)shared["Theme"]=="1" && (string)shared["Language"]=="cs","Only screen/locale and other common choices load before chooser");
            mc["Host"]="mc-next.local";AppPreferenceProfiles.Save(folder,"meshcore",legacy,mc);
            File.WriteAllText(mcPath,"torn");File.WriteAllText(mcPath+".new","partial");
            Check((string)AppPreferenceProfiles.Load(folder,"meshcore",legacy)["Host"]=="mc.local","Damaged profile recovers its own checked backup");
            byte[] mtBefore=File.ReadAllBytes(AppPreferenceProfiles.ProfilePath(folder,"meshtastic"));
            using(FileStream locked=new FileStream(mcPath,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
                bool failed=false;try{AppPreferenceProfiles.Save(folder,"meshcore",legacy,mc);}catch(IOException){failed=true;}
                Check(failed,"A locked active snapshot reports a save failure");
            }
            Check(Same(mtBefore,File.ReadAllBytes(AppPreferenceProfiles.ProfilePath(folder,"meshtastic"))),"Failed MC save leaves inactive MT intact");
            Check(!AppPreferenceProfiles.IsProtocolKey("PIN") && AppPreferenceProfiles.IsProtocolKey("Latitude") && AppPreferenceProfiles.IsProtocolKey("DefaultChat"),"Whitelist isolates radio/map/conversation choices");
        }finally{foreach(string file in Directory.GetFiles(folder))File.Delete(file);Directory.Delete(folder);}
    }
    static void Telemetry()
    {
        byte[] request=MeshCoreProtocol.CreateTelemetryRequest("mc:"+new string('a',64));
        Check(request.Length==38 && request[0]==0x32 && request[33]==3 && request[34]==0xFA && request[37]==0,"MC tagged request asks BASE/ENV with reserved zeros");
        Check(request[1]==0xAA && request[32]==0xAA && (request[34]&2)!=0,"Full peer key is encoded; location is excluded");
        Check(Same(MeshCoreProtocol.CreateSelfTelemetryRequest(),Hex("27000000")),"Self telemetry has the upstream four-byte command");
        bool invalid=false;try{MeshCoreProtocol.CreateTelemetryRequest("short");}catch(ArgumentException){invalid=true;}Check(invalid,"Partial identities cannot target telemetry");
        string error;TelemetryInfo values=MeshCoreTelemetry.Parse(Hex("0178C80174012D0167FFC902680101"),0,out error);
        // channel 2 humidity = 0.5%, trailing 01 is deliberately malformed.
        Check(values==null && error.StartsWith("Truncated"),"Partial sensor payload is rejected atomically");
        values=MeshCoreTelemetry.Parse(Hex("0178640174012D0167FFC9026801"),0,out error);
        Check(values!=null && values.Get("Battery")=="100 %" && values.Get("Voltage")=="3.01 V" && values.Get("Temp")=="-5.5 C" && values.Get("Humidity [C2]")=="0.5 %","LPP signed/big endian/scaled/channel values");
        Check(MeshCoreTelemetry.Parse(Hex("017801017802"),0,out error)==null && error.StartsWith("Duplicate"),"Duplicate sensors cannot silently overwrite readings");
        Check(MeshCoreTelemetry.Parse(Hex("01F000"),0,out error)==null && error.StartsWith("Unsupported"),"Unsupported sensor type is explicit");
        Check(MeshCoreTelemetry.Parse(new byte[0],0,out error)==null,"Empty readings are not a successful reply");
        values=MeshCoreTelemetry.Parse(Hex("0188F85EE0002710000064"),0,out error);
        Check(values!=null && values.Get("GPS").StartsWith("-50, 1 / 1 m"),"Signed 24-bit GPS values decode independently of map sharing");
        TelemetryRequestMatch pending=new TelemetryRequestMatch(7,"peer");Check(!pending.Expired(int.MaxValue),"Queued request starts timeout only at dispatch");
        pending.Accept(0x12345678,int.MaxValue-20,1000);
        pending.BridgeToken=99;pending.NodeEpoch=7;
        Check(!pending.BridgeChanged(99,7,true) && pending.BridgeChanged(99,8,true) && pending.BridgeChanged(100,7,true) && pending.BridgeChanged(99,7,false),"Bridge lease/epoch loss invalidates an old node request even on the same TCP socket");
        Check(pending.Matches(7,0x12345678) && !pending.Matches(8,0x12345678) && !pending.Matches(7,1),"Reply must match tag and connection epoch");
        Check(!pending.Expired(unchecked(int.MinValue+200)) && pending.Expired(unchecked(int.MinValue+1000)),"Telemetry timeout survives monotonic TickCount wrap");
        byte[] packet=MeshtasticCodec.EncodeTelemetryRequest(22,0x10203040),data=Bytes(Bytes(packet,1),4);
        Check(Number(Bytes(packet,1),2)==22 && Number(Bytes(packet,1),6)==0x10203040 && Number(data,1)==67 && Number(data,3)==1,"MT request has a single recipient, packet ID, port and want_response");
        Check(Same(Bytes(data,2),Hex("1200")) && Number(data,4)==ulong.MaxValue,"MT empty DeviceMetrics request does not misuse Data.dest");
        for(int variant=2;variant<=6;variant++){
            byte[] typed=MeshtasticCodec.EncodeTelemetryRequest(22,1,variant);
            Check(Same(Bytes(Bytes(Bytes(typed,1),4),2),new byte[]{(byte)((variant<<3)|2),0}),"Each supported MT request is its typed empty telemetry message");
        }
        FromRadioItem received=RadioTelemetry(Hex("1200"),0,true);
        Check(received.Kind==FromRadioKind.TelemetryRequest && received.WantResponse && received.Number==11 && received.ToNode==22,"Incoming MT request is distinct from received readings");
        received=RadioTelemetry(B(2,Join(V(1,84),Float(2,3.75f),V(5,86400))),0x10203040,false);
        Check(received.Kind==FromRadioKind.Telemetry && received.RequestId==0x10203040 && received.ReplyId==0 && received.Telemetry.Get("Battery")=="84%" && received.Telemetry.Get("Uptime")=="1d 0h","MT device response keeps upstream request_id correlation and units");
        received=RadioTelemetry(B(3,Join(Float(1,-2.5f),Float(3,1012f),B(23,Join(BitConverter.GetBytes(11f),BitConverter.GetBytes(12f))))),5,false);
        Check(received.Telemetry.Get("Temp").StartsWith("-2") && received.Telemetry.Get("OneWire 1")==11f.ToString("0.0")+"C" && received.Telemetry.Get("OneWire 2")==12f.ToString("0.0")+"C","MT environment and packed OneWire arrays survive parsing");
        Check(RadioTelemetry(B(5,Join(Float(1,12.4f),Float(2,800f))),1,false).Telemetry.Get("CH1 mA")==800f.ToString("0.00")+"mA","MT power current uses upstream milliamps, not amps");
        Check(RadioTelemetry(B(6,Join(V(4,20),V(15,unchecked((ulong)-98L)))),1,false).Telemetry.Get("Noise Floor")=="-98dBm","MT signed local stats remain signed");
    }
    static void Privacy()
    {
        Check(PositionSharingPolicy.Broadcast(false,60)==int.MaxValue && PositionSharingPolicy.Precision(false,60,32)==0,"Sharing Off disables channels without changing local GPS");
        Check(PositionSharingPolicy.Precision(true,0,32)==0 && !PositionSharingPolicy.Smart(true,0,true),"Off interval cannot mean the firmware default or smart broadcast");
        Check(PositionSharingPolicy.Broadcast(true,60)==60 && PositionSharingPolicy.Precision(true,60,16)==16,"Explicit enabled sharing keeps selected precision/interval");
        byte[] original=Join(V(1,900),V(4,7),V(8,123),B(55,Hex("010203")));
        byte[] changed=MeshtasticCodec.EncodeMergedPositionConfig(22,1,original,int.MaxValue,false,false,1,60);
        byte[] position=Bytes(Bytes(Admin(changed),34),2);
        Check(Number(position,1)==int.MaxValue && Number(position,13)==1 && Number(position,5)==60,"GPS sampling remains enabled with mesh sharing Off");
        Check(Number(position,4)==7 && Number(position,8)==123 && Same(Bytes(position,55),Hex("010203")),"Unrelated and future position fields are preserved");
        byte[] authorized=MeshtasticCodec.WithSessionPasskey(changed,Hex("0102030405"));
        Check(Same(Bytes(Admin(authorized),101),Hex("0102030405")) && Number(Bytes(authorized,1),2)==22 && Number(Bytes(authorized,1),6)==1,"Admin session key is attached without altering target/packet ID");
        Check(Number(Bytes(Bytes(authorized,1),4),1)==6,"Privacy write uses local Admin, not an RF position packet");
        FromRadioItem config=MeshtasticCodec.DecodeFromRadio(B(5,B(2,new byte[0])));
        Check(config.Config.RawPositionConfig.Length==0 && config.Config.HasGpsMode && config.Config.HasPositionBroadcastSecs && config.Config.PositionBroadcastSecs==0,"Omitted fields in a complete config use defined defaults");
        FromRadioItem channel=MeshtasticCodec.DecodeFromRadio(B(10,Join(V(1,1),B(2,B(7,new byte[0])),V(3,2))));
        Check(channel.Channel.HasPositionPrecision && channel.Channel.PositionPrecision==0,"Empty module readback proves precision zero");
        channel=MeshtasticCodec.DecodeFromRadio(B(10,Join(V(1,1),V(3,2))));
        Check(!channel.Channel.HasPositionPrecision,"Absent channel settings remain unknown");
    }
    static void Emojis()
    {
        Check(EmojiCatalog.Items.Length==36,"Picker has the intended bounded catalog");
        foreach(EmojiChoice choice in EmojiCatalog.Items){
            string key;int length;Check(EmojiCatalog.Match(choice.Unicode,0,out key,out length) && key==choice.Asset && length==choice.Unicode.Length,"Catalog token maps to its PNG");
            string path=Path.Combine("MeshPDA-CE/Assets/Pictograms",choice.Asset+".png");byte[] png=File.ReadAllBytes(path);
            Check(png.Length>32 && png[0]==137 && png[1]==80 && png[2]==78 && png[3]==71 && png[19]==128 && png[23]==128,"Original 128px PNG asset exists");
        }
        string asset;int used;string skin="\uD83D\uDC4D\uD83C\uDFFD";
        Check(EmojiCatalog.Match(skin,0,out asset,out used) && used==4 && asset=="emoji_thumbup","Skin modifier renders one icon while preserving its original Unicode");
        Check(EmojiCatalog.Match("\u2764\uFE0F",0,out asset,out used) && used==2,"Emoji variation selector belongs to the icon");
        int caret;string grin="\uD83D\uDE00";
        Check(grin.Length==2 && char.IsSurrogatePair(grin,0) && Encoding.UTF8.GetBytes(grin).Length==4,"Two native editor code units represent one four-byte Unicode emoji");
        Check(EmojiCatalog.PickerColumns(240)==7 && EmojiCatalog.PickerColumns(320)==9 && EmojiCatalog.PickerColumns(480)==9 && EmojiCatalog.PickerColumns(800)==12,"Compact picker scales QVGA/landscape/VGA columns");
        Check(EmojiCatalog.PickerScrollWidth(240)==10 && EmojiCatalog.PickerScrollWidth(480)==20,"Picker rail scales with display resolution");
        Check(EmojiCatalog.PickerReveal(35,7,32,100,0,36)==92,"Last emoji becomes fully visible by HW navigation");
        Check(EmojiCatalog.PickerReveal(0,7,32,100,92,36)==0,"HW navigation can return to first row");
        Check(EmojiCatalog.PickerReveal(35,9,48,300,0,36)==0,"Tall VGA picker needs no scrolling");
        Check(EmojiCatalog.Insert("abc",1,1,grin,out caret)=="a"+grin+"c" && caret==3,"Selection replacement and caret placement");
        Check(EmojiCatalog.Insert("A"+grin+"B",2,0,"!",out caret)=="A!"+grin+"B","Insertion cannot split a surrogate pair");
        Check(EmojiCatalog.Insert("A"+grin+"B",1,1,"!",out caret)=="A!B","Selecting half a surrogate removes the whole glyph");
        Check(EmojiCatalog.Insert("abc",1,int.MaxValue,"!",out caret)=="a!","Oversized selection is clamped without overflow");
        ArrayList lines=ChatTextLayout.WrapPixels("abc "+skin+" abc\r\nlast",35,delegate(string token){string k;int n;return EmojiCatalog.Match(token,0,out k,out n)?16:5;});
        bool whole=false;foreach(string line in lines){int width=0;for(int i=0;i<line.Length;){if(EmojiCatalog.Match(line,i,out asset,out used)){width+=16;i+=used;if(line.IndexOf(skin)>=0)whole=true;}else{width+=5;i++;}}Check(width<=35,"Pixel-wrapped message fits available bubble width");}
        Check(whole && (string)lines[lines.Count-1]=="last","Wrap preserves whole emoji clusters and explicit line breaks");
        Check(Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(skin))==skin,"On-air UTF8 is preserved rather than PNG names");
    }
    static byte[] Log(byte[] payload,int route,int size,byte[] path){return Join(new byte[]{0x88,20,90,(byte)((5<<2)|route)},route==0?new byte[4]:new byte[0],new byte[]{(byte)(((size-1)<<6)|(path.Length/size))},path,payload);}
    static void Repeats()
    {
        foreach(int length in new int[]{0,1,16,55,56,63,64,65,128,177}){
            byte[] bytes=new byte[length];for(int i=0;i<length;i++)bytes[i]=(byte)i;
            Check(Same(ChannelKey.Hash(bytes),SHA256.Create().ComputeHash(bytes)),"Production SHA256 matches independent implementation across block boundaries");
        }
        byte[] key=Hex("000102030405060708090A0B0C0D0E0F");
        Check(Same(MeshCoreGroupFingerprint.Encrypt(key,Hex("00112233445566778899AABBCCDDEEFF")),Hex("69C4E0D86A7B0430D8CDB78070B4C55A")),"AES-128 matches NIST FIPS197 known-answer vector");
        byte[] multi=new byte[64];for(int i=0;i<multi.Length;i++)multi[i]=(byte)(i+10);
        using(AesManaged aes=new AesManaged()){aes.Key=key;aes.Mode=CipherMode.ECB;aes.Padding=PaddingMode.None;Check(Same(MeshCoreGroupFingerprint.Encrypt(key,multi),aes.CreateEncryptor().TransformFinalBlock(multi,0,multi.Length)),"Production AES matches independent multiblock ECB");}
        byte[] payload=MeshCoreGroupFingerprint.Payload(key,"Test",123,"Hello "+EmojiCatalog.Items[0].Unicode);
        byte[] text=Encoding.UTF8.GetBytes("Test: Hello "+EmojiCatalog.Items[0].Unicode),plain=new byte[((5+text.Length+15)/16)*16];Array.Copy(BitConverter.GetBytes(123u),plain,4);Array.Copy(text,0,plain,5,text.Length);
        byte[] cipher;using(AesManaged aes=new AesManaged()){aes.Key=key;aes.Mode=CipherMode.ECB;aes.Padding=PaddingMode.None;cipher=aes.CreateEncryptor().TransformFinalBlock(plain,0,plain.Length);}
        byte[] mac=new HMACSHA256(key).ComputeHash(cipher),hash=SHA256.Create().ComputeHash(key);
        Check(Same(payload,Join(new byte[]{hash[0],mac[0],mac[1]},cipher)),"Own RF fingerprint matches independent timestamp/type/UTF8/zero-pad/AES/HMAC fixture");
        MeshCoreRepeatCounter counter=new MeshCoreRepeatCounter(payload);
        byte[] first=Log(payload,1,1,Hex("AA"));
        Check(counter.Observe(first) && counter.Count==1 && !counter.Observe(first) && counter.Count==1,"Repeated identical RF path is counted only once");
        Check(counter.Observe(Log(payload,1,2,Hex("AABB"))) && counter.Observe(Log(payload,0,3,Hex("AABBCC"))),"Two/three-byte and transported flood paths are supported");
        Check(!counter.Observe(Log(payload,2,1,Hex("AA"))) && !counter.Observe(Log(payload,1,1,new byte[0])),"Direct/local zero-hop packets do not count as flood repeats");
        byte[] other=(byte[])payload.Clone();other[4]^=1;Check(!counter.Observe(Log(other,1,1,Hex("DD"))),"Different encrypted message cannot be attributed to our send");
        byte[] wrong=Log(payload,1,1,Hex("DD"));wrong[3]|=64;Check(!counter.Observe(wrong),"Unknown packet version is not guessed");
        Check(!counter.Observe(Log(payload,1,4,Hex("01020304"))) && !counter.Observe(new byte[]{0x88}),"Reserved path hash size and truncated RF log are rejected");
        for(int i=0;i<100;i++)counter.Observe(Log(payload,1,1,new byte[]{(byte)i}));Check(counter.Count==64,"Repeat path storage is bounded");
    }
    static void Replies()
    {
        Check(BridgeCommandReply.Accepts("PMB OK profile=MESHCORE\r\n","profile=MESHCORE"),"Verified profile ack is accepted");
        Check(!BridgeCommandReply.Accepts("PMB WARN no_response","ble_pin_set") && BridgeCommandReply.Failure("PMB WARN no_response","profile").IndexOf("did not reply")>=0,"No reply cannot become a rejected PIN");
        Check(!BridgeCommandReply.Accepts("PMB OK ble_pin_set_invalid","ble_pin_set") && !BridgeCommandReply.Accepts("PMB OK profile=MESHTASTIC","profile=MESHCORE"),"Ack token and requested profile are exact");
        Check(!BridgeCommandReply.Accepts("PMB ERR ble_busy\nPMB OK ble_pin_set","ble_pin_set") && BridgeCommandReply.Failure("PMB ERR ble_busy","PIN").IndexOf("not replaced")>=0,"Explicit refusal is not hidden by a later line");
        Check(!BridgeCommandReply.Expired(int.MaxValue-100,unchecked(int.MinValue+100),2500) && BridgeCommandReply.Expired(int.MaxValue-100,unchecked(int.MinValue+2600),2500),"Command deadline uses monotonic rollover-safe time");
        Check(!BridgeCommandReply.ResponseComplete(false,100,500) && !BridgeCommandReply.ResponseComplete(true,100,200) && BridgeCommandReply.ResponseComplete(true,100,320),"A complete reply ends after the quiet gap rather than waiting a full BLE-connect deadline");
    }
    static void Main(){Profiles();Telemetry();Privacy();Emojis();Repeats();Replies();Console.WriteLine("B110 production profile, telemetry, privacy, emoji, RF feedback and bridge reply checks passed: "+count);}
}
