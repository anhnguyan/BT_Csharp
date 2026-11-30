//Bai 2
//Khai báo thư viện
using System;
using System.Text;

//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    //Đơn thể chứa các phương thức
    internal class Bai2
    {
        //Phương thức điểm vào chương trình
        public static void XuatNhapChuoi()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 2:");
            Console.WriteLine("Nhap ho ten cua ban: ");
            string hoTen = Console.ReadLine();
            Console.WriteLine("Chao ban " + hoTen);
            Console.ReadLine();
        }
    }
}
