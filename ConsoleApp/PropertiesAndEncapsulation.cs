using System;

namespace ConsoleApp
{
    public class PersonEncapsulated
    {
        private int age;

        public int Age
        {
            get => age;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Age cannot be negative.");
                }
                else
                {
                    age = value;
                }
            }
        }
    }

    public class PropertiesAndEncapsulation
    {
        public static void Default()
        {
            PersonEncapsulated p = new PersonEncapsulated();

            p.Age = 5;

            Console.WriteLine($"Age: {p.Age}");
        }
    }
}