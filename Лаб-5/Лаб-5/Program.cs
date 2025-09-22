using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаб_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c, d, s;

            s = 0;

            Console.WriteLine("введите первый промежуток");

            Console.WriteLine("введите от");

            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("введите до");

            b = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("введите второй промежуток");

            Console.WriteLine("введите От");

            c = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("введите До");

            d = Convert.ToInt32(Console.ReadLine());


            if (a <= b & b >= c & c <= d & c >= a & d <= b)
            {

                for (int i = c; i < d; i++)
                {
                    if (i % 2 != 0)
                    {
                        s += i;
                    }
                }
                Console.WriteLine(s);
            }
            else
            {
                Console.WriteLine("Не соответсвует условию");
            }
        }
    }
}
