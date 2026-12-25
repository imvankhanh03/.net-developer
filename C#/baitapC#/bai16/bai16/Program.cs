int[] numbers = { 1, 2, 2, 3, 4, 4, 5 };

List<int> result = new List<int>();

foreach (int number in numbers)
{
    if (!result.Contains(number))
    {
        result.Add(number);
    }
}

Console.WriteLine("Mang sau khi xoa trung:");

foreach (int number in result)
{
    Console.Write(number + " ");
}