using System;
using System.Text;

namespace Lab02
{
    internal class Bai12
    {
        //Phuong thuc chuyen chuoi thanh cu thuong
        public string ChuyenChuThuong(string chuoi)
        {
            //ToLower() chuyen tat ca ky tu thanh chu thuong
            return chuoi.ToLower();
        }
        //Phuong thuc chuyen chuoi thanh chu hoa
        public string ChuyenChuHoa(string chuoi)
        {
            //ToUpper() chuyen tat ca ky tu thanh chu hoa
            return chuoi.ToUpper();
        }
        public int DemSoTu(string chuoi)
        {
            //Slipt() tach chuoi thanh nhieu phan, dua vao dau cach ' '
            //RemoveEmptyEntries giup bo qua nhung khoang trang thua
            string[] danhSachTu = chuoi.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //Length la so tu trong mang
            return danhSachTu.Length;
        }
        public void ThucHien()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Bai 12: Chuyển chuỗi sang ký tự thường, sang ký tự hoa, đếm số từ\r\ntrong chuỗi. ");
            Console.WriteLine("Nhap chuoi: ");
            string chuoi = Console.ReadLine();

            Bai12 bai12 = new Bai12();

            string chuThuong = bai12.ChuyenChuThuong(chuoi);
            string chuHoa = bai12.ChuyenChuHoa(chuoi);
            int soTu = bai12.DemSoTu(chuoi);
            Console.WriteLine($"Chuoi thuong: {chuThuong}");
            Console.WriteLine($"Chuoi hoa: {chuHoa}");
            Console.WriteLine($"So tu trong chuoi: {soTu}");
            Console.ReadLine();
        }
    }
}
