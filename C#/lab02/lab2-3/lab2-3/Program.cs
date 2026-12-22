char ch;
Console.WriteLine("Nhap ky tu tu ban phim: ");
ch = (char)Console.Read();

switch(ch)
{
    case 'a':
    case 'o':
    case 'e':
    case 'u':
    case 'i':
        Console.WriteLine("{0} la nguyen am.", ch);
        break;
    default:
        Console.WriteLine("{0} la phu am.", ch);
        break;
}