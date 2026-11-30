using System;
using System.Text;

namespace Lab02
{
    //Class NhanVien luu thong tin nhan vien(ho ten, muc luong, so ngay vang)
    internal class NhanVien
    {
        public string HoTen { get; set; }
        public double MucLuong { get; set; }
        public int SoNgayVang { get; set; }
        public NhanVien()
        {
            //Gia tri mac dinh
            HoTen = "";
            MucLuong = 0;
            SoNgayVang = 0;
        }
        public void Nhap()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 14:");
            Console.WriteLine("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.WriteLine("Nhap muc luong: ");
            MucLuong = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so ngay vang: ");
            SoNgayVang = int.Parse(Console.ReadLine());
        }
        //Phuong thuc tinh luong, moi ngay nghi bi tru 100.000
        public double TinhLuong()
        {
            return MucLuong - SoNgayVang * 100000;
        }
        public void Xuat()
        {
            Console.WriteLine("THONG TIN NHAN VIEN");
            Console.WriteLine($"Ho ten: {HoTen}");
            Console.WriteLine($"Muc luong: {MucLuong}");
            Console.WriteLine($"So ngay vang: {SoNgayVang}");
            Console.WriteLine($"Luong thuc nhan: {TinhLuong()}");
            Console.ReadLine();

        }
    }
}
