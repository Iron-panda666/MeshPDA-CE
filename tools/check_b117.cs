using System;
using System.IO;
using MeshPDACE.Core;

class CheckB117
{
    static int checks;
    static void Check(bool ok, string name) { checks++; if (!ok) throw new Exception(name); }
    static void Var(Stream s, uint value) { do { byte b=(byte)(value&127);value>>=7;s.WriteByte((byte)(b|(value==0?0:128))); } while(value!=0); }
    static void Fixed(Stream s, int field, uint value) { Var(s,(uint)(field*8+5));for(int i=0;i<4;i++)s.WriteByte((byte)(value>>(8*i))); }
    static byte[] Message(int field, byte[] body) { MemoryStream s=new MemoryStream();Var(s,(uint)(field*8+2));Var(s,(uint)body.Length);s.Write(body,0,body.Length);return s.ToArray(); }
    static FromRadioItem Ack(uint from, uint to, uint id, int error)
    {
        // Actual official Data.request_id (fixed32 field 6), ROUTING_APP=5,
        // Routing.error_reason is oneof field 3, even for zero/success.
        MemoryStream data=new MemoryStream();data.WriteByte(8);data.WriteByte(5);
        byte[] routing=new byte[]{24,(byte)error};byte[] body=Message(2,routing);data.Write(body,0,body.Length);Fixed(data,6,id);
        MemoryStream packet=new MemoryStream();Fixed(packet,1,from);Fixed(packet,2,to);body=Message(4,data.ToArray());packet.Write(body,0,body.Length);Fixed(packet,6,999);
        return MeshtasticCodec.DecodeFromRadio(Message(2,packet.ToArray()));
    }
    static FromRadioItem Queue(uint id,int result)
    { MemoryStream body=new MemoryStream();if(result!=0){body.WriteByte(8);Var(body,(uint)result);}body.WriteByte(32);Var(body,id);return MeshtasticCodec.DecodeFromRadio(Message(11,body.ToArray())); }
    static MeshtasticDelivery Pending(uint id)
    { return new MeshtasticDelivery(new MeshtasticSendReceipt(){PacketId=id,LocalNode=11,Session=7},22,0); }
    static void Main()
    {
        FromRadioItem ack=Ack(22,11,123,0);
        Check(ack.Kind==FromRadioKind.Routing && ack.HasRoutingError && ack.RoutingError==0 && ack.RequestId==123 && ack.Number==22 && ack.ToNode==11,"Official recipient ACK wire decoded");
        FromRadioItem queue=Queue(123,0);Check(queue.Kind==FromRadioKind.QueueStatus && queue.PacketId==123 && queue.QueueResult==0,"QueueStatus omitted-default res and VARINT packet id field 4");
        MeshtasticDelivery d=Pending(123);
        Check(!d.Observe(ack,8) && d.Status=="SENT","Old UI session ignored");
        Check(!d.Observe(Ack(22,11,124,0),7),"Unrelated original id ignored");
        Check(!d.Observe(Ack(22,33,123,0),7),"Another receiver ignored");
        Check(!d.Observe(Ack(33,11,123,0),7),"Other peer success ignored");
        Check(d.Observe(queue,7) && d.Status=="QUEUED","Local queue acceptance is not delivery");
        Check(d.Observe(Ack(11,11,123,0),7) && d.Status=="LOCAL ACK","Local implicit ACK is not delivery");
        Check(!d.Observe(Queue(123,0),7) && d.Status=="LOCAL ACK","Delayed queue acceptance cannot downgrade");
        Check(d.Expire(MeshtasticDelivery.WaitMs) && d.Status=="NO ACK","Bounded monotonic wait");
        Check(d.Observe(ack,7) && d.Status=="DELIVERED","Late recipient ACK upgrades missing confirmation");
        Check(!d.Observe(Ack(11,11,123,1),7) && !d.Observe(queue,7) && !d.Observe(ack,7),"Delivery survives late errors, queue status and duplicate ACK");
        d=Pending(234);Check(d.Observe(Ack(11,11,234,9),7) && d.Status=="ERROR DUTY CYCLE","Routing failure correlated and named");
        d=Pending(235);Check(d.Observe(Ack(33,11,235,1),7) && d.Status=="ERROR NO ROUTE","Correlated relay NAK is visible");
        d=Pending(345);Check(d.Observe(Queue(345,2),7) && d.Status=="QUEUE ERROR 2","Queue refusal correlated");
        d=Pending(456);Check(d.EndSession() && d.Status=="UNKNOWN" && !d.Observe(Ack(22,11,456,0),7),"Interrupted session cannot reuse ACK");
        Check(MeshtasticDelivery.RestoreStatus("QUEUED")=="UNKNOWN" && MeshtasticDelivery.RestoreStatus("DELIVERED")=="DELIVERED" && MeshtasticDelivery.RestoreStatus("ERROR PKI FAILED")=="ERROR PKI FAILED","Restart preserves final states without restarting pending delivery");
        d=new MeshtasticDelivery(new MeshtasticSendReceipt(){PacketId=567,LocalNode=11,Session=7},22,int.MaxValue-50);
        Check(!d.Expire(unchecked(int.MinValue+100)) && d.Expire(unchecked(int.MaxValue-50+MeshtasticDelivery.WaitMs)),"Delivery TickCount rollover");
        Check(!Pending(123).Observe(new FromRadioItem(){Kind=FromRadioKind.Routing,RequestId=123,Number=22,ToNode=11},7),"Route discovery without error oneof is not ACK");

        // Inspect outgoing wire independently, proving text does not request an
        // application response and channels do not claim a private peer receipt.
        foreach(uint target in new uint[]{22,UInt32.MaxValue}) {
            ProtoReader outer=new ProtoReader(MeshtasticCodec.EncodeTextMessage(target,123,"hi"));int f,w;outer.ReadTag(out f,out w);ProtoReader p=outer.ReadMessage();bool wantAck=false,wantResponse=false;
            while(p.ReadTag(out f,out w)) {if(f==10){wantAck=p.ReadVarint()!=0;}else if(f==4){ProtoReader data=p.ReadMessage();while(data.ReadTag(out f,out w)){if(f==3)wantResponse=data.ReadVarint()!=0;else data.Skip(w);}}else p.Skip(w);}
            Check(wantAck==(target==22) && !wantResponse,"Text wire ACK and want_response independent");
        }

        DateTime now=new DateTime(2026,10,14,12,0,0);AutoAdvertGate gate=new AutoAdvertGate();string reason;
        gate.Begin(1);Check(!gate.Take(1,"node",1,false,false,0,now,DateTime.MinValue,out reason),"Wait for complete synchronization");
        Check(gate.Take(1,"node",1,true,false,10,now,DateTime.MinValue,out reason),"Zero Hop after successful sync");
        gate.Begin(1);Check(!gate.Take(1,"node",2,true,false,20,now,DateTime.MinValue,out reason),"Duplicate/manual reload in same session cannot replay");
        gate.Begin(2);Check(!gate.Take(2,"node",2,true,false,30,now,DateTime.MinValue,out reason) && reason.Length>0,"Reconnect storm prevented by monotonic node cooldown");
        gate.Begin(3);Check(gate.Take(3,"other node",2,true,false,40,now,DateTime.MinValue,out reason),"Independent identity can advertise");
        gate.Begin(4);Check(!gate.Take(4,"new node",0,true,false,50,now,DateTime.MinValue,out reason),"Default Off suppresses RF");
        Check(!gate.Take(4,"new node",2,true,false,51,now,DateTime.MinValue,out reason),"Enabling after sync waits for next connection");
        gate.Begin(5);Check(!gate.Take(5,"new node",2,true,true,52,now,DateTime.MinValue,out reason),"Failed initial sync never advertises");
        gate.Begin(6);Check(!gate.Take(6,"new node",2,true,false,53,now,now.AddHours(1),out reason),"Future history/backward clock is conservative");
        gate.Begin(7);Check(!gate.Take(7,"new node",2,true,false,54,now,now.AddMinutes(-1),out reason),"Persisted recent manual request also guards restart");
        gate.Begin(8);Check(gate.Take(8,"new node",2,true,false,55,now,now.AddMinutes(-10),out reason),"Cooldown boundary permits a new connection");
        Check(!gate.Take(7,"new node",2,true,false,56,now,DateTime.MinValue,out reason),"Stale synchronization session ignored");
        Check(AppPreferenceProfiles.IsProtocolKey("AutoAdvertMode"),"Advert mode is in its own protocol profile");
        Console.WriteLine("B117 production codec/state checks passed: "+checks);
    }
}
