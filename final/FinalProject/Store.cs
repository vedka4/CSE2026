
public class Store
{
    private string _name;
    private int _code;
    private double _invoice;
    private bool _delivery = false;

    public Store(string name, int code, double invoice, bool delivered)
    {
        _name = name;
        _code = code;
        _invoice = invoice;
        _delivery = delivered;
    }

    public double Payment()
    {
        return _invoice;
    }

    public bool IsCompleted()
    {
        return _delivery;
    }
}