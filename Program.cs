using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("куз7рг");
            //Console.WriteLine("я устал");

            //string name = "арберт мухамедов";
            //Console.WriteLine(name);

            //int number = 32;
            //Console.WriteLine(number);

            //float floatNumber = 2.5f;
            //Console.WriteLine(floatNumber);

            //char sum = '*';
            //Console.WriteLine(sum);

            //string surname;
            //surname = "нагибатор2000";

            int attempts = 100;

            while (attempts > 0)
            {
                Console.WriteLine("Выберите действие (+, -, *, /, # - Выход): ");

                string op = Console.ReadLine();

                if (op == "#")
                {
                    break;
                }

                if (op != "+" && op != "-" && op != "*"  && op != "/")
                {
                    break;
                }

                Console.WriteLine("Введите первое число: ");
                float number1 = float.Parse(Console.ReadLine());

                Console.WriteLine("Введите второе число: ");
                float number2 = float.Parse(Console.ReadLine());

                if (op == "+")
                {
                    Console.WriteLine("сложение");
                    Console.WriteLine(number1 + number2);
                }

                if (op == "-")
                {
                    Console.WriteLine("вычитание");
                    Console.WriteLine(number1 - number2);
                }

                if (op == "*")
                {
                    Console.WriteLine("умножение");
                    Console.WriteLine(number1 * number2);
                }

                if (op == "/")
                {
                    Console.WriteLine("деление");
                    if (number2 == 0)
                    {
                        Console.WriteLine("НА 0 ДЕЛИТЬ НЕЛЬЗЯ");
                    }
                    else
                    {
                        Console.WriteLine(number1 / number2);
                    }

                }
                attempts = attempts - 1;
            }
        }
    }
}
