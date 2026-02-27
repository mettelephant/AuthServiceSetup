using Microsoft.AspNetCore.Authorization;

namespace ExpandedAuthTest.Api.Authorization;

public sealed record InventoryEntryAuthorizationRequirement(InventoryEntryAction Action) : IAuthorizationRequirement;
