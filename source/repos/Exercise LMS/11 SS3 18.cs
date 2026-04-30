using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _11_SS3_18
    {
        public static void Run()
        {
            // kiem tra cap so am duong
            // dung he so bool cho ra ket qua T or F
            Console.Write("Enter first integer:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter second integer:");
            int b = int.Parse(Console.ReadLine());
            bool result = (a < 0 && b > 0 || a > 0 && b < 0);
            Console.WriteLine(result);
        }
    }
}