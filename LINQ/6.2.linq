<Query Kind="Statements">
  <Reference Relative="..\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll">&lt;MyDocuments&gt;\CODE\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll</Reference>
</Query>

//6.2
using LINQ;
var dsMon = DuLieu.DS_Mon();
var dsHe = DuLieu2.DS_He();

//a.
var ketQuaA = from he in dsHe
				join mon in dsMon
				on he.MaHe equals mon.He
				select new
				{
					TenHe = he.TenHe,
					MaMon = mon.MaMon,
					TenMon = mon.TenMon
				};
ketQuaA.Dump("a. Dùng join để dùng liệt kê: Tên hệ, Mã môn, Tên môn.");

//b. Liệt kê cả những hệ chưa có môn học (left outer join với GroupJoin + DefaultIfEmpty).
var ketQuaB = dsHe.GroupJoin(dsMon, he => he.MaHe, mon => mon.He,(he, mons) => new {he,mons})
					.SelectMany(x => x.mons.DefaultIfEmpty(),(x, mon) => new
					{
						TenHe = x.he.TenHe,
						MaMon = mon?.MaMon ?? "(Không có môn)",
						TenMon = mon?.TenMon ?? "(Không có môn)"
					}
				);
ketQuaB.Dump("b. left outer join:");

//c. Liệt kê cả hệ chưa có môn học và môn học chưa khai báo hệ.
var heVaMon = dsHe.GroupJoin(dsMon, he => he.MaHe, mon => mon.He, (he, mons) => new {He = he, Mons = mons})
					.SelectMany(x => x.Mons.DefaultIfEmpty(), (x, mon) => new
					{
						MaHe = x.He.MaHe,
						TenHe = x.He.TenHe,
						MaMon = mon?.MaMon,
						TenMon = mon?.TenMon
					}
				);
var monKhongCoHe = dsMon.Where(mon => !dsHe.Any(he => he.MaHe == mon.He))
						.Select(mon => new
						{
							MaHe = mon.He,
							TenHe = "(Chưa khai báo hệ)",
							MaMon = mon.MaMon,
							TenMon = mon.TenMon
						});
var ketQuaC = heVaMon.Concat(monKhongCoHe);
ketQuaC.Dump("c. Cả hệ chưa có môn học và môn học chưa khai báo hệ.");

//d. Chỉ liệt kê những hệ chưa có môn học và những môn học chưa khai báo hệ.
var heChuaCoMon = dsHe.Where(he => !dsMon.Any(mon => mon.He == he.MaHe))
						.Select(he => new
						{
							MaHe = he.MaHe,
							TenHe = he.TenHe,
							MaMon = "(Không có)",
							TenMon = "(Không có)"
						});
var monChuaCoHe = dsMon.Where(mon => !dsHe.Any(he => he.MaHe == mon.He))
						.Select(mon => new
						{
							MaHe = mon.He,
							TenHe = "(Chưa khai báo)",
							MaMon = mon.MaMon,
							TenMon = mon.TenMon
						});
var ketQuaD = heChuaCoMon.Concat(monChuaCoHe);
ketQuaD.Dump("d. Hệ chưa có môn và môn chưa khai báo hệ");

//e. Lấy 5 môn học đầu tiên có số tiết giảm dần; hiển thị Tên hệ, Mã môn, Tên môn, Số tiết.
var ketQuaE = (from he in dsHe
				join mon in dsMon
				on he.MaHe equals mon.He
				orderby mon.SoTiet descending
				select new
				{
					TenHe = he.TenHe,
					MaMon = mon.MaMon,
					TenMon = mon.TenMon,
					SoTiet = mon.SoTiet
				})
				.Take(5);
ketQuaE.Dump("e. 5 môn học đầu tiên có số tiết giảm dần; hiển thị Tên hệ, Mã môn, Tên môn, Số tiết.");

//f.
var ketQuaF = from he in dsHe
				join mon in dsMon
				on he.MaHe equals mon.He into nhomMon
				select new
				{
					MaHe = he.MaHe,
					TenHe = he.TenHe,
					TongSoMon = nhomMon.Count()
				};
ketQuaF.Dump("f. Tổng số môn học của mỗi hệ: Mã hệ, Tên hệ, Tổng số môn.");

//g. Loại Số tiết khác nhau trong danh sách môn học.
var soLoaiSoTiet = dsMon.Select(x => x.SoTiet)
						.Distinct()
						.Count();
soLoaiSoTiet.Dump("g. Loại Số tiết khác nhau trong danh sách môn học.");

//h. Môn học đầu tiên có tên bắt đầu bằng “Lập trình”.
var ketQuaH = dsMon.FirstOrDefault(x =>x.TenMon.StartsWith("Lập trình"));
ketQuaH.Dump("h. Môn học đầu tiên có tên bắt đầu bằng “Lập trình”.");

//i. Liệt kê các môn theo từng hệ, đánh số thứ tự trong mỗi nhóm.
 var ketQuaI = dsMon.GroupBy(x => x.He)
 				.Select(g => new
				{
					He = g.Key,
					MonHoc = g
							.OrderBy(x => x.MaMon)
							.Select((mon, index) => new
							{
								STT = index + 1,
								mon.MaMon,
								mon.TenMon,
								mon.SoTiet
							})
				});
ketQuaI.Dump("i. Liệt kê các môn theo từng hệ, đánh số thứ tự trong mỗi nhóm.");
