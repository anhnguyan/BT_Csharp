using System;

namespace TH02
{
    // Lớp PhongBan dùng để quản lý nhiều nhân viên
    internal class PhongBan
    {
        // Field
        // Mảng chứa các nhân viên
        private NhanVien[] ds;

        //
        public PhongBan()
        {
            ds = new NhanVien[0];
        }
        //
        public PhongBan(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException(
                    "So luong nhan vien khong hop le!"
                );
            }
            ds = new NhanVien[n];
            // Khởi tạo từng nhân viên
            for (int i = 0; i < ds.Length; i++)
            {
                ds[i] = new NhanVien();
            }
        }
        //copy constructor
        public PhongBan(PhongBan pb)
        {
            ds = new NhanVien[pb.ds.Length];

            for (int i = 0; i < ds.Length; i++)
            {
                ds[i] = new NhanVien(pb.ds[i]);
            }
        }
        //property
        public int Count
        {
            get
            {
                return ds.Length;
            }
        }
        public NhanVien this[int i]
        {
            get
            {
                return ds[i];
            }
            set
            {
                ds[i] = value;
            }
        }

        public void Nhap()
        {
            Console.Write("Nhap so luong nhan vien: " );
            int n = int.Parse(Console.ReadLine());
            // Tạo mảng n nhân viên
            ds = new NhanVien[n];
            // Nhập từng nhân viên
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine($"\nNhan vien {i + 1}");
                ds[i] = new NhanVien();
                ds[i].Nhap();
            }
        }
        //Xuất danh sáhc nhân viên
        public void Xuat()
        {
            Console.WriteLine(
                "\n DANH SACH NHAN VIEN");
            for (int i = 0; i < ds.Length; i++)
            {
                Console.WriteLine(
                    $"\nNhan vien {i + 1}:"
                );
                ds[i].Xuat();
            }
        }
        //Tính tổng luoeng phòng ban
        public double TongLuong()
        {
            double tong = 0;
            // Cộng lương của từng nhân viên
            for (int i = 0; i < ds.Length; i++)
            {
                tong += ds[i].TinhLuong();
            }
            return tong;
        }

        public void ThucHien()
        {
            Console.WriteLine(" TINH LUONG NHAN VIEN");
            Nhap();
            Xuat();
            double tong = TongLuong();
            Console.WriteLine( $"\nTong luong cua phong ban: {tong:N0} VNĐ");
        }
    }
}