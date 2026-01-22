namespace Linq
{
    public class Linq
    {
        public void AulaWhere()
        {
            string nomeCompleto = "SAMUEL FRANCIS DA ROCHA ALVES";

            //tipo de busca
            //var resultado = nomeCompleto.Where(p => p == 'A');

            Func<char, bool> filtro = c => c == 'A';
            //var resultado = nomeCompleto.Where(filtro);

            var resultado = from c in nomeCompleto where c == 'E' select c;

            //percorrendo o resultado armazenado pela a busca
            foreach(var letra in resultado)
            {
                System.Console.WriteLine(letra);
            }

            var numeros = new int[] {10, 6, 5, 50, 15, 2};
            var resultadoNum = numeros.Where(p => p >= 10);
            foreach (var numero in resultadoNum)
            {
                System.Console.WriteLine(numero);
            }

        }

        public void AulaOrderBy()
        {
            var numeros = new int[] {10, 6, 5, 50, 15, 2};
            var resultado = numeros.OrderByDescending(p => p);

            foreach (var numero in resultado)
            {
                System.Console.WriteLine(numero);
            }

            var nomes = new string[] {"Samuel", "Rafael", "Eduardo"};
            var resultadoString = nomes.OrderBy(p => p);

            foreach (var nome in resultadoString)
            {
                System.Console.WriteLine(nome);
            }

        }

        public void AulaTake()
        {
            var numeros = new int[] {10, 6, 5, 50, 15, 2};
            var resultado = numeros.Where(p => p > 10).Take(3).OrderBy(p => p);

            foreach (var numero in resultado)
            {
                System.Console.WriteLine(numero);
            }
        }

        public void AulaCount()
        {
            var numeros = new int[] {10, 6, 5, 50, 15, 2};
            
            var resultado = numeros.Count(p => p > 10);

            System.Console.WriteLine(resultado);
            
        }

        public void AulaFisrtAndOrDefault()
        {
            var numeros = new int[] {10, 6, 5, 50, 15, 2};

            //pega o primeiro elemento
            var resultado = numeros.First();
            System.Console.WriteLine(resultado);

            //pega o primeiro elemento de acordo com o filtro
            var resultado2 = numeros.First(p => p > 15);
            System.Console.WriteLine(resultado2);

            //pega o primeiro elemento se exister, ou devolve valor padrão '0'
            var resultado3 = numeros.FirstOrDefault();
            System.Console.WriteLine(resultado3);

            var resultado4 = numeros.FirstOrDefault(p => p > 100);
            System.Console.WriteLine(resultado4);

            //sobrecarga
            var resultado5 = numeros.FirstOrDefault(p => p > 100, -99); //se não encontar o objeto definido no filtro, devolve '-99'
            System.Console.WriteLine(resultado5);


        }

    }
}