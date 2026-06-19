
using Lab10_LuzCama.Domain.DTOs.User;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record UpdateUserCommand : IRequest<UserResponseDTO?>
{
    public Guid UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
}

internal sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IUnitOfWork uow) => _unitOfWork = uow;

    public async Task<UserResponseDTO?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<User>();
        var user = await repo.GetByIdAsync(request.UserId);
        if (user == null) return null;

        if (request.Username != null) user.Username = request.Username;
        if (request.Email    != null) user.Email    = request.Email;

        await repo.UpdateAsync(user);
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
