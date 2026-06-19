
using Lab10_LuzCama.Domain.DTOs.Ticket;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record UpdateTicketCommand : IRequest<TicketResponseDTO?>
{
    public Guid TicketId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; } // abierto | en_proceso | cerrado
}

internal sealed class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand, TicketResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTicketCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TicketResponseDTO?> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var repo   = _unitOfWork.GetRepository<Ticket>();
        var ticket = await repo.GetByIdAsync(request.TicketId);
        if (ticket == null) return null;

        if (request.Title       != null) ticket.Title       = request.Title;
        if (request.Description != null) ticket.Description = request.Description;
        if (request.Status      != null)
        {
            ticket.Status = request.Status;
            if (request.Status == "cerrado") ticket.ClosedAt = DateTime.UtcNow;
        }

        await repo.UpdateAsync(ticket);
        await _unitOfWork.SaveChangesAsync();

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
