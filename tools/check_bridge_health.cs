using System;
using MeshPDACE.Core;
class CheckBridgeHealth {
    static void Check(bool value,string name){if(!value)throw new Exception(name);}
    static void Main(){
        byte[] header={0xF0,(byte)'P',(byte)'M',(byte)'B',2,2,1,6,0x78,0x56,0x34,0x12,9,0,0,0};
        byte[] mc=new byte[28];Array.Copy(header,mc,16);mc[16]=42;mc[20]=83;for(int i=24;i<28;i++)mc[i]=0xFF; BridgeHealth health=new BridgeHealth();
        Check(health.Observe(mc,false,unchecked((int)0xfffffff0)) && health.Token==0x12345678 && health.Epoch==9,"MC status and session/epoch");
        Check(health.TxBytes==42 && health.RxBytes==83 && health.DataRxAge==uint.MaxValue,"Forwarded counters and no-RX sentinel");
        Check(!health.Expired(5),"Tick rollover does not expire health");
        Check(health.Expired(12001),"Silence expires PDA display");
        byte[] mt=new byte[31];mt[0]=0xFA;mt[1]=0x7F;mt[2]=28;Array.Copy(mc,0,mt,3,28);
        Check(health.Observe(mt,true,100),"MT local protobuf envelope");
        mt[2]=27;Check(!health.Observe(mt,true,101),"Reject wrong protobuf length");
        mc[7]=8;Check(!health.Observe(mc,false,101),"Reject invalid node state");mc[7]=6;
        mc[8]=mc[9]=mc[10]=mc[11]=0;Check(!health.Observe(mc,false,101),"Reject zero session token");
        byte[] ping=BridgeHealth.Ping(0x12345678,9,true,false);
        Check(ping.Length==14 && ping[0]==0xF1 && ping[5]==1 && ping[6]==0x78 && ping[10]==9,"Scoped MC heartbeat");
        ping=BridgeHealth.Ping(0x12345678,9,false,true);
        Check(ping.Length==17 && ping[0]==0xFA && ping[1]==0x7F && ping[2]==14 && ping[8]==0,"MT heartbeat remains local envelope");
        Check(BridgeHealth.NodeText(5)=="NOT FOUND" && BridgeHealth.LinkText(1)=="READY" && BridgeHealth.PdaText(1)=="WAIT","Shared LCD/PDA labels");
        Console.WriteLine("Bridge health wire, lease age, rollover and labels passed");
    }
}
