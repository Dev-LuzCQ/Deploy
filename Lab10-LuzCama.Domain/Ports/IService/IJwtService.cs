namespace Lab10_LuzCama.Domain.Ports.IService;

public interface IJwtService
{
    string GenerateToken(Guid userId, string username, IEnumerable<string> roles);
}