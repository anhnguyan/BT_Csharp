<Query Kind="Statements">
  <Reference Relative="CODE\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll">&lt;MyDocuments&gt;\CODE\C#\LINQ\LINQ\bin\Debug\net9.0\LINQ.dll</Reference>
</Query>

// Bai 2.1
int[] mangSo = { 50, 42, 16, 3, 9, 8, 12, 7, 24, 0};

//a
//Method Syntax
var ketQuaA = mangSo
	.Where(x => x % 4 == 0 && x % 3 == 0);
//Query Syntax
//var ketQua = from x in mangSo
//				where x % 4 == 0 && x % 3 == 0
//				select x;
ketQuaA.Dump("a. Chia het cho 4 va 3");

//b
//Method
var ketQuaB = mangSo
	.Where(x => x <= 3);
//Query
//var ketQua = from x in mangSo
//				where x <= 3
//				select x;
ketQuaB.Dump("b. Cac phan tu <= 3");

//c
var ketQuaC = mangSo
	.Select(x => x % 2 == 0 ? x / 2 : x);
ketQuaC.Dump("c. So chan chia doi, so le giu nguyen");