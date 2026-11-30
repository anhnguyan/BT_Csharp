using System;
using MyLib;

namespace Buoi01Prj
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            Console.Write("Nhap a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Nhap b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Nhap c: ");
            double c = double.Parse(Console.ReadLine());

            double x1 = 0;
            double x2 = 0;

            int sn = LibBaiTap.GiaiPTBac2(
                a,
                b,
                c,
                ref x1,
                ref x2
            );

            if (sn == -1)
            {
                Console.WriteLine(
                    "Phuong trinh vo so nghiem."
                );
            }
            else if (sn == 0)
            {
                Console.WriteLine(
                    "Phuong trinh vo nghiem."
                );
            }
            else if (sn == 1)
            {
                Console.WriteLine(
                    $"Phuong trinh co mot nghiem: x = {x1}"
                );
            }
            else
            {
                Console.WriteLine(
                    "Phuong trinh co hai nghiem:"
                );

                Console.WriteLine(
                    $"x1 = {x1}"
                );

                Console.WriteLine(
                    $"x2 = {x2}"
                );
            }
        }
    }
}