namespace SalesAnalytics;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Product { get; set; } = "";
    public string Category { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string Status { get; set; } = "";

    public decimal Total => Quantity * UnitPrice;
}
