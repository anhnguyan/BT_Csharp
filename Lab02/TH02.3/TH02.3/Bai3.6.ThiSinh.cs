using System;

namespace TH02
{
    // abstract: lớp cha dùng để làm cơ sở cho các lớp thí sinh chuyên và siêu cúp
    internal abstract class ThiSinh
    {
        private string sbd;
        private string hoTen;
        private double bai1;
        private double bai2;
        private double bai3;

        //constructor mac dinh
        public ThiSinh()
        {
            sbd = "";
            hoTen = "";

            bai1 = 0;
            bai2 = 0;
            bai3 = 0;
        }


        public ThiSinh(
            string sbd,
            string hoTen,
            double bai1,
            double bai2,
            double bai3)
        {
            this.sbd = sbd;
            this.hoTen = hoTen;
            this.bai1 = bai1;
            this.bai2 = bai2;
            this.bai3 = bai3;
        }
        //property
        public string SBD
        {
            get { return sbd; }
            set { sbd = value; }
        }

        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }
        public double Bai1
        {
            get { return bai1; }
            set { bai1 = value; }
        }
        public double Bai2
        {
            get { return bai2; }
            set { bai2 = value; }
        }
        public double Bai3
        {
            get { return bai3; }
            set { bai3 = value; }
        }

        // Lớp con sẽ tự định nghĩa cách tính tổng điểm
        public abstract double TinhTongDiem();

        public virtual void Xuat()
        {
            Console.WriteLine($"SBD: {SBD} - Ho ten: {HoTen}");
            Console.WriteLine($"Bai 1: {Bai1}");
            Console.WriteLine($"Bai 2: {Bai2}");
            Console.WriteLine($"Bai 3: {Bai3}");
        }
    }
}