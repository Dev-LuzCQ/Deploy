
using Lab10_LuzCama.Domain.DTOs.UserRole;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record AssignRoleToUserCommand : IRequest<UserRoleResponseDTO>
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}

internal sealed class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, UserRoleResponseDTO>
{
    private readonly IUnitOfWork _unitOfWork;

    public AssignRoleToUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<UserRoleResponseDTO> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<UserRole>();

        var existing = (await repo.GetAllAsync())
            .FirstOrDefault(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId);

        if (existing != null)
            throw new InvalidOperationException("El usuario ya tiene ese rol asignado.");

        var userRole = new UserRole
        {
            UserId     = request.UserId,
            RoleId     = request.RoleId,
            AssignedAt = DateTime.UtcNow
        };

        await repo.AddAsync(userRole);
        await _unitOfWork.SaveChangesAsync();

        var roleRepo = _unitOfWork.GetRepository<Role>();
        var role     = await roleRepo.GetByIdAsync(request.RoleId);

        return new UserRoleResponseDTO
        {
            UserId     = userRole.UserId,
            RoleId     = userRole.RoleId,
            RoleName   = role?.RoleName ?? string.Empty,
            AssignedAt = userRole.AssignedAt
        };
    }
}
