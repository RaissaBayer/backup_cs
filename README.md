Para criar um arquivo padrão C# o comando utilizado foi:
dotnet new console

as classes tem atributos e métodos (são ações ou funções, tem parênteses) , dentro do método tem o parâmetro ou argumento

## para rodar o código utilize o comando dotnet run

\n representa quebra de linha dentro das aspas

- Convenções
variável é camelCase
o restante declara como PascalCase 
o nome do arquivo que contém a classe é sempre o nome da classe
o _ é o único caractere aceitável em variável, no início da palavra ou no meio

CÓDIGOS DE TESTE:

// Utilizando a classe, para referenciar utilizamos o nome dado no namespace
using C_.Models;
Pessoa pessoa1 = new Pessoa(); // ou C_.Models.Pessoa pessoa1 = new C_.Models.Pessoa(); assim sem usar o using antes
//Atribuindo valores a variável criada
pessoa1.Nome = "Raissa";
pessoa1.Idade = 25;
//Utilizando esses valores:
pessoa1.Apresentar();

// CRIANDO VARIÁVEIS (tem tipo e nome):
string apresentacao = "Olá, tudo bem?";
int quantidade = 1;
double altura = 1.80;
decimal preco = 1.80M; //trabalha sempre com a quantidade de decimais colocada (não ignora os zeros a direita da decimal)
bool condicao = true;
// ALTERANDO O VALOR DA VARIÁVEL / sobrescrevendo valores
apresentacao = "Testando";
quantidade = 10;
Console.WriteLine(apresentacao);
Console.WriteLine("Valor da variável quantidade: " + quantidade);
Console.WriteLine("Valor da variável altura: " + altura);
Console.WriteLine("Valor da variável preço: " + preco);
Console.WriteLine("Valor da variável condição: " + condicao);

using System.Data;
DateTime dataAtual = DateTime.Now; //pega a data e hora atual da máquina que está executando e guarda na variável
DateTime dataAtualMais5 = dataAtual.AddDays(5); //adiciona 5 dias a partir da data atual (daria pra colocar esse .AddDays em cima tbm depois de DateTime.Now.AddDays(5))
Console.WriteLine("Data: " + dataAtual);
Console.WriteLine("Data: " + dataAtualMais5);
Console.WriteLine("Data: " + dataAtual.ToString("dd/MM/yyyy")); //Representando só a data, sem horário
Console.WriteLine("Data: " + dataAtual.ToString("dd/MM/yyyy HH:mm"));
Console.WriteLine("Data: " + dataAtual.ToString("HH:mm"));

//OPERADORES DE ATRIBUIÇÃO
int a = 10;
int b = 20;
int c = a + b;
c += 5; // c = c + 5;
c -= 5; // c = c - 5;
c *= 5; // c = c * 5;
c /= 5; // c = c / 5;
Console.WriteLine(c);

// CAST - CASTING (conversão de um tipo para outro)
int d = Convert.ToInt32("5");
Console.WriteLine(d);
int e = int.Parse("5"); //faz o mesmo que o de cime, converte tipo string para inteiro 32 bits
Console.WriteLine(e);
// cuidado! se houver letra o código da erro nessa conversão para inteiro - precisa tratar o erro antes, verificando se é possível a conversão

//DIFERENÇA DO PARSE OU CONVERT
// tratamento de valores nulos (vazios)
int f = Convert.ToInt32(null); //converte null para 0, é melhor usar esse para não parar a aplicação, para não dar erro
Console.WriteLine(f);
int g = int.Parse(null); //não funciona esse código, pois não aceita valor nulo

//CONVERSÃO DE STRING
string h = "5"; //string tem que vir com aspas duplas
int inteiro = 5;
string i = inteiro.ToString(); //classe .ToString() tem em tudo, não tem Parse, não utilize o Convert para converter valores para string
Console.WriteLine(i);

// CAST IMPLÍCITO - não precisa usar a conversão diretamente
int a = 5;
double b = a; //está fazendo um cast implícito, faz a conversão automaticamente, os valores do inteiro(32) cabem no double(64)
Console.WriteLine(b);
long c = 5;
//int d = c; //agora dá erro porque o inteiro não tem todos os valores que o long tem, o long pode ter valor maior do que o int suporta, então deve fazer:
int d = Convert.ToInt32(c);
Console.WriteLine(d);

//CONVERSÃO DE MANEIRA SEGURA
string a = "15";
int b = 0;
int.TryParse(a, out b); //tenta converter o valor de a para b, caso dê erro ele retorna o valor de b
Console.WriteLine(b);
//posso também criar a variável dentro do tryparse e será a saída padrão que é 0:
int.TryParse(a, out int c); //nesse caso não declarei a variável antes, ela foi criada aqui dentro
Console.WriteLine(c);

