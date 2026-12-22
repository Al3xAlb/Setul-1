Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
bool isPrime = n >= 2;

for (int divisor = 2; divisor <= n / divisor && isPrime; divisor++)
{
    if (n % divisor == 0)
    {
        isPrime = false;
    }
}

if (isPrime)
{
    Console.WriteLine("Numarul este prim.");
}
else
{
    Console.WriteLine("Numarul nu este prim.");
}
