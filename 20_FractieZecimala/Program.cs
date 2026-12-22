Console.Write("m = ");
long m = long.Parse(Console.ReadLine()!);
Console.Write("n = ");
long n = long.Parse(Console.ReadLine()!);

if (n == 0)
{
    Console.WriteLine("Numitorul nu poate fi zero.");
}
else
{
    bool negative = (m < 0) != (n < 0);
    long numerator = Math.Abs(m);
    long denominator = Math.Abs(n);
    long wholePart = numerator / denominator;
    long remainder = numerator % denominator;
    string decimalPart = "";
    List<long> remainders = new();

    while (remainder != 0)
    {
        int repeatStart = remainders.IndexOf(remainder);
        if (repeatStart >= 0)
        {
            decimalPart = decimalPart[..repeatStart] +
                "(" + decimalPart[repeatStart..] + ")";
            break;
        }

        remainders.Add(remainder);
        remainder *= 10;
        decimalPart += (remainder / denominator).ToString();
        remainder %= denominator;
    }

    string result = (negative ? "-" : "") + wholePart;
    if (decimalPart != "")
    {
        result += "." + decimalPart;
    }

    Console.WriteLine($"{m}/{n} = {result}");

    long reducedDenominator = denominator;
    long commonDivisor = numerator;
    long other = reducedDenominator;
    while (other != 0)
    {
        long temp = commonDivisor % other;
        commonDivisor = other;
        other = temp;
    }

    reducedDenominator /= commonDivisor;
    bool hasTwoOrFive = reducedDenominator % 2 == 0 || reducedDenominator % 5 == 0;
    while (reducedDenominator % 2 == 0)
    {
        reducedDenominator /= 2;
    }

    while (reducedDenominator % 5 == 0)
    {
        reducedDenominator /= 5;
    }

    if (reducedDenominator == 1)
    {
        Console.WriteLine("Fractie neperiodica.");
    }
    else if (hasTwoOrFive)
    {
        Console.WriteLine("Fractie periodica mixta.");
    }
    else
    {
        Console.WriteLine("Fractie periodica simpla.");
    }
}
