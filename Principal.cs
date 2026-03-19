using System;
namespace Calculadora
{
    class Program
    {
        public static void Main()
        {
            float numero1, numero2, resultado;
            int operacao;

            Console.WriteLine ("============ Calculadora ============");
            Console.WriteLine ("\nDigite qual operação você deseja utilizar: ");
            Console.WriteLine ("\n1 - Somar");
            Console.WriteLine ("2 - Substrair");
            Console.WriteLine ("3 - Multiplicação");
            Console.WriteLine ("4 - Divisão\n");
            operacao = int.Parse(Console.ReadLine());

            switch (operacao)
            {
                case 1:

                Console.WriteLine ("\n============ Soma ============");
                Console.WriteLine ("\nDigite o primeiro número: ");
                numero1 = float.Parse(Console.ReadLine());
                Console.WriteLine ("Digite o segundo número: ");
                numero2 = float.Parse(Console.ReadLine());
                resultado = numero1 + numero2;
                Console.WriteLine ("\nSeu resultado é: "+resultado);
                break;

                case 2:

                Console.WriteLine ("\n============ Subtração ============");
                Console.WriteLine ("\nDigite o primeiro número: ");
                numero1 = float.Parse(Console.ReadLine());
                Console.WriteLine ("Digite o segundo número: ");
                numero2 = float.Parse(Console.ReadLine());
                resultado = numero1 - numero2;
                Console.WriteLine ("\nSeu resultado é: "+resultado);
                break;

                case 3:

                Console.WriteLine ("\n============ Multiplicação ============");
                Console.WriteLine ("\nDigite o primeiro número: ");
                numero1 = float.Parse(Console.ReadLine());
                Console.WriteLine ("Digite o segundo número: ");
                numero2 = float.Parse(Console.ReadLine());
                resultado = numero1 * numero2;
                Console.WriteLine ("\nSeu resultado é: "+resultado);
                break;

                case 4:

                Console.WriteLine ("\n============ Divisão ============");
                Console.WriteLine ("\nDigite o primeiro número: ");
                numero1 = float.Parse(Console.ReadLine());
                Console.WriteLine ("Digite o segundo número: ");
                numero2 = float.Parse(Console.ReadLine());
                resultado = numero1 / numero2;
                Console.WriteLine ("\nSeu resultado é: "+resultado);
                break;

                default:
                break;
            }
        }
    }
}