Console.Write("a = ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("b = ");
double b = double.Parse(Console.ReadLine()!);
Console.Write("c = ");
double c = double.Parse(Console.ReadLine()!);

if (a == 0)
{
    if (b == 0 && c == 0)
    {
        Console.WriteLine("Orice numar real este solutie.");
    }
    else if (b == 0)
    {
        Console.WriteLine("Ecuatia nu are solutii.");
    }
    else
    {
        Console.WriteLine($"Ecuatia este de gradul 1. x = {-c / b}");
    }
}
else
{
    double delta = b * b - 4 * a * c;

    if (delta > 0)
    {
        double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
        double x2 = (-b + Math.Sqrt(delta)) / (2 * a);
        Console.WriteLine($"Doua solutii reale: x1 = {x1}, x2 = {x2}");
    }
    else if (delta == 0)
    {
        Console.WriteLine($"O solutie reala: x = {-b / (2 * a)}");
    }
    else
    {
        double real = -b / (2 * a);
        double imaginary = Math.Sqrt(-delta) / Math.Abs(2 * a);
        Console.WriteLine($"Doua solutii complexe: x1 = {real} - {imaginary}i, x2 = {real} + {imaginary}i");
    }
}
