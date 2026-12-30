# Marketing API Review

## Scope and layer flow

The current Marketing HTTP API is for `MarketingPlan`. `Content` is a related
Core entity, but there is no Content controller or Content service yet.

The plan API follows this flow:

1. ASP.NET Core controller receives a request DTO and applies HTTP status codes.
2. DTOs validate shared input and map into Core types.
3. `IMarketingPlanService` defines the application-facing contract in Core.
4. `MarketingPlanService` implements that contract with EF Core.
5. `AppDbContext` applies organization query filters and tenant ownership when
   saving new entities.

The web project is the composition root: `DatabaseSetupBuilder` registers the
Core service interface with the EF implementation. Controllers return
`MarketingPlanResponse` instead of serializing Core entities directly.

| Layer | Location | Responsibility |
| --- | --- | --- |
| HTTP API | `OptimaSyncApp/Controllers/Marketing/MarketingPlanController.cs` | Routes, authorization, HTTP status codes |
| Request/response DTOs | `OptimaSyncApp/Dtos/MarketingPlanResource/` | Input validation and API representation |
| Core contract | `OptimaSyncApp.Core/Services/Marketing/IMarketingPlanService.cs` | Service operations independent of EF |
| Core update input | `OptimaSyncApp.Core/Models/Marketing/MarketingPlanUpdate.cs` | One update payload passed into the service |
| Domain entities | `OptimaSyncApp.Core/Models/Marketing/` | Plan/content state and domain methods |
| Persistence | `OptimaSyncApp.Entityframework/Services/Marketing/MarketingPlanService.cs` and `DbContextFactory/AppDbContext.cs` | EF queries, tenant scoping, persistence, cascade behavior |
| Migration | `OptimaSyncApp.Entityframework/Migrations/*_AddMarketingEntities.cs` | Marketing tables and relationship schema |
| Dependency registration | `OptimaSyncApp/HostBuilders/DatabaseSetupBuilder.cs` | Core service to EF implementation binding |

Overall, the dependency direction is appropriate: the Web/API layer depends on
Core, and EF implements the Core interface. The API DTOs do not leak into Core
or EF. For a larger application, consider a dedicated Core Create input record
instead of having the Create DTO construct a domain entity; the current mapping
keeps this small flow simple and still keeps the dependency direction inward.

## Endpoint contract

| Method | Route | Permission | Result |
| --- | --- | --- | --- |
| GET | `/api/MarketingPlan` | Organization context | Plans for the active organization |
| GET | `/api/MarketingPlan/{id}` | Organization context | One plan, or 404 |
| POST | `/api/MarketingPlan` | Owner/Admin | 201 with a resource location |
| PUT | `/api/MarketingPlan/{planId}` | Owner/Admin | Updated plan, or 404 |
| PATCH | `/api/MarketingPlan/{planId}` | Owner/Admin | Change status, or 404 |
| DELETE | `/api/MarketingPlan/{planId}` | Owner/Admin | 204, or 404 |

`OrgContext` remains required for every route. EF's global tenant filter scopes
plan reads, updates, status changes, and deletes to that organization.

## Changes made

- **Shared request validation** — `MarketingPlanRequest` owns the common fields
  and validation for name, description, budget, estimated content count, and
  date ordering. `CreateMarketingPlanRequest` and
  `UpdateMarketingPlanRequest` inherit it, avoiding duplicated validation.
- **Consistent naming and mapping** — renamed the misspelled Create request and
  service method. The Create DTO maps to a `MarketingPlan`; EF assigns its
  `OrganizationId` from the active organization context on save. The Update DTO
  maps to the Core `MarketingPlanUpdate` input record.
- **Update preserves entity identity** — the service loads the tracked,
  tenant-filtered plan and applies the update through `UpdateDetails`. It does
  not attach a new entity from the request, so the existing ID, status, and
  creation timestamp remain intact.
- **Status changes persist** — `ChangeStatusAsync` now calls `SaveChangesAsync`
  after applying the domain method. The endpoint returns 204 on success and
  404 when the plan is not visible in the active organization. The status DTO
  uses a nullable enum so an omitted status cannot silently default to the
  first enum value.
- **Create response points to the resource** — `CreatedAtAction` now targets
  the plan-by-ID endpoint rather than the collection endpoint.
- **Mutation authorization** — Create, Update, status change, and Delete are
  restricted to Owner/Admin. Reads remain available to authenticated
  organization-context members.
- **Delete cascades by decision** — deleting a plan deletes its linked Content
  rows. This behavior is explicit in the EF relationship configuration and is
  reflected in the migration. The delete service returns `false` for a plan
  that is not found in the active organization.
- **Database constraints and schema** — EF configuration now matches request
  limits for plan name, description, and budget precision. The
  `AddMarketingEntities` migration creates the plan/content tables, tenant
  indexes, and cascading relationship. The application currently applies
  pending migrations at startup.

## Remaining design considerations

- `MarketingPlan.ChangeStatus` currently permits any defined enum value; no
  business transition policy has been specified. If transitions need
  restrictions, implement them in Core rather than in the controller.
- `TargetJson` is currently treated as an opaque optional string. Add
  schema/JSON validation if the application requires a particular structure.
- `Program` logs migration failures and continues startup. In deployment,
  monitor those logs because the API cannot persist marketing data if the
  migration failed.

