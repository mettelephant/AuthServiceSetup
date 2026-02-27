using System.Security.Claims;
using ExpandedAuthTest.Api.Security;
using ExpandedAuthTest.Auth;
using ExpandedAuthTest.Auth.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExpandedAuthTest.Api.Tests;

public sealed class CurrentUserProviderTests
{
    [Fact]
    public async Task GetRequiredAsync_Throws_WhenCustomerIdMissing()
    {
        await using var authDb = CreateAuthDb();
        authDb.Users.Add(new AuthUser
        {
            Id = Guid.NewGuid(),
            ExternalSubject = "sub-1",
            Email = "person@example.com",
            DisplayName = "Person"
        });
        await authDb.SaveChangesAsync();

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", "sub-1")],
                "Bearer"))
        };

        var provider = new CurrentUserProvider(new HttpContextAccessor { HttpContext = httpContext }, authDb);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => provider.GetRequiredAsync());
    }

    [Fact]
    public async Task GetRequiredAsync_ReturnsCurrentUser_WhenClaimsValid()
    {
        await using var authDb = CreateAuthDb();
        var authUserId = Guid.NewGuid();
        authDb.Users.Add(new AuthUser
        {
            Id = authUserId,
            ExternalSubject = "sub-1",
            Email = "person@example.com",
            DisplayName = "Person"
        });
        await authDb.SaveChangesAsync();

        var customerId = Guid.NewGuid();
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", "sub-1"), new Claim("customer_id", customerId.ToString())],
                "Bearer"))
        };

        var provider = new CurrentUserProvider(new HttpContextAccessor { HttpContext = httpContext }, authDb);
        var user = await provider.GetRequiredAsync();

        Assert.Equal(customerId, user.CustomerId);
        Assert.Equal(authUserId, user.AuthUserId);
        Assert.Equal("sub-1", user.Subject);
    }

    private static AuthDbContext CreateAuthDb()
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AuthDbContext(options);
    }
}
