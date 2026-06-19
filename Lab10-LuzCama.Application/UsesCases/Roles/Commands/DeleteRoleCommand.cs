
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record DeleteRoleCommand(Guid RoleId) : IRequest<bool>;

internal sealed class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRoleCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<Role>();
        var role = await repo.GetByIdAsync(request.RoleId);
        if (role == null) return false;

        await repo.DeleteAsync(request.RoleId);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
