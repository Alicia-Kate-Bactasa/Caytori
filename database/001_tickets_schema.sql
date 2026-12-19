-- Caytori: tickets schema (additive and idempotent; safe to re-run).
-- Apply manually after review:  psql "$DATABASE_URL_UNPOOLED" -f database/001_tickets_schema.sql

CREATE TABLE IF NOT EXISTS companies (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  name        text NOT NULL,
  allow_reopen boolean NOT NULL DEFAULT true,
  created_at  timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS users (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  company_id  uuid NOT NULL REFERENCES companies(id),
  name        text NOT NULL,
  email       text NOT NULL,
  role        text NOT NULL CHECK (role IN ('platform_admin','it_head','it_employee','normal_employee')),
  department  text,
  tier        text CHECK (tier IN ('L1','L2','L3','LEAD')),
  created_at  timestamptz NOT NULL DEFAULT now(),
  UNIQUE (company_id, email)
);

CREATE TABLE IF NOT EXISTS categories (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  company_id  uuid NOT NULL REFERENCES companies(id),
  name        text NOT NULL,
  UNIQUE (company_id, name)
);

CREATE TABLE IF NOT EXISTS tickets (
  id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  company_id    uuid NOT NULL REFERENCES companies(id),
  subject       text NOT NULL,
  description   text NOT NULL DEFAULT '',
  reporter_id   uuid NOT NULL REFERENCES users(id),
  assignee_id   uuid REFERENCES users(id),
  department    text,
  category      text NOT NULL,
  priority      text NOT NULL CHECK (priority IN ('Low','Medium','High','Critical')),
  status        text NOT NULL DEFAULT 'OPEN' CHECK (status IN ('OPEN','IN_PROGRESS','RESOLVED','CLOSED')),
  escalation_tier   text CHECK (escalation_tier IN ('L1','L2','L3','LEAD')),
  escalation_reason text,
  created_at    timestamptz NOT NULL DEFAULT now(),
  updated_at    timestamptz NOT NULL DEFAULT now(),
  resolved_at   timestamptz
);
CREATE INDEX IF NOT EXISTS tickets_company_status_idx ON tickets (company_id, status);
CREATE INDEX IF NOT EXISTS tickets_assignee_idx ON tickets (assignee_id);

CREATE TABLE IF NOT EXISTS ticket_comments (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ticket_id   uuid NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
  author_id   uuid NOT NULL REFERENCES users(id),
  body        text NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ticket_comments_ticket_idx ON ticket_comments (ticket_id);

CREATE TABLE IF NOT EXISTS ticket_activity (
  id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  ticket_id   uuid NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
  actor_id    uuid REFERENCES users(id),
  action      text NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ticket_activity_ticket_idx ON ticket_activity (ticket_id);
