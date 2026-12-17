using System.Numerics;

public class PerformanceMetric : Metric
{
    public PerformanceMetric() : base("Performance")
    {
    }

    public override string Calculate(Route route)
    {
        int total = route.GetStoreCount();
        if (total == 0)
        {
            return "No store in this route";
        }
        int delivered = route.GetDeliveryCount();
        double percent = (double)delivered / total * 100;

        return $"Delivered: {delivered} of {total} ({Math.Round(percent, 1)}%)";
    }
}