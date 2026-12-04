using System;
using System.Collections.Generic;

namespace Shopping_Cart
{
    class Program
    {
        static void Main()
        {
            Console.Clear();

            List<string> products = new List<string>();
            int option;

            Console.WriteLine("Welcome to the TechShop!");
            Console.WriteLine("This is a program that simulates a shopping cart.\n");

            Console.WriteLine("1. Add a product");
            Console.WriteLine("2. Remove a product");
            Console.WriteLine("3. View the shopping cart");
            Console.WriteLine("4. Exit\n");

            Console.Write("What you wanna do today: ");
            option = Convert.ToInt16(Console.ReadLine());

            while(option != 4)
            {
                if(option == 1)
                {
                    int numProd;
                    
                    Console.Write("How many products you wanna add: ");
                    numProd = Convert.ToInt32(Console.ReadLine());

                    for(int i = 0; i < numProd; i++)
                    {
                        Console.Write($"Insira o produto {i + 1}: ");
                        string nome = (Console.ReadLine() ?? string.Empty).Trim();
                        products.Add(nome);
                    }
                } else if(option == 2)
                {
                    int reduceNum;

                    Console.Write("How many products you wanna remove: ");
                    reduceNum = Convert.ToInt32(Console.ReadLine());

                    for(int i = 0; i < reduceNum; i++)
                    {
                        Console.Write($"Insira o produto {i + 1}: ");
                        string nome = (Console.ReadLine() ?? string.Empty).Trim();
                        products.Remove(nome);
                    }
                } else if(option == 3)
                {
                    for()
                    {
                        
                    }
                }

            Console.ReadKey();
        }
        
        }
    }
}