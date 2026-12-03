using System;

namespace Secret_Number
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Random UnkNum = new Random();
            int TriedNum;
            int attempts = 0;

            Console.WriteLine("Welcome to S3cr3tNum!");
            Console.WriteLine("This is a program where you have to desvend the unknown number.");

            int SecNum = UnkNum.Next(0, 51);

            Console.Write("\nInsert a number between 0 and 50: ");
            TriedNum = Convert.ToInt32(Console.ReadLine());

            while(TriedNum != SecNum)
            {
                if(TriedNum < SecNum)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("\nTry again! The number is higher than the secret one: ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\nTry again! The number is lower than the secret one: ");
                }

                Console.ResetColor();
                TriedNum = Convert.ToInt32(Console.ReadLine());
                attempts++;
            }

            Console.WriteLine($"\nYou took {attempts} attempts to identify the secret number, which's {SecNum}!\n");
        }
    }
}