//OPERADORES CONDICIONAIS
int quantidadeEmEstoque = 10;
int quantidadeCompra = -0;
bool possivelVenda = quantidadeCompra > 0 && quantidadeEmEstoque >= quantidadeCompra;
Console.WriteLine($"Quantidade em estoque: {quantidadeEmEstoque}");
Console.WriteLine($"Quantidade Compra: {quantidadeCompra}");
Console.WriteLine($"É possível realizar a venda? {possivelVenda}"); //retorna booleano
if (quantidadeCompra == 0)
{
    Console.WriteLine("Venda Inválida.");
}
else if (possivelVenda)
{
    Console.WriteLine("Venda Realizada.");
}
else
{
    Console.WriteLine("Desculpe, não temos no estoque.");
}

Console.WriteLine("Digite uma letra: ");
string letra = Console.ReadLine();
switch (letra)
{
    case "a":
    case "e":
    case "i":
    case "o":
    case "u":
        Console.WriteLine("É uma vogal.");
        break;
    default:
        Console.WriteLine("Não é uma vogal.");
        break;
}
// if (letra == "a" || letra == "e" || letra == "i" || letra == "o" || letra == "u")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else
// {
//     Console.WriteLine("Não é uma vogal.");
// }


// OPERADORES LÓGICOS
// operador OR (pipe, ||)
bool maiorDeIdade = true;
bool possuiAutorizacaoDoResponsavel = false;
if (maiorDeIdade || possuiAutorizacaoDoResponsavel)
{
    Console.WriteLine("Entrada Liberada.");
}
else
{
    Console.WriteLine("Entrada não liberada.");
}
// operador AND (&&)
bool possuiPresencaMin = true;
double media = 7.5;
if (possuiPresencaMin && media >= 7)
{
    Console.WriteLine("Aprovado");
}
else
{
    Console.WriteLine("Reprovado");
}
// operador NOT (!)
bool choveu = false;
bool estaTarde = false;
if (!choveu && !estaTarde)
{
    Console.WriteLine("Vou pedalar");
}
else
{
    Console.WriteLine("Vou pedalar outro dia");
}


- CALCULADORA
using C_.Models;
Calculadora calc = new Calculadora();
calc.Somar(10, 30);
calc.Subtrair(10, 30);
calc.Multiplicar(10, 30);
calc.Divisao(2, 2);
calc.Potencia(2, 3);
calc.Seno(30);
calc.Cosseno(30);
calc.Tangente(30);
calc.RaizQuadrada(16);
int numeroIncremento = 10;
Console.WriteLine("Incrementando o 10");
numeroIncremento++;  // Igual a numeroIncremento = numeroIncremento + 1;
Console.WriteLine(numeroIncremento);
int numeroDecremento = 20;
Console.WriteLine("Decrementando o 20");
numeroDecremento--;  // Igual a numeroDecremento = numeroDecremento - 1;
Console.WriteLine(numeroDecremento);

int numero = 10;
// ESTRUTURA DE REPETIÇÃO FOR
for (int contador = 0; contador <= 10; contador++)
{
    Console.WriteLine($"{numero} * {contador} = {numero * contador}");
}

int numero = 10;
int contador = 0;
// ESTRUTURA DE REPETIÇÃO WHILE
while (contador <= 10)
{
    Console.WriteLine($"{numero} * {contador} = {numero * contador}");
    contador++;
}
o comando break também para o while em qualquer momento do código

int soma = 0, numero = 0;
// ESTRUTURA DE REPETIÇÃO DO WHILE
do
{
    Console.WriteLine("Digite um número (0 para parar): ");
    numero = Convert.ToInt32(Console.ReadLine());
    soma += numero;
} while (numero != 0); //como escrever diferente
Console.WriteLine($"A soma dos números digitados é {soma}");


string opcao;
while (true)
{
    Console.WriteLine("Digite a sua opção: ");
    Console.WriteLine("1 - Cadastrar cliente");
    Console.WriteLine("2 - Buscar cliente");
    Console.WriteLine("3 - Apagar cliente");
    Console.WriteLine("4 - Encerrar");
    opcao = Console.ReadLine();
    switch (opcao)
    {
        case "1":
            Console.WriteLine("Cadastro de cliente");
            break;

        case "2":
            Console.WriteLine("Busca de cliente");
            break;

        case "3":
            Console.WriteLine("Apagar cliente");
            break;

        case "4":
            Console.WriteLine("Encerrar");
            Environment.Exit(0);
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;

    }
}