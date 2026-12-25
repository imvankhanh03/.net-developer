using bai4_3;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Tao doi tuong Document
Document doc = new Document(
    "Xin chao! Day la tai lieu C# OOP."
);

string filename = "document.txt";

// 2. Ghi file
Console.WriteLine("===== GHI FILE =====");
doc.Write(filename);

// 3. Doc file
Console.WriteLine("\n===== DOC FILE =====");
doc.Read(filename);

// 4. Ma hoa
Console.WriteLine("\n===== MA HOA =====");
doc.Encrypt();

// 5. Giai ma
Console.WriteLine("\n===== GIAI MA =====");
doc.Decrypt();

Console.ReadKey();