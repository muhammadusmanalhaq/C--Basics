using System;

namespace ConsoleApp
{
    public class LibraryBook
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public LibraryBook()
        {
        }

        public LibraryBook(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }

    public class Constructors
    {
        public static void Default()
        {
            LibraryBook b1 = new LibraryBook();

            Console.Write("Enter book title: ");
            b1.Title = Console.ReadLine();

            Console.Write("Enter author name: ");
            b1.Author = Console.ReadLine();

            Console.WriteLine($"{b1.Title} by {b1.Author}");

            LibraryBook b2 = new LibraryBook("The Hobbit", "J.R.R. Tolkien");
            Console.WriteLine($"{b2.Title} by {b2.Author}");
        }
    }
}