using System.Globalization;

namespace MeshPDACE.Core
{
    public static class DisplayUnits
    {
        public static int Mode; // 0 metric, 1 imperial, 2 nautical
        public static string Distance(double meters)
        {
            // Convert at presentation time only; radio values and map geometry
            // remain in metres. Exports call MetricDistance independently.
            if (Mode == 1) return meters >= 1609.344 ? Number(meters / 1609.344, "0.0") + " mi" : Number(meters / 0.3048, "0") + " ft";
            if (Mode == 2) return Number(meters / 1852.0, "0.00") + " nmi";
            return MetricDistance(meters);
        }
        public static string MetricDistance(double meters)
        { return meters >= 1000 ? Number(meters / 1000, "0.0") + " km" : Number(meters, "0") + " m"; }
        private static string Number(double value, string format)
        { return value.ToString(format, CultureInfo.InvariantCulture); }
    }
}
