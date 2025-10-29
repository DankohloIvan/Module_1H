using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_1H
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1

            //
            //while (true)
            //{
            //    int number;
            //    Console.Write("Enter an integer at range (1; 100): ");
            //    number = int.Parse(Console.ReadLine());
            //    if (1 <= number && number <= 100)
            //    {
            //        if (number % 3 == 0 && number % 5 == 0)
            //        {
            //            Console.WriteLine("FizzBuzz");
            //        }
            //        else if (number % 3 == 0)
            //        {
            //            Console.WriteLine("Fizz");
            //        }
            //        else if (number % 5 == 0)
            //        {
            //            Console.WriteLine("Buzz");
            //        }
            //        else
            //        {
            //            Console.WriteLine(number);
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("The number is out of range. Setting number to 0.");
            //        number = 0;
            //    }
            //
            //}

            // 2

            //
            //int value;
            //Console.Write("Enter value: ");
            //value = int.Parse(Console.ReadLine());
            //int percent;
            //Console.Write("Enter percent: ");
            //percent = int.Parse(Console.ReadLine());

            //double result = value * percent / 100.0;
            //Console.WriteLine($"{percent} percent of {value} is {result}");
            //

            // 8

            int number;
            Console.Write("Enter number: ");
            number = int.Parse(Console.ReadLine());
            string digits = number.ToString();
            int sum = 0;

            for (int i = 0; i < digits.Length; i++)
            {
                int digit = int.Parse(digits[i].ToString());
                int power = i + 1;
                int digitPower = (int)Math.Pow(digit, digits.Length);
                sum += digitPower;
            }
            if (sum == number)
            {
                Console.WriteLine($"{number} is an Armstrong number.");
            }
            else
            {
                Console.WriteLine($"{number} is not an Armstrong number.");
            }
        }
    }
}
