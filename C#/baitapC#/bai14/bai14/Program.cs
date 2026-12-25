// tìm số lớn nhất
int[] numbers = { 5, 10, 3, 20, 8 };

int max = numbers[0];

for(int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
}

Console.WriteLine("So lon nhat: " + max);