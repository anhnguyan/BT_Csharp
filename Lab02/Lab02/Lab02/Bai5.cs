//Khai báo thư viện
using System;
//Khai báo không gian tên chứa bài làm
namespace Lab02
{
    //Đơn thể chứa các phương thức của bài 5
    internal class Bai5
    {
        //get: lấy giá trị của x/y, set: gán giá trị cho x/y
        public double X { get; set; }
        public double Y { get; set; }
        //Phương thức nhập hai so thuc
        public void NhapSoThuc()
        {
            Console.WriteLine("Nhap x: ");
            X = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap y: ");
            Y = double.Parse(Console.ReadLine());
        }
        //Phương thức tính X mũ Y
        public void TinhLuyThua()
        {
            //Math.Pow(X, Y) dùng để tính X^Y
            double ketQua = Math.Pow(X, Y);
            //Xuất kết quả
            Console.WriteLine($"Ket qua {X} mu {Y} la: {ketQua}");
        }
        public void TinhCanBacHai()
        {
            //Kiểm tra X và Y có >= 0 hay không
            if (X < 0 || Y < 0)
            {
                Console.WriteLine("Khong the tinh can bac hai cua so am.");
                return;
            }
            //Math.Sqrt() dùng để tính căn bậc hai
            double canX = Math.Sqrt(X);
            double canY = Math.Sqrt(Y);

            //Xuat ket qua
            Console.WriteLine($"Can bac 2 cua {X} = {canX}");
            Console.WriteLine($"Can bac 2 cua {Y} = {canY}");
        }
        //Phuong thuc hien thi Menu
        public void HienThiMenu()
        {
            Console.WriteLine("MENU");
            Console.WriteLine("1. Nhap hai gia tri so thuc cho x, y");
            Console.WriteLine("2. Tinh x^y");
            Console.WriteLine("3. Tinh can bac 2 cua x va y");
            Console.WriteLine("4. Thoat");
        }
        //Phuong thuc chay chuong trinh 
        public void ChayChuongTrinh()
        {
            Console.WriteLine("Bai 5:");
            //Bien lua lua chon cua cua nguoi dung
            int chon;
            //do...while dder menu duoc hien thi nhieu lan
            do
            {
                //Hien thi menu
                HienThiMenu();
                //Nhap lua chon
                Console.Write("Chon chuc nang:");
                chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1:
                        //Goi phuong thuc nhap X, Y
                        NhapSoThuc();
                        break;
                    case 2:
                        //Tinh can ban hai
                        TinhLuyThua();
                        break;
                    case 3:
                        //Tinh can bac 2 cua X va Y
                        TinhCanBacHai();
                        break;
                    case 4:
                        //Thoat
                        Console.WriteLine("Thoat chuong trinh.");
                        break;
                    default:
                        //Neu nhap so khong nam trong 1-4
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            } while (chon != 4); //Lap lai cho den khi nguoi dung chon thoat
            Console.ReadLine();
        }
    }
}
