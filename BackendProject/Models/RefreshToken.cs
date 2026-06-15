using System.ComponentModel.DataAnnotations;

namespace BackendProject.Models;

public class RefreshToken
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    // Stored hashed per requirement (A).
    [Required]
    public string TokenHash { get; set; } = string.Empty;

    public bool IsRevoked { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Rotation linkage: when this token is used, it should create a new token.
    public Guid? ReplacedByTokenId { get; set; }
}

