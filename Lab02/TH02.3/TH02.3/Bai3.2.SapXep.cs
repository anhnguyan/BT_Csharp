using System;

namespace TH02
{
    // Lớp SapXep chứa phương thức sắp xếp tổng quát
    internal class SapXep
    {
        // T là kiểu dữ liệu tổng quát
        // a là mảng cần sắp xếp
        // ss là đối tượng dùng để so sánh 2 phần tử
        public static void Sort<T>(
            T[] a,
            ISoSanh<T> ss)
        {
            // Dùng thuật toán Bubble Sort
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = 0; j < a.Length - 1 - i; j++)
                {
                    // Nếu a[j] > a[j + 1] thì đổi chỗ 2 phần tử
                    if (ss.SoSanh(a[j], a[j + 1]) > 0)
                    {
                        T temp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                    }
                }
            }
        }
    }
}