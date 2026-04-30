using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _16_SS3_27
    {
        public static void Run()
        {
            Console.Write("Input a number:");
            int n = int.Parse(Console.ReadLine());

            int sum = 0;
            int temp = Math.Abs(n);

            while (temp > 0)
            {
                sum += temp % 10;
                sum /= 10;
                Console.WriteLine($"Tong cac chu so:");
            }
        }
    }
}