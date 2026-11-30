//Khai báo thư viện
using System;
//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    //Đơn thể chứa các phương thức
    internal class Bai7
    {
        //bool la tra ve true va false
        public bool LaSoNguyenTo(int n)
        {
            if (n < 2)
            {
                return false;
            }
            //Kiem tra so tu 2 den can bac hai cua n
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                //Neu n chia het cho i => n ko phai so ngto
                if (n % i == 0)
                {
                    return false;
                }
            }
            //Neu khong tim duoc uoc nao => n la so nguyen to
            return true;
        }

        public void ThucHien()
        {
            Console.WriteLine("Bai 7:");
            Console.WriteLine("Nhap n: ");
            int n = int.Parse(Console.ReadLine());
            Bai7 bai7 = new Bai7();
            bool ketQua = bai7.LaSoNguyenTo(n);
            //Kiem tra ket qua
            if(ketQua)
            {
                Console.WriteLine($"{n} la so nguyen to");
            } else
            {
                Console.WriteLine($"{n} khong phai la so nguyen to");
            }
                Console.ReadLine();
        }
    }
}
