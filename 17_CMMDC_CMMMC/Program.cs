Console.Write("a = ");
long a = long.Parse(Console.ReadLine()!);
Console.Write("b = ");
long b = long.Parse(Console.ReadLine()!);

long positiveA = Math.Abs(a);
long positiveB = Math.Abs(b);
long first = positiveA;
long second = positiveB;

while (second != 0)
{
    long remainder = first % second;
    first = second;
    second = remainder;
}

long gcd = first;
long lcm = gcd == 0 ? 0 : positiveA / gcd * positiveB;

Console.WriteLine($"CMMDC = {gcd}");
Console.WriteLine($"CMMMC = {lcm}");
