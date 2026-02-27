using ExpandedAuthTest.Api.Domain;

namespace ExpandedAuthTest.Api.Features.Inventory.Contracts;

public sealed record InventoryItemDto(Guid Id, string ItemName, decimal Quantity, string Unit, string? Notes);

public sealed record InventoryEntryDto(
    Guid Id,
    Guid LocationId,
    Guid CreatedByUserId,
    InventoryStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? ValidatedAt,
    Guid? ValidatedByUserId,
    IReadOnlyList<InventoryItemDto> Items);

public sealed record InventoryItemInput(string ItemName, decimal Quantity, string Unit, string? Notes);
