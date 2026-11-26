# Guild honor activation migration — preparation only

No executable DDL is supplied: this checkout has no authoritative schema for
the guild row, Gold ledger, or the stored procedures that own those values.
Inventing column/table names or updating a cached balance would risk a partial
charge. Do not execute a migration until the live schema and transaction owner
are reviewed.

Required migration shape after schema confirmation:

1. Persist the active honor tier and UTC expiry on the authoritative guild
   record (or a normalized table with a unique guild key).
2. Add one transaction-owning database operation that locks/checks the guild
   and member Gold rows, verifies sufficient balance, debits Gold, updates the
   tier/expiry, and commits both changes or neither. Return a result only after
   commit; use affected-row checks to prevent concurrent double activation.
3. Preserve existing Gold accounting/audit semantics and member propagation
   contracts. Make the DDL idempotent only after confirming the actual schema.
4. Never perform this update in application code as separate debit and honor
   writes. Do not run this preparation document as SQL.

Protocol audit: `docs/guild-opcode129-subcode32-audit.md`. Opcode 129 is the
consortia packet, but subcode 32 and its client payload/response are not proven;
therefore no handler binding is made.

Operational note (2026-11-09): `dbo.GuildTimedBuff` was created in
`Db_Tank41_Gunny92` after full backup
`D:\Gunny92\backups\guild_timed_buff_pre_migration_20261109_224647\Db_Tank41_Gunny92.bak`;
`RESTORE VERIFYONLY` passed and there are no activated rows. Source-server
builds pass, but server code has not been deployed or restarted. The AS3 client
was edited, but the published SWF hash matches the old backup and does not
contain the new UI; Flex Ant/`FLEX_HOME` is missing. These facts do not unblock
the transaction/schema or protocol requirements above.
