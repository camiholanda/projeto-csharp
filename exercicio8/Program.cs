//algoritmo para exercitar o método chinês
int a, b, c;
//processamento
a = 10;
b = 8;
c = 4;
a = a + c;
b = c + a;
b = a;
c = a + b;
//impressão do resultado
Console.WriteLine($"Resultados: {a}, {b}, {c}");
