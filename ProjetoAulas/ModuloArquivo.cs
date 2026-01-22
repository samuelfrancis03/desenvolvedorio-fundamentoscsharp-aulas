namespace Arquivos
{
    public class Arquivos
    {
        public void AulaCriandoArquivo()
        {
            var escrever = new StreamWriter("Cadastro.txt", true); //Cria o arquivo no diretorio da aplicação
            
            System.Console.Write("Informe um nome: ");
            var nome = Console.ReadLine();
            
            escrever.WriteLine("ID: " + Random.Shared.Next(1,100)); //gerando numero aleatório
            escrever.WriteLine("Nome: " + nome);
            escrever.WriteLine("---------------------------");

            escrever.Close(); //fechando o arquivo
        }
        
        public void AulaLendoArquivo()
        {
            //lendo todo o documento
            var ler = File.ReadAllText("Cadastro.txt"); // ler todo o arquivo
            System.Console.WriteLine(ler);

            //lendo por linha
            var lerLinha = new StreamReader("Cadastro.txt");

            while(!lerLinha.EndOfStream) //enquanto lerLinha não chegar ao final
            {
                var conteudoLinha = lerLinha.ReadLine();
                System.Console.WriteLine(conteudoLinha);
            }
        }

         public void AulaExcluirArquivo()
        {
           if(File.Exists("Cadastro.txt"))
            {
                File.Delete("Cadastro.txt");
            }
        }

    }
}