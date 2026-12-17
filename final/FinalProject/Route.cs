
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

    public int GetStoreCount()
    {
        return _stores.Count;
    }

    public int GetDeliveryCount()
    {
        int count = 0;
        foreach (Store store in _stores)
        {
            if (store.IsCompleted())
            {
                count++;
            }
        }
        return count;
    }

    public double GetTotalRevenue()
    {
        double total = 0;

        foreach (Store store in _stores)
        {
            if (store.IsCompleted())
            {
                total += store.Payment();
            }
        }
        return total;
    }

    public double GetLostRevenue()
    {
        double lost = 0;

        foreach (Store store in _stores)
        {
            if (!store.IsCompleted())
            {
                lost += store.Payment();
            }
        }
        return lost;
    }
}