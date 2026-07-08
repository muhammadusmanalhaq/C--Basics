using System;
using System.Xml.Linq;

namespace ConsoleApp
{
    public class Professor : PersonData
    {
        public string Subject { get; set; }

        public Professor(string name, string subject) : base(name)
        {
            Subject = subject;
        }

        public override string Introduce()
        {
            return $"Hello, I am Professor {Name} and I teach {Subject}.";
        }
    }

    public class Polymorphism
    {
        public static void Default()
        {
            PersonData[] people = {
                new PersonData("Umar"),
                new Student("Usman", "FAST-NUCES"),
                new Professor("Ahmed", "Computer Science")
            };

            foreach (var p in people)
            {
                Console.WriteLine(p.Introduce());
            }
        }
    }
}