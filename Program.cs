using System;
using System.Collections.Generic;
// test 1; added my first change
namespace CustomerAppFinal
{
    class Product
    {
        public int ProductId;
        public string ProductName;
        public double Price;

        public Product(int productId, string productName, double price)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
        }
    }

    class Customer
    {
        public int Id;
        public string Name;
        public string Email;
        public List<Product> ShoppingList;

        public Customer(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
            ShoppingList = new List<Product>();
        }

        public void DisplayCustomerInfo()
        {
            Console.WriteLine($"Customer ID: {Id}, Name: {Name}, Email: {Email}");
            Console.WriteLine("Shopping List:");
            foreach (var product in ShoppingList)
            {
                Console.WriteLine($" - {product.ProductName} (${product.Price})");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Customer Cust1 = new Customer(1, "Biweekly6", "grbimal11@gmail.com");
            Customer Cust2 = new Customer(2, "Guragain", "20032737@students.koi.edu.au");

            Product p1 = new Product(101, "Laptop", 1200.00);
            Product p2 = new Product(102, "Mouse", 25.50);
            Product p3 = new Product(103, "Keyboard", 45.75);

            Cust1.ShoppingList.Add(p1);
            Cust1.ShoppingList.Add(p2);
            Cust1.ShoppingList.Add(p3);

            Cust1.DisplayCustomerInfo();
            Cust2.DisplayCustomerInfo();

            Console.ReadLine();
        }
    }
}