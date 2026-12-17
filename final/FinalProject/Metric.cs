
public abstract class Metric
{
    private string _name;

    public Metric(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public abstract string Calculate(Route route);

}