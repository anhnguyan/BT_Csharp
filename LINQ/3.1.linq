<Query Kind="Statements" />

//3.1 
int[] mangSo = {50, 42, 12, 3, 9, 8, 1, 50, 3, 42, 85};

//a
Console.WriteLine("a)");
//Tong so phan tu
int tongSoPhanTu = mangSo.Count();

//So phan tu chan
int soChan = mangSo.Count(x => x % 2 == 0);

//So phan tu le
int soLe = mangSo.Count(x => x % 2 != 0);

tongSoPhanTu.Dump("Tong so phan tu");
soChan.Dump("So phan tu chan");
soLe.Dump("So phan tu le");

//b
Console.WriteLine("b)");
int tong = mangSo.Sum();
int lonNhat = mangSo.Max();
int nhoNhat = mangSo.Min();

tong.Dump("Tong:");
lonNhat.Dump("Gia tri nho nhat:");
nhoNhat.Dump("Gia tri lon nhat:");

//c
Console.WriteLine("c)");
var giaTriKhacNhau = mangSo.Distinct();
giaTriKhacNhau.Dump ("Cac gia tri khac nhau");
int soLuong = giaTriKhacNhau.Count();
soLuong.Dump("So luong gia tri khac nhau");

//d
Console.WriteLine("d)");
var nhom = mangSo.GroupBy(x => x % 5);
foreach(var group in nhom)
{
	Console.WriteLine($"So du {group.Key}:");
	group.Dump();
}