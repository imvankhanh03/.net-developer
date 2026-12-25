List<string> products = new List<string>();

// Them san pham
products.Add("Laptop");
products.Add("Dien thoai");
products.Add("Ban phim");
products.Add("Chuot");

// Hien thi san pham
Console.WriteLine("Danh sach san pham:");

foreach (string product in products)
{
    Console.WriteLine(product);
}

// Tim kiem san pham
string searchProduct = "Laptop";

if (products.Contains(searchProduct))
{
    Console.WriteLine("Tim thay: " + searchProduct);
}
else
{
    Console.WriteLine("Khong tim thay san pham!");
}

// Xoa san pham
products.Remove("Chuot");

// Hien thi sau khi xoa
Console.WriteLine("Danh sach sau khi xoa:");

foreach (string product in products)
{
    Console.WriteLine(product);
}