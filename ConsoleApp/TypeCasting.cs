using System;

namespace ConsoleApp
{
    public class TypeCasting
    {
        public static void Default()
        {
            int whole = 10;
            double implicitDouble = whole; 

            double price = 19.95;
            int explicitInt = (int)price; // Explicit casting 

            Console.WriteLine($"implicitDouble={implicitDouble}, explicitInt={explicitInt}");

        }
    }
}
