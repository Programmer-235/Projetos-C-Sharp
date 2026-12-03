using System;

namespace Rolling_Die
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Random DieNum = new Random();

            int roll = 0;
            int attempts = 0;

            Console.WriteLine("Welcome to the Die Simulator!");
            Console.WriteLine("This is a program that simulates a die.");

            Console.WriteLine("\nPress enter to roll and take a number: \n");
            
            while(roll != 6)
            {
                Console.ReadKey();

                roll = DieNum.Next(1, 7);
                Console.WriteLine($"You rolled: {roll}.");
                attempts++;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nYou took {attempts} attempts to get a 6.\n");
        }
    }
}