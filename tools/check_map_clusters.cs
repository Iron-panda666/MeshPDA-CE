using System;
using System.Collections;
using MeshPDACE.Core;

class CheckMapClusters
{
    static ArrayList Group(int x, int y, int count)
    {
        ArrayList group = new ArrayList();
        for (int i = 0; i < count; i++) { MapClusterPoint point = new MapClusterPoint(); point.X = x; point.Y = y; group.Add(point); }
        return group;
    }
    static void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
    static void Main()
    {
        ArrayList groups = new ArrayList();
        groups.Add(Group(57, 58, 80)); groups.Add(Group(59, 58, 70)); groups.Add(Group(200, 58, 12));
        MapClusterLayout.Merge(groups, 58);
        Check(groups.Count == 2 && ((ArrayList)groups[0]).Count == 150, "Adjacent grid cells merge without losing count above 99");
        groups = new ArrayList(); groups.Add(Group(-1, 5, 1)); groups.Add(Group(1, 5, 1));
        Check(MapClusterLayout.Merge(groups, 32).Count == 1, "Negative viewport coordinates");
        groups = new ArrayList(); groups.Add(Group(0, 0, 1)); groups.Add(Group(58, 0, 1));
        Check(MapClusterLayout.Merge(groups, 58).Count == 2, "Separated groups remain distinct");
        groups = new ArrayList(); groups.Add(Group(0, 0, 1)); groups.Add(Group(8, 0, 1)); groups.Add(Group(12, 0, 1));
        MapClusterLayout.Merge(groups, 32);
        Check(groups.Count == 1 && ((ArrayList)groups[0]).Count == 3, "Repeated merging retains every member");
        Check(MapClusterLayout.Merge(new ArrayList(), 32).Count == 0, "Empty map");
        groups=new ArrayList();ArrayList solo=Group(80,40,1),cluster=Group(10,40,12);groups.Add(solo);groups.Add(cluster);
        Check(MapClusterLayout.HitSingle(groups,80,40,22)==solo[0],"A visible single is selectable independently of zoom/protocol");
        Check(MapClusterLayout.HitSingle(groups,10,40,22)==null,"A cluster never resolves to an arbitrary member");
        Check(MapClusterLayout.HitSingle(groups,102,40,22)==solo[0] && MapClusterLayout.HitSingle(groups,103,40,22)==null,"Stylus radius includes the exact edge");
        groups=new ArrayList();groups.Add(Group(57,40,1));groups.Add(Group(59,40,1));MapClusterLayout.Merge(groups,58);
        Check(MapClusterLayout.HitSingle(groups,57,40,22)==null,"Merged low-zoom neighbours cease being single hit targets");
        groups=new ArrayList();ArrayList local=Group(0,0,1);groups.Add(local);groups.Add(Group(0,0,5));
        Check(MapClusterLayout.HitSingle(groups,0,0,22)==local[0],"Separately drawn local marker remains eligible over a cluster");
        Check(MapClusterLayout.HitSingle(new ArrayList(),0,0,22)==null,"Hidden/no-position marker list cannot be hit");
        Console.WriteLine("Shared MC/MT map cluster checks passed");
    }
}
