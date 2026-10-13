using System;
using System.Collections;
using MeshPDACE.Core;
class CheckReceivedMessages
{
    static int checks;
    static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
    static MeshCoreMessageFrame Frame(uint time,string text)
    {MeshCoreMessageFrame frame=new MeshCoreMessageFrame();frame.PublicKeyPrefix="010203040506";frame.Timestamp=time;frame.Text=text;return frame;}
    static string Key(MeshCoreMessageFrame frame){return MeshCoreReceivedMessages.Fingerprint("self:one",frame);}
    static byte[] Wire(bool v3)
    {
        int offset=v3?4:1;byte[] bytes=new byte[offset+16];bytes[0]=v3?(byte)16:(byte)7;
        if(v3){bytes[1]=32;bytes[2]=1;bytes[3]=2;}for(int i=0;i<6;i++)bytes[offset+i]=(byte)(i+1);
        bytes[offset+6]=v3?(byte)255:(byte)3;bytes[offset+7]=0;uint timestamp=12345;
        for(int i=0;i<4;i++)bytes[offset+8+i]=(byte)(timestamp>>(i*8));bytes[offset+12]=(byte)'t';bytes[offset+13]=(byte)'e';bytes[offset+14]=(byte)'s';bytes[offset+15]=(byte)'t';return bytes;
    }
    static void Main()
    {
        DateTime utc=new DateTime(2026,10,13,21,0,0);MeshCoreReceivedMessages cache=new MeshCoreReceivedMessages();
        MeshCoreMessageFrame frame=Frame(12345,"test \ud83d\ude42");string original=Key(frame);
        Check(cache.Accept(original,0,utc),"First received message accepted");
        frame.PathLength=5;frame.Snr=12;frame.HasSnr=true;
        Check(Key(frame)==original && !cache.Accept(Key(frame),1000,utc.AddSeconds(1)),"Retry over another path/SNR suppressed");
        frame.Timestamp++;Check(cache.Accept(Key(frame),1001,utc),"Same text sent again at another sender time retained");frame.Timestamp--;
        frame.Text+="!";Check(cache.Accept(Key(frame),1002,utc),"Different content at same time retained");frame.Text="test \ud83d\ude42";
        frame.PublicKeyPrefix="060504030201";Check(cache.Accept(Key(frame),1003,utc),"Different sender retained");frame.PublicKeyPrefix="010203040506";
        frame.TextType=1;Check(cache.Accept(Key(frame),1004,utc),"CLI and plain messages not merged");frame.TextType=0;
        frame.AuthorPrefix="aabbccdd";Check(cache.Accept(Key(frame),1005,utc),"Different Room author retained");frame.AuthorPrefix="";
        Check(cache.Accept(MeshCoreReceivedMessages.Fingerprint("self:two",frame),1006,utc),"Different companion receiver retained");
        frame.IsChannel=true;frame.ChannelIndex=1;string channel=Key(frame);Check(cache.Accept(channel,1007,utc),"Channel and DM distinct");
        frame.ChannelIndex=2;Check(cache.Accept(Key(frame),1008,utc),"Different channel slot retained");
        Check(cache.Accept(MeshCoreReceivedMessages.Fingerprint("self:one|other channel key",frame),1009,utc),"Changed channel identity retained");
        frame.Timestamp=0;Check(Key(frame)=="" && cache.Accept(Key(frame),1010,utc) && cache.Accept(Key(frame),1011,utc),"No timestamp never hides repeated text");
        Check(Key(MeshCoreProtocol.ParseMessage(Wire(false)))==Key(MeshCoreProtocol.ParseMessage(Wire(true))),"V2/V3 SNR/path envelope preserves message identity");
        Check(cache.Accept(original,MeshCoreReceivedMessages.WindowMs,utc.AddMinutes(30)),"Window expiry permits clock-reset/repeated event");
        MeshCoreReceivedMessages restored=new MeshCoreReceivedMessages();restored.Import(original,utc,2500,utc.AddSeconds(2));
        Check(!restored.Accept(original,2501,utc.AddSeconds(2)),"Recent persisted receipt suppresses reconnect/restart copy");
        Check(restored.Accept(original,2500+MeshCoreReceivedMessages.WindowMs,utc.AddMinutes(31)),"Imported receipt expires");
        MeshCoreReceivedMessages invalid=new MeshCoreReceivedMessages();invalid.Import(original,utc.AddSeconds(1),0,utc);invalid.Import(original,utc.AddMinutes(-31),0,utc);invalid.Import("bad",utc,0,utc);Check(invalid.Count==0,"Future/expired/malformed persisted records ignored");
        MeshCoreReceivedMessages rollover=new MeshCoreReceivedMessages();rollover.Accept(original,int.MaxValue-100,utc);
        Check(!rollover.Accept(original,unchecked(int.MinValue+100),utc),"Tick rollover does not expire recent receipt");
        for(int i=0;i<MeshCoreReceivedMessages.Capacity+1;i++)invalid.Accept(Key(Frame((uint)(i+1),"bounded")),i,utc);
        Check(invalid.Count==MeshCoreReceivedMessages.Capacity,"Cache capacity bounded");
        Check(invalid.Accept(Key(Frame(1,"bounded")),600,utc),"Oldest capacity entry evicted");
        Check(invalid.Snapshot(MeshCoreReceivedMessages.WindowMs+1000).Count==0,"Snapshot excludes expired entries");
        Console.WriteLine("Production MC receive identity/replay checks passed: "+checks);
    }
}
