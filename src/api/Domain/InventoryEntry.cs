namespace ExpandedAuthTest.Api.Domain;

public sealed class InventoryEntry
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid LocationId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public InventoryStatus Status { get; set; } = InventoryStatus.Draft;
    public Guid? ValidatedByUserId { get; set; }
    public DateTimeOffset? ValidatedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<InventoryEntryItem> Items { get; set; } = [];
}
