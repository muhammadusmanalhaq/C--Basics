using System;

namespace ConsoleApp
{
    public class Booleans
    {
        public static void Default()
        {
            Console.WriteLine("Do you have permission to proceed? (yes/no)");
            string input = Console.ReadLine();
            bool hasPermission = input == "yes";

            if (hasPermission)
            {
                Console.WriteLine("You can proceed: you have permission.");
            }
            else
            {
                Console.WriteLine("Access denied.");
            }
        }
    }
}
