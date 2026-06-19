
using Lab10_LuzCama.Domain.DTOs.Response;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetResponseByIdQuery(Guid ResponseId) : IRequest<ResponseResponseDTO?>;

internal sealed class GetResponseByIdQueryHandler : IRequestHandler<GetResponseByIdQuery, ResponseResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetResponseByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ResponseResponseDTO?> Handle(GetResponseByIdQuery request, CancellationToken cancellationToken)
    {
        var repo     = _unitOfWork.GetRepository<Response>();
        var response = await repo.GetByIdAsync(request.ResponseId);
        if (response == null) return null;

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
