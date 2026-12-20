using System.ComponentModel.DataAnnotations;

namespace DryCleaningAPI.DTOs;

public class ServiceDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название услуги обязательно")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Цена должна быть от 0.01 до 100000")]
    public decimal BasePrice { get; set; }
}

public class CreateServiceDto
{
    [Required(ErrorMessage = "Название услуги обязательно")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Цена должна быть от 0.01 до 100000")]
    public decimal BasePrice { get; set; }
}

public class UpdateServiceDto
{
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal BasePrice { get; set; }
}