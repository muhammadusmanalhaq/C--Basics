using System;

namespace ConsoleApp
{
    public class Account
    {
        private int balance;

        public Account(int initial)
        {
            balance = initial;
        }

        public int GetBalance()
        {
            return balance;
        }
    }

    public class AccessModifiers
    {
        public static void Default()
        {
            var acc = new Account(100);
            Console.WriteLine($"Balance: {acc.GetBalance()}");
        }
    }
}
