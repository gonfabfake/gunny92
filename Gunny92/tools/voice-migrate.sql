-- ============================================================================
-- voice-migrate.sql
-- Propósito: criar/verificar (up idempotente) as tabelas de grupos de voz
--            para chat por voz signaling em Db_Tank41_Gunny92.
-- Data: 2026-11-08
-- Idempotente: pode ser executado múltiplas vezes sem erro e sem duplicar objetos.
-- Não grava áudio: apenas DDL de tabelas/índices; nenhum INSERT/UPDATE de mídia.
-- Não altera tabelas do jogo: somente cria tabelas novas IF OBJECT_ID IS NULL;
--            a única relação com tabelas do jogo é a FK opcional
--            FK_VoiceGroups_Owner -> Sys_Users_Detail(UserID), criada apenas
--            se a tabela de referência já existir.
-- Uso (ex.): sqlcmd -S .\SQL2012 -d Db_Tank41_Gunny92 -i D:\Gunny92\tools\voice-migrate.sql
-- ============================================================================
SET NOCOUNT ON;

-- Guard de banco: aborta se o banco alvo não existir (idempotente, sem efeito colateral).
IF DB_ID('Db_Tank41_Gunny92') IS NULL
BEGIN
    RAISERROR('[voice-migrate] Banco Db_Tank41_Gunny92 não encontrado, nada executado.', 16, 1);
    RETURN;
END
GO

USE Db_Tank41_Gunny92;
GO

SET NOCOUNT ON;

