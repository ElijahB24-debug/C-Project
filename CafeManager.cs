using System;
using System.Collections.Generic;
using System.IO;

class CafeManager
{
    static Dictionary<string, double> drinks = new Dictionary<string, double>()
    {
        {"Latte", 3.50},
        {"Espresso", 6.00},
        {"Frappuccino", 5.50}
    };

    static Dictionary<string, int> cart = new Dictionary<string, int>();
    static string cartFile = "cart.txt";
    static double taxRate = 0.095; 

    static void Greeting()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("        Welcome to Campus Cafe!       ");
        Console.WriteLine("======================================");
        Console.WriteLine($"     Sales Tax Rate: {taxRate * 100}%");
        Console.WriteLine("======================================");
        LoadCart();
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== MENU ===");
        foreach (var item in drinks)
        {
            Console.WriteLine($"{item.Key}: ${item.Value:F2}");
        }
    }

    static void ViewCart()
    {
        Console.WriteLine("\n=== CURRENT CART ===");
        if (cart.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        double total = 0;
        foreach (var item in cart)
        {
            double price = drinks[item.Key];
            double subtotal = price * item.Value;
            total += subtotal;
            Console.WriteLine($"{item.Key} x{item.Value} = ${subtotal:F2}");
        }

        Console.WriteLine($"Total so far: ${total:F2}");
    }

    static void AddItem()
    {
        Console.Write("Enter drink name: ");
        string name = Console.ReadLine().Trim();

        if (!drinks.ContainsKey(name))
        {
            Console.WriteLine("That drink is not on the menu.");
            return;
        }

        Console.Write("Enter quantity: ");
        if (int.TryParse(Console.ReadLine(), out int qty) && qty > 0)
        {
            if (cart.ContainsKey(name))
                cart[name] += qty;
            else
                cart[name] = qty;

            Console.WriteLine("Item added!");
            SaveCart();
        }
        else
        {
            Console.WriteLine("Invalid quantity.");
        }
    }

    static void RemoveItem()
    {
        Console.Write("Enter drink name to remove: ");
        string name = Console.ReadLine().Trim();

        if (!cart.ContainsKey(name))
        {
            Console.WriteLine("That item isn’t in your cart.");
            return;
        }

        cart.Remove(name);
        Console.WriteLine("Item removed!");
        SaveCart();
    }


    static void Checkout()
    {
        Console.WriteLine("\n=== CHECKOUT ===");
        if (cart.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        double subtotal = 0;
        foreach (var item in cart)
        {
            double price = drinks[item.Key];
            double lineTotal = price * item.Value;
            subtotal += lineTotal;
            Console.WriteLine($"{item.Key} x{item.Value} = ${subtotal:F2}");
        }

        double tax = subtotal * taxRate;
        double total = subtotal * tax;

        Console.WriteLine($"\nSubtotal: ${subtotal:F2}");
        Console.WriteLine($"Tax ({taxRate * 100}%): ${tax:F2}");
        Console.WriteLine($"TOTAL: ${total:F2}");
        Console.WriteLine("Thank you for visiting Campus Cafe!");
    }
    
    static void SaveCart()
    {
        using (StreamWriter writer = new StreamWriter(cartFile))
        {
            foreach (var item in cart)
            {
                writer.WriteLine($"{item.Key}:{item.Value}");
            }
        }
        Console.WriteLine("(Cart saved.)");
    }

    static void LoadCart()
    {
        if (File.Exists(cartFile))
        {
            string[] lines = File.ReadAllLines(cartFile);
            foreach (string line in lines)
            {
                string[] parts = line.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[1], out int qty))
                {
                    cart[parts[0]] = qty;
                }
            }
            Console.WriteLine("(Cart loaded.)");
        }
    }


    static void Main()
    {
        Greeting();

        while (true)
        {
            Console.WriteLine("\n-----------------------------");
            Console.WriteLine("1. Show Menu");
            Console.WriteLine("2. Add Item");
            Console.WriteLine("3. Remove Item");
            Console.WriteLine("4. Checkout");
            Console.WriteLine("5. Exit");
            Console.WriteLine("-------------------------------");
            Console.Write("Please select which option you would like to do (1-5): ");
            string choice = Console.ReadLine();

            if (choice == "1") ShowMenu();
            else if (choice == "2") AddItem();
            else if (choice == "3") RemoveItem();
            else if (choice == "4") Checkout();
            else if (choice == "5")
            {
                Console.WriteLine("Thank you! Please come again!");
                break;
            }
            else
            {
                Console.WriteLine("Not a valid choice.");
            }
        }
    }
}
