using System;

namespace ConsoleApp
{
    public class Variables
    {
        public static void Default()
        {
            string productName = "Wireless Mouse";
            double price = 29.99;
            int stockCount = 42;

            Console.WriteLine($"Product: {productName}, Price: {price}, Stock: {stockCount}");
        }
    }
}
