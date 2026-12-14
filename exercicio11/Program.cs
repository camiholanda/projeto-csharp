//algoritmo para exercitar o método chinês >> palindromo ?
//variáveis
int x, aux, p1, p2, p3;
Console.WriteLine("Entre com valor x:");
x = int.Parse(Console.ReadLine()!);

//processamento
aux = x;
p1 = aux % 10;
aux = aux / 10;
p2 = aux % 10;
aux = aux / 10;
p3 = aux % 10;

//impressao
Console.WriteLine($"{p1}, {p2}, {p3}");
