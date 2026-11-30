using System;

namespace TH02
{
    // Lop DaySo dung de luu mot day so n so nguyen
    internal class DaySo
    {
        //Field
        private int[] a;
        //Constructor 
        public DaySo()
        {
            a = new int[0];
        }
        //Constructor co tham so
        public DaySo(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException(
                    "So luong phan tu khong hop le!"
                );
            }
            a = new int[n];
        }
        //Copy constructor
        public DaySo(DaySo ds)
        {
            //Tao mang moi co cung kich thuoc
            a = new int[ds.a.Length];
            //So sanh tung phan tu
            for (int i = 0; i < ds.a.Length; i++)
            {
                a[i] = ds.a[i];
            }
        }
        //Property count
        //Tra ve so luong phan tu trong day
        public int Count
        {
            get
            {
                return a.Length;
            }
        }
        // Indexer
        public int this[int index]
        {
            get
            {
                return a[index];
            }
            set
            {
                a[index] = value;
            }
        }
        public void Nhap()
        {
            Console.WriteLine("Bai 2.3:");
            // Nhap so luong phan tu
            Console.Write("Nhap so luong phan tu n: ");
            int n = int.Parse(Console.ReadLine());
            // Tao lai mang co n phan tu
            a = new int[n];
            // Nhap tung phan tu
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write( $"Nhap a[{i}]: ");
                a[i] = int.Parse(Console.ReadLine());
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\nDay so:" );
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write(a[i] + " ");
            }
            Console.WriteLine();
        }
        //Tim so chan
        //So chan chia het cho 2: a[i] % 2 == 0
        public void TimSoChan()
        {
            Console.WriteLine(
                "\nCac so chan trong day:"
            );
            bool coSoChan = false;
            for (int i = 0; i < a.Length; i++)
            {
                // Kiem tra a[i] co phai la so chan khong
                if (a[i] % 2 == 0)
                {
                    Console.Write(a[i] + " " );
                    coSoChan = true;
                }
            }

            // Neu khong tim thay so chan
            if (!coSoChan)
            {
                Console.WriteLine("Khong co so chan");
            }
            else
            {
                Console.WriteLine();
            }
        }
        public void ThucHien()
        {
            Nhap();
            Xuat();
            TimSoChan();
            //Kiem tra inderxer
            Console.WriteLine("\nKIEM TRA INDERXER");
            if (Count > 0)
            {
                Console.WriteLine(
                    $"Phan tu dau tien a[0] = {this[0]}"
                );
            }
            //Kiem tra copy cóntructor
            DaySo dsCopy = new DaySo(this);
            Console.WriteLine( "\nDay sau khi Copy:");
            dsCopy.Xuat();
        }
    }
}