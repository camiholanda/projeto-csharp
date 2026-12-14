//variaveis
float a, b, acresc, desc;
//entrada do usuário
Console.WriteLine("Digite o valor de a: ");
a = float.Parse(Console.ReadLine()!);

Console.WriteLine("Digite o valor de b: ");
b = float.Parse(Console.ReadLine()!);
//processamento
acresc = a * 1.30f;
desc = b * 0.75f;
//impressão da saída
Console.WriteLine($"O valor com acréscimo é igual a {acresc} e o valor com desconto é igual a {desc}");



