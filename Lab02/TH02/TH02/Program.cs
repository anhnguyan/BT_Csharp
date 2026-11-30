using System;
using System.Text;

namespace TH02
{
    class Program
    {
        static void Main(string[] args)
        {
            //Bai1.1
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            SinhVien sv = new SinhVien();
            sv.Xuat();

            //Bai1.2
            Point point = new Point();
            point.ThucHien();

            //Bai1.3
            Person p = new Person();
            p.ThucHien();

            //Bai1.4
            PhanSo phanSo = new PhanSo();
            phanSo.ThucHien();

            //Bai2.1
            ArrayPoint arrayPoint = new ArrayPoint();
            arrayPoint.ThucHien();

            //Bai2.2
            PersonList personList = new PersonList();
            personList.ThucHien();

            //Bai2.3
            DaySo ds = new DaySo();
            ds.ThucHien();

            //Bai2.4
            MaTran mt = new MaTran();
            mt.ThucHien();

            //Bai2.3.DaThuc
            DaThuc daThuc = new DaThuc();
            daThuc.ThucHien();

            //Bai2.4.DayPhanSo
            DayPhanSo dps = new DayPhanSo();
            dps.ThucHien();

            //Bai2.5
            PhongBan pb = new PhongBan();
            pb.ThucHien();

            Console.ReadLine();
        }
    }
}