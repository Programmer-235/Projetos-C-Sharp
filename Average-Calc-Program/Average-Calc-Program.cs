// See https://aka.ms/new-console-template for more information
using System;

namespace AverageCalc
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            // Definição das variáveis para o armazenamento dos números
            double n1;
            double n2;
            double n3;

            // Enunciados para a inserção
            Console.Write("Input the first number: ");
            n1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Input the second number: ");
            n2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Input the third number: ");
            n3 = Convert.ToDouble(Console.ReadLine());

            // Modelagem variável da média
            double result;

            result = (n1 + n2 + n3) / 3;

            // Exposição do resultado final
            Console.WriteLine("\nThe average between these numbers is " + Math.Round(result, 2));
        }
    }
}
