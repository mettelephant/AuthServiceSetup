using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Api.Security;
using Microsoft.AspNetCore.Authorization;

namespace ExpandedAuthTest.Api.Authorization;

public sealed class InventoryEntryAuthorizationHandler(
    ICurrentUserProvider currentUserProvider,
    ITenantAuthorizationService tenantAuthorizationService)
    : AuthorizationHandler<InventoryEntryAuthorizationRequirement, InventoryEntry>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        InventoryEntryAuthorizationRequirement requirement,
        InventoryEntry resource)
    {
        CurrentUser currentUser;
        try
        {
            currentUser = await currentUserProvider.GetRequiredAsync();
        }
        catch
        {
            return;
        }

        if (resource.CustomerId != currentUser.CustomerId)
        {
            return;
        }

        var isCustomerMember = await tenantAuthorizationService.IsCustomerMemberAsync(resource.CustomerId, currentUser.AuthUserId);
        if (!isCustomerMember)
        {
            return;
        }

        if (requirement.Action == InventoryEntryAction.View)
        {
            context.Succeed(requirement);
            return;
        }

        var isLocationManager = await tenantAuthorizationService.IsLocationManagerAsync(resource.LocationId, currentUser.AuthUserId);

        if (requirement.Action == InventoryEntryAction.Validate && isLocationManager)
        {
            context.Succeed(requirement);
            return;
        }

        if (requirement.Action == InventoryEntryAction.Edit)
        {
            var isCreator = resource.CreatedByUserId == currentUser.AuthUserId;
            var creatorCanEdit = isCreator && resource.Status != InventoryStatus.Validated;
            if (creatorCanEdit || isLocationManager)
            {
                context.Succeed(requirement);
            }
        }
    }
}
