using System;

namespace ConsoleApp
{
    public class PersonData
    {
        public string Name { get; set; }

        public PersonData(string name)
        {
            Name = name;
        }

        public virtual string Introduce()
        {
            return $"Hi, I am {Name}.";
        }
    }

    public class Student : PersonData
    {
        public string University { get; set; }

        public Student(string name, string university) : base(name)
        {
            University = university;
        }

        public override string Introduce()
        {
            return $"Hi, I am {Name} and I study at {University}.";
        }
    }

    public class Inheritance
    {
        public static void Default()
        {
            PersonData p = new PersonData("Umar");
            Console.WriteLine(p.Introduce());

            Student s = new Student("Usman", "FAST-NUCES");
            Console.WriteLine(s.Introduce());

        }
    }
}