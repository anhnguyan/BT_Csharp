<Query Kind="Statements" />

//3.2
string[] monAn = { "Bun bo Hue", "Hu tieu heo", "Banh canh", "Banh mi", "Nuoc Ca phe", "Mi quang", "Com tam", "Nuoc chanh day", "Mi xao", "Bun rieu", "Banh cuon", "Mi goi", "Bun cha", "Hu tieu nam vang"};

//a
var monNganNhat = monAn.Where( x => x.Length == monAn.Min(y => y.Length));
var monDaiNhat = monAn.Where(x => x.Length == monAn.Max(y => y.Length));
monNganNhat.Dump("Cac mon ngan nhat:");
monDaiNhat.Dump("Cac mon dai nhat:");

//b
var nhomMonAn = monAn.GroupBy(x => x.Split(' ')[0]);
foreach (var group in nhomMonAn)
{
	Console.WriteLine($"Nhom: {group.Key}");
	group.Dump();
}

//c
int soMonBanh = monAn.Count(x => x.Split(' ')[0] == "Banh");
soMonBanh.Dump("c. So mon co tu dau tien la Banh:");