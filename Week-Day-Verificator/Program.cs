using System;

namespace Day_Verificator
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Console.WriteLine("Welcome to DayVerific!");
            Console.WriteLine("This is a program that show the week day that corresponds to the number.");

            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write("\nInsert a number from 1 to 7:");

            Console.ResetColor();

            Console.Write(" ");
            int numday = Convert.ToInt32(Console.ReadLine());

            switch (numday)
            {
                case 1:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nIt's Sunday.");
                    break;
                case 2:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\nIt's Monday.");
                    break;
                case 3:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("\nIt's Tuesday.");
                    break;
                case 4:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nIt's Wednesday.");
                    break;
                case 5:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\nIt's Thursday.");
                    break;
                case 6:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("\nIt's Friday.");
                    break;
                case 7:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nIt's Saturday.");
                    break;
                default:
                    Console.WriteLine("\nEnter a valid number.");
                    break;
            }

            Console.WriteLine();
        }
    }
}