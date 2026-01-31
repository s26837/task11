using System.ComponentModel.DataAnnotations;

namespace task10.DTOs;

public class LoginRequestDto
{
    [Required]
    [MaxLength(100)]
    public string Login { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Password { get; set; } = null!;
}
