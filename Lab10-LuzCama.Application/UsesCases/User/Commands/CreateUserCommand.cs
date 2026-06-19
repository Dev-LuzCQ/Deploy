
using Lab10_LuzCama.Domain.DTOs.User;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using Lab10_LuzCama.Domain.Ports.IService;
using MediatR;

public record CreateUserCommand : IRequest<UserResponseDTO>
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Email { get; set; }
}

internal sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserResponseDTO>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;

    public CreateUserCommandHandler(IUnitOfWork uow, IPasswordService passwordService)
    {
        _unitOfWork = uow;
        _passwordService = passwordService;
    }

    public async Task<UserResponseDTO> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            UserId       = Guid.NewGuid(),
            Username     = request.Username,
            PasswordHash = _passwordService.Hash(request.Password),
            Email        = request.Email,
            CreatedAt    = DateTime.UtcNow
        };

        var repo = _unitOfWork.GetRepository<User>();
        await repo.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return new UserResponseDTO
        {
            UserId    = user.UserId,
            Username  = user.Username,
            Email     = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}
