Console.Write("Numarul: ");
string number = Console.ReadLine()!.Trim();
bool isPalindrome = !number.StartsWith("-");

for (int left = 0, right = number.Length - 1;
     left < right && isPalindrome;
     left++, right--)
{
    if (number[left] != number[right])
    {
        isPalindrome = false;
    }
}

if (isPalindrome)
{
    Console.WriteLine("Numarul este palindrom.");
}
else
{
    Console.WriteLine("Numarul nu este palindrom.");
}
