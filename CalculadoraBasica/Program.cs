using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraBasica
{
    internal class Program
    {

        enum Opcao {Soma=1, Subtração, Multiplicação, Divisão}
        static void Main(string[] args)
        {
            Console.WriteLine("Escolha umas das opções abaixo: ");
            Console.WriteLine("1-Soma\n2-Subtração\n3-Multiplicação\n4-Divisão");
            int index = int.Parse(Console.ReadLine());

            Opcao Opcaoselecionada = (Opcao)index;

            switch (Opcaoselecionada)
            {
                case Opcao.Soma:
                    
                    Console.WriteLine("Digite um numero: ");
                    int soma1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Digite outro numero: ");
                    int soma2 = int.Parse(Console.ReadLine());

                    int somares = Soma.soma(soma1, soma2);

                    Console.WriteLine($"{soma1} + {soma2} = {somares}");

                    break;
                case Opcao.Subtração:

                    Console.WriteLine("Digite um numero: ");
                    int sub1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Digite outro numero: ");
                    int sub2 = int.Parse(Console.ReadLine());

                    int subres = Subtracao.subtracao(sub1, sub2);

                    Console.WriteLine($"{sub1} - {sub2} = {subres}");

                    break;
                case Opcao.Multiplicação:

                    Console.WriteLine("Digite um numero: ");
                    int mult1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Digite outro numero: ");
                    int mult2 = int.Parse(Console.ReadLine());

                    int multres = Multiplicacao.multiplicacao(mult1, mult2);

                    Console.WriteLine($"{mult1} x {mult2} = {multres}");

                    break;
                case Opcao.Divisão:

                    Console.WriteLine("Digite um numero: ");
                    int div1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Digite outro numero: ");
                    int div2 = int.Parse(Console.ReadLine());

                    float divres = Divisao.divisao(div1, div2);

                    Console.WriteLine($"{div1} : {div2} = {divres}");

                    break;
            }

        }
    }
}
