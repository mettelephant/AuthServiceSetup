using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using ExpandedAuthTest.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Inventory.ValidateInventoryEntry;

[ExtendObjectType("Mutation")]
public sealed class ValidateInventoryEntryMutation
{
    public async Task<InventoryEntryDto> ValidateInventoryEntryAsync(
        Guid id,
        [Service] InventoryDbContext inventoryDbContext,
        [Service] IAuthorizationService authorizationService,
        [Service] ICurrentUserProvider currentUserProvider,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        var entry = await inventoryDbContext.InventoryEntries
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Inventory entry not found.");

        var principal = httpContextAccessor.HttpContext?.User
            ?? throw new UnauthorizedAccessException("Authenticated principal is required.");

        var authResult = await authorizationService.AuthorizeAsync(
            principal,
            entry,
            new[] { new InventoryEntryAuthorizationRequirement(InventoryEntryAction.Validate) });
        if (!authResult.Succeeded)
        {
            throw new UnauthorizedAccessException("Not authorized to validate this entry.");
        }

        var currentUser = await currentUserProvider.GetRequiredAsync(cancellationToken);
        entry.Status = InventoryStatus.Validated;
        entry.ValidatedByUserId = currentUser.AuthUserId;
        entry.ValidatedAt = DateTimeOffset.UtcNow;
        entry.UpdatedAt = DateTimeOffset.UtcNow;

        await inventoryDbContext.SaveChangesAsync(cancellationToken);
        return entry.ToDto();
    }
}
