using System.ComponentModel.DataAnnotations;

namespace task10.DTOs;

public class RefreshRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}
