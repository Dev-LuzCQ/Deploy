using Lab10_LuzCama.Domain.Ports.IService;

namespace Lab10_LuzCama.Infrastructure.Adapters.Services;

public class PasswordService : IPasswordService
{
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) =>
        BCrypt.Net.BCrypt.Verify(password, hash);
}