
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record RemoveRoleFromUserCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}

internal sealed class RemoveRoleFromUserCommandHandler : IRequestHandler<RemoveRoleFromUserCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public RemoveRoleFromUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<UserRole>();

        var userRole = (await repo.GetAllAsync())
            .FirstOrDefault(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId);

        if (userRole == null) return false;

        await repo.RemoveAsync(userRole);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
