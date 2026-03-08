namespace StockSense.Domain.Models;

public class TopMovingProductResult
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int TotalMovements { get; set; }
    public int TotalQuantityIn { get; set; }
    public int TotalQuantityOut { get; set; }
}

public class MonthlyMovementResult
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalIn { get; set; }
    public int TotalOut { get; set; }
}