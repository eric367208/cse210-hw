using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Domestic (USA - $5 shipping)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Jordan Taylor", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "KB-104", 89.99m, 1));
        order1.AddProduct(new Product("USB-C Braided Cable", "CB-209", 12.50m, 2));
        order1.AddProduct(new Product("Ergonomic Wrist Rest", "WR-312", 19.99m, 1));

        // Order 2: International (Canada - $35 shipping)
        Address address2 = new Address("1200 Burrard St", "Vancouver", "BC", "Canada");
        Customer customer2 = new Customer("Alex Rivera", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("27-Inch Monitor Arm", "MA-501", 64.00m, 2));
        order2.AddProduct(new Product("Desk Mat XL", "DM-118", 24.50m, 1));

        List<Order> orders = new List<Order> { order1, order2 };

        for (int i = 0; i < orders.Count; i++)
        {
            Console.WriteLine($"================ ORDER {i + 1} ================");
            Console.WriteLine("PACKING LABEL:");
            Console.WriteLine(orders[i].GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine("SHIPPING LABEL:");
            Console.WriteLine(orders[i].GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"TOTAL PRICE: ${orders[i].CalculateTotalCost():0.00}");
            Console.WriteLine();
        }
    }
}
