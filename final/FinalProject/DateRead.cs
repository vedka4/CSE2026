public class DateRead
{
    private string _fileName;
    public DateRead(string fileName)
    {
        _fileName = fileName;
    }

    public List<Route> LoadRoutes()
    {
        List<Route> routes = new List<Route>();
        string[] lines = System.IO.File.ReadAllLines(_fileName);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(",");
            string routeName = parts[0];
            string driver = parts[1];
            string routeLeader = parts[2];
            double performance = double.Parse(parts[3]);
            string storeName = parts[4];
            int code = int.Parse(parts[5]);
            double invoice = double.Parse(parts[6]);
            bool delivery = bool.Parse(parts[7]);

            Route route = null;

            foreach (Route existing in routes)
            {
                if (existing.GetName() == routeName)
                {
                    route = existing;
                }
            }
            if (route == null)
            {
                Team team = new Team(driver, routeLeader, performance);
                route = new Route(routeName, team);
                routes.Add(route);
            }
            route.AddStore(new Store(storeName, code, invoice, delivery));
        }

        return routes;
    }
}