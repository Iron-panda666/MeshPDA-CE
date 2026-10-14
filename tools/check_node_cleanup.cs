using System;
using System.Collections;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using MeshPDACE;
using MeshPDACE.Core;
namespace MeshPDACE.Core
{
    internal sealed class TcpTransport
    {
        public static readonly ArrayList Writes = new ArrayList();
        public void WriteFrame(byte[] frame) { Writes.Add(frame); }
        public void Connect(string host, int port) { } public void Connect(SerialPort port) { } public void Close() { }
        public byte[] ReadFrame() { throw new InvalidOperationException(); }
    }
}
class CheckNodeCleanup
{
    static int count;
    static void Check(bool value, string label) { count++; if (!value) throw new Exception(label); }
    static void Set(object obj,string name,object value) { obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).SetValue(obj,value); }
    static object Get(object obj,string name) { return obj.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public).GetValue(obj); }
    static void Call(object obj,string name,params object[] args) { obj.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(obj,args); }
    static RadioClient Ready()
    {
        TcpTransport.Writes.Clear(); RadioClient r = new RadioClient(); object s = Activator.CreateInstance(typeof(RadioClient).GetNestedType("Session",BindingFlags.NonPublic),true);
        Set(s,"Id",1);Set(r,"session",s);Set(r,"generation",1);Set(r,"localNodeNumber",22u);return r;
    }
    static void Node(RadioClient r,uint number,bool favorite)
    { FromRadioItem i = new FromRadioItem(); i.Kind = FromRadioKind.Node; i.Node = new NodeInfo(); i.Node.Number=number;i.Node.IsNodeFavorite=favorite;Call(r,"ObserveNodeCleanup",i,new byte[]{1,2},false); }
    static void Complete(RadioClient r) { Call(r,"ObserveNodeCleanup",new FromRadioItem(),new byte[0],true); }
    static FromRadioItem Auth(uint from,bool key)
    { FromRadioItem i = new FromRadioItem();i.Kind=FromRadioKind.AdminChannel;i.Number=from;i.Channel=new ChannelInfo();i.Channel.Index=0;if(key)i.SessionPasskey=new byte[]{1,2,3};return i; }
    static void Main()
    {
        string folder=Path.GetFullPath("tmp/remote-cleanup-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
        try
        {
            RadioClient r=Ready();r.ClearConnectedNodeList(new uint[]{33},folder);
            Check(!r.CanReadLocalConfig && TcpTransport.Writes.Count==1,"snapshot before deletion");
            Node(r,22,false);Node(r,33,false);Node(r,44,true);Node(r,55,false);Complete(r);
            Check((int)Get(r,"nodeCleanupPhase")==2 && ((ArrayList)Get(r,"nodeCleanupTargets")).Count==1,"own/local favorite/node favorite protected");
            Check(Directory.GetFiles(folder).Length==1,"backup before writes");
            FromRadioItem other=Auth(99,true);Call(r,"ObserveNodeCleanup",other,new byte[0],false);
            Check((int)Get(r,"nodeCleanupPhase")==2,"wrong author cannot authorize");
            FromRadioItem good=Auth(22,true);Call(r,"ObserveNodeCleanup",good,new byte[0],false);
            Check((int)Get(r,"nodeCleanupPhase")==3 && good.SessionPasskey[0]==0,"secure writes then verification; key wiped");
            Node(r,22,false);Node(r,33,false);Node(r,44,true);Complete(r);
            Check(r.Status.StartsWith("Node clear verified:") && (int)Get(r,"nodeCleanupPhase")==0,"absence verified");r.Stop();
            r=Ready();r.ClearConnectedNodeList(new uint[0],folder);Node(r,22,false);Node(r,55,false);Complete(r);Call(r,"ObserveNodeCleanup",Auth(22,true),new byte[0],false);Node(r,22,false);Node(r,55,false);Complete(r);
            Check(r.Status.StartsWith("Node clear stopped:"),"remaining/reappearing node not success");r.Stop();
            r=Ready();r.ClearConnectedNodeList(new uint[0],folder);Node(r,55,false);Complete(r);Check(r.Status.StartsWith("Node clear stopped:"),"incomplete snapshot aborts before mutation");r.Stop();
            r=Ready();r.ClearConnectedNodeList(new uint[0],folder);Node(r,22,false);Node(r,55,false);Complete(r);int before=TcpTransport.Writes.Count;Call(r,"ObserveNodeCleanup",Auth(22,false),new byte[0],false);
            Check(r.Status.StartsWith("Node clear stopped:") && TcpTransport.Writes.Count==before,"missing authorization no mutation");r.Stop();
            r=Ready();r.ClearConnectedNodeList(new uint[0],folder);Set(r,"nodeCleanupTick",unchecked(Environment.TickCount-62000));Call(r,"PollNodeCleanupTimeout");Check(r.Status.StartsWith("Node clear stopped:"),"bounded timeout");r.Stop();
            r=Ready();r.ClearConnectedNodeList(new uint[0],folder);r.Stop();Check((int)Get(r,"nodeCleanupPhase")==0 && Get(r,"nodeCleanupProtected")==null,"disconnect cancels without replay");
            bool refused=false;try{MeshtasticCodec.EncodeRemoveNode(22,1,22,new byte[]{1});}catch(ArgumentException){refused=true;}Check(refused,"own node encoder guard");
            refused=false;try{MeshtasticCodec.EncodeRemoveNode(22,1,55,null);}catch(ArgumentException){refused=true;}Check(refused,"no unsecured removal encoder");
            byte[] favoriteWire=new byte[]{34,4,8,55,80,1};Check(MeshtasticCodec.DecodeFromRadio(favoriteWire).Node.IsNodeFavorite,"actual protobuf favorite field 10");
        }
        finally { if(Directory.Exists(folder))Directory.Delete(folder,true); }
        Console.WriteLine("Production remote node cleanup transaction checks passed: "+count);
    }
}
