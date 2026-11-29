using System;
// Exceeding requirements:
// The program keeps a count of how many times each activity
// (Breathing, Reflecting, Listing) is completed during the session.
// After each activity, it shows the user how many times they have done it.

class Program
{
    static void Main(string[] args)
    {
        int _breathingCount = 0;
        int _reflectingCount = 0;
        int _listingCount = 0;
        string choice = "";
        while (choice != "4")
        {
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("1.  Start breathing activity");
            Console.WriteLine("2.  Start reflecting activity");
            Console.WriteLine("3.  Start listing activity");
            Console.WriteLine("4.  Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();
            if (choice == "1")
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.Run();
                _breathingCount++;
                Console.WriteLine($"You have done this Activity {_breathingCount} times");
            }
            else if (choice == "2")
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity();
                reflectingActivity.Run();
                _reflectingCount++;
                Console.WriteLine($"You have done this Activity {_reflectingCount} times");

            }
            else if (choice == "3")
            {
                ListingActivity listingActivity = new ListingActivity();
                listingActivity.Run();
                _listingCount++;
                Console.WriteLine($"You have done this Activity {_listingCount} times");
            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}
