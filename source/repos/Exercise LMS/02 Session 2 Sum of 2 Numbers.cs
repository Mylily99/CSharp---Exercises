using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _02_Session_2_Sum_of_2_Numbers
    {
        public static void Run()
        {
            Console.Write("Nhap so thu nhat:");
            float a = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu hai:");
            float b = float.Parse(Console.ReadLine());
            float result = a + b;
            Console.WriteLine($"Tong hai so: {result}");
        }
    }
}