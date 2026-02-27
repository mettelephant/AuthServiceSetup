namespace ExpandedAuthTest.Api.Domain;

public sealed class InventoryEntryItem
{
    public Guid Id { get; set; }
    public Guid EntryId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
