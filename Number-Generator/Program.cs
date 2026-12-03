using System;

namespace Rolling_Dice
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Random GenNum = new Random();

            int roll1 = -1;
            int roll2 = 0;

            int attempts = 0;

            Console.WriteLine("Press enter to roll the dice.");

            while(roll1 != roll2)
            {
                Console.ReadKey();

                roll1 = GenNum.Next(1, 7);
                roll2 = GenNum.Next(1, 7);

                Console.WriteLine("\nYou rolled: " + roll1);
                Console.WriteLine("You rolled: " + roll2);
                attempts++;
            }

            Console.WriteLine($"\nYou got {attempts} attempts to get equal numbers.");
        }
    }
}