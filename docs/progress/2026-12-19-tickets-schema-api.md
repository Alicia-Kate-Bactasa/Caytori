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
- Schema not yet applied; endpoints untested against a live DB (build only).
