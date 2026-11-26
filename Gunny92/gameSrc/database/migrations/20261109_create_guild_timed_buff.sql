/*
  Prepared migration only. DO NOT execute until GuildID's physical type and
  the existing honor/Gold debit procedures have been verified against the DB.
  This adds isolated persistence for one active guild buff; it does not alter
  existing tables or perform currency operations.
*/
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.GuildTimedBuff', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GuildTimedBuff
    (
        GuildID          INT          NOT NULL,
        Tier             TINYINT      NOT NULL,
        ActivatedByUserID INT         NOT NULL,
        ActivatedAt      DATETIME2(0) NOT NULL,
        ExpiresAt        DATETIME2(0) NOT NULL,
        Version          ROWVERSION   NOT NULL,

        CONSTRAINT PK_GuildTimedBuff PRIMARY KEY CLUSTERED (GuildID),
        CONSTRAINT CK_GuildTimedBuff_Tier CHECK (Tier BETWEEN 1 AND 9),
        CONSTRAINT CK_GuildTimedBuff_Expiry CHECK (ExpiresAt > ActivatedAt)
    );
END;
ELSE
BEGIN
    THROW 51020, 'dbo.GuildTimedBuff already exists; validate its schema manually before applying this prepared migration.', 1;
END;
