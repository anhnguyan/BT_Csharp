//Khai báo thư viện
using System;

//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    //Đơn thể chứa các phương thức
    class Program
    {
        static void Main(string[]args)
        {
            Bai1.nhapHoTen();

            Bai2.XuatNhapChuoi();

            Bai3 bai3 = new Bai3();
            bai3.NhapSoNguyen();
            bai3.TinhLuyThua();
            bai3.XuatKetQua();

            Bai4 bai4 = new Bai4();
            bai4.KiemTraNhapSoNguyen();

            //Tao doi tuong Bai5
            Bai5 bai5 = new Bai5();
            //Chay chuong trinh menu
            bai5.ChayChuongTrinh();

            //Tao doi tuong Bai6
            Bai6 bai6 = new Bai6();
            //Goi phuong thuc thuc hien
            bai6.ThucHien();

            //Tao doi tuong Bai7
            Bai7 bai7 = new Bai7();
            bai7.ThucHien();

            Bai8 bai8 = new Bai8();
            bai8.ThucHien();

            Bai9 bai9 = new Bai9();
            bai9.ThucHien();

            Bai10 bai10 = new Bai10();
            bai10.ThucHien();

            Bai11 bai11 = new Bai11();
            bai11.ThucHien();

            Bai12 bai12 = new Bai12();
            bai12.ThucHien();

            //Bai 13
            SinhVien sv = new SinhVien();
            sv.Nhap();
            sv.Xuat();

            //Bai 14
            NhanVien nv = new NhanVien();
            nv.Nhap();
            nv.Xuat();

            Bai15 bai15 = new Bai15();
            bai15.ThucHien();

            Bai16 bai16 = new Bai16();
            bai16.ThucHien();

            Bai17 bai17 = new Bai17();
            bai17.ThucHien();
        }

    }
}