using System;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Address address2 = new Address("456 Oak Ave", "Toronto", "ON", "Canada");

        // Create customers
        Customer customer1 = new Customer("John Smith", address1);
        Customer customer2 = new Customer("Jane Doe", address2);

        // Create orders
        Order order1 = new Order(customer1);
        Order order2 = new Order(customer2);

        // Add products to order 1
        Product product1 = new Product("Laptop", "PROD001", 999.99m, 1);
        Product product2 = new Product("Mouse", "PROD002", 29.99m, 2);
        order1.AddProduct(product1);
        order1.AddProduct(product2);

        // Add products to order 2
        Product product3 = new Product("Keyboard", "PROD003", 79.99m, 1);
        Product product4 = new Product("Monitor", "PROD004", 349.99m, 1);
        order2.AddProduct(product3);
        order2.AddProduct(product4);

        // Display order 1
        Console.WriteLine("=== ORDER 1 ===");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total: ${order1.GetTotal():F2}\n");

        // Display order 2
        Console.WriteLine("=== ORDER 2 ===");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total: ${order2.GetTotal():F2}");
    }
}
