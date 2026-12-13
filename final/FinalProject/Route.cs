
public class Route
{
    private string _name;
    private Team _team;
    private List<Store> _stores = new List<Store>();

    public Route(string name, Team team)
    {
        _name = name;
        _team = team;
    }

    public void AddStore(Store store)
    {
        _stores.Add(store);
    }

    public string GetName()
    {
        return _name;
    }
}