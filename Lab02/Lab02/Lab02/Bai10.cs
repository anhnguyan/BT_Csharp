using System;

namespace Lab02
{
    internal class Bai10
    {
        //Tra ve true neu doi xung, false neu ko doi xung
        //left bat dau tu dau chuoi, right bat dau tu cuoi chuoi
        public bool LaChuoiDoiXung(string chuoi)
        {
            int left = 0;
            int right = chuoi.Length - 1;
            while( left < right)
            {
                //neu hai ky u khac nhau => chuoi ko doi xung
                if(chuoi[left] != chuoi[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 10:");
            Console.WriteLine("Nhap chuoi: ");
            string chuoi = Console.ReadLine();
            Bai10 bai10 = new Bai10();
            bool ketQua = bai10.LaChuoiDoiXung(chuoi);
            if (ketQua)
            {
                Console.WriteLine("Chuoi doi xung");
            }
            else
            {
                Console.WriteLine("Chuoi khong doi xung");
            }
            Console.ReadLine();
        }
    }
}
