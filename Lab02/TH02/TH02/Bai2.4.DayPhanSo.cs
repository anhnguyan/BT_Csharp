using System;

namespace TH02
{
    // Lop DayPhanSo dung de luu mot day gom n phan so
    internal class DayPhanSo
    {
        // field
        private PhanSo[] ds;
        //constructor mac dinh
        public DayPhanSo()
        {
            ds = new PhanSo[0];
        }
        //constructor co tham so
        public DayPhanSo(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("So luong phan so khong hop le!");
            }
            ds = new PhanSo[n];
            // Khoi tao tung phan so
            for (int i = 0; i < ds.Length; i++)
            {
                ds[i] = new PhanSo();
            }
        }
        // copy constructor
        public DayPhanSo(DayPhanSo d)
        {
            ds = new PhanSo[d.ds.Length];
            for (int i = 0; i < ds.Length; i++)
            {
                // Tạo phân số mới từ phân số cũ
                ds[i] = new PhanSo(d.ds[i]);
            }
        }
        //prooerty count
        public int Count
        {
            get
            {
                return ds.Length;
            }
        }
        //indexer
        public PhanSo this[int i]
        {
            get
            {
                return ds[i];
            }
            set
            {
                ds[i] = value;
            }
        }

        public void Nhap()
        {
            Console.Write("Nhap so luong phan so n: ");
            int n = int.Parse(Console.ReadLine());

            // Tạo mảng có n phần tử
            ds = new PhanSo[n];

            // Nhập từng phân số
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"\nNhap phan so thu {i + 1}:");
                ds[i] = new PhanSo();
                ds[i].Nhap();
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\nDay phan so:");
            for (int i = 0; i < ds.Length; i++)
            {
                Console.Write(ds[i]);

                if (i < ds.Length - 1)
                {
                    Console.Write(" ; ");
                }
            }
            Console.WriteLine();
        }
        // tinh tong phan so
        public PhanSo TinhTong()
        {
            // Khởi tạo tổng = 0
            PhanSo tong = new PhanSo(0, 1);
            // Cộng lần lượt từng phân số
            for (int i = 0; i < ds.Length; i++)
            {
                tong = tong + ds[i];
            }
            return tong;
        }
        public void ThucHien()
        {
            Nhap();
            Xuat();
            // Tính tổng
            PhanSo tong = TinhTong();
            Console.WriteLine($"Tong cac phan so = {tong}");
            Console.ReadLine();
        }
    }
}