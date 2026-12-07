using System;

namespace Random_Greeting
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            Console.WriteLine("Welcome to HiringAliens!");
            Console.WriteLine("This is a program where you have to choose some aliens to your business.");

            string hire = "N";

            while(hire != "Y")
            {
                Console.WriteLine("\n--- Candidate ---\n");
                GenAlien();

                Console.Write("\nDo you wanna hire this alien like a worker?(Y/N): ");
                hire = Console.ReadLine()?.ToUpper() ?? "";
            }

            Console.WriteLine("\nCongrats! You've hired you new alien!\n");
        }

        static void GenAlien()
        {
            Random alienGen = new Random();

            string name = "X-" + alienGen.Next(10, 9999).ToString();

            string[] planets = {"Mars", "Jupiter", "Kyron", "Neptune", "Mercury"};
            string place = planets[alienGen.Next(0, planets.Length)];

            int age = alienGen.Next(50, 500);

            Console.WriteLine($"Hi, my name's {name}!");
            Console.WriteLine($"I'm from {place} and I'm {age} years old.");
        }
    }
}