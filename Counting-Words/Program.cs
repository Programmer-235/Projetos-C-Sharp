using System;

namespace Counting_Words
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Console.WriteLine("Welcome to the WordCounter!");
            Console.WriteLine("This is a program that count and show the number of words in a sentence.");

            Console.Write("\nInsert a sentence: ");
            string sentence = (Console.ReadLine() ?? string.Empty).Trim();

            int numWords = CountWords(sentence);

            Console.WriteLine($"This sentence has {numWords} {(numWords == 1 ? "word" : "words")}.\n");

            Console.WriteLine("Press any key to finish...");
            Console.ReadKey();

            Console.WriteLine();
        }

        static int CountWords(string sentence)
        {
            if(string.IsNullOrWhiteSpace(sentence))
            {
                return 0;
            }
            
            int numWords = sentence.Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;
            return numWords;
        }
    }
}