using System;
using System.Collections.Generic;

namespace Ord_Noms_Alfa
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            int numEst;

            // Definição número de estudantes para alocar no array
            Console.Write("Insira o número de estudantes: ");
            numEst = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            // Declaração da tipologia e nome da lista, assim como a quantidade de elementos
            string[] nomes = new string[numEst];

            // Inserção dos nomes de cada estudante
            for(int i = 0; i < numEst; i++)
            {
                Console.Write($"Digite o nome do aluno {i + 1}: ");
                nomes[i] = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            Console.WriteLine("\n--- Listagem em ordem alfabética dos estudantes ---");

            // Loop for para a listagem em ordem alfabética dos nomes dos estudantes
            for(int i = 0; i < numEst; i++)
            {
                Array.Sort(nomes);
                Console.Write($"\nNome {i + 1}: {nomes[i]}");
            }

            Console.WriteLine("\n");
        }
    }
}