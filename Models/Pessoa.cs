using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C_.Models //Referencia as pastas que foi guardada a classe
{
    public class Pessoa
    {
        public string Nome { get; set; } //Atributo - tipo string pq é um conjunto/cadeia de caracteres
        public int Idade { get; set; } //Atributo

        public void Apresentar() //Método ou função, tem parênteses
        {
            //Dentro do método vem as ações
            Console.WriteLine($"Olá, meu nome é {Nome}, eu tenho {Idade} anos."); //Dentro do método vem o parâmetro
        }
    }
}