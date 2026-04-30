using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _18_SS3_30
    {
        public static void Run()
        {
            Console.Write("Hexademical number:");
            string hex = Console.ReadLine();
            int demical_num = Convert.ToInt32(hex, 16);
            Console.WriteLine($"Convert to:");
            Console.WriteLine($"Demical number; {demical_num}");
        }
    }
}