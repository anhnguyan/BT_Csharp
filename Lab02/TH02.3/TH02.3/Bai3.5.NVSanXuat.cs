using System;

namespace TH02
{
    // Kế thừa từ NhanVien
    internal class NhanVienSanXuat : NhanVien
    {
        //field
        private int soSanPham;

        public NhanVienSanXuat()
            : base()
        {
            soSanPham = 0;
        }

        public NhanVienSanXuat(
            string maNV,
            string hoTen,
            int soSanPham)
            : base(maNV, hoTen)
        {
            this.soSanPham = soSanPham;
        }
        //property
        public int SoSanPham
        {
            get { return soSanPham; }
            set { soSanPham = value; }
        }

        //Tinh lương
        public override double TinhLuong()
        {
            // Lương ban đầu
            double luong = SoSanPham * 1000;
            // Nếu sản xuất trên 3000 sản phẩm được thưởng thêm 5%
            if (SoSanPham > 3000)
            {
                luong = luong * 1.05;
            }

            return luong;
        }
        public override void Xuat()
        {
            base.Xuat();

            Console.WriteLine(
                $"So san pham: {SoSanPham}"
            );

            Console.WriteLine(
                $"Luong: {TinhLuong():N0} VNĐ"
            );
        }
    }
}