using System.Collections;
/*
<! ----------- ESTRUTURA DE DADOS ----------- !>
<! ----------- ESTRUTURA DE CONTROLE ----------- !>
*/


/*
int numero1 = 1;
var numero2 = 2;

//Definindo variaveis
Console.WriteLine("Primeiro progama");

//Inteiro
int idade = 33;
Console.WriteLine(idade);

//String
string nomePessoa = "Samuel Francis";
Console.WriteLine(nomePessoa); 

//Numeros com casas decimais
decimal valor = 200.99m;
Console.WriteLine(valor); 

double valorDouble = 200.99;
Console.WriteLine(valorDouble);
 
float valorFloat = 200.99f;
Console.WriteLine(valorFloat); 

//Variavel
var idadeNova = 34;

//Caratere
char flag = 'Y';
Console.WriteLine(flag);

//Boleano
bool ativo = true;
Console.WriteLine(ativo);

//Constante
const string descricao = "Curso CSHARP";
Console.WriteLine(descricao);
*/


/*
//Operadores aritimeticos
var soma = numero1 + numero2;
System.Console.WriteLine(soma);

var subtracao = numero1 - numero2;
System.Console.WriteLine(subtracao);

var multiplicacao = numero1 * numero2;
System.Console.WriteLine(multiplicacao);

var divisao = numero1 / numero2;
System.Console.WriteLine(divisao);
*/

/*
//Operadores relacionais
bool igual = numero1 == numero2;
Console.WriteLine(igual);

bool maior = numero1 > numero2;
Console.WriteLine(maior);

bool menor = numero1 < numero2;
Console.WriteLine(menor);

bool maiorOuIgual = numero1 >= numero2;
Console.WriteLine(maiorOuIgual);

bool menorOuIgual = numero1 <= numero2;
Console.WriteLine(menorOuIgual);

bool diferente = numero1 != numero2;
Console.WriteLine(diferente);
*/

/*
//Operadores lógicos
bool valido = numero2 > numero1 && 6 > 7;
Console.WriteLine(valido);

bool valido2 = numero2 > numero1 || 6 > 7;
Console.WriteLine(valido2);

bool valido3 = !(numero2 > 1);
Console.WriteLine(valido3);
*/

/*
//Operador ternário
bool ativo = false;
string status = ativo == true ? "Cadastro Ativo" : "Cadastro Inativo";
Console.WriteLine(status);
*/

/*
//Função
string NomeCompleto()
{
    string primeiroNome = "Samuel";
    string segundoNome = "Francis";
    return primeiroNome + " " + segundoNome; 
}

int SomaValores()
{
    return 8 + 2;

}

void Escrever()
{
    var nome = NomeCompleto();
    var soma = SomaValores();

    Console.WriteLine(nome);
    Console.WriteLine(soma);
}

Escrever();

//Função com parametros
int SomaValores(int a, int b)
{
    return a + b;
}

var soma = SomaValores(3, 5);
Console.WriteLine(soma);

string NomaEIdade(string nome, int idade)
{
    return "Meu nome é " + nome + " e tenho " + idade + " anos";
}


var nome = NomaEIdade("Samuel", 23);
Console.WriteLine(nome);
*/

