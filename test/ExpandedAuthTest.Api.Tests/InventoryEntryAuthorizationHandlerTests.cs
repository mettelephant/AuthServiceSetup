using System.Security.Claims;
using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace ExpandedAuthTest.Api.Tests;

public sealed class InventoryEntryAuthorizationHandlerTests
{
    [Fact]
    public async Task Edit_Succeeds_ForCreator_WhenNotValidated()
    {
        var currentUser = new CurrentUser("subject", Guid.NewGuid(), Guid.NewGuid(), null);
        var entry = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = currentUser.CustomerId,
            LocationId = Guid.NewGuid(),
            CreatedByUserId = currentUser.AuthUserId,
            Status = InventoryStatus.Submitted
        };

        var handler = new InventoryEntryAuthorizationHandler(
            new StubCurrentUserProvider(currentUser),
            new StubTenantAuthorizationService(isMember: true, isManager: false));

        var context = new AuthorizationHandlerContext(
            [new InventoryEntryAuthorizationRequirement(InventoryEntryAction.Edit)],
            new ClaimsPrincipal(),
            entry);

        await handler.HandleAsync(context);
        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task Validate_Fails_ForCreator_WhenNotManager()
    {
        var currentUser = new CurrentUser("subject", Guid.NewGuid(), Guid.NewGuid(), null);
        var entry = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = currentUser.CustomerId,
            LocationId = Guid.NewGuid(),
            CreatedByUserId = currentUser.AuthUserId,
            Status = InventoryStatus.Submitted
        };

        var handler = new InventoryEntryAuthorizationHandler(
            new StubCurrentUserProvider(currentUser),
            new StubTenantAuthorizationService(isMember: true, isManager: false));

        var context = new AuthorizationHandlerContext(
            [new InventoryEntryAuthorizationRequirement(InventoryEntryAction.Validate)],
            new ClaimsPrincipal(),
            entry);

        await handler.HandleAsync(context);
        Assert.False(context.HasSucceeded);
    }

    private sealed class StubCurrentUserProvider(CurrentUser user) : ICurrentUserProvider
    {
        public Task<CurrentUser> GetRequiredAsync(CancellationToken cancellationToken = default) => Task.FromResult(user);
    }

    private sealed class StubTenantAuthorizationService(bool isMember, bool isManager) : ITenantAuthorizationService
    {
        public Task<bool> IsCustomerMemberAsync(Guid customerId, Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult(isMember);

        public Task<bool> IsLocationManagerAsync(Guid locationId, Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult(isManager);
    }
}
