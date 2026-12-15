//algoritmo para exercitar o método chines

float v, r;

v = 1000;
//Para que o C# realize uma divisão decimal e calcule os 15% corretamente (resultando em 1520.875),
//basta indicar que pelo menos um dos números na divisão é do tipo float usando o sufixo f:
r = 15f / 100f;

v = v + r * v;
v = v + r * v;
v = v + r * v;

Console.WriteLine($"Valor de v: {v}");
