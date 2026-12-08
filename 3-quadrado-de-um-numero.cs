namespace PROJETOS_EM_CSHARP
{
    public class Arq3
    {
        public static void Executar()
        {
            //variáveis
            int num, quadrado;
            //entrada de dados do usuário
            Console.WriteLine("Digite um número para descobrir seu quadrado:");
            num = int.Parse(Console.ReadLine()!);

            quadrado = num * num;
            //impressão do resultado na tela
            Console.WriteLine($"O quadrado do número {num} é igual a {quadrado}");
        }
    }
}
