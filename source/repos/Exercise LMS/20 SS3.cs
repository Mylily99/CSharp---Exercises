using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _20_SS3
    {
        public static void Run()
        {
            Console.WriteLine("Input a first number (<100):");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Input a second number (<200):");
            int num2 = int.Parse(Console.ReadLine());

            bool result = (num1 < 100 && num2 > 200);
            Console.WriteLine(result);
        }
    }
}