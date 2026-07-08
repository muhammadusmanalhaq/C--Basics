using System;

namespace ConsoleApp
{
    public class UserInput
    {
        public static void Default()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            string ageInput = Console.ReadLine();

            int age = Convert.ToInt32(ageInput);

            Console.WriteLine($"Hello {name}, you are {ageInput} years old.");
        }
    }
}
