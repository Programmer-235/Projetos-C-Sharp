using System;

namespace CalcSolve
{
    class Program
    {
        static void Main()
        {
            Console.Clear();
            
            Console.WriteLine("Welcome to CalcSolve!");
            Console.WriteLine("In this program, some operations will appear you to solve.");

            int score = 0;

            // Cálculos
            Console.Write("\n12 x 5 - 15 = ");
            int result1 = Convert.ToInt32(Console.ReadLine());

            // Verificação
            if (result1 == 45)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong.");
            }

            Console.ResetColor();

            Console.Write("\n23 x 6 / 2 = ");
            int result2 = Convert.ToInt32(Console.ReadLine());

            if (result2 == 69)
            {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Correct!");
                    score++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong.");
            }

            Console.ResetColor();

            Console.Write("\n45 - 15 x 32 = ");
            int result3 = Convert.ToInt32(Console.ReadLine());

            if (result3 == -435)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Wrong.");
            }

            Console.ResetColor();

            Console.WriteLine($"\nYou got like the Final Score: {score}/3");
            Console.WriteLine();
        }
    }
}
