
namespace Lab10_LuzCama.Domain.Ports.IService;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string password, string hash);
}