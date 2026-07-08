using System;

namespace ConsoleApp
{
    public class Person
    {
        private string firstName;
        private string lastName;

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }

    public class ClassMembers
    {
        public static void Default()
        {
            Person p = new Person();

            Console.Write("Enter your first name: ");
            p.FirstName = Console.ReadLine();

            Console.Write("Enter your last name: ");
            p.LastName = Console.ReadLine();

            Console.WriteLine($"Object Created - Full Name: {p.GetFullName()}");
        }
    }
}