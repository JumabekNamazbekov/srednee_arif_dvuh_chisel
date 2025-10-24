using System;
namespace vtor_arif
{
           class Program
        {
            static void Main(string[] args)
            {
              
                double perviy, vtoroy,tretiy;

                Console.WriteLine("Введите первое число:");
                perviy = double.Parse(Console.ReadLine());

                Console.WriteLine("Введите второе число:");
                vtoroy = double.Parse(Console.ReadLine());

            Console.WriteLine("Введите третее число:");
            tretiy = double.Parse(Console.ReadLine());


           double sunRes = (perviy + vtoroy + tretiy);
            Console.WriteLine("Сумма всех чисел " + sunRes);

            double mulRes = (perviy * vtoroy * tretiy);

            Console.WriteLine("Произведение всех чисел " + mulRes);


        }
    }

    }

    
