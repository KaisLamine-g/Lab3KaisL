using System;

namespace Lab3KaisL
{
    /// <summary>
    /// Represents a pair of sneakers in a shoe store inventory.
    /// </summary>
    internal class Sneaker
    {
        // Private fields (backing fields for the full properties)
        private string brand = "Unknown";
        private double price;
        private int stock;

        // Full property with getter/setter
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        // Auto-implemented properties
        public string Model { get; set; } = "Unknown";
        public double Size { get; set; }

        // Full property with validation in the setter
        public double Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                {
                    price = value;
                }
                else
                {
                    Console.WriteLine("Price cannot be negative. Price set to 0.");
                    price = 0;
                }
            }
        }

        public int Stock
        {
            get { return stock; }
            set { stock = value < 0 ? 0 : value; }
        }

        // Default constructor
        public Sneaker()
        {
            brand = "Unknown";
            Model = "Unknown";
            Size = 42;
            Price = 0;
            Stock = 0;
        }

        // Constructor with parameters
        public Sneaker(string brand, string model, double size, double price, int stock)
        {
            Brand = brand;
            Model = model;
            Size = size;
            Price = price;
            Stock = stock;
        }

        // Method 1: display the sneaker information
        public void DisplayInfo()
        {
            Console.WriteLine($"{Brand} {Model} | Size: {Size} | Price: {Price:F2} EUR | Stock: {Stock}");
        }

        // Method 2: apply a discount (percentage) and return the new price
        public double ApplyDiscount(double percent)
        {
            if (percent > 0 && percent <= 100)
            {
                Price = Price - (Price * percent / 100);
            }
            return Price;
        }

        // Method 3: sell a pair (returns true if the sale was possible)
        public bool Sell(int quantity)
        {
            if (quantity > 0 && quantity <= Stock)
            {
                Stock -= quantity;
                Console.WriteLine($"Sold {quantity} pair(s) of {Brand} {Model}. Remaining stock: {Stock}");
                return true;
            }

            Console.WriteLine($"Cannot sell {quantity} pair(s) of {Brand} {Model}. Stock available: {Stock}");
            return false;
        }
    }
}
