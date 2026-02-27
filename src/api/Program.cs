using ExpandedAuthTest.Api.Authorization;
using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Features.Inventory.CreateInventoryEntry;
using ExpandedAuthTest.Api.Features.Inventory.GetInventoryEntries;
using ExpandedAuthTest.Api.Features.Inventory.GetInventoryEntry;
using ExpandedAuthTest.Api.Features.Inventory.SubmitInventoryEntry;
using ExpandedAuthTest.Api.Features.Inventory.UpdateInventoryEntry;
using ExpandedAuthTest.Api.Features.Inventory.ValidateInventoryEntry;
using ExpandedAuthTest.Api.Features.Locations.GetLocations;
using ExpandedAuthTest.Api.GraphQL;
using ExpandedAuthTest.Api.Security;
using ExpandedAuthTest.Api.Startup;
using ExpandedAuthTest.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
builder.Services.AddScoped<ITenantAuthorizationService, TenantAuthorizationService>();

var connectionString = builder.Configuration.GetConnectionString("appdb")
    ?? builder.Configuration.GetConnectionString("postgres")
    ?? throw new InvalidOperationException("Connection string 'appdb' was not configured.");

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly("ExpandedAuthTest.Auth")));
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Oidc:Authority"];
        options.Audience = builder.Configuration["Authentication:Oidc:Audience"];
        options.RequireHttpsMetadata = builder.Configuration.GetValue("Authentication:Oidc:RequireHttpsMetadata", true);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = "sub",
            RoleClaimType = "roles"
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.AuthenticatedCustomer, policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("customer_id");
    });
});

builder.Services.AddScoped<IAuthorizationHandler, InventoryEntryAuthorizationHandler>();

builder.Services.AddGraphQLServer()
    .ModifyRequestOptions(options =>
    {
        options.IncludeExceptionDetails = builder.Environment.IsDevelopment();
    })
    .AddErrorFilter<GraphQlErrorFilter>()
    .AddQueryType(descriptor => descriptor.Name("Query"))
    .AddMutationType(descriptor => descriptor.Name("Mutation"))
    .AddTypeExtension<GetLocationsQuery>()
    .AddTypeExtension<GetInventoryEntriesQuery>()
    .AddTypeExtension<GetInventoryEntryQuery>()
    .AddTypeExtension<CreateInventoryEntryMutation>()
    .AddTypeExtension<UpdateInventoryEntryMutation>()
    .AddTypeExtension<SubmitInventoryEntryMutation>()
    .AddTypeExtension<ValidateInventoryEntryMutation>();

builder.Services.AddOpenApi();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHostedService<DevelopmentDataInitializer>();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL("/graphql");
app.MapDefaultEndpoints();

app.Run();
