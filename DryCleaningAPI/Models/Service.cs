namespace DryCleaningApi.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}