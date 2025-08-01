using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter start value: ");
                if (!int.TryParse(Console.ReadLine(), out int start))
                {
                    Console.WriteLine("Invalid input for start.");
                    return;
                }

                Console.Write("Enter end value: ");
                if (!int.TryParse(Console.ReadLine(), out int end))
                {
                    Console.WriteLine("Invalid input for end.");
                    return;
                }

                if (start >= end)
                {
                    Console.WriteLine("Start must be less than end.");
                    return;
                }

                Console.WriteLine($"Prime numbers between {start} and {end}:");

                for (int num = start; num <= end; num++)
                {
                    if (IsPrime(num))
                    {
                        Console.Write(num + " ");
                    }
                }

                Console.WriteLine();
            }

            static bool IsPrime(int number)
            {
                if (number < 2) return false;

                for (int i = 2; i <= number / 2; i++)  
                {
                    if (number % i == 0)
                    {
                        return false;
                    }
                }
                return true;
            }
        

    }
}
