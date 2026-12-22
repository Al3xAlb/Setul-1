Console.Write("a = ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("b = ");
double b = double.Parse(Console.ReadLine()!);

if (a == 0 && b == 0)
{
    Console.WriteLine("Orice numar real este solutie.");
}
else if (a == 0)
{
    Console.WriteLine("Ecuatia nu are solutii.");
}
else
{
    Console.WriteLine($"x = {-b / a}");
}
