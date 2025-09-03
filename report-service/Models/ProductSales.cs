namespace ReportService.Models;

public class ProductSales
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public long TotalQuantity { get; set; }
}
