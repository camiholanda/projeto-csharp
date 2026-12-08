namespace PROJETOS_EM_CSHARP
{
    public class Arq1
    {
        public static void Executar()
        {
            //variáveis
            int num, cubo;
            //entrada de dados do usuário
            Console.WriteLine("Digite um número:");
            // leitura do número digitado pelo usuário e processamento do cálculo do cubo
            num = int.Parse(Console.ReadLine()!);
            cubo = num * num * num;
            //impressão do resultado na tela
            Console.WriteLine($"O cubo do número {num} é igual a {cubo}");
        }
    }
}