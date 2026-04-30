using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _05_SS3_09
    {
        public static void Run()
        {
            Console.Write("Nhap so thu nhat:");
            float a = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu hai:");
            float b = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu ba:");
            float c = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu tu:");
            float d = float.Parse(Console.ReadLine());
            float average = (a + b + c + d) / 4;
            Console.WriteLine($"The average of {a} , {b}, {c}, {d} is: {average}");


        }
        }
}
