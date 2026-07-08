using System;

namespace ConsoleApp
{
    public enum OrderStatus
    {
        Pending,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Enums
    {
        public static void Default()
        {
            Console.Write("Update order status (Pending, Shipped, Delivered, Cancelled): ");
            string input = Console.ReadLine();

            if (Enum.TryParse(input, true, out OrderStatus status))
            {
                switch (status)
                {
                    case OrderStatus.Pending:
                        Console.WriteLine("Order pending");
                        break;
                    case OrderStatus.Shipped:
                        Console.WriteLine("Order Shipped");
                        break;
                    case OrderStatus.Delivered:
                        Console.WriteLine("Order Delivered");
                        break;
                    case OrderStatus.Cancelled:
                        Console.WriteLine("Order Cancelled");
                        break;
                }
            }
            else
            {
                Console.WriteLine("wrong val entered");
            }
        }
    }
}