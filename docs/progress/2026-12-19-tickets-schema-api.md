# 2026-12-19: Tickets schema and API

## Done
- `database/001_tickets_schema.sql`: additive, idempotent schema (companies, users, categories, tickets, ticket_comments, ticket_activity).
- ASP.NET API: EF Core `CaytoriDbContext`, `TicketsController` (list/filter, get, create, patch status/assignee/priority, add comment). Replaced the WeatherForecast template.
- Reopen of closed tickets honours `companies.allow_reopen`; assignee must be IT staff of the same company; every query is scoped by `companyId`.

## Next
- Review and apply the SQL to Neon (not applied yet).
- Set `ConnectionStrings:Default` via user-secrets, then smoke-test the endpoints.
- Connect `Tickets.tsx` to the API in place of mock data.
- Real auth (replaces route-based tenant scoping).

## Blockers / open issues
- Schema not yet applied to the database; endpoints untested against a live DB (build only).

## Status at merge
- Added `src/lib/api.ts`, a typed client for the tickets API (`VITE_API_URL`, default `http://localhost:5154`). Not yet used by the UI.
- The target database was empty when checked, so applying `database/001_tickets_schema.sql` cannot conflict with existing data. The apply step is still pending and has to be run deliberately by a maintainer.
- Frontend still runs on mock data in `src/data.ts`; no auth yet (tenant scope is by route).

## Next steps (in order)
1. Apply the schema, set `ConnectionStrings:Default` with `dotnet user-secrets`, smoke-test the endpoints.
2. Connect `Tickets.tsx` to `src/lib/api.ts`.
3. Add real authentication and replace route-based tenant scoping.
4. Persist Settings and Profile toggles.
5. Add a test script.
