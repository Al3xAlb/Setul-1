Console.Write("a = ");
int a = int.Parse(Console.ReadLine()!);
Console.Write("b = ");
int b = int.Parse(Console.ReadLine()!);
Console.Write("n (divizor) = ");
int n = int.Parse(Console.ReadLine()!);

if (n == 0)
{
    Console.WriteLine("Divizorul nu poate fi zero.");
}
else
{
    if (a > b)
    {
        int temporary = a;
        a = b;
        b = temporary;
    }

    int count = 0;
    for (int value = a; ; value++)
    {
        if (value % n == 0)
        {
            count++;
        }

        if (value == b)
        {
            break;
        }
    }

    Console.WriteLine($"In interval se afla {count} numere divizibile cu {n}.");
}
