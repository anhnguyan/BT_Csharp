using System;
using System.Collections.Generic;

namespace Lab02
{
    internal class Bai15
    {
        public int[] A { get; set; }
        public void NhapMang()
        {
            Console.WriteLine("Bai 15:");
            Console.WriteLine("Nhap so phan tu n: ");
            int n = int.Parse(Console.ReadLine());
            A = new int[n];
            for(int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                //Nhap gia tri cho phan tu
                A[i] = int.Parse(Console.ReadLine());
            }
        }
        public void XuatMang()
        {
            Console.WriteLine("Mang vua nhap: ");
            for(int i = 0; i < A.Length; i++)
            {
                Console.WriteLine(A[i] + " ");
            }
            Console.WriteLine();  
        }
        public int TimMax()
        {
            int max = A[0];
            for (int i = 1; i < A.Length; i++)
            {
                if (A[i] > max)
                {
                    max = A[i];
                }
            }
            return max;
        }
        public int TimMin()
        {
            int min = A[0];
            for(int i = 1; i <A.Length; i++)
            {
                if (A[i] < min)
                {
                    min = A[i];
                }
            }
            return min;
        }
        public bool LaSoNguyenTo(int n)
        {
            if(n < 2)
            {
                return false;
            }
            for(int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % 1 == 0)
                {
                    return false;
                }
            }
            return true;
        }
        public int[] TimSoNguyenTo()
        {
            //list dung de luu cac so nguyen to
            List<int> ketQua = new List<int>();

            // Duyet qua mang ban dau
            foreach (int x in A)
            {
                if (LaSoNguyenTo(x))
                {
                    // Them x vao danh sach
                    ketQua.Add(x);
                }
            }
            //Chuyen List<int> thanh int[]
            return ketQua.ToArray();
            Console.ReadLine();
        }
        public void ThucHien()
        {
            NhapMang();
            XuatMang();
            Console.WriteLine($"Phan tu lon nhat: {TimMax()}");
            Console.WriteLine($"Phan tu nho nhat: {TimMin()}");
            int[] soNguyenTo = TimSoNguyenTo();
            Console.WriteLine("Cac so nguyen to: ");
            for (int i = 0; i < soNguyenTo.Length; i++)
            {
                Console.WriteLine(soNguyenTo[i] + " ");
            }
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}
