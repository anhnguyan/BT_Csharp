using System;

namespace NMLT.Buoi01
{
    class Bai6
    {
        public static void HamMu()
        {
            //Khai bao bien
            double a;
            int n;
            double ketQua;

            //Xuat ra man hinh
            Console.WriteLine("Nhap so thuc a: ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so mu n: ");
            n = int.Parse(Console.ReadLine());

            //Tinh a^n
            ketQua = Math.Pow(a, n);
            Console.WriteLine("Ket qua {0}^{1} = {2}", a, n, ketQua);

            //Dung chuong trinh
            Console.ReadLine();

        }
    }
}