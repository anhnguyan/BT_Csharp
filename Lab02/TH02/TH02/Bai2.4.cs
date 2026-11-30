using System;
using System.Net.Http.Headers;

namespace TH02
{
    // Lop MaTran dung de bieu dien mot mang 2 chieu
    internal class MaTran
    {
        // Feild
        private int[,] a;
        //Constructor mac dinh
        //Tao mot ma tran rong co kich thuoc 0 * 0
        public MaTran()
        {
            a = new int[0, 0];
        }
        //Constructor co tham so
        public MaTran(int n, int m)
        {
            if (n < 0 || m < 0)
            {
                throw new ArgumentException("Kich thuoc ma tran khong hop le!");
            }
            a = new int[n, m];
        }
        //copy constructor
        public MaTran(MaTran mt)
        {
            int n = mt.SoDong;
            int m = mt.SoCot;

            // Tạo ma trận mới cùng kích thước
            a = new int[n, m];
            //sao chep tung phan tu
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    a[i, j] = mt.a[i, j];
                }
            }
        }
        //property so dong
        public int SoDong
        {
            get
            {
                return a.GetLength(0);
            }
        }
        //property
        public int SoCot
        {
            get
            {
                return a.GetLength(1);
            }
        }
        //Indexer
        public int this[int i, int j]
        {
            get
            {
                return a[i, j];
            }
            set
            {
                a[i, j] = value;
            }
        }

        //Kiem tra so nguyen to
        //so nguyen to la so lon hon hoac bang 2, chi chia het cho 1 va chinh no
        private bool LaSoNguyenTo(int n)
        {
            if (n < 2)
            {
                return false;
            }
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                // Neu chia het cho i thi khong phai so nguyen to
                if (n % i == 0)
                {
                    return false;
                }
            }
            //Khong tim thay uoc nao => n la so nguyen to
            return true;
        }

        public void Nhap()
        {
            Console.Write("Nhap so dong n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhap so cot m: ");
            int m = int.Parse(Console.ReadLine());
            // Tao ma tran moi
            a = new int[n, m];
            // Nhap tung phan tu
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(
                        $"Nhap a[{i},{j}]: "
                    );

                    a[i, j] = int.Parse(
                        Console.ReadLine()
                    );
                }
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\nMa tran:");
            for (int i = 0; i < SoDong; i++)
            {
                for (int j = 0; j < SoCot; j++)
                {
                    Console.Write(a[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        public void TimSoNguyenTo()
        {
            Console.WriteLine("\nCac so nguyen to trong ma tran:");
            bool coSoNguyenTo = false;
            // Duyet tung dong
            for (int i = 0; i < SoDong; i++)
            {
                //Duyet tung cot
                for (int j = 0; j < SoCot; j++)
                {
                    //Kiem tra phan tu a[i, j]
                    if (LaSoNguyenTo(a[i, j]))
                    {
                        Console.Write(a[i, j] + " ");
                        coSoNguyenTo = true;
                    }
                }
            }
            //Neu khong co so nguyen to
            if (!coSoNguyenTo)
            {
                Console.WriteLine("Khong co so nguyen to!");
            }
            else
            {
                Console.WriteLine();
            }
        }
        public void ThucHien()
        {
            Nhap();
            Xuat();
            TimSoNguyenTo();
            //Indexer
            Console.WriteLine("\nKIEM TRA INDEXER");
            if (SoDong > 0 && SoCot > 0)
            {
                Console.WriteLine($"a[0,0] = {this[0, 0]}");
            }
            //Kiem tra copy construtor
            MaTran B = new MaTran(this);
            Console.WriteLine("\nMa tran sau khi Copy:");
            B.Xuat();
            Console.ReadLine();
        }
    }
}