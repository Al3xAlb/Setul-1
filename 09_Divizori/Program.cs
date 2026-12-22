Console.Write("n (numar pozitiv) = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("Introduceti un numar pozitiv.");
}
else
{
    Console.Write($"Divizorii lui {n}: ");
    for (int divisor = 1; divisor <= n; divisor++)
    {
        if (n % divisor == 0)
        {
            Console.Write(divisor + " ");
        }
    }

    Console.WriteLine();
}
