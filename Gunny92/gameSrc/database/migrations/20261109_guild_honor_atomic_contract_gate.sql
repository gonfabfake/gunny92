/*
  PREPARATION / FAIL-CLOSED GATE - DO NOT RUN as a deployment migration.

  The repository has no verified physical contract for guild ownership, Gold
  balance/ledger, or existing transaction-owning debit operations. This file
  deliberately creates or changes no database object and names no guessed
  tables, columns, or procedures. It prevents an accidental partial rollout.

  Replace this gate only in a separately reviewed migration after documenting
  the real schema and proving the atomic contract in
  database/migrations/README-guild-honor-activation-contract.md.
*/
SET NOCOUNT ON;
THROW 51021,
    'Guild honor activation is blocked: verify the real guild/Gold schema and transaction owner, then author a reviewed atomic migration.',
    1;
