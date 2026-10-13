using System;
using System.Collections;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using MeshPDACE;
using MeshPDACE.Core;

// A test transport records local protobuf writes. Production RadioClient owns
// all transaction state, guards, channel verification and failure handling.
namespace MeshPDACE.Core
{
    internal sealed class TcpTransport
    {
        public static readonly ArrayList Writes=new ArrayList();
        public void WriteFrame(byte[] frame){Writes.Add(frame);}
        public void Connect(string host,int port){}
        public void Connect(SerialPort port){}
        public void Close(){}
        public byte[] ReadFrame(){throw new InvalidOperationException("No real transport in fixture");}
    }
}
class CheckPositionTransaction
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
    static FieldInfo Field(object obj,string name){return obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);}
    static void Set(object obj,string name,object value){Field(obj,name).SetValue(obj,value);}
    static object Get(object obj,string name){return Field(obj,name).GetValue(obj);}
    static void Call(object obj,string name,params object[] args){obj.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(obj,args);}
    static byte[] Bytes(byte[] raw,int target){ProtoReader r=new ProtoReader(raw);int f,w;while(r.ReadTag(out f,out w)){if(f==target&&w==2)return r.ReadBytes();r.Skip(w);}return null;}
    static uint Value(byte[] raw,int target){ProtoReader r=new ProtoReader(raw);int f,w;while(r.ReadTag(out f,out w)){if(f==target&&w==0)return(uint)r.ReadVarint();r.Skip(w);}return uint.MaxValue;}
    static byte[] Admin(byte[] packet){return Bytes(Bytes(Bytes(packet,1),4),2);}
    static RadioClient Ready()
    {
        TcpTransport.Writes.Clear();RadioClient client=new RadioClient();Type type=typeof(RadioClient).GetNestedType("Session",BindingFlags.NonPublic);
        object session=Activator.CreateInstance(type,true);Set(session,"Id",1);Set(client,"session",session);Set(client,"generation",1);Set(client,"localNodeNumber",22u);
        Set(client,"latestPositionConfig",new byte[]{8,0,32,7,66,3,1,2,3});return client;
    }
    static FromRadioItem Channel(int index,int precision,bool key)
    {
        FromRadioItem item=new FromRadioItem();item.Kind=FromRadioKind.AdminChannel;item.Channel=new ChannelInfo();
        item.Channel.Index=index;item.Channel.Role=2;item.Channel.HasPositionPrecision=true;item.Channel.PositionPrecision=precision;
        item.Channel.RawChannelBytes=new byte[]{8,(byte)index,18,11,18,1,1,58,2,8,(byte)precision,162,1,1,42,24,2};
        if(key)item.SessionPasskey=new byte[]{1,2,3};return item;
    }
    static void Begin(RadioClient client){client.ApplyPositionAndPrivacy(new int[]{0,2},0,int.MaxValue,false,false,1,60,0,0,0);}
    static void Deliver(RadioClient client,int channel,int precision,bool key){Call(client,"ApplyPendingPositionPrecision",Channel(channel,precision,key));}
    static void Main()
    {
        RadioClient client=Ready();Check(client.CanReadLocalConfig,"Fresh local config is available");Begin(client);
        Check(!client.CanReadLocalConfig && TcpTransport.Writes.Count==1,"First action reads one complete channel before writing");
        Deliver(client,7,0,true);Check(TcpTransport.Writes.Count==1,"Unrelated admin response cannot advance privacy update");
        bool blocked=false;try{client.RequestConfig();}catch(InvalidOperationException){blocked=true;}Check(blocked,"NodeDB reload cannot interleave the admin privacy transaction");
        blocked=false;try{client.DeleteMeshtasticChannel(2);}catch(InvalidOperationException){blocked=true;}Check(blocked,"Channel editor cannot interleave privacy writes");
        Deliver(client,0,16,true);Check(TcpTransport.Writes.Count==5,"Read/write/commit is followed by an explicit readback");
        byte[] set=Admin((byte[])TcpTransport.Writes[2]);
        Check(ChannelKey.Same(Bytes(set,101),new byte[]{1,2,3}),"Channel write reuses only the received session key");
        byte[] settings=Bytes(Bytes(set,33),2);Check(Bytes(settings,2)[0]==1 && Bytes(settings,20)[0]==42 && Value(Bytes(settings,7),1)==0,"Channel PSK and future fields survive the precision-only write");
        Deliver(client,0,0,false);Check(TcpTransport.Writes.Count==6 && (int)Get(client,"pendingPositionPrecision")==0,"Verified first channel requests the second channel");
        Deliver(client,2,16,true);Deliver(client,2,0,false);
        Check(Get(client,"expectedPositionReadback")!=null && TcpTransport.Writes.Count==15,"GPS configuration is written only after every selected channel was read back");
        for(int i=0;i<TcpTransport.Writes.Count-1;i++)Check(Value(Bytes(Bytes((byte[])TcpTransport.Writes[i],1),4),1)==6,"Every privacy operation is local Admin, never a position broadcast");
        byte[] position=Bytes(Bytes(Admin((byte[])TcpTransport.Writes[11]),34),2);
        Check(Value(position,1)==int.MaxValue && Value(position,13)==1 && Value(position,5)==60 && Value(position,4)==7,"Sharing Off preserves GPS and unrelated configuration");
        RadioConfigInfo actual=new RadioConfigInfo();actual.RawPositionConfig=position;actual.PositionBroadcastSecs=int.MaxValue;actual.GpsMode=1;actual.GpsUpdateInterval=60;
        Set(client,"positionReadbackConfig",actual);Set(client,"configRequestPending",false);Call(client,"VerifyPositionReadback");
        Check(client.Status.IndexOf("verified")>=0 && client.CanReadLocalConfig,"Fresh matching configuration completes verification");

        client=Ready();Begin(client);Deliver(client,0,16,false);
        Check(client.Status.IndexOf("unavailable")>=0 && TcpTransport.Writes.Count==1 && Get(client,"pendingPositionPlan")==null,"Missing admin key stops before any write");
        client=Ready();Begin(client);Deliver(client,0,16,true);Deliver(client,0,16,true);
        Check(client.Status.IndexOf("mismatch")>=0 && TcpTransport.Writes.Count==5 && Get(client,"pendingPositionPlan")==null,"Wrong readback prevents GPS write and reports unverified state");
        client=Ready();Begin(client);Set(client,"positionOperationTick",unchecked(Environment.TickCount-61000));client.PollPositionOperationTimeout();
        Check(client.Status.IndexOf("timed out")>=0 && TcpTransport.Writes.Count==1 && Get(client,"pendingPositionPlan")==null,"Silence times out without replay or a false success");
        client=Ready();Begin(client);Deliver(client,0,16,true);Deliver(client,0,0,false);Deliver(client,2,16,true);Deliver(client,2,0,false);
        Set(client,"positionReadbackConfig",new RadioConfigInfo());Set(client,"configRequestPending",false);Call(client,"VerifyPositionReadback");
        Check(client.Status.IndexOf("unverified")>=0,"Missing final config is explicitly unverified");
        client=Ready();Begin(client);Deliver(client,0,16,true);object plan=Get(client,"pendingPositionPlan");byte[] held=(byte[])Get(plan,"Passkey");client.Stop();
        Check(Get(client,"pendingPositionPlan")==null && held[0]==0 && held[1]==0 && held[2]==0,"Stopping wipes pending credentials and cancels the operation");
        Console.WriteLine("Production MT privacy transaction checks passed: "+checks);
    }
}
