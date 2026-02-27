namespace ExpandedAuthTest.Api.Authorization;

public interface ITenantAuthorizationService
{
    Task<bool> IsCustomerMemberAsync(Guid customerId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsLocationManagerAsync(Guid locationId, Guid userId, CancellationToken cancellationToken = default);
}
