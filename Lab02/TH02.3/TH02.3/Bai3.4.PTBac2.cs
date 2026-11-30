using System;

namespace TH02
{
    // PTBac2Console kế thừa ConsoleMenu
    internal class PTBac2Console : ConsoleMenu
    {
        public PTBac2Console()
        {
            // Đăng ký phương thức XuLyChucNang
            // vào Event Choose
            Choose += XuLyChucNang;
        }

        //Xu ly chuc nang
        private void XuLyChucNang(int chon)
        {
            switch (chon)
            {
                case 1:
                    GiaiPhuongTrinh();
                    break;

                case 2:
                    GioiThieu();
                    break;

                default:
                    Console.WriteLine(
                        "Chuc nang khong hop le!"
                    );
                    break;
            }
        }

        private void GiaiPhuongTrinh()
        {
            Console.WriteLine();
            Console.WriteLine( "Giai phuong trinh bac 2");
            Console.Write("Nhap a: ");
            double a = double.Parse(Console.ReadLine() );

            Console.Write("Nhap b: ");
            double b = double.Parse( Console.ReadLine() );

            Console.Write("Nhap c: ");
            double c = double.Parse(Console.ReadLine());

            // Trường hợp a = 0
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        Console.WriteLine("Phuong trinh co vo so nghiem.");
                    }
                    else
                    {
                        Console.WriteLine( "Phuong trinh vo nghiem.");
                    }
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine( $"Phuong trinh co nghiem x = {x}");
                }

                return;
            }

            // Tính delta
            double delta = b * b - 4 * a * c;
            // Delta < 0
            if (delta < 0)
            {
                Console.WriteLine("Phuong trinh vo nghiem.");
            }

            // Delta = 0
            else if (delta == 0)
            {
                double x =-b / (2 * a);

                Console.WriteLine( $"Phuong trinh co nghiem kep x = {x}");
            }

            // Delta > 0
            else
            {
                double x1 =(-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine($"x1 = {x1}");
                Console.WriteLine($"x2 = {x2}");
            }
        }

        private void GioiThieu()
        {
            Console.WriteLine();

            Console.WriteLine("Day la chuong trinh giai phuong trinh bac 2." );
            Console.WriteLine("Chuong trinh su dung ke thua va Event.");
        }

        public void ThucHien()
        {
            Console.WriteLine(" Bai 3.4");
            // Chạy menu
            Run();
            Console.ReadLine();
        }
    }
}