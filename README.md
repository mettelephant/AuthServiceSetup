# ExpandedAuthTest

Sample multi-tenant GraphQL API using .NET 10, Aspire, PostgreSQL, and OIDC.

## Architecture

- `ExpandedAuthTest.AppHost`: Aspire orchestration for API + Postgres + Keycloak (local dev)
- `src/ExpandedAuthTest.Auth`: auth schema entities + `AuthDbContext`
- `src/api`: inventory schema + GraphQL vertical slices + authn/authz
- `test/ExpandedAuthTest.Api.Tests`: auth and authorization tests

## Data Model

- `auth` schema (`AuthDbContext`): customers, users, customer_users, locations, location_managers
- `inventory` schema (`InventoryDbContext`): inventory_entries, inventory_entry_items

## Claim Contract

Expected access token claims:

- `sub` (canonical subject identifier, required)
- `customer_id` (tenant identifier, GUID, required)
- `user_id` (optional compatibility claim)
- `roles` (optional role list)

## Local Run

1. Start orchestration from AppHost:
   - `dotnet run --project .\ExpandedAuthTest.AppHost\ExpandedAuthTest.AppHost.csproj`
2. GraphQL endpoint:
   - `https://localhost:<api-port>/graphql`

In development, the API startup:

1. Applies auth migrations
2. Applies inventory migrations
3. Seeds demo auth/inventory data idempotently

## Business Rules

- Inventory statuses: `Draft -> Submitted -> Validated`
- Creators can edit only while entry is `Draft` or `Submitted`
- Location managers can edit and validate entries at their managed locations
- Tenant isolation is enforced by `customer_id` filtering + authorization checks
