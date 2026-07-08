using System;

namespace ConsoleApp
{
    public class Switch
    {
        public static string DayType(int dayNumber)
        {
            switch (dayNumber)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                    return "Weekday";
                case 6:
                case 7:
                    return "Weekend";
                default:
                    return "Invalid";
            }
        }

        public static void Default()
        {
            Console.Write("Enter first day number: ");
            string input1 = Console.ReadLine();
            int day1 = Convert.ToInt32(input1);

            Console.Write("Enter second day number: "); 
            string input2 = Console.ReadLine();
            int day2 = Convert.ToInt32(input2);

            Console.WriteLine($"Day {day1} => {DayType(day1)}");
            Console.WriteLine($"Day {day2} => {DayType(day2)}");
        }
    }
}
