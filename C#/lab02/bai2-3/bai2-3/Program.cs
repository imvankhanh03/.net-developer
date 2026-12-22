
Console.Write("Nhap so giay: ");
int totalSeconds = int.Parse(Console.ReadLine());

int hours = totalSeconds / 3600;
int minutes = (totalSeconds % 3600) / 60;
int seconds = totalSeconds % 60;

Console.WriteLine($"{hours:D2}:{minutes:D2}:{seconds:D2}");
