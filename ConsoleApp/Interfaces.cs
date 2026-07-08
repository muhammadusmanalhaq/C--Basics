using System;

namespace ConsoleApp
{
    public interface IPrintable
    {
        void Print();
    }

    public class Invoice : IPrintable
    {
        public int Id { get; set; }
        public int Amount { get; set; }

        public void Print()
        {
            Console.WriteLine($"Invoice {Id}: {Amount:C}");
        }
    }

    public class Photograph : IPrintable
    {
        public string Resolution { get; set; }

        public void Print()
        {
            Console.WriteLine($"Printing photo at {Resolution}.");
        }
    }

    public class Interfaces
    {
        public static void Default()
        {
            IPrintable[] printQueue = {
                new Invoice { Id = 1, Amount = 250 },
                new Photograph { Resolution = "4K" },
                new Invoice { Id = 2, Amount = 500 }
            };

            foreach (var item in printQueue)
            {
                item.Print();
            }
        }
    }
}