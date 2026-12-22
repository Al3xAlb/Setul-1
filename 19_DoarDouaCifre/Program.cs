Console.Write("Numarul: ");
string number = Console.ReadLine()!.Trim().TrimStart('-');
string distinctDigits = "";

foreach (char digit in number)
{
    if (!distinctDigits.Contains(digit))
    {
        distinctDigits += digit;
    }
}

if (distinctDigits.Length == 2)
{
    Console.WriteLine("Numarul este format din exact doua cifre distincte.");
}
else
{
    Console.WriteLine("Numarul nu este format din exact doua cifre distincte.");
}
