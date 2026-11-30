using System;

namespace TH02
{
    internal delegate int SoSanh<T>(
        T a,
        T b
    );

    internal class SapXepDelegate
    {
        public static void Sort<T>(
            T[] a,
            SoSanh<T> ss)
        {
            // Dùng Bubble Sort
            for (int i = 0;
                 i < a.Length - 1;
                 i++)
            {
                for (int j = 0;
                     j < a.Length - 1 - i;
                     j++)
                {
                    // Gọi delegate để so sánh
                    if (ss(a[j], a[j + 1]) > 0)
                    {
                        // Đổi chỗ hai phần tử
                        T temp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = temp;
                    }
                }
            }
        }
        //So sánh nhân viên
        public static int SoSanhNhanVien(
            NhanVienDelegate a,
            NhanVienDelegate b)
        {
            // Sắp xếp theo lương tăng dần
            return a.Luong.CompareTo(b.Luong);
        }

        public void ThucHien()
        {
            Console.WriteLine("Bai 3.3");

            // Tạo mảng nhân viên
            NhanVienDelegate[] ds =
            {
                new NhanVienDelegate(
                    "NV01",
                    "Nguyen Van A",
                    10000000
                ),
                new NhanVienDelegate(
                    "NV02",
                    "Tran Thi B",
                    8000000
                ),
                new NhanVienDelegate(
                    "NV03",
                    "Le Van C",
                    12000000
                ),
                new NhanVienDelegate(
                    "NV04",
                    "Pham Van D",
                    9000000
                )
            };

            Console.WriteLine("\nDanh sach ban dau:" );

            foreach (NhanVienDelegate nv in ds)
            {
                nv.Xuat();
            }
            // Tạo delegate
            SoSanh<NhanVienDelegate> ss = SoSanhNhanVien;
            // Gọi phương thức Sort
            SapXepDelegate.Sort(
                ds,
                ss
            );
            // Danh sách sau khi sắp xếp
            Console.WriteLine(
                "\nDanh sach sau khi sap xep:"
            );

            foreach (NhanVienDelegate nv in ds)
            {
                nv.Xuat();
            }
        }
    }
}