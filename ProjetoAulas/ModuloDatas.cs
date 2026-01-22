namespace Datas
{
    public class ManipulandoData
    {
        public void AulaDateTime()
        {
            var date1 = new DateTime(2012, 12, 02, 19, 22, 23); //Coloca os parametros passados com o formato DD-MM-YYYY HH:MM:SS  
            var date2 = DateTime.Parse("2022/12/22 19:25:23"); //Converte a string para data
            var date3 = DateTime.Now; //Pega DD-MM-YYYY HH:MM:SS do dia
            var date4 = DateTime.Today; //Pega DD-MM-YYYY
           

            System.Console.WriteLine(date1);
            System.Console.WriteLine(date2);
            System.Console.WriteLine(date3);
            System.Console.WriteLine(date4);

            //formatando data
            System.Console.WriteLine(date1.ToString("yyy-MM-dd HH:mm:ss"));

            var dateOffset1 = new DateTimeOffset(DateTime.Now, new TimeSpan(-3, 0, 0)); //Formato Utc
            System.Console.WriteLine(dateOffset1.LocalDateTime);
            System.Console.WriteLine(dateOffset1.UtcDateTime);
        }

        public void AulaSubtraindoDatas()
        {
            var date1 = DateTime.Now;
            var date2 = DateTime.Parse("2026-01-01");

            var diff = date1 - date2;

            System.Console.WriteLine((int)diff.TotalDays);
            System.Console.WriteLine(diff.TotalDays);
            System.Console.WriteLine(diff.TotalHours);

            var diff2 = date1.Subtract(date2);
            System.Console.WriteLine(diff2.TotalDays);
            System.Console.WriteLine(diff2.TotalHours);
            System.Console.WriteLine((int)diff2.TotalHours);
            
        }

        public void AulaAdicionandoDatas()
        {
            var date1 = DateTime.Now;

            //Adicionando a Dias, Mes e Anos
            System.Console.WriteLine(date1.AddDays(3));
            System.Console.WriteLine(date1.AddMonths(3));
            System.Console.WriteLine(date1.AddYears(2));
            System.Console.WriteLine(date1.AddYears(5).ToString("yyyy-MM-dd HH:mm:ss"));

            //Adicionando a Horas, Minutos e Segundos
            System.Console.WriteLine(date1.AddHours(1));
            System.Console.WriteLine(date1.AddMinutes(10));
            System.Console.WriteLine(date1.AddSeconds(30));
        }
        
        public void AulaRecuperaDiaSemana()
        {
            var date1 = DateTime.Now;

            System.Console.WriteLine(date1.DayOfWeek);
        }

        public void AulaDateOnly()
        {
            var somenteData = new DateOnly(2026, 01, 20);
            var somenteData2 = DateOnly.Parse("2026-01-20");

            System.Console.WriteLine(somenteData);
            System.Console.WriteLine(somenteData2);

        }

        public void AulaTimeOnly()
        {
            var somenteHoras = new TimeOnly(21, 32, 30);
            var somenteHoras2 = TimeOnly.Parse("21:32:30");

            System.Console.WriteLine(somenteHoras);
            System.Console.WriteLine(somenteHoras2);
            System.Console.WriteLine(somenteHoras.ToString("HH:mm:ss"));

        }

    }
}