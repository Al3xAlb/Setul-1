Console.Write("y1 = ");
int y1 = int.Parse(Console.ReadLine()!);
Console.Write("y2 = ");
int y2 = int.Parse(Console.ReadLine()!);

if (y1 > y2)
{
    int temporary = y1;
    y1 = y2;
    y2 = temporary;
}

int count = 0;
for (int year = y1; ; year++)
{
    if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
    {
        count++;
    }

    if (year == y2)
    {
        break;
    }
}

Console.WriteLine($"Intre anii dati sunt {count} ani bisecti.");
