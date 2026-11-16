using System;

// To exceed core requirements I made sure that each prompt and question will not repeat until
// each item has been used once
class Program
{
    static void Main(string[] args)
    {
        ShowMenu();
    }
    static void ShowMenu()
    {
        string menu = """
        Menu Options:
          1. Start breathing activity
          2. Start reflecting activity
          3. Start listing activity
          4. Quit
        Select a choice from the menu: 
        """;
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();
        int  choice = 0;
        while (choice != 4)
        {
            Console.Clear();
            Console.Write(menu);
            choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                breathingActivity.Run();
            }
            else if (choice == 2)
            {
                reflectingActivity.Run();
            }
            else if (choice == 3)
            {
                listingActivity.Run();
            }
            else
            {
                
            }
        }
    }
}