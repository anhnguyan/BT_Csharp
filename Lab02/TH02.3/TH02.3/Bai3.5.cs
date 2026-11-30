using System;

namespace TH02
{
    internal class Bai35
    {
        public void ThucHien()
        {
            Console.WriteLine(
                "Bai 3.5"
            );

            NhanVien[] ds =
            {
                new NhanVienKinhDoanh(
                    "KD01",
                    "Nguyen A",
                    10000000,
                    5
                ),
                new NhanVienKinhDoanh(
                    "KD02",
                    "Tran B",
                    12000000,
                    8
                ),
                new NhanVienSanXuat(
                    "SX01",
                    "Le C",
                    2500
                ),
                new NhanVienSanXuat(
                    "SX02",
                    "Pham D",
                    4000
                )
            };

            foreach (NhanVien nv in ds)
            {
                Console.WriteLine();
                nv.Xuat();
            }
            Console.ReadLine();
        }
    }
}