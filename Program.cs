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