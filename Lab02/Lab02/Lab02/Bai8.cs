// Khai bao thu vien
using System;
//Khai bao khong gian ten chua bai lam
namespace Lab02
{
    internal class Bai8
    {
        public void HoanVi(ref double a, ref double b)
        {
            double temp = a;
            a = b;
            b = temp;
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 8:");
            Console.WriteLine("Nhap a:");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap b:");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine($"Truoc khi hoan vi: a = {a}, b = {b}");
            Bai8 bai8 = new Bai8();
            bai8.HoanVi(ref a, ref b);
            Console.WriteLine($"Sau khi hoan vi: a = {a}, b = {b}");
            Console.ReadLine();
        }
    }
}
