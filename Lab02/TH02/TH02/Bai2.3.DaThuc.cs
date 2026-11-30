using System;

namespace TH02
{
    internal class DaThuc
    {
        //Field
        private DonThuc[] ds;
        //constructor mac dinh
        public DaThuc()
        {
            ds = new DonThuc[0];
        }
        //constructor co tham so
        public DaThuc(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("Bac da thuc khong hop le!");
            }
            ds = new DonThuc[n + 1];
            //Khoi tao tung don thuc
            for (int i = 0; i < ds.Length; i++)
            {
                ds[i] = new DonThuc(0, i);
            }
        }
        //copy constructor
        public DaThuc(DaThuc p)
        {
            //Tao mang moi co cung so luong don thuc
            ds = new DonThuc[p.ds.Length];
            //Sao chep tung don thuc
            for (int i = 0; i < p.ds.Length; i++)
            {
                ds[i] = new DonThuc(
                    p.ds[i].A,
                    p.ds[i].N
                );
            }
        }
        //property
        public int Count
        {
            get
            {
                return ds.Length;
            }
        }
        //indexer
        public DonThuc this[int i]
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
            Console.WriteLine("Bai 2.3. Da Thuc");
            Console.Write("Nhap bac cua da thuc n: ");
            int n = int.Parse(Console.ReadLine());
            // Da thuc bac n co n + 1 don thuc
            ds = new DonThuc[n + 1];
            // Nhap he so cua tung đon thuc
            for (int i = 0; i < ds.Length; i++)
            {
                Console.Write($"Nhap he so a{i}: ");
                double a = double.Parse(Console.ReadLine());
                // Đon thuc thu i: ai * x^i
                ds[i] = new DonThuc(a, i);
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\nDa thuc:");

            for (int i = 0; i < ds.Length; i++)
            {
                // Đon thuc dau tien
                if (i == 0)
                {
                    Console.Write(ds[i].A);
                }
                else
                {
                    // Neu he so duong
                    if (ds[i].A >= 0)
                    {
                        Console.Write(" + ");
                    }
                    else
                    {
                        Console.Write(" - ");
                    }
                    // In gia tri tuyet doi cua he so
                    Console.Write(Math.Abs(ds[i].A));
                }
                // x^0 = 1 nen khong can in x
                if (i == 0)
                {
                    continue;
                }
                // x^1 chi can viet x
                if (i == 1)
                {
                    Console.Write("x");
                }
                else
                {
                    Console.Write($"x^{i}");
                }
            }
            Console.WriteLine();
        }
        //Tinh gia tri da thuc
        public double TinhGiaTri(double x)
        {
            double ketQua = 0;
            // Duyet qua tung don thuc
            for (int i = 0; i < ds.Length; i++)
            {
                //Tinh gia tri
                ketQua += ds[i].TinhGiaTri(x);
            }
            return ketQua;
        }
        public void ThucHien()
        {
            Nhap();
            Xuat();
            Console.WriteLine("\nKIEM TRA INDEXER");
            if (Count > 0)
            {
                Console.WriteLine($"Don thuc thu 0: {this[0]}");
            }
            //Tinh da thuc
            Console.Write("\nNhap gia tri x: ");
            double x = double.Parse(Console.ReadLine());
            double ketQua = TinhGiaTri(x);
            Console.WriteLine($"P({x}) = {ketQua}");
            Console.ReadLine();
        }
    }
}