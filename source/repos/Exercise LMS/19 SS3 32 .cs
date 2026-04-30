using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _19_SS3
    {
        public static void Run()
        {
            int [] arr1 = { 1,3,-5,4};
            int[] arr2 = { 1, 4, -5, 2 };

            Console.WriteLine("Nhan 2 so tuong ung:");
            for (int i = 0; i < arr1.Length; i++) ;
            {
                int result = arr1[i] * arr2[i];
                Console.WriteLine(result + "");
            }


        }
    }
}
