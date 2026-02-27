using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Inventory.SubmitInventoryEntry;

[ExtendObjectType("Mutation")]
public sealed class SubmitInventoryEntryMutation
{
    public async Task<InventoryEntryDto> SubmitInventoryEntryAsync(
        Guid id,
        [Service] InventoryDbContext inventoryDbContext,
        [Service] IAuthorizationService authorizationService,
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
            new[] { new InventoryEntryAuthorizationRequirement(InventoryEntryAction.Edit) });
        if (!authResult.Succeeded)
        {
            throw new UnauthorizedAccessException("Not authorized to submit this entry.");
        }

        if (entry.Status == InventoryStatus.Validated)
        {
            throw new InvalidOperationException("Validated entries cannot be submitted.");
        }

        entry.Status = InventoryStatus.Submitted;
        entry.UpdatedAt = DateTimeOffset.UtcNow;
        await inventoryDbContext.SaveChangesAsync(cancellationToken);
        return entry.ToDto();
    }
}
