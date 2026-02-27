using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Security;
using ExpandedAuthTest.Auth;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Locations.GetLocations;

[ExtendObjectType("Query")]
public sealed class GetLocationsQuery
{
    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(
        [Service] ICurrentUserProvider currentUserProvider,
        [Service] ITenantAuthorizationService tenantAuthorizationService,
        [Service] AuthDbContext authDbContext,
        CancellationToken cancellationToken)
    {
        var currentUser = await currentUserProvider.GetRequiredAsync(cancellationToken);
        var member = await tenantAuthorizationService.IsCustomerMemberAsync(currentUser.CustomerId, currentUser.AuthUserId, cancellationToken);
        if (!member)
        {
            throw new UnauthorizedAccessException("User is not a member of this customer.");
        }

        return await authDbContext.Locations
            .Where(x => x.CustomerId == currentUser.CustomerId && x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new LocationDto(x.Id, x.Code, x.Name))
            .ToListAsync(cancellationToken);
    }
}

public sealed record LocationDto(Guid Id, string Code, string Name);
