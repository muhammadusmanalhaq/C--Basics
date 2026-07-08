using System;

namespace ConsoleApp
{
    public class MethodOverloading
    {
        public static string Greet(string name)
        {
            return $"Hello, {name}!";
        }

        public static string Greet(string name, string title)
        {
            return $"Hello, {title} {name}!";
        }

        public static string Greet(int age)
        {
            return $"Hello, You are {age} years old.";
        }
    }
}
