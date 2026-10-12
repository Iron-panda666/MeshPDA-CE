using System;
namespace MeshPDACE.Core
{
    // Shared bounds for painted DEV rails, pointer dragging and HW keys.
    public static class DevScrollMath
    {
        public static int Maximum(int extent,int page){return Math.Max(0,extent-Math.Max(1,page));}
        public static int Clamp(long value,int maximum){return value<0?0:value>maximum?maximum:(int)value;}
        public static int ThumbLength(int track,int page,int extent,int minimum)
        {return Math.Min(track,Math.Max(minimum,(int)((long)track*Math.Max(1,page)/Math.Max(1,extent))));}
        public static int ThumbOffset(int value,int maximum,int travel)
        {return maximum<=0?0:(int)((long)value*Math.Max(0,travel)/maximum);}
        public static int Drag(int start,int delta,int maximum,int travel)
        {return travel<=0?0:Clamp((long)start+(long)delta*maximum/travel,maximum);}
    }
}
