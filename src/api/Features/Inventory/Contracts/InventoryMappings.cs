using ExpandedAuthTest.Api.Domain;

namespace ExpandedAuthTest.Api.Features.Inventory.Contracts;

public static class InventoryMappings
{
    public static InventoryEntryDto ToDto(this InventoryEntry entry)
    {
        return new InventoryEntryDto(
            entry.Id,
            entry.LocationId,
            entry.CreatedByUserId,
            entry.Status,
            entry.CreatedAt,
            entry.UpdatedAt,
            entry.ValidatedAt,
            entry.ValidatedByUserId,
            entry.Items
                .Select(item => new InventoryItemDto(item.Id, item.ItemName, item.Quantity, item.Unit, item.Notes))
                .ToList());
    }
}
