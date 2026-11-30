using System;

namespace TH02
{
    internal class Bai36
    {
        public void ThucHien()
        {
            Console.WriteLine("Bai 3.6");
            // Mảng có kiểu ThiSinh nhưng có thể chứa nhiều loại thí sinh

            ThiSinh[] ds =
            {
                // Thí sinh Chuyên
                new ThiSinhChuyen(
                    "C01",
                    "Nguyen A",
                    8,
                    7,
                    9,
                    8
                ),
                new ThiSinhChuyen(
                    "C02",
                    "Tran B",
                    9,
                    8,
                    7,
                    10
                ),

                new ThiSinhSieuCup(
                    "SC01",
                    "Le C",
                    8,
                    9,
                    7,
                    9
                ),
                new ThiSinhSieuCup(
                    "SC02",
                    "Pham D",
                    10,
                    8,
                    9,
                    7
                )
            };

            foreach (ThiSinh ts in ds)
            {
                Console.WriteLine();
                ts.Xuat();
                Console.WriteLine( );
            }
            Console.ReadLine();
        }
    }
}