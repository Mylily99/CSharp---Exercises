using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Session04
{

    internal class Ex_5_bài
    {
        public static void Run()
        {
                // BÀI 1: MÁY TÍNH 
                Console.WriteLine("\n--- Bai 1: Calculator ---");
                Console.Write("Nhap so thu nhat: ");
                float a = float.Parse(Console.ReadLine());
                Console.Write("Nhap so thu hai: ");
                float b = float.Parse(Console.ReadLine());
                Console.Write("Nhap phep tinh (+, -, *, /): ");
                char n = char.Parse(Console.ReadLine());
                float res1 = 0;
                if (n == '+') res1 = a + b;
                else if (n == '-') res1 = a - b;
                else if (n == '*') res1 = a * b;
                else if (n == '/') res1 = a / b;
                Console.WriteLine($"Ket qua: {res1}");

                // BÀI 2: TINH HAM SO 
                Console.WriteLine("\n--- Bai 2: Ham so x = y^2 + 2y + 1 ---");
                for (int y = -5; y <= 5; y++)
                {
                    int x = y * y + 2 * y + 1;
                    Console.WriteLine($"y = {y}, x = {x}");
                }

                // BÀI 3: TINH VAN TOC
                Console.WriteLine("\n--- Bai 3: Tinh van toc ---");
                Console.Write("Nhap quang duong (km): ");
                float dist = float.Parse(Console.ReadLine());
                Console.Write("Nhap gio: ");
                float h = float.Parse(Console.ReadLine());
                Console.Write("Nhap phut: ");
                float m = float.Parse(Console.ReadLine());
                Console.Write("Nhap giay: ");
                float s = float.Parse(Console.ReadLine());
                float totalH = h + m / 60 + s / 3600;
                Console.WriteLine($"Toc do: {dist / totalH} km/h");

                // BÀI 4: HINH CAU
                Console.WriteLine("\n--- Bai 4: Dien tich & The tich hinh cau ---");
                Console.Write("Nhap ban kinh r: ");
                float r = float.Parse(Console.ReadLine());
                Console.WriteLine($"Dien tich: {4 * Math.PI * r * r}");
                Console.WriteLine($"The tich: {4.0 / 3 * Math.PI * r * r * r}");

                // BÀI 5: KIEM TRA KY TU
                Console.WriteLine("\n--- Bai 5: Kiem tra ky tu ---");
                Console.Write("Nhap mot ky tu: ");
                char c = char.Parse(Console.ReadLine());
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u' ||
                    c == 'A' || c == 'E' || c == 'I' || c == 'O' || c == 'U')
                    Console.WriteLine($"{c} la nguyen am");
                else if (char.IsDigit(c))
                    Console.WriteLine($"{c} la chu so");
                else
                    Console.WriteLine($"{c} la ky tu khac");

            
             
        }
    }
}
namespace ConsoleApp1.Session04
{
  
    internal class Ex01
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap mot so");
            int a = int.Parse(Console.ReadLine());
            if (a % 2 == 0)
                Console.WriteLine($"{a} la so chan");
            else
                Console.WriteLine($"{a} la so le");


        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex02
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap so dau tien");
            float a = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu hai");
            float b = float.Parse(Console.ReadLine());
            Console.Write("Nhap so thu ba");
            float c = float.Parse(Console.ReadLine());

