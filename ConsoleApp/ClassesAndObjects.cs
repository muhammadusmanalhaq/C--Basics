using System;

namespace ConsoleApp
{
    public class Book
    {
        public string Title;
        public string Author;

        public void PrintInfo()
        {
            Console.WriteLine($"{Title} by {Author}");
        }
    }

    public class ClassesAndObjects
    {
        public static void Default()
        {
            Console.WriteLine("Enter the title of the book:");
            string title = Console.ReadLine();

            Console.WriteLine("Enter the name of author:");
            string author = Console.ReadLine();

            var book = new Book { Title = title, Author = author };

            Console.WriteLine("Book information:");

            book.PrintInfo();
        }
    }
}
