/*
  Migration: guild skill level storage.

  Schema notes:
  - The external guild schema and GuildID data type are not confirmed.
    INT is used here based on PlayerCharacter.ConsortiaID (System.Int32); physical DB type is still an assumption. Align with the
    actual guild identifier before applying this migration if necessary.
  - No foreign key is declared because the referenced schema is unknown.
  - SkillType identifiers are represented as ASCII-compatible varchar tokens
    (letters, digits, underscore); this migration does not invent a skill list.
  - If the table already exists, it is validated, never silently repaired.
*/

SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.GuildSkillLevel', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GuildSkillLevel
    (
        GuildID   INT      NOT NULL,
        SkillType VARCHAR(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [Level]   TINYINT     NOT NULL,

        CONSTRAINT PK_GuildSkillLevel
            PRIMARY KEY CLUSTERED (GuildID, SkillType),

        CONSTRAINT CK_GuildSkillLevel_SkillType_AsciiToken
            CHECK
            (
                DATALENGTH(SkillType) BETWEEN 1 AND 64
                AND SkillType NOT LIKE '%[^A-Za-z0-9_]%' COLLATE Latin1_General_100_BIN2
            ),

        CONSTRAINT CK_GuildSkillLevel_Level_Range
            CHECK ([Level] BETWEEN 0 AND 9)
    );
END
ELSE
BEGIN
    DECLARE @TableId INT = OBJECT_ID(N'dbo.GuildSkillLevel', N'U');

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.columns
        WHERE object_id = @TableId AND name = N'GuildID'
          AND system_type_id = TYPE_ID(N'int') AND is_nullable = 0
    )
        THROW 51001, 'dbo.GuildSkillLevel exists with an incompatible GuildID column; no changes made.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.columns
        WHERE object_id = @TableId AND name = N'SkillType'
          AND system_type_id = TYPE_ID(N'varchar') AND max_length = 64
          AND is_nullable = 0
    )
        THROW 51002, 'dbo.GuildSkillLevel exists with an incompatible SkillType column; no changes made.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.columns
        WHERE object_id = @TableId AND name = N'Level'
          AND system_type_id = TYPE_ID(N'tinyint') AND is_nullable = 0
    )
        THROW 51003, 'dbo.GuildSkillLevel exists with an incompatible Level column; no changes made.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.key_constraints AS kc
        WHERE kc.parent_object_id = @TableId AND kc.type = N'PK'
          AND
          (
              SELECT COUNT(*) FROM sys.index_columns AS ic
              WHERE ic.object_id = @TableId AND ic.index_id = kc.unique_index_id
                AND ic.key_ordinal > 0
          ) = 2
          AND EXISTS
          (
              SELECT 1 FROM sys.index_columns AS ic
              JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
              WHERE ic.object_id = @TableId AND ic.index_id = kc.unique_index_id
                AND ic.key_ordinal = 1 AND c.name = N'GuildID'
          )
          AND EXISTS
          (
              SELECT 1 FROM sys.index_columns AS ic
              JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
              WHERE ic.object_id = @TableId AND ic.index_id = kc.unique_index_id
                AND ic.key_ordinal = 2 AND c.name = N'SkillType'
          )
    )
        THROW 51004, 'dbo.GuildSkillLevel exists without the expected (GuildID, SkillType) primary key; no changes made.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = @TableId AND name = N'CK_GuildSkillLevel_SkillType_AsciiToken'
    )
        THROW 51005, 'dbo.GuildSkillLevel is missing its SkillType validation constraint; no changes made.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = @TableId AND name = N'CK_GuildSkillLevel_Level_Range'
    )
        THROW 51006, 'dbo.GuildSkillLevel is missing its Level validation constraint; no changes made.', 1;
END;
