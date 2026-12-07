// I added a level system. It displays the current level along with the points. 
// For every 1000 points earned, the user levels up and is shown a message.


using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        DisplayMenu();
    }
    private static void DisplayMenu()
    {
        GoalManager manager = new GoalManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine($"\nYou have {manager.GetScore()} points.");
            Console.WriteLine($"You are level {manager.GetLevel()}\n");

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            Console.Write("Select a choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal(manager);
            }
            else if (choice == "2")
            {
                manager.ListGoals();
            }
            else if (choice == "3")
            {
                Console.Write("Enter filename: ");
                string filename = Console.ReadLine();
                manager.Save(filename);
            }
            else if (choice == "4")
            {
                Console.Write("Enter filename: ");
                string filename = Console.ReadLine();
                manager.Load(filename);
            }
            else if (choice == "5")
            {
                RecordEvent(manager);
            }
            else if (choice == "6")
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string goalType = Console.ReadLine();
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        if (goalType == "1")
        {
            Goal goal = new SimpleGoal(name, description, points);
            manager.AddGoal(goal);
        }
        else if (goalType == "2")
        {
            Goal goal = new EternalGoal(name, description, points);
            manager.AddGoal(goal);
        }
        else if (goalType == "3")
        {
            Console.Write("How many times does this goal need to be completed for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            Goal goal = new ChecklistGoal(name, description, points, target, bonus);
            manager.AddGoal(goal);
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }
    }

    private static void RecordEvent(GoalManager manager)
    {
        Console.WriteLine("The goals are: ");
        manager.ListGoals();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine());
        manager.RecordEvent(index - 1);
    }
}