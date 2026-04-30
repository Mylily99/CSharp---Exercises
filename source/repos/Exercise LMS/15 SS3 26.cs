using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _15_SS3_25
    {
        //hàm nhận số n, true ( nguyên tố ) hoặc false ( không )
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i = 0) return false;
            return true;
        }
        public static void Run()
        {
            int count = 0;
            // đếm số ngto đã tìm
            long sum = 0;
            // tổng cộng dồn
            int num = 2;
            // số đang kiểm tra ( bat dau tu 2)

            while (count < 500) ;
            // chạy đến khi đếm đủ 500 snt
            {
                // bên trong while
                if (IsPrime(num))
                    // nếu num là snt
                {
                    sum += num;
                    // cộng vào tổng
                    count++;
                    // đếm thêm 1
                }

                num++;
                // ssang số tiếp theo
                }
            Console.WriteLine("Sum of the first 500 Prime numbers:");
            Console.WriteLine(sum);


            }
        }
}