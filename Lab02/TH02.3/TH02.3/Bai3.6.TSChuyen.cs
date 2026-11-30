using System;

namespace TH02
{
    internal class ThiSinhChuyen : ThiSinh
    {
        private double tiengAnh;

        //constructor
        public ThiSinhChuyen() : base()
        {
            tiengAnh = 0;
        }

        public ThiSinhChuyen(
            string sbd,
            string hoTen,
            double bai1,
            double bai2,
            double bai3,
            double tiengAnh)
            : base(
                sbd,
                hoTen,
                bai1,
                bai2,
                bai3)
        {
            this.tiengAnh = tiengAnh;
        }
        //property
        public double TiengAnh
        {
            get { return tiengAnh; }
            set { tiengAnh = value; }
        }


        public override double TinhTongDiem()
        {
            // Tổng 3 bài lập trình
            double tong =
                Bai1 + Bai2 + Bai3;

            // Tính điểm thưởng tiếng Anh
            if (TiengAnh >= 7 &&
                TiengAnh <= 8)
            {
                tong += 1;
            }
            else if (TiengAnh >= 9 &&
                     TiengAnh <= 10)
            {
                tong += 2;
            }
            return tong;
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Tieng Anh: {TiengAnh}");
            Console.WriteLine( $"Tong diem: {TinhTongDiem()}");
        }
    }
}