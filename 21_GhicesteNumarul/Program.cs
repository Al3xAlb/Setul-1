Console.WriteLine("Gandeste un numar intreg intre 1 si 1024.");

int low = 1;
int high = 1024;
while (low < high)
{
    int middle = (low + high + 1) / 2;
    Console.Write($"Numarul este mai mare sau egal cu {middle}? (da/nu): ");
    string answer = Console.ReadLine()!.Trim().ToLower();

    while (answer != "da" && answer != "nu")
    {
        Console.Write("Raspundeti cu da sau nu: ");
        answer = Console.ReadLine()!.Trim().ToLower();
    }

    if (answer == "da")
    {
        low = middle;
    }
    else
    {
        high = middle - 1;
    }
}

Console.WriteLine($"Numarul tau este {low}.");
