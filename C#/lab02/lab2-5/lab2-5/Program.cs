bool check_i;
Console.Write("danh sach cac so nguyen to tu 2-100: ");
// duyệt từ 2-100
for(int i = 2; i <= 100; i++)
{
    check_i = true;
    for(int j = 2; i <=i / 2; i++)
    {
        if(i % j == 0)
        {
            check_i = false;
            break;
        }
    }
    if (check_i)
    {
        Console.Write("{0}", i);
    }
}