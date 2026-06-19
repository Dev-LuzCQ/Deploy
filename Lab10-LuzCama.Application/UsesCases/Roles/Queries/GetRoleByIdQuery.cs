
using Lab10_LuzCama.Domain.DTOs.Role;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetRoleByIdQuery(Guid RoleId) : IRequest<RoleResponseDTO?>;

internal sealed class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRoleByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<RoleResponseDTO?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<Role>();
        var role = await repo.GetByIdAsync(request.RoleId);
        if (role == null) return null;

        return new RoleResponseDTO
        {
            RoleId   = role.RoleId,
            RoleName = role.RoleName
        };
    }
}
