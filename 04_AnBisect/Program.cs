Console.Write("Anul: ");
int year = int.Parse(Console.ReadLine()!);

if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
{
    Console.WriteLine("An bisect.");
}
else
{
    Console.WriteLine("Nu este an bisect.");
}
