using System;
namespace Lab02
{
    internal class Bai9
    {
        //Phuong thuc tim gia tri lon nhat, nho nhat
        //max, min su dung out
        //lay a lam max & lay a lam min
        //sau do kiem tra b, c co lon/ nho hon a khong
        //tu do => max,min
        public void TimMaxMin(
            double a,
            double b,
            double c,
            out double max,
            out double min)
        {
            max = a;
            min = a;
            if(b > max)
            {
                max = b;
            }
            if(c > max)
            {
                max = c;
            }

            if(b < min)
            {
                min = b;
            }
            if(c < min)
            {
                min = c;
            }
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 9:");
            Console.WriteLine("Nhap a: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap b: ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap c: ");
            double c = double.Parse(Console.ReadLine());
            double max;
            double min;
            Bai9 bai9 = new Bai9();
            bai9.TimMaxMin(
                a,
                b,
                c,
                out max,
                out min);
            Console.WriteLine($"Gia tri lon nhat: {max}");
            Console.WriteLine($"Gia tri nho nhat: {min}");
            Console.ReadLine();
        }
    }
}
