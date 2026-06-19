
using Lab10_LuzCama.Domain.DTOs.Role;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetAllRolesQuery : IRequest<IEnumerable<RoleResponseDTO>>;

internal sealed class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, IEnumerable<RoleResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllRolesQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<RoleResponseDTO>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var repo  = _unitOfWork.GetRepository<Role>();
        var roles = await repo.GetAllAsync();

        return roles.Select(r => new RoleResponseDTO
        {
            RoleId   = r.RoleId,
            RoleName = r.RoleName
        });
    }
}
