using System;

namespace ConsoleApp
{
    public class Arrays
    {
        public static void Default()
        {
            double[] temps = { 72.5, 68.0, 75.2, 70.1, 69.8 };

            double max = temps[0];
            double min = temps[0];

            foreach (var t in temps)
            {
                if (t > max) 
                    max = t;
                if (t < min) 
                    min = t;
            }

            Console.WriteLine($"Max: {max}, Min: {min}");
        }
    }
}
