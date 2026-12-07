using System;
using System.Collections.Generic;

namespace Shopping_Cart
{
    class Program
    {
        static List<string> products = new List<string>();

        static void Main()
        {
        
            while(true)
            {
                Console.Clear();

                Console.WriteLine("Welcome to the TechShop!");
                Console.WriteLine("This is a program that simulates a shopping cart.");

                Console.WriteLine("\n--- TechShop Shopping Cart ---");

                Console.WriteLine("\n1. Add a product");
                Console.WriteLine("2. Remove a product");
                Console.WriteLine("3. View the shopping cart");
                Console.WriteLine("4. Exit\n");

                Console.Write("What you wanna do today: ");

                if(!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("\nInvalid option. Please press any key to try again and choose a number between 1 and 4.");
                    Console.ReadKey();
                    continue;
                }

                switch(option)
                {
                    case 1:
                        Console.Write("\nHow many products you wanna add: ");
                        if(int.TryParse(Console.ReadLine(), out int numProd) && numProd > 0)
                        {

                            Console.WriteLine("\n--- Adding Items ---\n");

                            for(int i = 0; i < numProd; i++)
                            {
                                Console.Write($"Insert the name of the product {i + 1} to add: ");
                                string nome = (Console.ReadLine() ?? string.Empty).Trim();
                                
                                if(!string.IsNullOrEmpty(nome))
                                {
                                    products.Add(nome);
                                    Console.WriteLine($"-> '{nome}' added!\n");
                                }
                            }

                            Console.WriteLine("Items added successfully! Press any key to proceed...");
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid number. Press any key to return to the menu...");
                        }

                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("\nHow many products you wanna remove: ");
                        if(int.TryParse(Console.ReadLine(), out int reduceNum) && reduceNum > 0)
                        {
                            Console.WriteLine("\n--- Removing Items ---\n");

                            for(int i = 0; i < reduceNum; i++)
                            {
                                Console.Write($"Enter the name of the product {i + 1} to remove: ");
                                string nome = (Console.ReadLine() ?? string.Empty).Trim();

                                if(!string.IsNullOrEmpty(nome))
                                {
                                    if(products.Remove(nome))
                                    {
                                        Console.WriteLine($"-> '{nome}' successfully removed!\n");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"X - '{nome}' not found in the cart.\n");
                                    }
                                }
                            }

                            Console.WriteLine("Finished removing the items of the cart. Press any key to return to the menu...");
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid number. Press any key to return to the menu...");
                        }

                        Console.ReadKey();
                        break;
                
                    case 3:
                        // Chamando um método separado para manter a estrutura limpa
                        ViewCart();
                        break;

                    case 4:
                        Console.Write("\nDo you really wanna exit? (Y/N): ");
                        string answer = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                        if(answer == "Y")
                        {
                            Console.WriteLine("\nLogging out...\n");
                            return;
                        }
                        else if(answer == "N")
                        {
                            Console.WriteLine("\nPress any key to return to the menu...");
                            Console.ReadKey();
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid character. Press any key to try again.");
                            Console.ReadKey();
                            continue;
                        }

                    default:
                        Console.WriteLine("\nOption out of range. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }

        }

        static void ViewCart()
        {
            Console.WriteLine("\n--- Shopping Cart Products ---\n");

            if(products.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
            }
            else
            {
                for(int i = 0; i < products.Count; i++)
                {
                    Console.WriteLine($"Product {i + 1}: {products[i]}");
                }
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}