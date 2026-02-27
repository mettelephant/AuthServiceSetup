using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Features.Inventory.Contracts;
using ExpandedAuthTest.Api.Security;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Features.Inventory.GetInventoryEntries;

public sealed record InventoryDateRangeInput(DateOnly? From, DateOnly? To);

[ExtendObjectType("Query")]
public sealed class GetInventoryEntriesQuery
{
    public async Task<IReadOnlyList<InventoryEntryDto>> GetInventoryEntriesAsync(
        Guid? locationId,
        InventoryStatus? status,
        InventoryDateRangeInput? dateRange,
        int skip,
        int take,
        [Service] ICurrentUserProvider currentUserProvider,
        [Service] ITenantAuthorizationService tenantAuthorizationService,
        [Service] InventoryDbContext inventoryDbContext,
        CancellationToken cancellationToken)
    {
        if (take <= 0 || take > 200)
        {
            throw new ArgumentOutOfRangeException(nameof(take), "take must be between 1 and 200.");
        }
        if (skip < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skip), "skip must be greater than or equal to 0.");
        }

        var currentUser = await currentUserProvider.GetRequiredAsync(cancellationToken);
        var member = await tenantAuthorizationService.IsCustomerMemberAsync(currentUser.CustomerId, currentUser.AuthUserId, cancellationToken);
        if (!member)
        {
            throw new UnauthorizedAccessException("User is not a member of this customer.");
        }
        if (dateRange is not null && dateRange.From is not null && dateRange.To is not null && dateRange.From > dateRange.To)
        {
            throw new ArgumentException("'from' cannot be greater than 'to'.", nameof(dateRange));
        }

        var query = inventoryDbContext.InventoryEntries
            .AsNoTracking()
            .Include(x => x.Items)
            .Where(x => x.CustomerId == currentUser.CustomerId);

        if (locationId is not null)
        {
            query = query.Where(x => x.LocationId == locationId.Value);
        }

        if (status is not null)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (dateRange?.From is not null)
        {
            var from = dateRange.From.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt >= from);
        }

        if (dateRange?.To is not null)
        {
            var to = dateRange.To.Value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt <= to);
        }

        var entries = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return entries.Select(x => x.ToDto()).ToList();
    }
}
