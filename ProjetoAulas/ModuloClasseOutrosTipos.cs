using System.Runtime.InteropServices;

namespace Cadastro
{

    public static class Calculos
    {
        public static int SomarNumeros(int a, int b)
        {
            return a + b;
        }
    }

    public class Produto
    {
        private int Id;
        public string Descricao {get; set;}

        //public readonly int Estoque; ou
        public int Estoque {get;}

        public Produto()
        {
            Estoque = 1;
        }

        public void ImprimirDescricao()
        {
            Console.WriteLine(GetId() + " - " + Descricao);
        }

        public void SetId(int id)
        {
            Id = id;
        }

        public int GetId()
        {
            return Id;
        }
    }    

    public class Pessoa
    {
        public int Id {get; set;}
        public  string Endereco {get; set;}
        public  string Cidade {get; set;}
        public  string Cep {get; set;}

        public void ImprimirDados()
        {
           Console.WriteLine("Codigo: " + Id);
           Console.WriteLine("Endereço: " + Endereco);
           Console.WriteLine("Cidade: " + Cidade);
           Console.WriteLine("Cep: " + Cep);

        }
    }

    public class PessoaFisica : Pessoa //herdando de Pessoa
    {
        public string CPF {get; set;}

        public void ImprimirCpf()
        {
            Console.WriteLine("CPF: " + CPF);
        }
    }

    public class Funcionario : PessoaFisica
    {
        public string Mtricula {get; set;}
    }

    public sealed class Configuracao //A classe selada não permite herança dessa classe
    {
        public string Host {get; set;}
    }

    public abstract class Animal //não pode ser herdada
    {
        public string Nome {get; set;}
        public abstract string GetInformacoes(); //quem herdar da classe Animal é obrigado a implementar esse metodo
        public void ImprimirDados()
        {
            Console.WriteLine("Nome animal: " + Nome);
            Console.WriteLine("Informações: "  + GetInformacoes());
        }

    }

    public class Cachorro : Animal
    {
        public override string GetInformacoes()
        {
            return "Cachorro é um bom amigo";
        }
    }

    public record Curso (int Id, string Descricao); //cria dados de forma imutavel e sem apontar para o mesmo ponto de memoria

    public interface INotificacao //Força a classe que é obrigada a implementar as propiedas, funçoes e metodos (contrato)
    {
         string Descrição {get; set;}
         void Notificar();
    }

    public class NotificacaoCliente : INotificacao
    {
        public string Descrição { get; set; }

        public void Notificar()
        {
            Console.WriteLine("Notificando Cliente");
        }
    }

        public class NotificacaoFuncionario : INotificacao
    {
        public string Descrição { get; set; }

        public void Notificar()
        {
            Console.WriteLine("Notificando Funcionario");
        }
    }
}