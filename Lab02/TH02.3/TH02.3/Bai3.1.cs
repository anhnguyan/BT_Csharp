using System;

namespace TH02
{
    // Lớp SinhVien dùng để lưu thông tin sinh viên
    // IComparable<SinhVien> cho phép các đối tượng SinhVien có thể so sánh với nhau
    //
    // Nhờ đó có thể sử dụng:
    //
    // Array.Sort()

    internal class SinhVien : IComparable<SinhVien>
    {
        // Field
        private string maSV;
        private string hoTen;
        private double diem;

        public SinhVien()
        {
            maSV = "";
            hoTen = "";
            diem = 0;
        }

        //constructor có tham số
        public SinhVien(
            string maSV,
            string hoTen,
            double diem)
        {
            this.maSV = maSV;
            this.hoTen = hoTen;
            this.diem = diem;
        }

        //propẻty
        public string MaSV
        {
            get { return maSV; }
            set { maSV = value; }
        }
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        public double Diem
        {
            get { return diem; }
            set { diem = value; }
        }
        //Compareto
        // Phương thức này dùng để so sánh 2 SinhVien
        // this  → sinh viên hiện tại
        // other → sinh viên được đem ra so sánh
        // Kết quả:
        // < 0  → this đứng trước other
        // = 0  → bằng nhau
        // > 0  → this đứng sau other

        public int CompareTo(SinhVien other)
        {
            return this.Diem.CompareTo(other.Diem);
        }

        public void Nhap()
        {
            Console.Write("Nhap ma sinh vien: ");
            MaSV = Console.ReadLine();
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap diem: ");
            Diem = double.Parse(Console.ReadLine());
        }

        public void Xuat()
        {
            Console.WriteLine(
                $"Ma SV: {MaSV} - Ho ten: {HoTen} - Diem: {Diem}"
            );
        }
        //ToString
        public override string ToString()
        {
            return $"{MaSV} - {HoTen} - {Diem}";
        }

        public static void ThucHien()
        {
            Console.WriteLine(
                "BAI 3.1"
            );

            SinhVien[] ds =
            {
                new SinhVien(
                    "SV01",
                    "Nguyen A",
                    8
                ),

                new SinhVien(
                    "SV02",
                    "Tran B",
                    6
                ),

                new SinhVien(
                    "SV03",
                    "Le C",
                    9
                )
            };

            Console.WriteLine("\nDanh sach ban dau:" );

            foreach (SinhVien sv in ds)
            {
                sv.Xuat();
            }
            Array.Sort(ds);
            Console.WriteLine(
                "\nDanh sach sau khi sap xep:"
            );

            foreach (SinhVien sv in ds)
            {
                sv.Xuat();
            }
            Console.ReadLine();
        }
    }
}