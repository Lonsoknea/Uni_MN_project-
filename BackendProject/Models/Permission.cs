using System.ComponentModel.DataAnnotations;

namespace BackendProject.Models;

public class Permission
{
    [Key]
    public Guid Id { get; set; }

    [Required, MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(256)]
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

