
using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // Create the first customer (USA)
        Address address1 = new Address(
            "123 Main Street",
            "New York",
            "NY",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        // Create the first order
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Laptop", "P001", 800.00m, 1));
        order1.AddProduct(new Product("Mouse", "P002", 25.00m, 2));
        order1.AddProduct(new Product("Keyboard", "P003", 50.00m, 1));


        // Create the second customer (Brazil)
        Address address2 = new Address(
            "Rua das Flores, 100",
            "Joao Pessoa",
            "Paraiba",
            "Brazil"
        );

        Customer customer2 = new Customer("Maria Silva", address2);

        // Create the second order
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "P004", 60.00m, 1));
        order2.AddProduct(new Product("Monitor", "P005", 200.00m, 2));
        order2.AddProduct(new Product("Webcam", "P006", 45.00m, 1));


        // Store orders in a list
        List<Order> orders = new List<Order>
        {
            order1,
            order2
        };

        // Display order information
        int orderNumber = 1;

        foreach (Order order in orders)
        {
            Console.WriteLine("==================================");
            Console.WriteLine($"ORDER #{orderNumber}");
            Console.WriteLine("==================================");

            Console.WriteLine(order.GetPackingLabel());

            Console.WriteLine(order.GetShippingLabel());

            Console.WriteLine(
                $"\nTotal Price: {order.GetTotalCost().ToString("C", CultureInfo.GetCultureInfo("en-US"))}"
            );

            Console.WriteLine();

            orderNumber++;
        }
    }
}
