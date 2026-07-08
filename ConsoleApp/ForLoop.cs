using System;

namespace ConsoleApp
{
    public class ForLoop
    {
        public static void Default()
        {
            int value = 5;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{value} x {i} = {value * i}");
            }
        }
    }
}
