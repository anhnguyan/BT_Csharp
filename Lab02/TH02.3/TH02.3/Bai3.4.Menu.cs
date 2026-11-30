using System;

namespace TH02
{
    // Delegate dùng để xử lý chức năng được chọn
    internal delegate void ChooseHandler(int chon);

    // Lớp ConsoleMenu là lớp cơ sở
    // Các lớp khác có thể kế thừa từ lớp này
    internal class ConsoleMenu
    {
        // Event Choose dùng để thông báo cho lớp con biết người dùng đã chọn chức năng nào
        public event ChooseHandler Choose;

        //Hien thi menu
        public virtual void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine(" MENU");
            Console.WriteLine("1. Chuc nang 1");
            Console.WriteLine("2. Chuc nang 2");
            Console.WriteLine("0. Thoat");
            Console.Write("Thuc hien: ");
        }

        public void Run()
        {
            int chon;

            do
            {
                // Hiển thị menu
                ShowMenu();
                // Nhập lựa chọn
                chon = int.Parse(Console.ReadLine());
                // Nếu chọn 0 thì thoát
                if (chon == 0)
                {
                    Console.WriteLine(
                        "Thoat chuong trinh."
                    );
                }
                else
                {
                    // Kích hoạt Event Choose
                    // Nếu có phương thức đăng ký
                    // vào event thì phương thức đó sẽ
                    // được gọi tại đây.
                    Choose?.Invoke(chon);
                }
            } while (chon != 0);
        }
    }
}