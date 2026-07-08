using System;

namespace ConsoleApp
{
    public class Output
    {
        public static void Default()
        {
            Console.Write("in same line -- ");
            Console.Write("Hello there");
            Console.WriteLine(); // \n

            var name = "Alex";
            var age = 29;
            Console.WriteLine($"Interpolated: Name = {name}, Age = {age}");

            string multi = "Line1\nLine2\nLine3";
            Console.WriteLine("Using \\n:\n" + multi);

            Console.WriteLine("Using 3 WriteLine:");
            Console.WriteLine("Line1");
            Console.WriteLine("Line2");
            Console.WriteLine("Line3");
        }
    }
}
