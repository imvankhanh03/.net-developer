int n = 10;

for (int i = 1; i <= n; i++)
{
    // Căn giữa kiểu tháp số (mỗi bậc lệch 1 khoảng cách tương đối)
    Console.Write(new string(' ', (n - i) * 2));

    // Nửa tăng: i phần tử bắt đầu từ i
    for (int j = 0; j < i; j++)
    {
        Console.Write((i + j) % 10 + " ");
    }

    // Nửa giảm: i - 1 phần tử lùi từ i + i - 2 về i
    for (int j = i - 2; j >= 0; j--)
    {
        Console.Write((i + j) % 10 + " ");
    }

    Console.WriteLine();
}
