using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _07_SS3_12
      {  
        public static void Run()
        {
            Console.Write("Enter one number:");
            float n = float.Parse(Console.ReadLine());
            Console.WriteLine($"{n} {n} {n} {n}");
            Console.WriteLine($"{n}{n}{n}{n}");
            Console.WriteLine("{0} {0} {0} {0}",n);
            Console.WriteLine("{0}{0}{0}{0}",n);
        }
    }
}