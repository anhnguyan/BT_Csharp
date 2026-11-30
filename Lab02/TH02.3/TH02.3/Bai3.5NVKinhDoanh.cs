using System;

namespace TH02
{
    // Kế thừa từ lớp NhanVien
    internal class NhanVienKinhDoanh : NhanVien
    {
        //field
        private double luongCoBan;
        private int soHopDong;

        public NhanVienKinhDoanh()
            : base()
        {
            luongCoBan = 0;
            soHopDong = 0;
        }

        public NhanVienKinhDoanh(
            string maNV,
            string hoTen,
            double luongCoBan,
            int soHopDong)
            : base(maNV, hoTen)
        {
            this.luongCoBan = luongCoBan;
            this.soHopDong = soHopDong;
        }
        //property
        public double LuongCoBan
        {
            get { return luongCoBan; }
            set { luongCoBan = value; }
        }
        public int SoHopDong
        {
            get { return soHopDong; }
            set { soHopDong = value; }
        }
        // override:
        // Viết lại phương thức TinhLuong() của lớp cha

        public override double TinhLuong()
        {
            return LuongCoBan
                   + SoHopDong * 500000;
        }

        public override void Xuat()
        {
            base.Xuat();

            Console.WriteLine(
                $"Luong co ban: {LuongCoBan:N0}"
            );

            Console.WriteLine(
                $"So hop dong: {SoHopDong}"
            );

            Console.WriteLine(
                $"Luong: {TinhLuong():N0} VNĐ"
            );
        }
    }
}