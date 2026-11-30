//Khai báo thư viện
using System;
using System.Text;

//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    //Đơn thể chứa các phương thức
    internal class Bai3
    {
        //get: lấy giá trị của x/y, set: gán giá trị cho x/y
        public int X { get; set; }
        public int Y { get; set; }
        public void NhapSoNguyen()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 3:");
            //Nhap x
            Console.WriteLine("Nhap so nguyen x:");
            X = int.Parse(Console.ReadLine());
            //Nhap y
            Console.WriteLine("Nhap so nguyen y:");
            Y = int.Parse(Console.ReadLine());
        }
        public int TinhLuyThua()
        {
            //Ép kết quả từ double về int
            return (int)Math.Pow(X, Y);
        }
        //Phương thức xuất hiện kết quả
        public void XuatKetQua()
        {
            Console.WriteLine($"Ket qua {X} mu {Y} la: {TinhLuyThua()}");
            Console.ReadLine();
        }
    }
}
