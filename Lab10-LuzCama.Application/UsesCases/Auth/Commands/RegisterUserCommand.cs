
using Lab10_LuzCama.Domain.Constants;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using Lab10_LuzCama.Domain.Ports.IService;
using MediatR;

public record RegisterUserCommand : IRequest<Unit>
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Email { get; set; }
}

internal sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;

    public RegisterUserCommandHandler(IUnitOfWork unitOfWork, IPasswordService passwordService)
    {
        _unitOfWork      = unitOfWork;
        _passwordService = passwordService;
    }

    public async Task<Unit> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            UserId       = Guid.NewGuid(),
            Username     = request.Username,
            PasswordHash = _passwordService.Hash(request.Password),
            Email        = request.Email
        };

        var userRepo = _unitOfWork.GetRepository<User>();
        await userRepo.AddAsync(user);

        // Asignar rol "User" por defecto
        var roleRepo    = _unitOfWork.GetRepository<Role>();
        var roles       = await roleRepo.GetAllAsync();
        var defaultRole = roles.FirstOrDefault(r => r.RoleName == AppRoles.User);

        if (defaultRole != null)
        {
            var userRoleRepo = _unitOfWork.GetRepository<UserRole>();
            await userRoleRepo.AddAsync(new UserRole
            {
                UserId     = user.UserId,
                RoleId     = defaultRole.RoleId,
                AssignedAt = DateTime.Now
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}
