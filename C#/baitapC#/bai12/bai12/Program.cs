var students = new List<Student>
{
    new("An", 8.5),
    new("Binh", 6.0),
    new("Chi", 9.2)
};

// Them hoc sinh
students.Add(new("Dung", 7.4));

// In danh sach + xep loai
foreach (var s in students)
{
    string rank = s.Score >= 8 ? "Gioi" : s.Score >= 6.5 ? "Kha" : "Trung binh";
    Console.WriteLine($"{s.Name,-8} | {s.Score,4:F1} | {rank}");
}

// Diem trung binh lop
double avg = students.Average(s => s.Score);
Console.WriteLine($"Diem TB lop: {avg:F2}");

// Tim theo ten
var found = students.FirstOrDefault(s => s.Name.Equals("Chi", StringComparison.OrdinalIgnoreCase));
if (found is not null)
    Console.WriteLine($"Tim thay: {found.Name} - {found.Score}");

record Student(string Name, double Score);
