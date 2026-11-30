using System;

namespace TH02
{
    internal class SinhVien
    {
        private string hoTen;
        private int namSinh;
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        public int NamSinh
        {
            get { return namSinh; }
            set { namSinh = value; }
        }

        public SinhVien()
        {
            hoTen = "";
            namSinh = 0;
        }
        public SinhVien(string hoTen, int namSinh)
        {
            this.hoTen = hoTen;
            this.namSinh = namSinh;
        }
        public void Nhap()
        {
            Console.WriteLine("Bai1.1:");
            Console.WriteLine("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.WriteLine("Nhap nam sinh: ");
            NamSinh = int.Parse(Console.ReadLine());
            Console.WriteLine();
        }
        public int TinhTuoi()
        {
            int namHienTai = DateTime.Now.Year;
            return namHienTai - NamSinh;
        }
        public void Xuat()
        {
            Nhap();
            Console.WriteLine("THONG TIN SINH VIEN");
            Console.WriteLine("Ho ten: " + HoTen);
            Console.WriteLine("Nam sinh: " + NamSinh);
            Console.WriteLine("Tuoi: " + TinhTuoi());
            Console.ReadLine();
        }
    }
}
