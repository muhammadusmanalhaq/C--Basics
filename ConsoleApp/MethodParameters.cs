using System;

namespace ConsoleApp
{
    public class MethodParameters
    {
        public static double ComputeTotalWithTax(double subtotal, double taxRate = 8.5)
        {
            return subtotal + (subtotal * taxRate / 100.0);
        }

        public static void Default()
        {
            Console.WriteLine($"Total with default tax: {ComputeTotalWithTax(100.0)}");
            Console.WriteLine($"Total with custom tax: {ComputeTotalWithTax(100.0, 10.0)}");
        }
    }
}
