
using Lab10_LuzCama.Domain.DTOs.Response;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record CreateResponseCommand : IRequest<ResponseResponseDTO>
{
    public Guid TicketId { get; set; }
    public Guid ResponderId { get; set; }
    public string Message { get; set; } = null!;
}

internal sealed class CreateResponseCommandHandler : IRequestHandler<CreateResponseCommand, ResponseResponseDTO>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateResponseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ResponseResponseDTO> Handle(CreateResponseCommand request, CancellationToken cancellationToken)
    {
        var response = new Response
        {
            ResponseId  = Guid.NewGuid(),
            TicketId    = request.TicketId,
            ResponderId = request.ResponderId,
            Message     = request.Message,
            CreatedAt   = DateTime.UtcNow
        };

        var repo = _unitOfWork.GetRepository<Response>();
        await repo.AddAsync(response);
        await _unitOfWork.SaveChangesAsync();

        return new ResponseResponseDTO
        {
            ResponseId  = response.ResponseId,
            TicketId    = response.TicketId,
            ResponderId = response.ResponderId,
            Message     = response.Message,
            CreatedAt   = response.CreatedAt
        };
    }
}
