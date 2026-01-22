namespace Strings
{
    public class TrabalhandoComStrings
    {
        public void ConverterMinusculas()
        {
            System.Console.Write("Favor digitar uma informação: ");
            var linha = Console.ReadLine();
            System.Console.WriteLine(linha.ToLower());
        }

        public void ConverterMaiusculas()
        {
            System.Console.Write("Favor digitar uma informação: ");
            var linha = Console.ReadLine();
            System.Console.WriteLine(linha.ToUpper());
        }

        public void AulaSubstring()
        {
            System.Console.Write("Favor digitar uma informação: ");
            var linha = Console.ReadLine();
            System.Console.WriteLine(linha.Substring(0,6)); //Substring(onde começa a percorrer, quais os elementos que são retornados)
            System.Console.WriteLine(linha.Substring(1)); //Substring(onde começa a percorrer, quais os elementos que são retornados)
        }

        public void AulaRange()
        {
            string nomeArquivo = "2022_12_01_backup.bak";
            var ano = nomeArquivo[..4]; //pega os 4 primeiros char da string
            System.Console.WriteLine(ano);

            var extensão = nomeArquivo[^3..]; //pega os 3 ultimos char da string
            System.Console.WriteLine(extensão);

            var nome = nomeArquivo[11..^4]; //pega a partir da posição 11 e elime os ultimos 4 char da string
            System.Console.WriteLine(nome);

            var nomeCompleto = nomeArquivo[..^4]; //pega todos os char excluido apenos os 4 ultimos char da string
            System.Console.WriteLine(nomeCompleto);

        }

        public void AulaContains()
        {
            string nomeArquivo = "2022_12_01_backup.bak"; 
            if (nomeArquivo.Contains("backup")) //verifica se a palavra informada contem na variavel
            {
                System.Console.WriteLine("Palavra encontrada");
            }
            else
            {
                System.Console.WriteLine("Palavrao não encontrada");
            }

        }

        public void AulaTrim()
        {
            string teste = "**SAMUEL FRANCIS**";

            System.Console.WriteLine("TRIM: " + teste.Trim('*')); //elimina TODOS carateres especificos, e quando não passamos parametro elimina os espaços
            System.Console.WriteLine("TRIM Inicio: " + teste.TrimStart('*')); //elimina os carateres especificos INICIAIS, e quando não passamos parametro elimina os espaços
            System.Console.WriteLine("TRIM Final: " + teste.TrimEnd('*')); //elimina os carateres especificos FINAIS, e quando não passamos parametro elimina os espaços
        }

        public void AulaStartEndWith()
        {
            string teste = "Curso Csharp";

            System.Console.WriteLine("Inicio: " + teste.StartsWith("Curso")); //verifica se variavel começa com o parametro
            System.Console.WriteLine("Final: " + teste.EndsWith("Csharp02")); //verifica se variavel termina com o parametro
   
        }
        public void AulaReplace()
        {
            string teste = "Curso Csharp";
            System.Console.WriteLine(teste);
            System.Console.WriteLine(teste.Replace("Csharp", "C#")); //recebe dois parametros onde o primeiro que é a palavra que quer achar, e a outra pela qual quer substituir
        }

        public void AulaLength()
        {
            string teste = Console.ReadLine();
            System.Console.WriteLine(teste);
            System.Console.WriteLine(teste.Length);
        }
    }
}