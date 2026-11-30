using System;

namespace TH02
{
    // Lớp NhanVien
    internal class NhanVienDelegate
    {
        //Field
        private string maNV;
        private string hoTen;
        private double luong;

        //constructor
        public NhanVienDelegate()
        {
            maNV = "";
            hoTen = "";
            luong = 0;
        }

        public NhanVienDelegate(
            string maNV,
            string hoTen,
            double luong)
        {
            this.maNV = maNV;
            this.hoTen = hoTen;
            this.luong = luong;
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

        public double Luong
        {
            get { return luong; }
            set { luong = value; }
        }

        public void Xuat()
        {
            Console.WriteLine(
                $"Ma NV: {MaNV} - Ho ten: {HoTen} - Luong: {Luong:N0}"
            );
        }
    }
}