using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _09_ss3_015
    {
        public static void Run()
        {
            Console.Write("Enter a string:");
            string str = Console.ReadLine();

            Console.Write("Enter index to remove:");
            int index = int.Parse(Console.ReadLine());
            string result = str.Remove(index, 1);
            Console.WriteLine(result);


        }
    }
}
