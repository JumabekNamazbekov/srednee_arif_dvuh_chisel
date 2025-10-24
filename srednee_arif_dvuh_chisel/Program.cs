using System;

namespace srednee
{
    class Program
    {
        static void Main(string[] args) {
            //{
            //    Console.WriteLine("Введите первое число:");
            //    double num1 = Convert.ToDouble(Console.ReadLine());
            //    Console.WriteLine("Введите второе число:");
            //    double num2 = Convert.ToDouble(Console.ReadLine());
            //    double average = (num1 + num2) / 2;
            //    Console.WriteLine($"Среднее арифметическое двух чисел: {average}");


            double per, vtor;

            Console.WriteLine("Введите первое число");
            per = double.Parse(Console.ReadLine());

            Console.WriteLine("Введите второе число");
            vtor = double.Parse(Console.ReadLine());

            double res = (per + vtor) / 2;
            Console.WriteLine("Среднее арифметическое двух чисел: " + res);
        }
    }
}

 
