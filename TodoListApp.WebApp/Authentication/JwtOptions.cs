using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Authentication;

internal sealed class JwtOptions
{
    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required]
    public string SigningKey { get; set; } = string.Empty;

    [Range(1, 60)]
    public int TokenLifetimeMinutes { get; set; }
}
