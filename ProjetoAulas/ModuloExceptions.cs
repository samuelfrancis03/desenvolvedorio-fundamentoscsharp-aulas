namespace Exceptions
{
    
    public class ModuloExceptions
    {
        public void AulaGerandoExceptions()
        {   
            while(true)
            {
                System.Console.Write("Informe um numero:");
                var numero = Console.ReadLine();
                var resultado = 500 / int.Parse(numero);
                Console.WriteLine("Resultado: " + resultado);
            }
        }

        public void AulaTratandoExceptions()
        {   
            while(true)
            {   
                try //tenta executar 
                {
                   System.Console.Write("Informe um numero:");
                    var numero = Console.ReadLine();
                    var resultado = 500 / int.Parse(numero);
                    Console.WriteLine("Resultado: " + resultado); 
                }
                catch(DivideByZeroException exception) //exceção costumizada já da linguagem
                {
                    System.Console.WriteLine("Ocorreu um erro de divisão: " + exception.Message); //mostra a menssage do erro
                    System.Console.WriteLine("Linha do erro: " + exception.StackTrace);
                }
                catch(Exception exception) //se ocorrer alguma exceção apresenta essa mensagem e continua tratando | O parametro captura a exceção
                {
                    System.Console.WriteLine("Ocorreu um erro: " + exception.Message); //mostra a menssage do erro
                    System.Console.WriteLine("Linha do erro: " + exception.StackTrace);
                }
                
            }
        }


    }

}