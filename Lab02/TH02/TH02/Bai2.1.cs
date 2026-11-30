using System;
using System.Collections;

namespace TH02
{
    internal class ArrayPoint
    {
        //Field
        //ArrayList dung de luu ds cac Point
        //ArrayList co the chua nhieu doi tuong
        private ArrayList dsPoint;

        //Constructor
        public ArrayPoint()
        {
            dsPoint = new ArrayList();
        }

        //Indexer
        //Inxerder cho phep truy cap Point bang cu phap: ds[0], ds[1], ds[2]
        public Point this[int index]
        {
            get
            {
                return (Point)dsPoint[index];
            }
            set
            {
                dsPoint[index] = value;
            }
        }
        //Point
        //them mot point vao arrayList
        public void Add(Point p)
        {
            dsPoint.Add(p);
        }
        //So luong Point
        //Count cho biest hien tai co bao nhieu Point
        public int Count
        {
            get
            {
                return dsPoint.Count;
            }
        }
        //Xuat danh sach Point
        public void Xuat()
        {
            for (int i = 0; i < dsPoint.Count; i++)
            {
                Console.WriteLine($"Point {i}: {this[i]}");
            }
        }
        public void ThucHien()
        {
            Console.WriteLine("Bai 2.1:");
            //Tao mot ArrayPoint
            ArrayPoint ds = new ArrayPoint();
            //Tao cac Point
            Point A = new Point(1, 2);
            Point B = new Point(3, 4);
            Point C = new Point(5, 6);
            //them point danh sach
            ds.Add(A);
            ds.Add(B);
            ds.Add(C);
            //Xuat danh sach
            Console.WriteLine("\n Danh sach Point:");
            ds.Xuat();
            //Su dung Inderxer
            Console.WriteLine("\nTruy cap bang Inderxer:");
            Console.WriteLine("ds[0] = " + ds[0]);
            Console.WriteLine("ds[1] = " + ds[1]);
            Console.WriteLine("ds[2] = " + ds[2]);

            //Thay doi point bang inderxer
            ds[1] = new Point(10, 20);
            Console.WriteLine("\nSau khi thay doi ds[1]:");
            ds.Xuat();
            Console.WriteLine($"\nSo luong Point: {ds.Count}");
            Console.ReadLine();
        }
    }
}
