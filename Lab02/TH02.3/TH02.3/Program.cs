using System;

namespace TH02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //Bai 3.1:
            SinhVien.ThucHien();

            //Bai 3.2
            SoSanhSinhVien app32 = new SoSanhSinhVien();
            app32.ThucHien();

            //Bai 3.3
            SapXepDelegate app33 = new SapXepDelegate();
            app33.ThucHien();

            //Bai 3.4
            PTBac2Console app34 = new PTBac2Console();
            app34.ThucHien();

            //Bai 3.5
            Bai35 app35 =new Bai35();
            app35.ThucHien();

            //Bai 3.6
            Bai36 app36 = new Bai36();
            app36.ThucHien();

            Console.ReadKey();
        }
    }
}