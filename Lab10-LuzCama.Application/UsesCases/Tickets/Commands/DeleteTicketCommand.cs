
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record DeleteTicketCommand(Guid TicketId) : IRequest<bool>;

internal sealed class DeleteTicketCommandHandler : IRequestHandler<DeleteTicketCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTicketCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<bool> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
    {
        var repo   = _unitOfWork.GetRepository<Ticket>();
        var ticket = await repo.GetByIdAsync(request.TicketId);
        if (ticket == null) return false;

        await repo.DeleteAsync(request.TicketId);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
