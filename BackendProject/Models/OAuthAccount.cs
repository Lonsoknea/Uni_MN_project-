using System.ComponentModel.DataAnnotations;

namespace BackendProject.Models;

public class OAuthAccount
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    [Required, MaxLength(32)]
    public string Provider { get; set; } = string.Empty; // google/github/facebook

    [Required, MaxLength(128)]
    public string ProviderUserId { get; set; } = string.Empty;

    [Required]
    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

