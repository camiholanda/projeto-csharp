namespace PROJETOS_EM_CSHARP
{
    public class Arq2
    {
        public static void Executar()
        {
            //variáveis
            int num1, num2, resto;
            //entrada de dados do usuário
            Console.WriteLine("Digite o primeiro número:");
            num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número:");
            num2 = int.Parse(Console.ReadLine()!);
            //processamento do cálculo do resto da divisão
            resto = num1 % num2;
            //impressão do resultado na tela
            Console.WriteLine($"A divisão de {num1} por {num2} tem resto {resto}");
        }
    }
}