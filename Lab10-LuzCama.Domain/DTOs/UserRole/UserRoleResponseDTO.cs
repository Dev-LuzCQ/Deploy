namespace Lab10_LuzCama.Domain.DTOs.UserRole;


public class UserRoleResponseDTO
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = null!;
    public DateTime? AssignedAt { get; set; }
}
