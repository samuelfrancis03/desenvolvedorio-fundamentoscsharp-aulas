namespace Conversores
{
    public class Conversor
    {
        public void ConvertAndParse()
        {
            int numero = int.Parse("1");
            Console.WriteLine(numero);

            int numero2 = Convert.ToInt32("1");
            System.Console.WriteLine(numero2);

            int numero3 = Convert.ToInt32(null); //apenas no convert conseguimos converter o valor nulo para 0
            System.Console.WriteLine(numero3);

            bool verdadeiro = bool.Parse("true");
            System.Console.WriteLine(verdadeiro);

            bool verdadeiro2 = bool.Parse("false");
            System.Console.WriteLine(verdadeiro2);
        }

        public void AulaTryParse()
        {
            string numero = "a";

            if(int.TryParse(numero, out int numeroConvertido)) //Tenta converter, caso não conseguir devolve um valor padrão, '0', tipo.TryParse(variavel, out tipo variavelParaSaida)
            {
                System.Console.WriteLine("Numero convertido com sucesso!");
            }

            System.Console.WriteLine(numeroConvertido);

            
        }
    }
}