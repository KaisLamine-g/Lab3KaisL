using System;

namespace Lab3KaisL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab 3 - Sneaker Store ===");
            Console.WriteLine();

            // Instantiate the class (create objects)
            Sneaker sneaker1 = new Sneaker("Nike", "Air Force 1", 43, 119.99, 5);
            Sneaker sneaker2 = new Sneaker("Adidas", "Samba OG", 42, 110.00, 2);

            // Object created with the default constructor, then filled with setters
            Sneaker sneaker3 = new Sneaker();
            sneaker3.Brand = "New Balance";
            sneaker3.Model = "550";
            sneaker3.Size = 44;
            sneaker3.Price = 129.99;
            sneaker3.Stock = 3;

            // Calling the methods
            Console.WriteLine("Inventory:");
            sneaker1.DisplayInfo();
            sneaker2.DisplayInfo();
            sneaker3.DisplayInfo();
            Console.WriteLine();

            // Using a getter
            Console.WriteLine($"The first sneaker is a {sneaker1.Brand} {sneaker1.Model}.");
            Console.WriteLine();

            // Apply a discount
            double newPrice = sneaker2.ApplyDiscount(20);
            Console.WriteLine($"20% discount on {sneaker2.Model}: new price = {newPrice:F2} EUR");
            Console.WriteLine();

            // Sell some pairs
            sneaker1.Sell(2);
            sneaker2.Sell(3);
            Console.WriteLine();

            // Setter validation
            sneaker3.Price = -50;
            Console.WriteLine();

            Console.WriteLine("Updated inventory:");
            sneaker1.DisplayInfo();
            sneaker2.DisplayInfo();
            sneaker3.DisplayInfo();
        }
    }
}
