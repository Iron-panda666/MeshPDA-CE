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
        Console.WriteLine("Shared MC/MT map cluster checks passed");
    }
}
