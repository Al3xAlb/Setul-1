Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
Console.Write("k = ");
int k = int.Parse(Console.ReadLine()!);

if (k == 0)
{
    Console.WriteLine("Nu se poate imparti la zero.");
}
else if (n % k == 0)
{
    Console.WriteLine($"{n} se divide cu {k}.");
}
else
{
    Console.WriteLine($"{n} nu se divide cu {k}.");
}
