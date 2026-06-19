
using Lab10_LuzCama.Domain.DTOs.Role;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record UpdateRoleCommand : IRequest<RoleResponseDTO?>
{
    public Guid RoleId { get; set; }
    public string? RoleName { get; set; }
}

internal sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, RoleResponseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRoleCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<RoleResponseDTO?> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.GetRepository<Role>();
        var role = await repo.GetByIdAsync(request.RoleId);
        if (role == null) return null;

        if (request.RoleName != null) role.RoleName = request.RoleName;

        await repo.UpdateAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return new RoleResponseDTO
        {
            RoleId   = role.RoleId,
            RoleName = role.RoleName
        };
    }
}
