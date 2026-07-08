using System;

namespace ConsoleApp
{
    public class DataTypes
    {
        public static void Default()
        {
            int studentId = 0585;
            double gpa = 3.75;
            char grade = 'A';
            bool isEnrolled = true;
            string fullName = "Jordan Smith";

            Console.WriteLine($"ID: {studentId}, Name: {fullName}, GPA: {gpa}, Grade: {grade}, Enrolled: {isEnrolled}");
        }
    }
}
