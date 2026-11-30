<Query Kind="Statements" />

//Bai 2.2
string[] mangChuoi = 
{
	"dau", "long", "hai", "a", "to", "nga",
	"Thuy", "Kieu", "la", "chi", "em", "la",
	"Thuy", "Van"
};

//a
var ketQua2A = mangChuoi
	.Where(x => x.Length == 4)
	.OrderBy(x => x[0]);
ketQua2A.Dump("a. Co 4 ky tu");

//b
var ketQua2B = mangChuoi
	.Select(x => $"{x.ToLower()} - {x.ToUpper()}");
ketQua2B.Dump("b. Chu thuong - CHU HOA");

//c
var ketQua2C = mangChuoi
	.Where(x => x.Contains("u"));
ketQua2C.Dump("c. Chua ky tu u");


//d
var ketQua2D = mangChuoi
	.Where(x => char.IsUpper(x[0]));
ketQua2D.Dump("d. Bat dau bang chu in hoa");