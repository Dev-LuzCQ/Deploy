
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record DeleteUserCommand(Guid UserId) : IRequest<bool>;

internal sealed class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public DeleteUserCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var repo = _uow.GetRepository<User>();
        var user = await repo.GetByIdAsync(request.UserId);
        if (user == null) return false;

        await repo.DeleteAsync(request.UserId);
        await _uow.SaveChangesAsync();
        return true;
    }
}