-- ============================================================================
-- 1/5 VoiceGroups
-- ============================================================================
IF OBJECT_ID('dbo.VoiceGroups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VoiceGroups (
        ID           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VoiceGroups PRIMARY KEY,
        OwnerID      INT            NOT NULL,
        Nome         NVARCHAR(100)  NOT NULL,
        CodigoHash   NVARCHAR(64)   NOT NULL CONSTRAINT UQ_VoiceGroups_CodigoHash UNIQUE,
        MaxMembers   TINYINT        NOT NULL CONSTRAINT DF_VoiceGroups_MaxMembers DEFAULT (6),
        IsPrivate    BIT            NOT NULL CONSTRAINT DF_VoiceGroups_IsPrivate DEFAULT (1),
        Status       NVARCHAR(20)   NOT NULL CONSTRAINT DF_VoiceGroups_Status DEFAULT (N'open'),
        CreatedAt    DATETIME2      NOT NULL CONSTRAINT DF_VoiceGroups_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt    DATETIME2      NOT NULL CONSTRAINT DF_VoiceGroups_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

-- FK opcional para Sys_Users_Detail somente se a tabela existir e a FK ainda não existir.
IF OBJECT_ID('dbo.Sys_Users_Detail', 'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_VoiceGroups_Owner')
BEGIN
    ALTER TABLE dbo.VoiceGroups
        ADD CONSTRAINT FK_VoiceGroups_Owner
        FOREIGN KEY (OwnerID) REFERENCES dbo.Sys_Users_Detail(UserID);
END
GO

-- ============================================================================
-- 2/5 VoiceGroupMembers
-- ============================================================================
IF OBJECT_ID('dbo.VoiceGroupMembers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VoiceGroupMembers (
        ID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VoiceGroupMembers PRIMARY KEY,
        GroupID  INT           NOT NULL,
        UserID   INT           NOT NULL,
        Role     NVARCHAR(20)  NOT NULL CONSTRAINT DF_VoiceGroupMembers_Role DEFAULT (N'member'), -- 'owner','member','muted'
        IsMuted  BIT           NOT NULL CONSTRAINT DF_VoiceGroupMembers_IsMuted DEFAULT (0),
        JoinedAt DATETIME2     NOT NULL CONSTRAINT DF_VoiceGroupMembers_JoinedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_VoiceGroupMembers_Group
            FOREIGN KEY (GroupID) REFERENCES dbo.VoiceGroups(ID) ON DELETE CASCADE,
        CONSTRAINT UQ_VoiceGroupMembers_GroupUser UNIQUE (GroupID, UserID)
    );
END
GO

-- ============================================================================
-- 3/5 VoiceGroupInvites
-- ============================================================================
IF OBJECT_ID('dbo.VoiceGroupInvites', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VoiceGroupInvites (
        ID             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VoiceGroupInvites PRIMARY KEY,
        GroupID        INT            NOT NULL,
        InvitedBy      INT            NOT NULL,
        InvitedUserID  INT            NULL,
        Nick           NVARCHAR(50)   NULL,
        CodigoHash     NVARCHAR(64)   NOT NULL,
        ExpiresAt      DATETIME2      NOT NULL CONSTRAINT DF_VoiceGroupInvites_ExpiresAt DEFAULT (DATEADD(HOUR, 24, SYSUTCDATETIME())),
        RevokedAt      DATETIME2      NULL,
        UsedAt         DATETIME2      NULL,
        Type           NVARCHAR(20)   NOT NULL CONSTRAINT DF_VoiceGroupInvites_Type DEFAULT (N'group'), -- 'group','private'
        CreatedAt      DATETIME2      NOT NULL CONSTRAINT DF_VoiceGroupInvites_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_VoiceGroupInvites_Group
            FOREIGN KEY (GroupID) REFERENCES dbo.VoiceGroups(ID) ON DELETE CASCADE
    );
END
GO

-- ============================================================================
-- 4/5 VoiceSessions
-- ============================================================================
IF OBJECT_ID('dbo.VoiceSessions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VoiceSessions (
        ID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VoiceSessions PRIMARY KEY,
        UserID    INT            NOT NULL,
        GroupID   INT            NULL,
        TokenHash NVARCHAR(64)   NOT NULL,
        ExpiresAt DATETIME2      NOT NULL CONSTRAINT DF_VoiceSessions_ExpiresAt DEFAULT (DATEADD(SECOND, 60, SYSUTCDATETIME())), -- 60s signaling
        Ip        NVARCHAR(45)   NULL,
        CreatedAt DATETIME2      NOT NULL CONSTRAINT DF_VoiceSessions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_VoiceSessions_Group
            FOREIGN KEY (GroupID) REFERENCES dbo.VoiceGroups(ID) ON DELETE SET NULL
    );
END
GO

-- ============================================================================
-- 5/5 VoiceUserSettings (sem IDENTITY, PK por UserID)
-- ============================================================================
IF OBJECT_ID('dbo.VoiceUserSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VoiceUserSettings (
        UserID         INT       NOT NULL CONSTRAINT PK_VoiceUserSettings PRIMARY KEY,
        MicEnabled     BIT       NOT NULL CONSTRAINT DF_VoiceUserSettings_MicEnabled DEFAULT (1),
        SpeakerEnabled BIT       NOT NULL CONSTRAINT DF_VoiceUserSettings_SpeakerEnabled DEFAULT (1),
        PushToTalk     BIT       NOT NULL CONSTRAINT DF_VoiceUserSettings_PushToTalk DEFAULT (0),
        UpdatedAt      DATETIME2 NOT NULL CONSTRAINT DF_VoiceUserSettings_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

-- ============================================================================
-- Índices NONCLUSTERED idempotentes (IF NOT EXISTS sys.indexes).
-- IX_VoiceGroups_CodigoHash não é criado aqui: a UNIQUE UQ_VoiceGroups_CodigoHash
-- já indexa CodigoHash.
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceGroupMembers_GroupID' AND object_id = OBJECT_ID('dbo.VoiceGroupMembers'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceGroupMembers_GroupID ON dbo.VoiceGroupMembers (GroupID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceGroupMembers_UserID' AND object_id = OBJECT_ID('dbo.VoiceGroupMembers'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceGroupMembers_UserID ON dbo.VoiceGroupMembers (UserID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceGroupInvites_GroupID' AND object_id = OBJECT_ID('dbo.VoiceGroupInvites'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceGroupInvites_GroupID ON dbo.VoiceGroupInvites (GroupID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceGroupInvites_CodigoHash' AND object_id = OBJECT_ID('dbo.VoiceGroupInvites'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceGroupInvites_CodigoHash ON dbo.VoiceGroupInvites (CodigoHash);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceGroupInvites_InvitedUserID' AND object_id = OBJECT_ID('dbo.VoiceGroupInvites'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceGroupInvites_InvitedUserID ON dbo.VoiceGroupInvites (InvitedUserID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceSessions_UserID' AND object_id = OBJECT_ID('dbo.VoiceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceSessions_UserID ON dbo.VoiceSessions (UserID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceSessions_GroupID' AND object_id = OBJECT_ID('dbo.VoiceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceSessions_GroupID ON dbo.VoiceSessions (GroupID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceSessions_TokenHash' AND object_id = OBJECT_ID('dbo.VoiceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceSessions_TokenHash ON dbo.VoiceSessions (TokenHash);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoiceSessions_ExpiresAt' AND object_id = OBJECT_ID('dbo.VoiceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_VoiceSessions_ExpiresAt ON dbo.VoiceSessions (ExpiresAt);
END
GO

PRINT '[voice-migrate] OK: tabelas de voz verificadas/criadas em Db_Tank41_Gunny92.';
