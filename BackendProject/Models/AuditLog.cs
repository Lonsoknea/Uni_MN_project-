using System.ComponentModel.DataAnnotations;

namespace BackendProject.Models;

public class AuditLog
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(64)]
    public string? ActorUserId { get; set; }

    [MaxLength(64)]
    public string? ActorRole { get; set; }

    [Required, MaxLength(64)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? Resource { get; set; }

    [MaxLength(2048)]
    public string? DetailsJson { get; set; }

    [MaxLength(64)]
    public string? IpAddress { get; set; }
}

