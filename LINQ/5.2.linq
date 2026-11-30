<Query Kind="Statements">
  <Reference Relative="..\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll">&lt;MyDocuments&gt;\CODE\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll</Reference>
</Query>

//Bai 5.2
using LINQ;
var ds = DuLieu.DS_Mon();
//a
int tongSoMon = ds.Count();
tongSoMon.Dump("a. Tổng số môn:");

//b
int soMonLapTrinh = ds.Count(x => x.TenMon.StartsWith("Lập trình"));
soMonLapTrinh.Dump("b. Số môn bắt đầu bằng Lập trình:");

//c
int tongSoTietKTV = ds.Where(x => x.He == "KTV")
						.Sum(x => x.SoTiet);
tongSoTietKTV.Dump("c. Tổng số tiết của hệ KTV:");

//d
var ketQuaD = ds.GroupBy(x => x.He)
				.Select(g => new
				{
					He = g.Key,
					TongSoMon = g.Count()
				});
ketQuaD.Dump("d. Tổng số môn của mỗi hệ");

//e
var ketQuaE = ds.GroupBy(x => x.SoTiet)
				.Select(g => new
				{
					SoTiet = g.Key,
					TongSoMon = g.Count()
				})
				.OrderByDescending(x => x.SoTiet);
ketQuaE.Dump("e. Nhóm theo số tiết:");

//f
var ketQuaF = ds.OrderByDescending(x => x.SoTiet).First();
ketQuaF.Dump("f. Thông tin môn học có số tiết cao nhất");

//g. Thống kê theo hệ: tổng số môn, tổng số tiết, số tiết cao nhất, số tiết thấp nhất
var ketQuaG = ds.GroupBy(x => x.He)
				.Select(g => new
				{
					He = g.Key,
					TongSoMon = g.Count(),
					TongSoTiet = g.Sum(x => x.SoTiet),
					SoTietCaoNhat = g.OrderByDescending(x => x.SoTiet).First().SoTiet,
					SoTietThapNhat = g.OrderBy(x => x.SoTiet).First().SoTiet
				});
ketQuaG.Dump("g. Thống kê theo hệ:");

//h. Liệt kê các môn học được phân nhóm theo Hệ.
var ketQuaH = ds.GroupBy(x => x.He);
Console.WriteLine("h. Liệt kê các môn học được phân nhóm theo Hệ.");
foreach(var group in ketQuaH)
{
	Console.WriteLine($"He:");
	group.Dump();
}

//i. Liệt kê các môn học được phân nhóm theo Số tiết và tăng dần theo Số tiết
var ketQuaI = ds.GroupBy(x => x.SoTiet)
				.OrderBy(g => g.Key);
Console.WriteLine("i. Liệt kê các môn học được phân nhóm theo Số tiết và tăng dần theo Số tiết:");
foreach(var group in ketQuaI)
{
	Console.WriteLine($"Số tiết: {group.Key}");
	group.Dump();
}

//j. Với hệ KTV, phân nhóm theo học phần HP2, HP3, HP4, HP5; sắp xếp theo Mã môn.
var ketQuaJ = ds.Where(x => x.He == "KTV").GroupBy(x => x.MaMon.Split('_')[0])
				.OrderBy(g => g.Key);
				Console.WriteLine("j. Với hệ KTV, phân nhóm theo học phần HP2, HP3, HP4, HP5; sắp xếp theo Mã môn:");
foreach (var group in ketQuaJ)
{
	Console.WriteLine($"Học phần: {group.Key}");
	var monHoc = group.OrderBy(x => x.MaMon);
	monHoc.Dump();
}

//k. Phân nhóm theo Hệ, chỉ lấy các môn có Số tiết > 40; trong mỗi nhóm sắp xếp theo Mã môn.
var ketQuaK = ds.Where(x => x.SoTiet > 40).GroupBy(x => x.He).OrderBy(g => g.Key);
Console.WriteLine("k. Phân nhóm theo Hệ, chỉ lấy các môn có Số tiết > 40; trong mỗi nhóm sắp xếp theo Mã môn.");
foreach (var group in ketQuaK)
{
	Console.WriteLine($"Hệ: {group.Key}");
	var monHoc = group.OrderBy(x => x.MaMon);
	monHoc.Dump();
}
