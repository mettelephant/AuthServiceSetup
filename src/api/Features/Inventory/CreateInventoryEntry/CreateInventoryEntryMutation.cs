using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using ExpandedAuthTest.Api.Security;

namespace ExpandedAuthTest.Api.Features.Inventory.CreateInventoryEntry;

public sealed record CreateInventoryEntryInput(Guid LocationId, IReadOnlyList<InventoryItemInput> Items);

[ExtendObjectType("Mutation")]
public sealed class CreateInventoryEntryMutation
{
    public async Task<InventoryEntryDto> CreateInventoryEntryAsync(
        CreateInventoryEntryInput input,
        [Service] InventoryDbContext inventoryDbContext,
        [Service] ICurrentUserProvider currentUserProvider,
        [Service] ITenantAuthorizationService tenantAuthorizationService,
        CancellationToken cancellationToken)
    {
        if (input.Items.Count == 0)
        {
            throw new ArgumentException("At least one item is required.", nameof(input));
        }

        var currentUser = await currentUserProvider.GetRequiredAsync(cancellationToken);
        var member = await tenantAuthorizationService.IsCustomerMemberAsync(currentUser.CustomerId, currentUser.AuthUserId, cancellationToken);
        if (!member)
        {
            throw new UnauthorizedAccessException("User is not a member of this customer.");
        }

        var entry = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = currentUser.CustomerId,
            LocationId = input.LocationId,
            CreatedByUserId = currentUser.AuthUserId,
            Status = InventoryStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            Items = input.Items.Select(x => new InventoryEntryItem
            {
                Id = Guid.NewGuid(),
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                Unit = x.Unit,
                Notes = x.Notes
            }).ToList()
        };

        inventoryDbContext.InventoryEntries.Add(entry);
        await inventoryDbContext.SaveChangesAsync(cancellationToken);

        return entry.ToDto();
    }
}
