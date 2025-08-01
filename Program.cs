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

