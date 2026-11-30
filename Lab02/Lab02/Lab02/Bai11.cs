//Khai báo thư viện
using System;
using System.Reflection.Metadata.Ecma335;

namespace Lab02
{
    internal class Bai11
    {
        //
        public string DaoChuoi(string chuoi)
        {
            //Tao chuoi ket qua rong
            string ketQua = "";
            //Duyet tu ky tu cuoi ve ky tu dau
            for (int i = chuoi.Length - 1; i >= 0; i--)
            {
                //them tung ky tu vao chuoi ket qua
                ketQua += chuoi[i];
            }
            //tra ve ket qua da dao
            return ketQua;
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 11:");
            Console.WriteLine("Nhap chuoi: ");
            string chuoi = Console.ReadLine();
            Bai11 bai11 = new Bai11();
            string ketQua = bai11.DaoChuoi(chuoi);
            Console.WriteLine($"Chuoi sau khi dao:{ketQua}");
            Console.ReadLine();
        }
    }
}
