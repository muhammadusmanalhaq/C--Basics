using System;

namespace ConsoleApp
{
    public class WhileLoop
    {
        public static void Default()
        {
            int n = 5;
            while (n > 0)
            {
                Console.WriteLine($"Counting down: {n}");
                n--;
            }
            int count = 0;
            string input;
            Console.Write("Enter a positive integer: ");
            input = Console.ReadLine();
            count = Convert.ToInt32(input);
            do
            {
                Console.WriteLine($"Counting down: {count}");
                count--;
         
            }
            while (count > 0);
        }
    }
}
