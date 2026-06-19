
using Lab10_LuzCama.Domain.DTOs.Response;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetAllResponsesQuery : IRequest<IEnumerable<ResponseResponseDTO>>;

internal sealed class GetAllResponsesQueryHandler : IRequestHandler<GetAllResponsesQuery, IEnumerable<ResponseResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllResponsesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<ResponseResponseDTO>> Handle(GetAllResponsesQuery request, CancellationToken cancellationToken)
    {
        var repo      = _unitOfWork.GetRepository<Response>();
        var responses = await repo.GetAllAsync();

        return responses.Select(r => new ResponseResponseDTO
        {
            ResponseId  = r.ResponseId,
            TicketId    = r.TicketId,
            ResponderId = r.ResponderId,
            Message     = r.Message,
            CreatedAt   = r.CreatedAt
        });
    }
}
