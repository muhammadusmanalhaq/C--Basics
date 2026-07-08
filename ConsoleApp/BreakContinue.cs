using System;

namespace ConsoleApp
{
    public class BreakContinue
    {
        public static void Default()
        {
            int[] values = { 3, -1, 5, 7, -2, 9 };
            Console.WriteLine("Positive values:");
            foreach (var v in values)
            {
                if (v < 0) 
                    continue;
                Console.WriteLine(v);
            }
            foreach (var v in values)
            {
                if (v == 7)
                {
                    Console.WriteLine("Found 7, stopping search.");
                    break;
                }
            }
        }
    }
}
