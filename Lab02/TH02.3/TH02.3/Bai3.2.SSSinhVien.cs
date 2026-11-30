namespace TH02
{
    // Lớp SoSanhSinhVien dùng để so sánh 2 SinhVien
    internal class SoSanhSinhVien : ISoSanh<SinhVien>
    {
        public int SoSanh(
            SinhVien a,
            SinhVien b)
        {
            // So sánh theo điểm
            return a.Diem.CompareTo(b.Diem);
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 3.2");

            // Tạo mảng sinh viên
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
            Console.WriteLine("\nDanh sach ban dau:");

            foreach (SinhVien sv in ds)
            {
                sv.Xuat();
            }
            SoSanhSinhVien ss = new SoSanhSinhVien();
            SapXep.Sort(
                ds,
                ss
            );
            Console.WriteLine("\nDanh sach sau khi sap xep:" );
            foreach (SinhVien sv in ds)
            {
                sv.Xuat();
            }
            Console.ReadLine();
        }
    }
}