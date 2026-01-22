using Cadastro;
//AulaClasses();
//AulaPropLeitura();
//AulaHeranca();
//AulaClasseSelada();
//AulaClasseAbstrata();
//AulaRecord();
//AulaInterface();
//Conversores();
//TrabalhandoComStrings();
//TrabalhandoComDatas();
//TrabalhandoComExceptions();
//TrabalhandoComArquivos();
TrabalhandoComLinq();


static void AulaClasses()
{
    var resultado = Cadastro.Calculos.SomarNumeros(2,3);

    var produto = new Cadastro.Produto();
    produto.SetId(1);
    produto.Descricao = "Teclado";

    produto.ImprimirDescricao();
    Console.WriteLine(produto.GetId());

    Console.WriteLine(resultado);
}

static void AulaPropLeitura()
{
    var produto = new Cadastro.Produto();
    produto.Descricao = "Mouse";
    Console.WriteLine(produto.Estoque);

}

static void AulaHeranca()
{
    /*
    var pessoaFisica = new Cadastro.PessoaFisica();
    pessoaFisica.Id = 1;
    pessoaFisica.Endereco = "Endereco Teste";
    pessoaFisica.Cidade = "Cidade Teste";
    pessoaFisica.Cep = "123456789";
    pessoaFisica.CPF = "12345678910";

    pessoaFisica.ImprimirDados();
    pessoaFisica.ImprimirCpf();
    */

    var funcionario = new Cadastro.Funcionario();
    funcionario.Id = 10;
    funcionario.Endereco = "Endereco Teste";
    funcionario.Cidade = "Cidade Teste";
    funcionario.Cep = "123456789";
    funcionario.CPF = "12345678910";

    funcionario.ImprimirDados();
    funcionario.ImprimirCpf();
}

static void AulaClasseSelada()
{
    var configuracao = new Cadastro.Configuracao
    {
        Host = "localhost"
    };

    Console.WriteLine(configuracao.Host);
}

static void AulaClasseAbstrata()
{
    var cachorro = new Cadastro.Cachorro();
    cachorro.Nome = "Dog";
    cachorro.ImprimirDados();
    
}

static void AulaRecord()
{
    var curso1 = new Cadastro.Curso (1, "Curso");
    var curso2 = curso1 with { Descricao = "Teste Novo"}; //Definindo um novo objeto copiando do curso1, alterando apenas a prop Descrição

    Console.WriteLine(curso1 == curso2);

}

static void AulaInterface()
{
    var notificacaoCliente = new Cadastro.NotificacaoCliente();
    notificacaoCliente.Notificar();

    Cadastro.INotificacao notificacao = new Cadastro.NotificacaoFuncionario();
    notificacao.Notificar();
}

static void Conversores()
{
    var conversores = new Conversores.Conversor();
    conversores.ConvertAndParse();

    System.Console.WriteLine("");

    conversores.AulaTryParse();
}

static void TrabalhandoComStrings()
{
    var trabalhandoComStrings = new Strings.TrabalhandoComStrings();
    //trabalhandoComStrings.ConverterMinusculas();
    //trabalhandoComStrings.ConverterMaiusculas();
    //trabalhandoComStrings.AulaSubstring();
    //trabalhandoComStrings.AulaRange();
    //trabalhandoComStrings.AulaContains();
    //trabalhandoComStrings.AulaTrim();
    //trabalhandoComStrings.AulaStartEndWith();
    //trabalhandoComStrings.AulaReplace();
    trabalhandoComStrings.AulaLength();
}

static void TrabalhandoComDatas()
{
    var trabalhandoComDatas = new Datas.ManipulandoData();
    //trabalhandoComDatas.AulaDateTime();
    //trabalhandoComDatas.AulaSubtraindoDatas();
    //trabalhandoComDatas.AulaAdicionandoDatas();
    //trabalhandoComDatas.AulaRecuperaDiaSemana();
    //trabalhandoComDatas.AulaDateOnly();
    trabalhandoComDatas.AulaTimeOnly();


}

static void TrabalhandoComExceptions()
{
    var trabalhandoComExceptions = new Exceptions.ModuloExceptions();
    //trabalhandoComExceptions.AulaGerandoExceptions();
    trabalhandoComExceptions.AulaTratandoExceptions();
}

static void TrabalhandoComArquivos()
{
    var trabalhandoComArquivos = new Arquivos.Arquivos();
    //trabalhandoComArquivos.AulaCriandoArquivo();
    //trabalhandoComArquivos.AulaLendoArquivo();
    trabalhandoComArquivos.AulaExcluirArquivo();
}

static void TrabalhandoComLinq()
{
    var trabalhandoComLinq = new Linq.Linq();
    //trabalhandoComLinq.AulaWhere();
    //trabalhandoComLinq.AulaOrderBy();
    //trabalhandoComLinq.AulaTake();
    //trabalhandoComLinq.AulaCount();
    trabalhandoComLinq.AulaFisrtAndOrDefault();
}

static void TesteParaOCommit()
{
    
}