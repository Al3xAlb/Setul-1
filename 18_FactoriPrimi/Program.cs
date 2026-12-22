Console.Write("n (numar pozitiv) = ");
int n = int.Parse(Console.ReadLine()!);

if (n < 1)
{
    Console.WriteLine("Introduceti un numar pozitiv.");
}
else if (n == 1)
{
    Console.WriteLine("Numarul 1 nu are factori primi.");
}
else
{
    int remaining = n;
    bool firstFactor = true;

    Console.Write($"{n} = ");
    for (int factor = 2; factor <= remaining / factor; factor++)
    {
        int exponent = 0;
        while (remaining % factor == 0)
        {
            exponent++;
            remaining /= factor;
        }

        if (exponent > 0)
        {
            if (!firstFactor)
            {
                Console.Write(" x ");
            }

            Console.Write($"{factor}^{exponent}");
            firstFactor = false;
        }
    }

    if (remaining > 1)
    {
        if (!firstFactor)
        {
            Console.Write(" x ");
        }

        Console.Write($"{remaining}^1");
    }

    Console.WriteLine();
}
