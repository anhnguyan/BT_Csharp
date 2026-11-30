using System;

namespace TH02
{
    //Lop PhanSo bieu dien mot phan so
    //trong mot phan so co tu so va mau so
    internal class PhanSo
    {
        //field
        private int tu;
        private int mau;
        //property
        public int Tu
        {
            get { return tu; }
            set { tu = value; }
        }
        public int Mau
        {
            get { return mau; }
            set { mau = value; }
        }
        //constructor mac dinh
        //de la phan so thi mau phai >= 1
        public PhanSo()
        {
            tu = 0;
            mau = 1;
        }
        //constructor co tham so
        public PhanSo (int tu, int mau)
        {
            if(mau == 0)
            {
                throw new ArgumentException("Mau so khong duoc bang 0");
            }
            this.tu = tu;
            this.mau = mau;
            //Neu mau am thi day dau am len tu de phan so o dang chuan
            if(this.mau < 0)
            {
                this.tu = -this.tu;
                this.mau = -this.mau;
            }
        }
        //Constructor chi co tu
        //Neu chi truyen tu so thi mau so mac dinh la 1
        public PhanSo(int tu)
        {
            this.tu = tu;
            this.mau = 1;
        }
        //Copy constructor
        //Tao mot phan so moi co gia tri giong phan so da co
        public PhanSo(PhanSo p)
        {
            this.tu = p.tu;
            this.mau = p.mau;
        }
        public void Nhap()
        {
            Console.WriteLine("Bai 1.4:");
            Console.WriteLine("Nhap tu so: ");
            Tu = int.Parse(Console.ReadLine());
            do
            {
                Console.WriteLine("Nhap mau so: ");
                Mau = int.Parse(Console.ReadLine());

                if (Mau == 0)
                {
                    Console.WriteLine("Loi! Mau so phai khac 0.");
                }
            } while (Mau == 0);
            if (Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau;
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Phan so: " + this);
        }
        //Rut gon phan so
        //Tim uoc chung lon nhat
        private int UCLN(int a, int b)
        {
            // Chuyen ve so duong
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }

            return a;
        }
        //Rut gon phan so
        public void RutGon()
        {
            int ucln = UCLN(Tu, Mau);

            Tu = Tu / ucln;
            Mau = Mau / ucln;
            // Dua dau am len tu
            if (Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau;
            }
        }
        //override toTring()
        public override string ToString()
        {
            if (Tu == 0)
            {
                return "0";
            }

            if (Mau == 1)
            {
                return Tu.ToString();
            }
            return Tu + "/" + Mau;
        }
        // Toan tu + mot ngoi
        public static PhanSo operator +(PhanSo A)
        {
            return new PhanSo(A.Tu, A.Mau);
        }
        // Toan tu - mot ngoi
        public static PhanSo operator -(PhanSo A)
        {
            return new PhanSo(-A.Tu, A.Mau);
        }
        //Toan tu + hai ngoi
        public static PhanSo operator +(PhanSo A, PhanSo B)
        {
            int tu = A.Tu * B.Mau
                   + B.Tu * A.Mau;

            int mau = A.Mau * B.Mau;

            PhanSo C = new PhanSo(tu, mau);

            C.RutGon();

            return C;
        }
        //Toan tu - hai ngoi
        public static PhanSo operator -(PhanSo A, PhanSo B)
        {
            int tu = A.Tu * B.Mau
                   - B.Tu * A.Mau;

            int mau = A.Mau * B.Mau;

            PhanSo C = new PhanSo(tu, mau);

            C.RutGon();

            return C;
        }
        // Toan tu *
        public static PhanSo operator *(PhanSo A, PhanSo B)
        {
            int tu = A.Tu * B.Tu;
            int mau = A.Mau * B.Mau;

            PhanSo C = new PhanSo(tu, mau);

            C.RutGon();

            return C;
        }
        //Toan tu /
        public static PhanSo operator /(PhanSo A, PhanSo B)
        {
            // Không được chia cho phân số 0
            if (B.Tu == 0)
            {
                throw new DivideByZeroException("Khong the chia cho phan so 0!");
            }

            int tu = A.Tu * B.Mau;
            int mau = A.Mau * B.Tu;

            PhanSo C = new PhanSo(tu, mau);

            C.RutGon();

            return C;
        }
        // Toan tu >
        public static bool operator >(PhanSo A, PhanSo B)
        {
            return A.Tu * B.Mau > B.Tu * A.Mau;
        }
        // Toan tu <
        public static bool operator <(PhanSo A, PhanSo B)
        {
            return A.Tu * B.Mau < B.Tu * A.Mau;
        }
        // Toan tu >=
        public static bool operator >=(PhanSo A, PhanSo B)
        {
            return A.Tu * B.Mau >= B.Tu * A.Mau;
        }
        // Toan tu <=
        public static bool operator <=(PhanSo A, PhanSo B)
        {
            return A.Tu * B.Mau <= B.Tu * A.Mau;
        }
        //Toan tu ==
        public static bool operator ==(PhanSo A, PhanSo B)
        {
            return A.Tu * B.Mau
                 == B.Tu * A.Mau;
        }
        //Toan tu !=
        public static bool operator !=(PhanSo A, PhanSo B)
        {
            return !(A == B);
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 1.4:");
            // Tao 2 phan so
            PhanSo A = new PhanSo();
            PhanSo B = new PhanSo();
            // Nhap phan so A
            Console.WriteLine("\nNhap phan so A:");
            A.Nhap();
            // Nhap phan so B
            Console.WriteLine("\nNhap phan so B:");
            B.Nhap();
            // Rut gon
            A.RutGon();
            B.RutGon();
            // Xuat A va B
            Console.WriteLine("\nA = " + A);
            Console.WriteLine("B = " + B);

            //Toan tu mot ngoi
            Console.WriteLine("\n TOAN TU MOT NGOI");
            PhanSo C = +A;
            Console.WriteLine("+A = " + C);
            PhanSo D = -A;
            Console.WriteLine("-A = " + D);

            //Toan tu hai ngoi
            Console.WriteLine("\n TOAN TU HAI NGOI");
            Console.WriteLine("A + B = " + (A + B));
            Console.WriteLine("A - B = " + (A - B));
            Console.WriteLine("A * B = " + (A * B));
            Console.WriteLine("A / B = " + (A / B));

            //So sanh
            Console.WriteLine("\n SO SANH");
            Console.WriteLine("A > B  : " + (A > B));
            Console.WriteLine("A < B  : " + (A < B));
            Console.WriteLine("A >= B : " + (A >= B));
            Console.WriteLine("A <= B : " + (A <= B));
            Console.WriteLine("A == B : " + (A == B));
            Console.WriteLine("A != B : " + (A != B));
            Console.ReadLine();
        }
    }
}
