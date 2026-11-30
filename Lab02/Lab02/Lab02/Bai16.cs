using System;

namespace Lab02
{
    internal class Bai16
    {
        // Property luu mang ten
        public string[] HoTen { get; set; }

        // Phuong thuc nhap danh sach ho ten
        public void NhapDanhSach()
        {
            Console.WriteLine("Bai 16:");
            Console.Write("Nhap so luong nguoi: ");
            int n = int.Parse(Console.ReadLine());

            // Tao mang n phan tu
            HoTen = new string[n];

            // Nhap tung ho ten
            for (int i = 0; i < HoTen.Length; i++)
            {
                Console.Write($"Nhap ho ten nguoi thu {i + 1}: ");
                HoTen[i] = Console.ReadLine();
            }
        }
        public void SapXep()
        {
            // Array.Sort() sap xep mang theo thu tu tang dan
            Array.Sort(HoTen);
        }
        // Phhuong thuc xuat danh sach
        public void XuatDanhSach()
        {
            Console.WriteLine("Danh sach ten theo thu tu tang dan");
            for (int i = 0; i < HoTen.Length; i++)
            {
                Console.WriteLine(HoTen[i]);
            }
        }
        public void ThucHien()
        {
            NhapDanhSach();
            SapXep();
            XuatDanhSach();
            Console.ReadLine();
        }
    }
}