/*
//Estrutura de dados
//ArrayList
var arrayList = new ArrayList();
arrayList.Add(1); //0
arrayList.Add("Samuel"); //1
arrayList.Add(true); //2

//Console.WriteLine(arrayList[0]); //acesso por indice

arrayList.RemoveAt(1);
//arrayList.Clear();

foreach(var item in arrayList)
{
    Console.WriteLine(item);
}


//Array Tipado
var arrayTipadoNumero = new int[3] {1, 2, 3};
arrayTipadoNumero[0] = 5;
arrayTipadoNumero[1] = 5;
arrayTipadoNumero[2] = 10;

//Array.Resize(ref arrayTipadoNumero, 100); //Aumenta o tamanho do array
//arrayTipadoNumero[10] = 100;

foreach(var item in arrayTipadoNumero)
{
    Console.WriteLine(item);
}


var arrayTipadoString = new string[2] {"Samuel", "Francis"};

foreach(var item in arrayTipadoString)
{
    Console.WriteLine(item);
}

//Lista Genérica
var lista = new List<string>(10) 
{
    "Samuel",
    "Francis",
};

lista.Add("da Rocha");
lista.Add("Curso");

var nome = lista[0];
Console.WriteLine(nome);

lista.RemoveAt(1);

foreach (var item in lista)
{
    Console.WriteLine(item);
}

//Dicionário 
var dicionario = new Dictionary<int, string>()
{
    {5, "Teste"},
    {6, "Teste 6"},
};
dicionario.Add(100, "Samuel");
dicionario[50] = "Curso";

var nome = dicionario[50];
Console.WriteLine(nome);

foreach (var item in dicionario)
{
    Console.Write(item.Key + " - ");
    Console.WriteLine(item.Value);
}

//Queue(Fila)
//First In - First Out

var queue = new Queue<string>();
queue.Enqueue("Samuel"); //Empilhar
queue.Enqueue("Francis");

// var nome = queue.Peek(); //pega o primeiro elemento idependente da chamada
// var nome1 = queue.Peek();

var nome = queue.Dequeue(); //Desempilha os elementos na ordem
var nome1 = queue.Dequeue(); 

Console.WriteLine(nome);
Console.WriteLine(nome1);

//Stack(Pilha)

var stack = new Stack<string>();
stack.Push("Samuel"); //Empilhar elementos
stack.Push("Almeida"); 

var nome = stack.Pop(); //Desempilha os elementos
var nome1 = stack.Pop();
Console.WriteLine(nome);
Console.WriteLine(nome1);

/*
foreach(var item in stack)
{
    Console.WriteLine(item);
}
*/

/*
//Estrutura de Controle
//IF - ELSE IF - ELSE

var diaDaSemana = 0;
var diaDeTrabalho = false;

if(diaDaSemana == 0 && diaDeTrabalho)
{
    Console.WriteLine("Hoje é Domingo");
}
else if(diaDaSemana == 0 && diaDeTrabalho == false)
{
    Console.WriteLine("Hoje é Domingo, mas não é dia de trabalho");
}
else
{
    Console.WriteLine("Hoje não é Domingo");
}


var diaSemana = 0;

if(diaSemana == 0)
{
    Console.WriteLine("Hoje é Domingo");
}
else if(diaSemana == 1)
{
    Console.WriteLine("Hoje é Segunda");
}
else if(diaSemana == 2)
{
    Console.WriteLine("Hoje é Terça");
}
else if(diaSemana == 3)
{
    Console.WriteLine("Hoje é Quarta");
}
else if(diaSemana == 4)
{
    Console.WriteLine("Hoje é Quinta");
}else if(diaSemana == 5)
{
    Console.WriteLine("Hoje é Sexta");
}
else if(diaSemana == 6)
{
    Console.WriteLine("Hoje é Sabado");
}
else
{
    Console.WriteLine("Dia da semana invalido");
}

//Switch
var diaDaSemana = 6;

switch(diaDaSemana)
{
    case 0:
        Console.WriteLine("Hoje é Domingo");
        break;
    case 1:
        Console.WriteLine("Hoje é Segunda");
        break;
    case 2:
        Console.WriteLine("Hoje é Terça");
        break;
    case 3:
        Console.WriteLine("Hoje é Quarta");
        break;
    case 4:
        Console.WriteLine("Hoje é Quinta");
        break;
    case 5:
        Console.WriteLine("Hoje é Sexta");
        break;
    case 6:
        Console.WriteLine("Hoje é Sabado");
    break;
    default:
        Console.WriteLine("Dia da semana invalido");
        break;
}

//FOR
var lista =  new List<string>() {"Samuel", "Curso", "Csharp"};

for(int i = 0; i < lista.Count; i++)
{
    var nome = lista[i];
    Console.WriteLine(nome);
}

//FOREACH
var lista =  new List<string>() {"Samuel", "Curso", "Csharp"};

foreach(var item in lista)
{
    Console.WriteLine(item);
}


//WHILE
var i = 3;
while(i < 2)
{
   Console.WriteLine("var i: " + i);
   i++;
}

//DO WHILE
var j = 3;

do
{
    Console.WriteLine("var j: " + j);
    j++;    
}
while(j < 2);


//BREAK - CONTINUE

var i = 0;
while(i < 5)
{
    if (i < 2)
    {
      Console.WriteLine("Continuando...");
      i++;  
      continue; //força que o loop volte ao inicio (reinicio) 
    }

   Console.WriteLine("var i: " + i);
   i++;

   if (i == 2)
    {
       Console.WriteLine("Valor de i é igual a 2");
       break; //força que o while seja interrompido. 
    }
}
*/