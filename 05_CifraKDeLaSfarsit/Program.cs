Console.Write("Numarul: ");
string number = Console.ReadLine()!.Trim().TrimStart('-');
Console.Write("k = ");
int k = int.Parse(Console.ReadLine()!);

if (k < 1 || k > number.Length)
{
    Console.WriteLine("k nu se afla in intervalul valid al cifrelor numarului.");
}
else
{
    Console.WriteLine($"Cifra a {k}-a de la sfarsit este {number[number.Length - k]}.");
}
