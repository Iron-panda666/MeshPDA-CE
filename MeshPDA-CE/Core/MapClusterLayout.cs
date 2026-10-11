using System;
using System.Collections;

namespace MeshPDACE.Core
{
    public class MapClusterPoint
    {
        public int X;
        public int Y;
    }

    public static class MapClusterLayout
    {
        // Merge neighbouring grid groups by screen distance. Drawing and hit
        // testing must use the same final groups, including grid-edge cases.
        public static ArrayList Merge(ArrayList groups, int spacing)
        {
            while (true)
            {
                int left = -1, right = -1;
                double closest = (double)spacing * spacing;
                for (int i = 0; i < groups.Count; i++)
                {
                    double x, y;
                    Center((ArrayList)groups[i], out x, out y);
                    for (int j = i + 1; j < groups.Count; j++)
                    {
                        double otherX, otherY;
                        Center((ArrayList)groups[j], out otherX, out otherY);
                        double dx = x - otherX, dy = y - otherY;
                        double distance = dx * dx + dy * dy;
                        if (distance < closest)
                        { closest = distance; left = i; right = j; }
                    }
                }
                if (left < 0) return groups;
                ((ArrayList)groups[left]).AddRange((ArrayList)groups[right]);
                groups.RemoveAt(right);
            }
        }

        private static void Center(ArrayList group, out double x, out double y)
        {
            x = y = 0;
            foreach (MapClusterPoint point in group) { x += point.X; y += point.Y; }
            x /= group.Count; y /= group.Count;
        }
    }
}
