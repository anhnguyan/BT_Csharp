using System;
using System.Text;

namespace Lab02
{
    internal class SinhVien
    {
        //Class SinhVien dung de luu thong tin mot sinh vien( mssv, ho ten, dia chi, nam thu)
        public string MaSinhVien { get; set; }
        public string HoTen { get; set; }
        public string DiaChi { get; set; }
        public int NamThu { get; set; }
        public SinhVien() 
        {
            //Gan gia tri ban dau cho cac property
            MaSinhVien = "";
            HoTen = "";
            DiaChi = "";
            NamThu = 1;
        }
        public void Nhap()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 13:");
            Console.WriteLine("Nhap ma sinh vien: ");
            MaSinhVien = Console.ReadLine();
            Console.WriteLine("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.WriteLine("Nhap dia chi: ");
            DiaChi = Console.ReadLine();
            Console.WriteLine("Nhap sinh vien nam thu: ");
            NamThu = int.Parse(Console.ReadLine());
        }
        public void Xuat()
        {
            Console.WriteLine("THONG TIN SINH VIEN:");
            Console.WriteLine($"Ma sinh vien: {MaSinhVien}");
            Console.WriteLine($"Ho ten: {HoTen}");
            Console.WriteLine($"Dia chi: {DiaChi}");
            Console.WriteLine($"Sinh vien nam thu: {NamThu}");
            Console.ReadLine();
        }
    }
}
