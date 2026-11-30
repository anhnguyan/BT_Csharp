using System;
using System.Collections;

namespace TH02
{
    internal class PersonList
    {
        //Field
        private ArrayList dsPerson;
        //Constructor mac dinh
        public PersonList()
        {
            dsPerson = new ArrayList();
        }
        //Copy constructor
        public PersonList(PersonList ds)
        {
            //Duyet qua tung Person trong danh sach cu
            dsPerson = new ArrayList();
            for(int i = 0; i < dsPerson.Count; i++)
            {
                //Lay Person ra khoi danh sach, tao mot Person moi bang Copy Constructor
                Person p = (Person)ds.dsPerson[i];
                Person newPerson = new Person(p);
                dsPerson.Add(newPerson);//Them Person moi vao danh sach

            }
        }

        //Them mot Person vao ArrayList
        public void Add(Person x)
        {
            dsPerson.Add(x);
        } 

        public void Nhap()
        {
            Console.WriteLine("Bai 2.2:");
            Console.WriteLine("Nhap so luong nguoi: ");
            int n = int.Parse(Console.ReadLine());
            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap Person thu {i + 1}");
                //Tao person moi
                Person p = new Person();
                p.Nhap();
                Add(p);
            }
        }

        public void Xuat()
        {
            Console.WriteLine("DANH SACH PERSON");
            for(int i = 0; i < dsPerson.Count; i++)
            {
                Console.WriteLine($"\n Person thu {i + 1}");
                Person p = ( Person )dsPerson[i];
                p.Xuat();
            }
        }
        //livingPeople
        // Tra ve mot PersonList chu nhung nguoi con song, nguoi song: yod == 0
        public PersonList LivingPeople()
        {
            PersonList result = new PersonList();
            //Duyet toan bo danh sach, lay person hien tai
            for (int i = 0; i < dsPerson.Count; i++)
            {
                Person p = (Person )dsPerson[i];
                if (p.IsLiving())
                {
                    result.Add(new Person(p));
                }
            }
            //Tra ve danh sach nhung nguoi con song
            return result;
        }

        public void ThucHien()
        {
            PersonList ds = new PersonList();
            ds.Nhap();
            ds.Xuat();
            PersonList dsLiving = ds.LivingPeople();

            Console.WriteLine("\nNHUNG NGUOI CON SONG");
            dsLiving.Xuat();
            Console.ReadLine();
        }
    }
}
