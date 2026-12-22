Console.Write("a = ");
decimal a = decimal.Parse(Console.ReadLine()!);
Console.Write("b = ");
decimal b = decimal.Parse(Console.ReadLine()!);

a = a + b;
b = a - b;
a = a - b;

Console.WriteLine($"Dupa schimbare: a = {a}, b = {b}");
