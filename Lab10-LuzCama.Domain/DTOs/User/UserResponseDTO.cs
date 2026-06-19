
namespace Lab10_LuzCama.Domain.DTOs.User;

public class UserResponseDTO
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string? Email { get; set; }
    public DateTime? CreatedAt { get; set; }
}