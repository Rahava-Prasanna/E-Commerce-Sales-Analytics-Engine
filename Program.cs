
using SalesAnalytics;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<Order> orders =
[
    new() { OrderId = 1001, CustomerName = "Arun", Product = "Laptop", Category = "Electronics", Quantity = 1, UnitPrice = 55000m, Status = "Completed" },
    new() { OrderId = 1002, CustomerName = "Priya", Product = "Headphones", Category = "Electronics", Quantity = 2, UnitPrice = 2500m, Status = "Completed" },
    new() { OrderId = 1003, CustomerName = "Kiran", Product = "Office Chair", Category = "Furniture", Quantity = 1, UnitPrice = 8000m, Status = "Pending" },
    new() { OrderId = 1004, CustomerName = "Arun", Product = "Keyboard", Category = "Electronics", Quantity = 1, UnitPrice = 1500m, Status = "Completed" },
    new() { OrderId = 1005, CustomerName = "Meena", Product = "Desk", Category = "Furniture", Quantity = 1, UnitPrice = 12000m, Status = "Cancelled" },
    new() { OrderId = 1006, CustomerName = "Priya", Product = "Mouse", Category = "Electronics", Quantity = 3, UnitPrice = 700m, Status = "Completed" }
];

Console.WriteLine("1. Total revenue from completed orders");
decimal totalRevenue = orders
    .Where(o => o.Status == "Completed")
    .Sum(o => o.Total);

Console.WriteLine($"₹{totalRevenue:N2}");

Console.WriteLine("\n2. Completed orders sorted by total (highest first)");
orders.Where(o => o.Status == "Completed")
      .OrderByDescending(o => o.Total)
      .Select(o => new { o.OrderId, o.CustomerName, o.Product, o.Total })
      .ToList()
      .ForEach(o => Console.WriteLine($"{o.OrderId} | {o.CustomerName} | {o.Product} | ₹{o.Total:N2}"));

Console.WriteLine("\n3. Revenue grouped by category");
orders.Where(o => o.Status == "Completed")
      .GroupBy(o => o.Category)
      .Select(g => new { Category = g.Key, Revenue = g.Sum(o => o.Total) })
      .ToList()
      .ForEach(x => Console.WriteLine($"{x.Category}: ₹{x.Revenue:N2}"));

Console.WriteLine("\n4. Total spending by customer (completed orders)");
orders.Where(o => o.Status == "Completed")
      .GroupBy(o => o.CustomerName)
      .Select(g => new { Customer = g.Key, Spending = g.Sum(o => o.Total) })
      .OrderByDescending(x => x.Spending)
      .ToList()
      .ForEach(x => Console.WriteLine($"{x.Customer}: ₹{x.Spending:N2}"));

Console.WriteLine("\n5. Count orders by status");
orders.GroupBy(o => o.Status)
      .Select(g => new { Status = g.Key, Count = g.Count() })
      .ToList()
      .ForEach(x => Console.WriteLine($"{x.Status}: {x.Count}"));

