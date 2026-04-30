using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _10_SS3_16
    {
        public static void Run()
        {
            Console.Write("Enter a string:");
            string str = Console.ReadLine();
            // lay ky tu dau tien
            char first = str[0];
            // lay ky tu cuoi cung
            char last = str[str.Length - 1];
            // cai chinh giua la doan y nhu cu
            string result = last + str  .Substring(1, str.Length - 2) + first;
            Console.WriteLine(result);

    }
}
}