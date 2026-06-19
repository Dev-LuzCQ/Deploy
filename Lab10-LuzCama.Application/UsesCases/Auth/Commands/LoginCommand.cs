
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using Lab10_LuzCama.Domain.Ports.IService;
using MediatR;

public record LoginCommand : IRequest<string?>
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}

internal sealed class LoginCommandHandler : IRequestHandler<LoginCommand, string?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IUnitOfWork unitOfWork, IPasswordService passwordService, IJwtService jwtService)
    {
        _unitOfWork      = unitOfWork;
        _passwordService = passwordService;
        _jwtService      = jwtService;
    }

    public async Task<string?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userRepo = _unitOfWork.GetRepository<User>();
        var users    = await userRepo.GetAllAsync();
        var user     = users.FirstOrDefault(u => u.Username == request.Username);

        if (user == null || !_passwordService.Verify(request.Password, user.PasswordHash))
            return null;

        var userRoleRepo = _unitOfWork.GetRepository<UserRole>();
        var roleRepo     = _unitOfWork.GetRepository<Role>();

        var userRoles = (await userRoleRepo.GetAllAsync())
            .Where(ur => ur.UserId == user.UserId)
            .ToList();

        var roles     = await roleRepo.GetAllAsync();
        var rolesDict = roles.ToDictionary(r => r.RoleId, r => r.RoleName);
        var roleNames = userRoles
            .Where(ur => rolesDict.ContainsKey(ur.RoleId))
            .Select(ur => rolesDict[ur.RoleId]);

        return _jwtService.GenerateToken(user.UserId, user.Username, roleNames);
    }
}
