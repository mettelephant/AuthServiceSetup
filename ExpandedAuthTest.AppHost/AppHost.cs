var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgWeb();
var appDb = postgres.AddDatabase("appdb");

var keycloak = builder.AddKeycloak("keycloak", 8080)
    .WithRealmImport("./realms");

builder.AddProject<Projects.ExpandedAuthTest>("api")
    .WithReference(appDb)
    .WithReference(keycloak)
    .WaitFor(appDb)
    .WaitFor(keycloak)
    .WithEnvironment("Authentication__Oidc__Authority", "http://localhost:8080/realms/expandedauthtest")
    .WithEnvironment("Authentication__Oidc__Audience", "expandedauthtest-api")
    .WithEnvironment("Authentication__Oidc__RequireHttpsMetadata", "false");

builder.Build().Run();
