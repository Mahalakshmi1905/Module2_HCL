
using System;
using System.Collections.Generic;

namespace Module2_SalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            Console.WriteLine("Total Orders: " + orders.Count);

            // 1. Find all delivered orders
            var deliveredOrders = orders
                .Where(o => o.IsDelivered)
                .ToList();

            Console.WriteLine("\nDelivered Orders:");
            deliveredOrders.ForEach(o =>
                Console.WriteLine(o.CustomerName));

            // 2. Find all pending orders
            var pendingOrders = orders
                .Where(o => !o.IsDelivered)
                .ToList();

            Console.WriteLine("\nPending Orders:");
            pendingOrders.ForEach(o =>
                Console.WriteLine(o.CustomerName));

            // 3. Find high-value orders
            var highValueOrders = orders
                .Where(o => o.TotalAmount > 500)
                .ToList();

            Console.WriteLine("\nHigh Value Orders:");
            highValueOrders.ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));

            // 4. Calculate total sales
            decimal totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine("\nTotal Sales: " + totalSales);

            // 5. Calculate category-wise sales
            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(o => o.TotalAmount)
                });

            Console.WriteLine("\nCategory Wise Sales:");

            categorySales.ToList().ForEach(item => Console.WriteLine($"{item.Category}: {item.Total}"));

        }
    }
}
