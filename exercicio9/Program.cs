//algoritmo para exercitar o método chinês
//entradas do número invertem na saída
//variaveis
float x, y, k;
//entrada do usuário
Console.WriteLine("Escreva o valor de x:");
x = float.Parse(Console.ReadLine()!);

Console.WriteLine("Escreva o valor de y:");
y = float.Parse(Console.ReadLine()!);
//processamento
k = x;
x = y;
y = k;
//impressão do resultado
Console.WriteLine($"Resultado de x: {x} e resultado de y: {y}");

