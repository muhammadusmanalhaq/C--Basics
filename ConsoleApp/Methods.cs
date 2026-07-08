using System;

namespace ConsoleApp
{
    public class Methods
    {
        public static double CalculateTotal(double price, int quantity)
        {
            return price * quantity;
        }

        public static bool IsValidAge(int age)
        {
            return age >= 0 && age <= 120;
        }

        public static double ApplyDiscount(double total, double discountPercent)
        {
            return total - (total * discountPercent / 100.0);
        }
    }
}
