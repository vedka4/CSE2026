
public class Manager
{

    private List<Route> _routes = new List<Route>();
    private List<Metric> _metrics = new List<Metric>();

    public Manager()
    {
        DateRead reader = new DateRead("routes.csv");
        _routes = reader.LoadRoutes();

        _metrics.Add(new MoneyMetric());
        _metrics.Add(new PerformanceMetric());
    }

    public void Start()
    {
        string choice = "";
        while (choice != "3")
        {
            Console.WriteLine("Daily Delivery Report");
            Console.WriteLine("1. View routes");
            Console.WriteLine("2. View route details");
            Console.WriteLine("3. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                ListRoutes();
            }
            else if (choice == "2")
            {
                ShowRouteDetails();
            }
        }
    }

    public void ListRoutes()
    {
        int count = 1;
        foreach (Route route in _routes)
        {
            Console.WriteLine($"{count}. {route.GetName()}");
            count++;
        }
    }
    public void ShowRouteDetails()
    {
        ListRoutes();
        Console.Write("Which route? ");
        int routeNumber = int.Parse(Console.ReadLine());
        Route route = _routes[routeNumber - 1];

        foreach (Metric metric in _metrics)
        {
            Console.WriteLine($"{metric.GetName()} : {metric.Calculate(route)}");
        }
    }

}