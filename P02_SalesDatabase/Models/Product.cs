namespace P02_SalesDatabase.Models;

internal class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = "No description";
    public float Quantity { get; set; }
    public decimal Price { get; set; }
    public ICollection<Sale> Sales { get; set; } = [];
}