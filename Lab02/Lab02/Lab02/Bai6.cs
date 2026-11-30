//Khao bao thu vien
using System;
//Khai bao khong gian ten chua bai lam
namespace Lab02
{
    //Đơn thể chứa các phương thức của bài 6
    internal class Bai6
    {
        //a, b,c là các tham số đầu vào
        public int TimMax(int a, int b, int c)
        {
            //Ban dau cho max = a, sau do so sanh voi b va c de tim ai lon hon max => sln
            int max = a;
            if (b > max)
            {
                max = b;
            }
            if ( c > max)
            {
                max = c;
            }    
            //Tra ve gia tri lon nhat
            return max;
        }
        //Phuong thuc nhap va xu lly
        public void ThucHien()
        {
            Console.WriteLine("Bai 6:");
            //Nhap a
            Console.WriteLine("Nhap a: ");
            int a = int.Parse(Console.ReadLine());
            //Nhap b
            Console.WriteLine("Nhap b: ");
            int b = int.Parse(Console.ReadLine());
            //Nhap c
            Console.WriteLine("Nhap c: ");
            int c = int.Parse(Console.ReadLine());
            //Tao doi tuong Bai6
            Bai6 bai6 = new Bai6();
            //Tim gia tri lon nhat
            int max = bai6.TimMax(a, b, c);
            //Hien thi ket qua
            Console.WriteLine($"Gia tri lon nhat la: {max}");
            Console.ReadLine();
        }
    }
}
