<Query Kind="Statements">
  <Reference Relative="..\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll">&lt;MyDocuments&gt;\CODE\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll</Reference>
</Query>

//Bai 5.1
using LINQ;
var ds = DuLieu.DS_Mon();
//a
var ketQuaA = ds.Where(x => x.TenMon.StartsWith("Lập trình"))
				.Select(x => x.TenMon);
ketQuaA.Dump("a. Các môn bắt đầu bẳng lập trình:");

//b
var ketQuaB = ds.Where(x => x.He == "CD")
				.OrderByDescending(x => x.SoTiet)
				.ThenBy(x => x.MaMon);
ketQuaB.Dump("b. Các môn thuộc hệ CD:");

//c
var ketQuaC = ds.Where(x => x.TenMon.ToLower().Contains("web"))
				.Select(x => new
				{
					x.TenMon,
					x.He
				});
ketQuaC.Dump("c. Môn có chứa từ web");

//d
var ketQuaD = ds.Where(x => x.He == "KTV")
				.OrderBy(x => x.MaMon);
ketQuaD.Dump("d. Môn thuộc hệ KTV:");