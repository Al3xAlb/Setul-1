Console.Write("Primul numar: ");
decimal a = decimal.Parse(Console.ReadLine()!);
Console.Write("Al doilea numar: ");
decimal b = decimal.Parse(Console.ReadLine()!);
Console.Write("Al treilea numar: ");
decimal c = decimal.Parse(Console.ReadLine()!);
Console.Write("Al patrulea numar: ");
decimal d = decimal.Parse(Console.ReadLine()!);
Console.Write("Al cincilea numar: ");
decimal e = decimal.Parse(Console.ReadLine()!);

if (a > b) { decimal t = a; a = b; b = t; }
if (a > c) { decimal t = a; a = c; c = t; }
if (a > d) { decimal t = a; a = d; d = t; }
if (a > e) { decimal t = a; a = e; e = t; }
if (b > c) { decimal t = b; b = c; c = t; }
if (b > d) { decimal t = b; b = d; d = t; }
if (b > e) { decimal t = b; b = e; e = t; }
if (c > d) { decimal t = c; c = d; d = t; }
if (c > e) { decimal t = c; c = e; e = t; }
if (d > e) { decimal t = d; d = e; e = t; }

Console.WriteLine($"In ordine crescatoare: {a}, {b}, {c}, {d}, {e}");
