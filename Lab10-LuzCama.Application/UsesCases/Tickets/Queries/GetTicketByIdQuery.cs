
using Lab10_LuzCama.Domain.DTOs.Ticket;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetTicketByIdQuery(Guid TicketId) : IRequest<TicketResponseDTO?>;

internal sealed class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTicketByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TicketResponseDTO?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var repo   = _unitOfWork.GetRepository<Ticket>();
        var ticket = await repo.GetByIdAsync(request.TicketId);
        if (ticket == null) return null;

        return new TicketResponseDTO
        {
            TicketId    = ticket.TicketId,
            UserId      = ticket.UserId,
            Title       = ticket.Title,
            Description = ticket.Description,
            Status      = ticket.Status,
            CreatedAt   = ticket.CreatedAt,
            ClosedAt    = ticket.ClosedAt
        };
    }
}
