using ExpandedAuthTest.Auth;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Security;

public sealed class CurrentUserProvider(
    IHttpContextAccessor httpContextAccessor,
    AuthDbContext authDbContext) : ICurrentUserProvider
{
    public async Task<CurrentUser> GetRequiredAsync(CancellationToken cancellationToken = default)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException("Authenticated user is required.");
        }

        var subject = principal.FindFirst("sub")?.Value;
        var customerIdClaim = principal.FindFirst("customer_id")?.Value;
        var tokenUserIdClaim = principal.FindFirst("user_id")?.Value;

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new UnauthorizedAccessException("Token claim 'sub' is required.");
        }

        if (!Guid.TryParse(customerIdClaim, out var customerId))
        {
            throw new UnauthorizedAccessException("Token claim 'customer_id' is missing or invalid.");
        }

        Guid? tokenUserId = null;
        if (!string.IsNullOrWhiteSpace(tokenUserIdClaim) && Guid.TryParse(tokenUserIdClaim, out var parsedTokenUserId))
        {
            tokenUserId = parsedTokenUserId;
        }

        var authUserId = await authDbContext.Users
            .Where(x => x.ExternalSubject == subject && x.IsActive)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (authUserId == Guid.Empty && tokenUserId is not null)
        {
            authUserId = await authDbContext.Users
                .Where(x => x.Id == tokenUserId.Value && x.IsActive)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (authUserId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("No provisioned auth user exists for the token identity.");
        }

        return new CurrentUser(subject, customerId, authUserId, tokenUserId);
    }
}
