Console.Write("Numarul: ");
string number = Console.ReadLine()!.Trim();
bool negative = number.StartsWith("-");
if (negative)
{
    number = number[1..];
}

string reversed = "";
for (int i = number.Length - 1; i >= 0; i--)
{
    reversed += number[i];
}

reversed = reversed.TrimStart('0');
if (reversed == "")
{
    reversed = "0";
}

if (negative && reversed != "0")
{
    reversed = "-" + reversed;
}

Console.WriteLine("Cifrele in ordine inversa: " + reversed);
