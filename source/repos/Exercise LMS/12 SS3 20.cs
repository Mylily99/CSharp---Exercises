using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _12_SS3_20
    {
        public static void Run()
        {
            Console.Write("Enter your first number:");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter your second number:");
            int b = int.Parse(Console.ReadLine());
            // tạo hộp tên result, khai báo trước
            int result;
            if (a > b) ;
                result = Math.Abs(a - b) * 2;
            else
                result = Math.Abs(a - b);
            Console.WriteLine($"Result: {result}");
        }
    }
}