float valor, equiv;
Console.WriteLine("Digite um valor em reais: ");
valor = float.Parse(Console.ReadLine()!);
equiv = valor / 5.70f;
Console.WriteLine($"O valor em dólares é: {equiv}");