namespace WebApiAsync.Entities;

public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int CategoryId { get; set; }
    public int CompanyId { get; set; }
    public double Price { get; set; }
}