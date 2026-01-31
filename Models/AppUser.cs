using System.ComponentModel.DataAnnotations;

namespace task10.Models;

public class AppUser
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string Login { get; set; } = null!;
    
    [MaxLength(256)]
    public string Password { get; set; } = null!;
    [MaxLength(256)]
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
