using System.ComponentModel.DataAnnotations;

namespace DryCleaningAPI.DTOs;

public class ClientDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "ФИО обязательно для заполнения")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "ФИО должно быть от 2 до 100 символов")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон обязателен")]
    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон должен быть в формате +7XXXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;
}

public class CreateClientDto
{
    [Required(ErrorMessage = "ФИО обязательно для заполнения")]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон обязателен")]
    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон должен быть в формате +7XXXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;
}

public class UpdateClientDto
{
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон должен быть в формате +7XXXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;
}