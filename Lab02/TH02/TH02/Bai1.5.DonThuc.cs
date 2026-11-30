using System;

namespace TH02
{
    internal class DonThuc
    {
        //Field
        //He so a
        private double a;
        //So mu n
        private int n;

        //property
        public double A
        {
            get { return a; }
            set { a = value; }
        }
        public int N
        {
            get { return n; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("So mu la so nguyen khong am");
                }
                n = value;
            }
            
        }
        //constructor mac dinh
        //Don thuc mac dinh P(x) = 0 * x^0
        public DonThuc()
        {
            a = 0;
            n = 0;
        }
        //construction co tham so

        public DonThuc(double a, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("So mu phai la so nguyen khong am!");
            }

            this.a = a;
            this.n = n;
        }
        //copy construction
        public DonThuc(DonThuc p)
        {
            this.a = p.a;
            this.n = p.n;
        }

        public void Nhap()
        {
            Console.Write("Nhap he so a: ");
            A = double.Parse(Console.ReadLine());

            do
            {
                Console.Write("Nhap so mu n: ");
                N = int.Parse(Console.ReadLine());

                if (N < 0)
                {
                    Console.WriteLine(
                        "Loi! So mu phai >= 0."
                    );
                }

            } while (N < 0);
        }
        //Tinh gia tri don thuc
        public double TinhGiaTri(double x)
        {
            return A * Math.Pow(x, N);
        }
        //Tinh dao ham
        public DonThuc DaoHam()
        {
            //Truong hop n = 0, P(x) = a, 
            if (N == 0)
            {
                return new DonThuc(0, 0);
            }
            //He so moi, a * n
            double heSoMoi = A * N;
            //So mu moi, 
            int soMuMoi = N - 1;
            return new DonThuc(
                heSoMoi,
                soMuMoi
            );
        }
        //Override ToString()

        public override string ToString()
        {
            // Neu a = 0, P(x) = 0
            if (A == 0)
            {
                return "0";
            }
            //Neu a = 0, P(x) = 0
            if (N == 0)
            {
                return A.ToString();
            }
            //Neu n = 1, P(x) = ax
            if (N == 1)
            {
                if (A == 1)
                {
                    return "x";
                }
                if (A == -1)
                {
                    return "-x";
                }
                return A + "x";
            }
            // Truong hop n >= 2
            if (A == 1)
            {
                return "x^" + N;
            }

            if (A == -1)
            {
                return "-x^" + N;
            }

            return A + "x^" + N;
        }

        public void ThucHien()
        {
            // Tao don thuc
            DonThuc P = new DonThuc();

            // Nhap don thuc
            Console.WriteLine("\nNhap don thuc:");
            P.Nhap();

            // Xuat don thuc
            Console.WriteLine("\nDon thuc P(x): " + P);

            //Tinh gia tri
            Console.Write("\nNhap gia tri x: ");
            double x = double.Parse(Console.ReadLine());
            double ketQua = P.TinhGiaTri(x);
            Console.WriteLine( $"P({x}) = {ketQua}");

            //Dao ham
            DonThuc Q = P.DaoHam();
            Console.WriteLine("\nDao ham P'(x) = " + Q);
            Console.ReadLine();
        }
    }
}
