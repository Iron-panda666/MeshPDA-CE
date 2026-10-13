using System;
using MeshPDACE.Core;
class CheckMeshCoreRouting
{
    static int checks;
    static void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
    static void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,label);}
    static void Main()
    {
        Check(MeshCoreRouting.DeliveryWait(0)==5000 && MeshCoreRouting.DeliveryWait(uint.MaxValue)==300000,"Bounded delivery wait without overflow");
        Check(!MeshCoreRouting.DeliveryExpired(4999,0,5000) && MeshCoreRouting.DeliveryExpired(5000,0,5000),"Delivery wait threshold");
        Check(MeshCoreRouting.DeliveryExpired(unchecked(int.MinValue+2500),int.MaxValue-2500,5000),"Tick rollover preserves ACK timeout");
        byte[] snapshot=new byte[148];snapshot[0]=3;for(int i=1;i<148;i++)snapshot[i]=(byte)i;snapshot[34]=1;
        byte[] written=MeshCoreRouting.SetPath(snapshot,new byte[]{0xab,0xcd,0xef,0x12},2,false);
        Check(written.Length==144 && written[0]==9 && written[35]==0x42,"Two two-byte hops use packed count, not byte length");
        for(int i=1;i<144;i++)if(i!=35 && (i<36 || i>=100))Check(written[i]==snapshot[i],"Preserve identity/favourite/name/GPS");
        Check(snapshot[0]==3 && snapshot[35]==35,"Original snapshot unchanged");
        Check(written[36]==0xab && written[39]==0x12 && written[40]==0,"Unused path tail cleared");
        byte[] actual=(byte[])written.Clone();actual[0]=3;Check(MeshCoreRouting.PathMatches(actual,written),"Readback accepted");actual[34]=0;Check(!MeshCoreRouting.PathMatches(actual,written),"Changed favourite rejects full snapshot verification");
        Check(MeshCoreRouting.SetPath(snapshot,new byte[0],2,true)[35]==255,"Flood sentinel");
        Check(MeshCoreRouting.SetPath(snapshot,new byte[0],2,false)[35]==64,"Direct zero-hop preserves two-byte encoding");
        Check(MeshCoreRouting.PathLabel(64).IndexOf("0 hops / 2B")>=0,"Packed zero-hop presentation");
        Reject(delegate{MeshCoreRouting.SetPath(snapshot,new byte[65],1,false);},"Path capacity");
        Reject(delegate{MeshCoreRouting.SetPath(snapshot,new byte[3],2,false);},"Partial hash rejected");
        Reject(delegate{MeshCoreRouting.SetPath(new byte[35],new byte[0],2,false);},"Truncated snapshot rejected");
        string a="mc:"+"0102"+new string('0',60),b="mc:"+"0304"+new string('0',60);
        byte[] path=MeshCoreRouting.RepeaterPath(new string[]{a,b},2);Check(path.Length==4 && path[0]==1 && path[2]==3,"Full-key repeater order");
        Reject(delegate{MeshCoreRouting.RepeaterPath(new string[]{a,a},2);},"Repeated hash rejected");
        Reject(delegate{MeshCoreRouting.RepeaterPath(new string[]{"mc:0102"},2);},"Short public key rejected");
        byte[] scope=MeshCoreRouting.Scope("#test",12),hash=ChannelKey.Hashtag("#test");Check(scope.Length==18 && scope[0]==54 && scope[1]==0,"Scope wire shape");for(int i=0;i<16;i++)Check(scope[i+2]==hash[i],"Official hashtag transport key");
        Check(MeshCoreRouting.Scope("",0).Length==2 && MeshCoreRouting.Scope("*",12)[1]==1,"Default and explicitly unscoped differ");
        Reject(delegate{MeshCoreRouting.Scope("*",11);},"Unscoped capability gate");
        Reject(delegate{MeshCoreRouting.Scope("#test",7);},"Scope capability gate");
        Reject(delegate{MeshCoreRouting.Scope("test",12);},"Exact hashtag required");
        byte[] def=MeshCoreRouting.DefaultScope("#test");Check(def.Length==48 && def[0]==63 && def[1]=='t' && def[5]==0 && def[32]==hash[0],"Persistent node default layout");
        Check(MeshCoreRouting.DefaultScope("").Length==1,"Clear default scope");
        byte[] radio=MeshCoreRouting.Radio(869618,62500,8,8,true);Check(radio[0]==11 && MeshCoreProtocol.ReadUInt32(radio,1)==869618 && MeshCoreProtocol.ReadUInt32(radio,5)==62500 && radio[11]==1,"Radio wire and repeat preserved");
        Reject(delegate{MeshCoreRouting.Radio(0,62500,8,8,false);},"Invalid frequency");
        actual=(byte[])written.Clone();actual[0]=3;var parsed=MeshCoreProtocol.ParseContact(actual);Check(parsed.PathLength==66 && parsed.PathSummary.IndexOf("2 hops / 2B")>=0 && parsed.PathSummary.EndsWith("abcd ef12".Replace(" ","")),"Packed contact path decoded correctly");
        Console.WriteLine("Production MeshCore route, scope and radio checks passed: "+checks);
    }
}
