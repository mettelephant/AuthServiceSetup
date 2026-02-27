namespace ExpandedAuthTest.Api.Security;

public interface ICurrentUserProvider
{
    Task<CurrentUser> GetRequiredAsync(CancellationToken cancellationToken = default);
}
