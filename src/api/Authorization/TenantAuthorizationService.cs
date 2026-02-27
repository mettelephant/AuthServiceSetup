using ExpandedAuthTest.Auth;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Authorization;

public sealed class TenantAuthorizationService(AuthDbContext authDbContext) : ITenantAuthorizationService
{
    public Task<bool> IsCustomerMemberAsync(Guid customerId, Guid userId, CancellationToken cancellationToken = default)
    {
        return authDbContext.CustomerUsers.AnyAsync(
            x => x.CustomerId == customerId && x.UserId == userId && x.IsActive,
            cancellationToken);
    }

    public Task<bool> IsLocationManagerAsync(Guid locationId, Guid userId, CancellationToken cancellationToken = default)
    {
        return authDbContext.LocationManagers.AnyAsync(
            x => x.LocationId == locationId && x.UserId == userId,
            cancellationToken);
    }
}
