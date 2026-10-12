using System;
using MeshPDACE.Core;
class CheckDevScroll
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static void Main(){
        Check(DevScrollMath.Maximum(90,120)==0,"Short log has no vertical overflow");
        Check(DevScrollMath.Maximum(450,108)==342,"25 rows and six-row viewport");
        Check(DevScrollMath.ThumbLength(108,108,450,18)==25,"Proportional RAW thumb");
        Check(DevScrollMath.ThumbLength(9,108,450,18)==9,"Small track never exceeds bounds");
        Check(DevScrollMath.ThumbOffset(342,342,83)==83,"Final record can be reached");
        Check(DevScrollMath.Drag(0,83,342,83)==342,"Drag reaches RAW end");
        Check(DevScrollMath.Drag(342,-83,342,83)==0,"Drag reaches start");
        Check(DevScrollMath.Drag(10,-99999,342,83)==0,"Negative drag clamps");
        Check(DevScrollMath.Drag(10,99999,342,83)==342,"Overshoot clamps");
        Check(DevScrollMath.Drag(0,50000,2000000,100)==2000000,"Long horizontal records avoid overflow");
        Check(DevScrollMath.Drag(0,10,0,0)==0,"Full thumb has no travel");
        Console.WriteLine("DEV independent scroll geometry and drag bounds passed");
    }
}
