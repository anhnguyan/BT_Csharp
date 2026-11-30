using System;

namespace TH02
{
    internal class Person
    {
        //Field lưu thong tin nguoi(id, ho ten, nam sinh, nam mat)
        private string id;
        private string name;
        private int yob;
        private int yod;

        //property
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Yob
        {
            get { return yob; }
            set { yob = value; }
        }
        public int Yod
        {
            get { return yod; }
            set { yod = value; }
        }
        //Default constructor
        public Person()
        {
            id = "";
            name = "";
            yob = 0;
            yod = 0;
        }
        //Copy constructor
        public Person(Person p)
        {
            this.id = p.id;
            this.name = p.name;
            this.yob = p.yob;
            this.yod = p.yod;
        }
        //Nhap thong tin 
        public void Nhap()
        {
            Console.WriteLine("Bai1.3:");
            Console.WriteLine("Nhap ID: ");
            Id = Console.ReadLine();
            Console.WriteLine("Nhap ho ten: ");
            Name = Console.ReadLine();
            Console.WriteLine("Nhap nam sinh: ");
            Yob = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap nam mat (0 neu con song): ");
            Yod = int.Parse(Console.ReadLine());
        }

        //Xuat thong tin 
        public void Xuat()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Ho ten: " + Name);
            Console.WriteLine("Nam sinh: " + Yob);
            Console.WriteLine("Nam mat: " + Yod);
        }
        
        //Phuong thuc IsLiving()
        public bool IsLiving()
        {
            if(Yod == 0)
            {
                return true;
            } else
            {
                return false;
            }
        }

        public void ThucHien()
        {
            Person p = new Person();
            Console.WriteLine("\nNhap thong tin Person: ");
            p.Nhap();
            Console.WriteLine("\nThong tin Person: ");
            p.Xuat();
            Console.WriteLine("\nTinh trang: ");
            if (p.IsLiving())
            {
                Console.WriteLine("Person con song");
            } else
            {
                Console.WriteLine("Person da mat");
            }
            //Kiem tra copy constructor
            Person p2 = new Person(p);
            Console.WriteLine("\n Person sau khi copy:");
            p2.Xuat();
            Console.ReadLine();
        }
    }
}
