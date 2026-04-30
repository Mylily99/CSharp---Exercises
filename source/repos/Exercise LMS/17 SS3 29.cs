using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_LMS
{
    internal class _17_SS3_29
    {
        public static void Run()
        {
            Console.Write("Enter  the file path:");
            string path = Console.Readline();

            if (File.Exists(path))
            {
                FileInfo FileInfo = new FileInfo(path);
                Console.WriteLine($"Size of file:{FileInfo.Length}bytes");
            }
            else
            {
                Console.WriteLine("File not found:");
        }
}
    }