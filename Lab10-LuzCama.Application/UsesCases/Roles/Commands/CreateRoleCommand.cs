
using Lab10_LuzCama.Domain.DTOs.Role;
using Lab10_LuzCama.Domain.Entities;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using MediatR;

public record CreateRoleCommand : IRequest<RoleResponseDTO>
{
    public string RoleName { get; set; } = null!;
}

internal sealed class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleResponseDTO>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateRoleCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<RoleResponseDTO> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = new Role
        {
            RoleId   = Guid.NewGuid(),
            RoleName = request.RoleName
        };

        var repo = _unitOfWork.GetRepository<Role>();
        await repo.AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return new RoleResponseDTO
        {
            RoleId   = role.RoleId,
            RoleName = role.RoleName
        };
    }
}
