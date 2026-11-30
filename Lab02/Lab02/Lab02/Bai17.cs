using System;
using System.Collections.Generic;

namespace Lab02
{
    internal class Bai17
    {
        // Property luu so dong cua mang
        public int N { get; set; }

        // Property luu so cot cua mang
        public int M { get; set; }

        // Property luu mang 2 chieu
        public int[,] A { get; set; }

        // Phuong thuc nhap n va m
        public void NhapKichThuoc()
        {
            Console.WriteLine("Bai 17:");
            Console.Write("Nhap n (so dong): ");
            N = int.Parse(Console.ReadLine());

            Console.Write("Nhap m (so cot): ");
            M = int.Parse(Console.ReadLine());
        }
        public void SinhNgauNhien()
        {
            A = new int[N, M];
            Random random = new Random();

            // Duyet tung dong
            for (int i = 0; i < N; i++)
            {
                // Duyet tung cot
                for (int j = 0; j < M; j++)
                {
                    // Sinh so ngau nhien tu 10 den 100
                    //Next(10,101), SNN = 10, SLN = 100
                    A[i, j] = random.Next(10, 101);
                }
            }
        }
        public void XuatMang()
        {
            Console.WriteLine("\nMang A:");
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    Console.Write(A[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        public int[] TimSoChan()
        {
            // List dung de luu cac so chan
            List<int> soChan = new List<int>();

            // Duyet toan bo mang
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    // Neu chia het cho 2 thi la so chan
                    if (A[i, j] % 2 == 0)
                    {
                        // Them so chan vao List
                        soChan.Add(A[i, j]);
                    }
                }
            }
            return soChan.ToArray();
        }

        // Phuong thuc tim cac so le
        public int[] TimSoLe()
        {
            // List dung de luu cac so le
            List<int> soLe = new List<int>();

            // Duyet toan bo mang
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    // Neu chia cho 2 du khac 0 thi la so le
                    if (A[i, j] % 2 != 0)
                    {
                        // Them so le vao List
                        soLe.Add(A[i, j]);
                    }
                }
            }

            //Chuyen List<int> thanh int[]
            return soLe.ToArray();
        }

        // Phuong thuc xuat mang mot chieu
        public void XuatMangMotChieu(int[] mang)
        {
            // Duyet tung phan tu
            for (int i = 0; i < mang.Length; i++)
            {
                Console.Write(mang[i] + " ");
            }

            Console.WriteLine();
        }
        public void ThucHien()
        {
            // Buoc 1: Nhap kich thuoc n, m
            NhapKichThuoc();
            //Buoc2: Sinh mang ngau nhien
            SinhNgauNhien();
            // Buoc 3: Xuat mang
            XuatMang();
            // Buoc 4: Tim cac so chan
            int[] soChan = TimSoChan();
            Console.Write("\nMang cac so chan: ");
            XuatMangMotChieu(soChan);

            // Buoc 5: Tim cac so le
            int[] soLe = TimSoLe();

            Console.Write("Mang cac so le: ");
            XuatMangMotChieu(soLe);
        }
    }
}
