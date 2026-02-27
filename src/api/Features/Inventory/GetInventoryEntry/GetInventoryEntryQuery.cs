using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Inventory.GetInventoryEntry;

[ExtendObjectType("Query")]
public sealed class GetInventoryEntryQuery
{
    public async Task<InventoryEntryDto?> GetInventoryEntryAsync(
        Guid id,
        [Service] InventoryDbContext inventoryDbContext,
        [Service] IAuthorizationService authorizationService,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        var entry = await inventoryDbContext.InventoryEntries
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entry is null)
        {
            return null;
        }

        var principal = httpContextAccessor.HttpContext?.User
            ?? throw new UnauthorizedAccessException("Authenticated principal is required.");
        var authResult = await authorizationService.AuthorizeAsync(
            principal,
            entry,
            new[] { new InventoryEntryAuthorizationRequirement(InventoryEntryAction.View) });

        if (!authResult.Succeeded)
        {
            throw new UnauthorizedAccessException("Not authorized to view this inventory entry.");
        }

        return entry.ToDto();
    }
}
