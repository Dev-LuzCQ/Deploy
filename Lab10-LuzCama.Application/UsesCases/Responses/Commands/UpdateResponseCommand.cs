
using Lab10_LuzCama.Domain.DTOs.Response;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record UpdateResponseCommand : IRequest<ResponseResponseDTO?>
{
    public Guid ResponseId { get; set; }
    public string? Message { get; set; }
}

internal sealed class UpdateResponseCommandHandler : IRequestHandler<UpdateResponseCommand, ResponseResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateResponseCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ResponseResponseDTO?> Handle(UpdateResponseCommand request, CancellationToken cancellationToken)
    {
        var repo     = _unitOfWork.GetRepository<Response>();
        var response = await repo.GetByIdAsync(request.ResponseId);
        if (response == null) return null;

        if (request.Message != null) response.Message = request.Message;

        await repo.UpdateAsync(response);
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
