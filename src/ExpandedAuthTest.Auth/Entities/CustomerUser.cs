namespace ExpandedAuthTest.Auth.Entities;

public sealed class CustomerUser
{
    public Guid CustomerId { get; set; }
    public Guid UserId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
