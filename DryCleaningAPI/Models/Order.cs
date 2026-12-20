namespace DryCleaningApi.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "Принят"; // Принят, В процессе, Готов, Выдан
    public decimal FinalPrice { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
}