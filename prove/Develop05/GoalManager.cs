
using System.Runtime;
using System.Xml.Serialization;
using System.IO;

public class GoalManager
{
    private int _score = 0;
    private List<Goal> _goals = new List<Goal>();

    public GoalManager()
    {

    }
    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("1.  Create new goal");
            Console.WriteLine("2.  List Goals");
            Console.WriteLine("3.  Save Goals");
            Console.WriteLine("4.  Load Goals");
            Console.WriteLine("5.  Record Event");
            Console.WriteLine("6.  Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();
            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }

            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }

    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Your score is: {_score} points");
    }
    public void CreateGoal()
    {
        Console.WriteLine("The type of Goal are: ");
        Console.WriteLine("1.  Simple Goal");
        Console.WriteLine("2.  Eternal Goal");
        Console.WriteLine("3.  CheckListGoal");
        Console.Write("Which type of goal would you like to create?  ");
        string choise = Console.ReadLine();
        Console.Write("What is the name? ");
        string name = Console.ReadLine();
        Console.Write("What is the description? ");
        string description = Console.ReadLine();
        Console.Write("What are the points? ");
        int points = int.Parse(Console.ReadLine());

        if (choise == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (choise == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (choise == "3")
        {
            Console.Write("How many time: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("what is the bonus: ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }

    }
    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}.{_goals[i].GetDetailsString()}");
        }
    }
    public void SaveGoals()
    {
        Console.Write("What is the filename?");
        string fileName = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }
    // LoadGoals written with tutoring help (Claude)
    public void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string fileName = Console.ReadLine();

        string[] lines = System.IO.File.ReadAllLines(fileName);

        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(":");
            string type = typeAndData[0];
            string[] parts = typeAndData[1].Split(",");

            string name = parts[0];
            string description = parts[1];
            int points = int.Parse(parts[2]);

            if (type == "SimpleGoal")
            {
                bool isComplete = bool.Parse(parts[3]);
                _goals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (type == "ChecklistGoal")
            {
                int target = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
        }
    }
    public void RecordEvent()
    {
        ListGoalDetails();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine());
        Goal selectedGoal = _goals[index - 1];
        int pointsEarned = selectedGoal.RecordEvent();
        _score += pointsEarned;
        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
    }

}