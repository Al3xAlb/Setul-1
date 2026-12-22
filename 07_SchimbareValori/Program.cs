Console.Write("a = ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("b = ");
double b = double.Parse(Console.ReadLine()!);

double temporary = a;
a = b;
b = temporary;

Console.WriteLine($"Dupa schimbare: a = {a}, b = {b}");
