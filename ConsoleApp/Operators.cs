using System;

namespace ConsoleApp
{
    public class Operators
    {
        public static bool IsPositiveAndEven(int number)
        {
            return number > 0 && number % 2 == 0;
        }

        public static void Default()
        {
            int[] test = { -4, -1, 0, 3, 4, 10 };
            foreach (var n in test)
            {
                Console.WriteLine($"{n}: Positive and even? {IsPositiveAndEven(n)}");
            }

            test[1] = ++test[1];
            Console.WriteLine($"{test[1]}: Incremented value at index 1");

            test[2] = --test[2];
            Console.WriteLine($"{test[2]}: Decremented value at index 2");

            test[3] = test[3] / 3;
            Console.WriteLine($"{test[3]}: Divided value at index 3 by 3");

            test[4] = test[4] * 2;
            Console.WriteLine($"{test[4]}: Multiplied value at index 4 by 2");

        }
    }
}
