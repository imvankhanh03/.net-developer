int[] numbers = { 5, 2, 5, 3, 5, 8, 2 };

int count = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] == 5)
    {
        count++;
    }
}

Console.WriteLine("So lan xuat hien: " + count);