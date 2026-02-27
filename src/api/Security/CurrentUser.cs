namespace ExpandedAuthTest.Api.Security;

public sealed record CurrentUser(
    string Subject,
    Guid CustomerId,
    Guid AuthUserId,
    Guid? TokenUserId);
