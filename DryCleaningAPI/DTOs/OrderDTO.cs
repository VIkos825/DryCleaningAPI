using System.ComponentModel.DataAnnotations;

namespace DryCleaningAPI.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
    public int ClientId { get; set; }
    public int ServiceId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
}

public class CreateOrderDto
{
    [Required(ErrorMessage = "ID клиента обязателен")]
    public int ClientId { get; set; }

    [Required(ErrorMessage = "ID услуги обязателен")]
    public int ServiceId { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Итоговая цена должна быть положительной")]
    public decimal FinalPrice { get; set; }
}

public class UpdateOrderDto
{
    [RegularExpression("^(Принят|В процессе|Готов|Выдан)$", ErrorMessage = "Недопустимый статус")]
    public string Status { get; set; } = string.Empty;
}