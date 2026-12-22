Console.Write("Primul numar: ");
decimal a = decimal.Parse(Console.ReadLine()!);
Console.Write("Al doilea numar: ");
decimal b = decimal.Parse(Console.ReadLine()!);
Console.Write("Al treilea numar: ");
decimal c = decimal.Parse(Console.ReadLine()!);

if (a > b)
{
    decimal temporary = a;
    a = b;
    b = temporary;
}

if (a > c)
{
    decimal temporary = a;
    a = c;
    c = temporary;
}

if (b > c)
{
    decimal temporary = b;
    b = c;
    c = temporary;
}

Console.WriteLine($"In ordine crescatoare: {a}, {b}, {c}");
