using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _04_SS3_07
    {
        public static void Run()
        {
            Console.Write("Nhap so thu nhat:");
            float a = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu hai:");
            float b = float.Parse(Console.ReadLine());
            Console.WriteLine($" {a} + {b} = {a + b}");
            Console.WriteLine($" {a} - {b} = {a - b}");
            Console.WriteLine($" {a} * {b} = {a * b}");
            Console.WriteLine($" {a} / {b} = {a / b}");
            Console.WriteLine($" {a} mod {b} = {a % b}");
        }
    }
}