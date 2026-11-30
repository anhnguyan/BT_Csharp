using System;

namespace TH02
{
    internal class ThiSinhSieuCup : ThiSinh
    {
        //field
        private double csdl;
        //constructor
        public ThiSinhSieuCup()
            : base()
        {
            csdl = 0;
        }

        public ThiSinhSieuCup(
            string sbd,
            string hoTen,
            double bai1,
            double bai2,
            double bai3,
            double csdl)
            : base(
                sbd,
                hoTen,
                bai1,
                bai2,
                bai3)
        {
            this.csdl = csdl;
        }

        //property
        public double CSDL
        {
            get { return csdl; }
            set { csdl = value; }
        }


        public override double TinhTongDiem()
        {
            return Bai1
                 + Bai2
                 + Bai3
                 + CSDL;
        }

        public override void Xuat()
        {
            base.Xuat();

            Console.WriteLine(
                $"Diem CSDL: {CSDL}"
            );

            Console.WriteLine(
                $"Tong diem: {TinhTongDiem()}"
            );
        }
    }
}