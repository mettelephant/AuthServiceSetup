namespace ExpandedAuthTest.Auth.Entities;

public sealed class LocationManager
{
    public Guid LocationId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
