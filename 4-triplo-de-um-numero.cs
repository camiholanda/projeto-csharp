namespace PROJETOS_EM_CSHARP
{
    public class Arq4
    {
        public static void Executar()
        {
            //variaveis
            int a, b, c, triplo;
            //entrada de dados do usuário
            Console.WriteLine("Digite o primeiro número: ");
            a = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número: ");
            b = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o terceiro número: ");
            c = int.Parse(Console.ReadLine()!);
            //processamento do cálculo do triplo da soma dos números
            triplo = (a + b + c) * 3;
            //impressão do resultado na tela
            Console.WriteLine("O triplo da soma dos números é: " + triplo);
        }
    }
}