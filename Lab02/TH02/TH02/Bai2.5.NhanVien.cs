using System;

namespace TH02
{
    // Lớp NhanVien dùng để lưu thông tin của một nhân viên
    internal class NhanVien
    {
        // field
        private string hoTen;
        private double mucLuong;
        private int soNgayVang;

        //Constructor mặc định
        public NhanVien()
        {
            hoTen = "";
            mucLuong = 0;
            soNgayVang = 0;
        }
        //constructor có tham số
        public NhanVien(
            string hoTen,
            double mucLuong,
            int soNgayVang)
        {
            this.hoTen = hoTen;
            this.mucLuong = mucLuong;
            this.soNgayVang = soNgayVang;
        }
        //copy constructor
        public NhanVien(NhanVien nv)
        {
            this.hoTen = nv.hoTen;
            this.mucLuong = nv.mucLuong;
            this.soNgayVang = nv.soNgayVang;
        }
        //property
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }

        public double MucLuong
        {
            get { return mucLuong; }
            set { mucLuong = value; }
        }

        public int SoNgayVang
        {
            get { return soNgayVang; }
            set { soNgayVang = value; }
        }

        public void Nhap()
        {
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap muc luong: ");
            MucLuong = double.Parse(Console.ReadLine());
            Console.Write("Nhap so ngay vang: ");
            SoNgayVang = int.Parse(Console.ReadLine());
        }

        public double TinhLuong()
        {
            // Mỗi ngày vắng bị trừ 100.000 VNĐ
            double tienPhat = SoNgayVang * 100000;
            // Lương thực nhận
            double luong = MucLuong - tienPhat;
            return luong;
        }

        public void Xuat()
        {
            Console.WriteLine($"Ho ten: {HoTen}");
            Console.WriteLine($"Muc luong: {MucLuong:N0} VNĐ");
            Console.WriteLine($"So ngay vang: {SoNgayVang}");
            Console.WriteLine($"Luong thuc nhan: {TinhLuong():N0} VNĐ");
        }

        public override string ToString()
        {
            return $"{HoTen} - {TinhLuong():N0} VNĐ";
        }
    }
}