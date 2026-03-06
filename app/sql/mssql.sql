
-- ============================================================
-- Migration: Initial schema for Referral Tracking System
-- ============================================================

-- 1. Create database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ReferralDB')
BEGIN
    CREATE DATABASE ReferralDB;
END
GO

USE ReferralDB;
GO

-- 2. Agents table
IF NOT EXISTS (
    SELECT * FROM sys.objects
    WHERE object_id = OBJECT_ID(N'[dbo].[Agents]') AND type = N'U'
)
BEGIN
    CREATE TABLE [dbo].[Agents] (
        [Id]           INT IDENTITY(1,1)  NOT NULL,
        [ParentId]     INT                    NULL,
        [FirstName]    NVARCHAR(100)      NOT NULL,
        [LastName]     NVARCHAR(100)      NOT NULL,
        [PhoneNumber]  NVARCHAR(20)       NOT NULL,
        [Username]     NVARCHAR(100)      NOT NULL,
        [PasswordHash] NVARCHAR(500)      NOT NULL,
        [Status]       NVARCHAR(50)       NOT NULL CONSTRAINT [DF_Agents_Status]    DEFAULT ('inactive'),
        [CreatedAt]    DATETIME2          NOT NULL CONSTRAINT [DF_Agents_CreatedAt] DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_Agents]               PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Agents_Username]      UNIQUE ([Username]),
        CONSTRAINT [FK_Agents_ParentAgent]   FOREIGN KEY ([ParentId])
            REFERENCES [dbo].[Agents]([Id])
    );

    CREATE NONCLUSTERED INDEX [IX_Agents_ParentId] ON [dbo].[Agents]([ParentId]);
END
GO

-- 3. Sessions table
IF NOT EXISTS (
    SELECT * FROM sys.objects
    WHERE object_id = OBJECT_ID(N'[dbo].[Sessions]') AND type = N'U'
)
BEGIN
    CREATE TABLE [dbo].[Sessions] (
        [Id]         UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_Sessions_Id]        DEFAULT (NEWID()),
        [AgentId]    INT              NOT NULL,
        [CreatedAt]  DATETIME2        NOT NULL CONSTRAINT [DF_Sessions_CreatedAt] DEFAULT (GETUTCDATE()),
        [ExpiresAt]  DATETIME2        NOT NULL,
        CONSTRAINT [PK_Sessions]       PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Sessions_Agent] FOREIGN KEY ([AgentId])
            REFERENCES [dbo].[Agents]([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_Sessions_AgentId]   ON [dbo].[Sessions]([AgentId]);
    CREATE NONCLUSTERED INDEX [IX_Sessions_ExpiresAt] ON [dbo].[Sessions]([ExpiresAt]);
END
GO

-- NOTE: The initial admin agent (username: admin, password: Password123!) is seeded
-- automatically by the application on first startup via the C# startup seeder.
-- No manual password hash insertion is required here.