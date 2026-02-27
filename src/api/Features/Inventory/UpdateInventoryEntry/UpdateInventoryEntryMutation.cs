using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Inventory.UpdateInventoryEntry;

public sealed record UpdateInventoryEntryInput(IReadOnlyList<InventoryItemInput> Items);

[ExtendObjectType("Mutation")]
public sealed class UpdateInventoryEntryMutation
{
    public async Task<InventoryEntryDto> UpdateInventoryEntryAsync(
        Guid id,
        UpdateInventoryEntryInput input,
        [Service] InventoryDbContext inventoryDbContext,
        [Service] IAuthorizationService authorizationService,
        [Service] IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        if (input.Items.Count == 0)
        {
            throw new ArgumentException("At least one item is required.", nameof(input));
        }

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
            throw new UnauthorizedAccessException("Not authorized to edit this entry.");
        }

        entry.UpdatedAt = DateTimeOffset.UtcNow;
        entry.Items.Clear();
        foreach (var item in input.Items)
        {
            entry.Items.Add(new InventoryEntryItem
            {
                Id = Guid.NewGuid(),
                EntryId = entry.Id,
                ItemName = item.ItemName,
                Quantity = item.Quantity,
                Unit = item.Unit,
                Notes = item.Notes
            });
        }

        await inventoryDbContext.SaveChangesAsync(cancellationToken);
        return entry.ToDto();
    }
}
