float sal, aum_salario;

Console.WriteLine("Digite o salário do funcionário: ");
sal = float.Parse(Console.ReadLine()!);
aum_salario = sal * 1.15f;
Console.WriteLine("O salário com aumento de 15% é:" + aum_salario);


