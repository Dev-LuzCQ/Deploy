
using Lab10_LuzCama.Domain.DTOs.User;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetAllUsersQuery : IRequest<IEnumerable<UserResponseDTO>>;

internal sealed class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersQueryHandler(IUnitOfWork uow) => _unitOfWork = uow;

    public async Task<IEnumerable<UserResponseDTO>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var repo  = _unitOfWork.GetRepository<User>();
        var users = await repo.GetAllAsync();

        return users.Select(u => new UserResponseDTO
        {
            UserId    = u.UserId,
            Username  = u.Username,
            Email     = u.Email,
            CreatedAt = u.CreatedAt
        });
    }
}