            if (a >= b && a >= c)
                Console.WriteLine($"{a} la so lon nhat");
            else if (b >= a && b >= c)
                Console.WriteLine($"{b} la so lon nhat");
            else
                Console.WriteLine($"{c} la so lon nhat");

        }

    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex03
    {
        public static void Run()

        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap x:");
            float x = float.Parse(Console.ReadLine());
            Console.Write("Nhap y:");
            float y = float.Parse(Console.ReadLine());

            if (x > 0 && y > 0)
                Console.WriteLine("Goc phan tu thu nhat");
            else if (x > 0 && y < 0)
                Console.WriteLine("Goc phan tu thu tu");
            else if (x < 0 && y > 0)
                Console.WriteLine("Goc phan tu thu hai");
            else if (x < 0 && y < 0)
                Console.WriteLine("Goc phan tu thu ba");
            else if (x == 0 && y == 0)
                Console.WriteLine("Goc toa do");
            else if (x == 0)
                Console.WriteLine("Tren truc y");
            else
                Console.WriteLine("Tren truc x");


        }

    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex01_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhap canh a cua tam giac: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhap canh b cua tam giac: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Nhap canh c cua tam giac: ");
            int c = int.Parse(Console.ReadLine());
            if (a == b && b == c)
                Console.WriteLine("Tam giác là tam giác đều!");
            else if (a == b || b == c || c == a)
                Console.WriteLine("Tam giác là tam giác cân!");
            else
                Console.WriteLine("Tam giác là tam giác thường!");
        }

    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex02_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            float sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Nhập số {i}:");
                float num = float.Parse(Console.ReadLine());
                sum += num;
            }
            float average = sum / 10;
            Console.WriteLine($"Tổng: {sum}");
            Console.WriteLine($"Trung bình: {average}");
        }

    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex03_slide2
    {
        public static void Run()
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập Bảng cửu chương cần tìm:");
            int n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{n} x {i}={n * i}");
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex04_slide2
    {
        // in tam giác với 1 số 
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập một số bất kỳ:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(n + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex05_slide2
    {
        // in tam giác với chữ số tăng dần đến số đó
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập một số bất kỳ:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex05_v2_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập một số bất kỳ:");
            int n = int.Parse(Console.ReadLine());

            int num = 1;
            // biến num tăng dần từ 1
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(num + " ");
                    num++;
                    //in num rồi tăng lên 1
                }
                Console.WriteLine();
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex05_v3_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            // còn bài tam giác cân 
            Console.Write("Nhập một số bất kỳ: ");
            int n = int.Parse(Console.ReadLine());
            int num = 1;

            for (int i = 1; i <= n; i++)
            {
                // In khoảng trắng ở đầu hàng (giảm dần từ n-1 về 0)
                for (int s = i; s < n; s++)
                {
                    Console.Write(" "); // Chỉ cần 1 khoảng trắng duy nhất
                }

                // In số và thêm khoảng trắng phía sau số
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(num + "  "); // Có 2 khoảng trắng sau biến num
                    num++;
                }

                Console.WriteLine(); // Xuống dòng
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex06_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            // bài 6

            Console.Write("Nhập số: ");
            int n = int.Parse(Console.ReadLine());
            double sum = 0;
            string series = " ";
            for (int i = 1; i <= n; i++)
            {
                sum += 1.0 / i;
                if (i == 1)
                    series += "1";
                else
                    series += $"1/{i}";
            }
            Console.WriteLine($"Series:{series}");
            Console.WriteLine($"Sum:{sum}");



        }
    }
    internal class Ex07_slide2
    {
        public static void Run()
         
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập số cần kiểm tra: ");
            int a = int.Parse(Console.ReadLine());
            int tong_uoc = 1;
            for (int i = 2; i <= a / 2; i++)
            {
                if (a % i == 0)
                    tong_uoc += i;
            }
            if (tong_uoc == a)
                Console.WriteLine($"{a} là số hoàn hảo");
            else
                Console.WriteLine($"{a} không phải là số hoàn hảo");
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex07_v2_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            int n = 5000; //tìm các số hoàn hảo từ 1 đến n
            for (int so = 6; so <= n; so++)
            {
                int tong_uoc = 0;
                for (int i = 1; i <= so / 2; i++)
                {
                    if (so % i == 0)
                    {
                        // Console.Write($"{i} + ");
                        tong_uoc += i;
                    }
                }
                bool isPerfect = tong_uoc == so;
                if (isPerfect)
                    Console.WriteLine($"{so} là số hoàn hảo!");
                //Console.WriteLine($"={tong_uoc}. Hoan hao = {isPerfect};\
            }
        }
    }
}
namespace ConsoleApp1.Session04
{
    internal class Ex08_slide2
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập số cần kiểm tra: ");
            int a = int.Parse(Console.ReadLine());
            if (a < 2)
                Console.WriteLine($"{a} không phải là số nguyên tố");
            else
            {
                bool isPrime = true; //giả sử số đó là snt
                for (int i = 2; i <= Math.Sqrt(a); i++)
                {
                    if (a % i == 0)
                    {
                        isPrime = false; // nếu có ước số nào chia het thi so do ko phai la sont
                        break;  // không cần ktr nếu thấy ước số chia hết
                    }
                }
                if (isPrime) //in ket qua
                    Console.WriteLine($"{a} là số nguyên tố");
                else
                    Console.WriteLine($"{a} không là số nguyên tố");
            }
        }
    }
}















