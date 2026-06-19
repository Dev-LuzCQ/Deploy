
using Lab10_LuzCama.Domain.DTOs.Ticket;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record CreateTicketCommand : IRequest<TicketResponseDTO>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
}

internal sealed class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, TicketResponseDTO>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TicketResponseDTO> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            TicketId    = Guid.NewGuid(),
            UserId      = request.UserId,
            Title       = request.Title,
            Description = request.Description,
            Status      = "abierto",
            CreatedAt   = DateTime.UtcNow
        };

        var repo = _unitOfWork.GetRepository<Ticket>();
        await repo.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();

        return new TicketResponseDTO
        {
            TicketId    = ticket.TicketId,
            UserId      = ticket.UserId,
            Title       = ticket.Title,
            Description = ticket.Description,
            Status      = ticket.Status,
            CreatedAt   = ticket.CreatedAt
        };
    }
}
