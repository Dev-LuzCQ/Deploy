
using Lab10_LuzCama.Domain.DTOs.User;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserResponseDTO?>;

internal sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUserByIdQueryHandler(IUnitOfWork uow) => _unitOfWork = uow;

    public async Task<UserResponseDTO?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<User>();
        var user = await repo.GetByIdAsync(request.UserId);
        if (user == null) return null;

        return new UserResponseDTO
        {
            UserId    = user.UserId,
            Username  = user.Username,
            Email     = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}
