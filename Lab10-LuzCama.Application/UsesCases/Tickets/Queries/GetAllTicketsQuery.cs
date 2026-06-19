
using Lab10_LuzCama.Domain.DTOs.Ticket;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetAllTicketsQuery : IRequest<IEnumerable<TicketResponseDTO>>;

internal sealed class GetAllTicketsQueryHandler : IRequestHandler<GetAllTicketsQuery, IEnumerable<TicketResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllTicketsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<TicketResponseDTO>> Handle(GetAllTicketsQuery request, CancellationToken cancellationToken)
    {
        var repo    = _unitOfWork.GetRepository<Ticket>();
        var tickets = await repo.GetAllAsync();

        return tickets.Select(t => new TicketResponseDTO
        {
            TicketId    = t.TicketId,
            UserId      = t.UserId,
            Title       = t.Title,
            Description = t.Description,
            Status      = t.Status,
            CreatedAt   = t.CreatedAt,
            ClosedAt    = t.ClosedAt
        });
    }
}
