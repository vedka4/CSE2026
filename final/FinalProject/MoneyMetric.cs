
public class MoneyMetric : Metric
{
    public MoneyMetric() : base("Money")
    {

    }

    public override string Calculate(Route route)
    {
        double lost = route.GetLostRevenue();
        double revenue = route.GetTotalRevenue();

        return $"Revenue:${revenue} | Lost:${lost}";
    }
}