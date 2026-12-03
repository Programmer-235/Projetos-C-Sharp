// See https://aka.ms/new-console-template for more information

using System;

namespace My_First_Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Console.Title = "My First Program using C#";

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("I'm an AI that will collect all the information that I need to destroy the humankind.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nThat's a joke bro.");
            Console.WriteLine("I'm just a code of a program running on the terminal.");
            Console.WriteLine("\n- Did you like it?");

            Console.ReadLine();

            Console.WriteLine("\n- What's your favorite color?");

            Console.ReadLine();
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nCool! My favorite one is BLUE like the sea. Have a good day!");

            Console.ReadKey();
        }
    }
}
