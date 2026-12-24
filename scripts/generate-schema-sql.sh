#!/usr/bin/env bash
# Regenerates docs/database_schema.sql from the EF Core migrations, so the documented SQL can never drift from the
# schema the application actually uses. CI runs this and fails if the committed file differs.
set -euo pipefail

cd "$(dirname "$0")/.."
dotnet tool restore > /dev/null

body="$(mktemp)"
trap 'rm -f "$body"' EXIT

dotnet ef migrations script --idempotent \
  --project backend/ArrangeMarriage.Infrastructure \
  --startup-project backend/ArrangeMarriage.API \
  --output "$body" > /dev/null

{
  cat <<'HEADER'
-- Marriage Arranger database schema (PostgreSQL)
--
-- GENERATED FROM THE EF CORE MIGRATIONS - DO NOT EDIT BY HAND.
-- To change the schema: change the model, add a migration (see README), then run scripts/generate-schema-sql.sh
--
-- The script is idempotent: on an empty database it creates everything, on an existing one it applies only the
-- migrations that are missing. Apply it with:
--   psql -d ArrangeMarriageDb -f docs/database_schema.sql

HEADER
  # The EF tool writes a UTF-8 byte-order mark; psql would treat it as part of the first statement.
  sed '1s/^\xEF\xBB\xBF//' "$body"
} > docs/database_schema.sql

echo "Wrote docs/database_schema.sql"
