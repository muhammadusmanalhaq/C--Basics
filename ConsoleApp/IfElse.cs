using System;

namespace ConsoleApp
{
    public class IfElse
    {
        public static string Grade(int score)
        {
            if (score >= 90) return "A";
            else if (score >= 80) return "B";
            else if (score >= 70) return "C";
            else if (score >= 60) return "D";
            else return "F";
        }

        public static void Default()
        {
            Console.Write("Enter your score: ");
            string input = Console.ReadLine();
            int score = Convert.ToInt32(input);
            Console.WriteLine($"Score {score} => Grade {Grade(score)}");
        }
    }
}
