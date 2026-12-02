using AgroMG.Domain.Enums;
using AgroMG.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AgroMG.Api.Authorization;

public sealed class UserRoleRequirement(IReadOnlySet<UserRole> allowedRoles) : IAuthorizationRequirement
{
    public IReadOnlySet<UserRole> AllowedRoles { get; } = allowedRoles;
}

public sealed class UserRoleAuthorizationHandler(AgroDbContext dbContext) : AuthorizationHandler<UserRoleRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, UserRoleRequirement requirement)
    {
        var userIdValue = context.User.FindFirstValue("sub") ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return;
        }

        var profile = await dbContext.UserProfiles.AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.UserId == userId);
        if (profile is { IsActive: true } && requirement.AllowedRoles.Contains(profile.Role))
        {
            context.Succeed(requirement);
        }
    }
}
