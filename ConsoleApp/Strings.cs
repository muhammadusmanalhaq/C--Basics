using System;

namespace ConsoleApp
{
    public class Strings
    {
        public static void Default()
        {
            string fullName = "Taylor Johnson";

            string welcome = "Welcome, " + fullName + "!";

            Console.WriteLine(welcome);
            Console.WriteLine($"Length: {fullName.Length}");
            Console.WriteLine($"Upper: {fullName.ToUpper()}");
            Console.WriteLine($"Substring (last name): {fullName.Substring(7)}");
            Console.WriteLine($"Contains 'Johnson'? {fullName.Contains("Johnson")} ");
        }
    }
}
