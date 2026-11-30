using System;

namespace TH02
{
    //lớp point dùng để biểu diễn một điểm trong mặt phẳng
    //mọt point có 2 toạ độ: x & y
    internal class Point
    {
        //Field dùng để lưu toạ độ của điểm
        //private: chỉ được truy cập trực tiếp bên trong class Point
        private double x;
        private double y;
        public double X
        {
            //Property X/Y dùng để đọc/thay đổi giá trị của x/y
            get { return x; }
            set { x = value; }
        }
        public double Y
        {
            get { return y; }
            set { y = value; }
        }
        //Constructor mặc định không có tham số
        //Khi tạo Point: Point A = new Point(); => x = 0 & y = 0
        public Point()
        {
            x = 0;
            y = 0;
        }
        //Constructor có tham số giúp tạo point với toạ độ được truyền vào ngay từ đầu
        //VD: Point A = new Point(2,3);
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public Point(Point p)
        {
            this.x = p.x;
            this.y = p.y;
        }
        public void Nhap()
        {
            Console.WriteLine("Nhap x: ");
            X = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhap y: ");
            Y = double.Parse(Console.ReadLine());
        }
        public void Xuat()
        {
            Console.WriteLine("x = " + X);
            Console.WriteLine("y = " + Y);
        }
        //override nghĩa là viết lại cách ToString() hoạt động cho class Point.
        public override string ToString()
        {
            return "(" + X + ", " + Y + ")";
        }
        //Cộng 2 Point 
        //vd: Point A = new Point(2, 3); Point B = new Point(4, 5);
        //Point C = A + B;
        public static Point operator +(Point A, Point B)
        {
            return new Point(A.X + B.X, A.Y + B.Y);
        }
        //Trừ 2 Point
        public static Point operator -(Point A, Point B)
        {
            return new Point(A.X - B.X, A.Y - B.Y);
        }
        //Lấy âm
        public static Point operator -(Point A)
        {
            return new Point(-A.X, -A.Y);
        }
        //KHOẢNG CÁCH GIỮA 2 ĐIỂM
        //Phương thức thành viên
        public double Distance(Point B)
        {
            //Khoảng cách X giữa A và B
            double dx = B.X - this.X;
            //Khoảng cách Y giữa A và B
            double dy = B.Y - this.Y;
            //Khoảng cách giữa 2 điểm
            return Math.Sqrt(dx * dx + dy * dy);
        }
        //Phương thức tĩnh
        public static double Distance(Point A, Point B)
        {
            double dx = B.X - A.X;
            double dy = B.Y - A.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
        //TRUNG ĐIỂM
        //Phương thức thành viên
        public Point MidPoint(Point B)
        {
            double x = (this.X + B.X) / 2;
            double y = (this.Y + B.Y) / 2;
            return new Point(x, y);
        }
        //Phương thức tĩnh
        public static Point MidPoint(Point A, Point B)
        {
            double x = (A.X + B.X) / 2;
            double y = (A.Y + B.Y) / 2;

            return new Point(x, y);
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 1.2:");
            Point A = new Point();
            Point B = new Point();
            Console.WriteLine("Nhap diem A: ");
            A.Nhap();
            Console.WriteLine("\nNhap diem B: ");
            B.Nhap();
            Console.WriteLine("\nDiem A: " + A);
            Console.WriteLine("Diem B: " + B);

            //Phep toan
            Point C = A + B;
            Console.WriteLine("\nA + B = " + C);

            Point D = A - B;
            Console.WriteLine("A - B = " + D);

            Point E = -A;
            Console.WriteLine("-A = " + E);

            //Khoang cach
            double d1 = A.Distance(B);
            Console.WriteLine($"\nKhoang cach AB (thanh vien): {d1}");
            double d2 = Point.Distance(A, B);
            Console.WriteLine($"Khoang cach AB (tinh): {d2}");

            //Trung diem
            Point I1 = A.MidPoint(B);
            Console.WriteLine($"Trung diem (thanh vien): {I1}");
            Point I2 = Point.MidPoint(A, B);
            Console.WriteLine($"Trung diem (tinh): {I2}");
            Console.ReadLine();
        }
    }

    
}
