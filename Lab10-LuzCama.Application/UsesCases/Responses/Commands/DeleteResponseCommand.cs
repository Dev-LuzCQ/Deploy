
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record DeleteResponseCommand(Guid ResponseId) : IRequest<bool>;

internal sealed class DeleteResponseCommandHandler : IRequestHandler<DeleteResponseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteResponseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(DeleteResponseCommand request, CancellationToken cancellationToken)
    {
        var repo     = _unitOfWork.GetRepository<Response>();
        var response = await repo.GetByIdAsync(request.ResponseId);
        if (response == null) return false;

        await repo.DeleteAsync(request.ResponseId);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
