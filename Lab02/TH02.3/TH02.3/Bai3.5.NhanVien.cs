using System;

namespace TH02
{
    // Lớp NhanVien chứa những thông tin chung của tất cả nhân viên
    internal abstract class NhanVien
    {
        private string maNV;
        private string hoTen;

        public NhanVien()
        {
            maNV = "";
            hoTen = "";
        }

        public NhanVien(
            string maNV,
            string hoTen)
        {
            this.maNV = maNV;
            this.hoTen = hoTen;
        }
        //property
        public string MaNV
        {
            get { return maNV; }
            set { maNV = value; }
        }
        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        //Phuong thức tính lương
        // abstract: Lớp cha chỉ quy định nhân viên phải có cách tính lương.
        // Lớp con sẽ tự định nghĩa cách tính.

        public abstract double TinhLuong();

        public virtual void Xuat()
        {
            Console.WriteLine(
                $"Ma NV: {MaNV} - Ho ten: {HoTen}"
            );
        }
    }
}