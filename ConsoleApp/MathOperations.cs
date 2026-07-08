using System;

namespace ConsoleApp
{
    public class MathOperations
    {
        public static double CircleArea(double radius)
        {
            double area = Math.PI * Math.Pow(radius, 2);
            return Math.Round(area, 2);
        }

        public static void Default()
        {
            Console.WriteLine("Enter the radius of the circle:");
            string r = Console.ReadLine();
            double radius = Convert.ToDouble(r);
            Console.WriteLine($"Circle radius {radius} has an area {CircleArea(radius)}");
            Console.WriteLine($"Sqrt of 16 = {Math.Sqrt(16)}");
        }
    }
}
