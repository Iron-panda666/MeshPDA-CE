using System;
namespace MeshPDACE.Core
{
    public static class PositionSharingPolicy
    {
        // Meshtastic 0 seconds means "use default", not OFF. Precision 0 on
        // every active channel stops position packets; GPS remains independent.
        public static int Broadcast(bool share,int interval){return share && interval>0?interval:int.MaxValue;}
        public static int Precision(bool share,int interval,int selected){return share && interval>0?Math.Max(0,Math.Min(32,selected)):0;}
        public static bool Smart(bool share,int interval,bool selected){return share && interval>0 && selected;}
    }
}
