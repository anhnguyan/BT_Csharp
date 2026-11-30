//Khai báo thư viện
using System;
using System.Runtime.CompilerServices;
//Khai báo không giam tên chứa bài làm
namespace Lab02
{
    //Bai4 ke thua tu Bai3
    internal class Bai4 : Bai3
    {
        //Phương thức kiểm tra và nhập số nguyên
        public void KiemTraNhapSoNguyen()
        {
            Console.WriteLine("Bai 4:");
            int temp;
            Console.WriteLine("Nhap so nguyen x: ");
            while(!int.TryParse(Console.ReadLine(), out temp))
            {
                Console.WriteLine("Loi! Vui long nhap mot so nguyen.");
                Console.WriteLine("Nhap lai x: ");
            }
            X = temp;
            Console.WriteLine("Nhap so nguyen y: ");
            while(!int.TryParse(Console.ReadLine(), out temp ))
            {
                Console.WriteLine("Loi! Vui long nhap mot so nguyen.");
                Console.WriteLine("Nhap lai y:");

            }
            Y = temp;
            Console.ReadLine();
        }
    }
}
