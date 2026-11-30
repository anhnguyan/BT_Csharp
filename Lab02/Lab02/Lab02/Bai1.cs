//Bai 1
//Khai báo thư viện
using System;
using System.Text;

//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    class Bai1
    {
        public static void nhapHoTen()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 1:");
            Console.WriteLine("Nhap ho ten: ");
            string hoTen = Console.ReadLine();
            Console.WriteLine("Ho ten cua ban: " + hoTen);
            Console.ReadLine();
        }
    }
}
