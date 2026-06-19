
using Lab10_LuzCama.Domain.DTOs.UserRole;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record GetRolesByUserQuery(Guid UserId) : IRequest<IEnumerable<UserRoleResponseDTO>>;

internal sealed class GetRolesByUserQueryHandler : IRequestHandler<GetRolesByUserQuery, IEnumerable<UserRoleResponseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRolesByUserQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<UserRoleResponseDTO>> Handle(GetRolesByUserQuery request, CancellationToken cancellationToken)
    {
        var userRoleRepo = _unitOfWork.GetRepository<UserRole>();
        var roleRepo     = _unitOfWork.GetRepository<Role>();

        var userRoles = (await userRoleRepo.GetAllAsync())
            .Where(ur => ur.UserId == request.UserId)
            .ToList();

        var roles     = await roleRepo.GetAllAsync();
        var rolesDict = roles.ToDictionary(r => r.RoleId, r => r.RoleName);

        return userRoles.Select(ur => new UserRoleResponseDTO
        {
            UserId     = ur.UserId,
            RoleId     = ur.RoleId,
            RoleName   = rolesDict.TryGetValue(ur.RoleId, out var name) ? name : string.Empty,
            AssignedAt = ur.AssignedAt
        });
    }
}
