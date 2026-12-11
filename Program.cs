using System;
using System.Collections.Generic;
using System.Linq;

namespace Module_2
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Category { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsDelivered { get; set; }
    }

    internal class Program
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

            Console.Write("Enter the high-value order threshold: ");
            decimal highValueThreshold = decimal.Parse(Console.ReadLine());

            var deliveredOrders = orders
                .Where(order => order.IsDelivered)
                .ToList();

            var highValueOrders = orders
                .Where(order => order.TotalAmount > highValueThreshold)
                .ToList();

            var salesByCategory = orders
                .GroupBy(order => order.Category)
                .Select(group => new
                {
                    Category = group.Key,
                    OrderCount = group.Count(),
                    TotalSales = group.Sum(order => order.TotalAmount)
                })
                .OrderByDescending(item => item.TotalSales)
                .ToList();

            var uniqueCustomerCount = orders
                .Select(order => order.CustomerName)
                .Distinct()
                .Count();

            var topOrder = orders
                .OrderByDescending(order => order.TotalAmount)
                .FirstOrDefault();

            Console.WriteLine("Delivered orders:");
            deliveredOrders.ForEach(order => Console.WriteLine(
                $"Order {order.OrderId}: {order.CustomerName} - {order.TotalAmount:C}"));

            Console.WriteLine($"\nHigh-value orders (over {highValueThreshold:C}):");
            highValueOrders.ForEach(order => Console.WriteLine(
                $"Order {order.OrderId}: {order.CustomerName} - {order.TotalAmount:C}"));

            Console.WriteLine("\nSales by category:");
            salesByCategory.ForEach(item => Console.WriteLine(
                $"{item.Category}: {item.OrderCount} orders, {item.TotalSales:C} total sales"));

            Console.WriteLine($"\nUnique customers: {uniqueCustomerCount}");
            Console.WriteLine($"Top order: {topOrder.OrderId} ({topOrder.CustomerName}) - {topOrder.TotalAmount:C}");
        }
    }
}
