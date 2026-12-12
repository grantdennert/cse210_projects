using System;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        Address address = new Address("1234 Main Street", "Rexburg", "ID", "USA");
        Customer customer = new Customer("Grant Dennert", address);
        Order order1 = new Order(customer);
        order1.AddProduct(new Product("Beans", "B216", 1.17, 15));
        order1.AddProduct(new Product("Rice", "R104", 2.49, 3));
        orders.Add(order1);

        Address address2 = new Address("45 Oak Avenue", "Boise", "ID", "USA");
        Customer customer2 = new Customer("Mikey Jackson", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Pasta", "P310", 1.89, 4));
        order2.AddProduct(new Product("Sauce", "S205", 3.25, 7));
        order2.AddProduct(new Product("Cheese", "C112", 4.50, 1));
        orders.Add(order2);

        Address address3 = new Address("78 Rainbow Road", "Toronto", "ON", "Canada");
        Customer customer3 = new Customer("Tommy Boy", address3);
        Order order3 = new Order(customer3);
        order3.AddProduct(new Product("Nails", "N450", 8.99, 2));
        order3.AddProduct(new Product("Tack Hammer", "TH120", 5.75, 1));
        orders.Add(order3);

        Console.Clear();
        foreach (Order order in orders)
        {
            Console.WriteLine("--------------\n");
            Console.WriteLine($"{order.GetShippingLabel()}\n\n{order.GetPackingLabel()}");
            Console.WriteLine($"Total Cost: ${order.GetTotalCost():F2}\n");
        }
    }
}