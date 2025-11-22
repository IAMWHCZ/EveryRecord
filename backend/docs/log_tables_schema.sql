-- 建库语句
IF NOT EXISTS (SELECT name FROM master.sys.databases WHERE name = N'EveryRecord')
BEGIN
    CREATE DATABASE [EveryRecord];
    PRINT '数据库EveryRecord创建成功';
END
ELSE
    PRINT '数据库EveryRecord已存在';
GO

USE [EveryRecord];
GO

-- 确保日志表所在的模式存在
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'dbo')
BEGIN
    EXEC('CREATE SCHEMA [dbo]');
END
GO

-- SystemLogs表建表SQL
CREATE TABLE [dbo].[SystemLogs] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL,
    [Timestamp] DATETIME2(3) NOT NULL,
    [Level] NVARCHAR(128) NOT NULL,
    [Message] NVARCHAR(MAX) NULL,
    [SourceContext] NVARCHAR(512) NULL,
    [Exception] NVARCHAR(MAX) NULL,
    [LogEvent] NVARCHAR(MAX) NULL,
    [MachineName] NVARCHAR(128) NULL,
    [ThreadId] INT NULL,
    CONSTRAINT [PK_SystemLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 创建索引以提高查询性能
CREATE NONCLUSTERED INDEX [IX_SystemLogs_Timestamp] ON [dbo].[SystemLogs] ([Timestamp] DESC);
CREATE NONCLUSTERED INDEX [IX_SystemLogs_Level] ON [dbo].[SystemLogs] ([Level]);
CREATE NONCLUSTERED INDEX [IX_SystemLogs_SourceContext] ON [dbo].[SystemLogs] ([SourceContext]);


-- UserActivityLogs表建表SQL
CREATE TABLE [dbo].[UserActivityLogs] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL,
    [Timestamp] DATETIME2(3) NOT NULL,
    [Level] NVARCHAR(128) NOT NULL,
    [Message] NVARCHAR(MAX) NULL,
    [SourceContext] NVARCHAR(512) NULL,
    [Exception] NVARCHAR(MAX) NULL,
    [LogEvent] NVARCHAR(MAX) NULL,
    [MachineName] NVARCHAR(128) NULL,
    [ThreadId] INT NULL,
    [UserId] NVARCHAR(128) NULL,
    [RequestPath] NVARCHAR(256) NULL,
    [ActionType] NVARCHAR(50) NULL,
    CONSTRAINT [PK_UserActivityLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 创建索引以提高查询性能
CREATE NONCLUSTERED INDEX [IX_UserActivityLogs_Timestamp] ON [dbo].[UserActivityLogs] ([Timestamp] DESC);
CREATE NONCLUSTERED INDEX [IX_UserActivityLogs_UserId] ON [dbo].[UserActivityLogs] ([UserId]);
CREATE NONCLUSTERED INDEX [IX_UserActivityLogs_RequestPath] ON [dbo].[UserActivityLogs] ([RequestPath]);
CREATE NONCLUSTERED INDEX [IX_UserActivityLogs_ActionType] ON [dbo].[UserActivityLogs] ([ActionType]);


-- ErrorLogs表建表SQL
CREATE TABLE [dbo].[ErrorLogs] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL,
    [Timestamp] DATETIME2(3) NOT NULL,
    [Level] NVARCHAR(128) NOT NULL,
    [Message] NVARCHAR(MAX) NULL,
    [SourceContext] NVARCHAR(512) NULL,
    [Exception] NVARCHAR(MAX) NULL,
    [LogEvent] NVARCHAR(MAX) NULL,
    [MachineName] NVARCHAR(128) NULL,
    [ThreadId] INT NULL,
    [ExceptionDetails] NVARCHAR(MAX) NULL,
    [RequestPath] NVARCHAR(256) NULL,
    CONSTRAINT [PK_ErrorLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 创建索引以提高查询性能
CREATE NONCLUSTERED INDEX [IX_ErrorLogs_Timestamp] ON [dbo].[ErrorLogs] ([Timestamp] DESC);
CREATE NONCLUSTERED INDEX [IX_ErrorLogs_Level] ON [dbo].[ErrorLogs] ([Level]);
CREATE NONCLUSTERED INDEX [IX_ErrorLogs_RequestPath] ON [dbo].[ErrorLogs] ([RequestPath]);
CREATE NONCLUSTERED INDEX [IX_ErrorLogs_SourceContext] ON [dbo].[ErrorLogs] ([SourceContext]);


-- ApiRequestLogs表建表SQL (接口请求日志表)
CREATE TABLE [dbo].[ApiRequestLogs] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL,
    [Timestamp] DATETIME2(3) NOT NULL,
    [RequestMethod] NVARCHAR(10) NOT NULL,
    [RequestPath] NVARCHAR(500) NOT NULL,
    [RequestHeaders] NVARCHAR(MAX) NULL, -- JSON格式的请求头
    [RequestBody] NVARCHAR(MAX) NULL, -- JSON格式的请求体（可选）
    [StatusCode] INT NOT NULL,
    [ResponseHeaders] NVARCHAR(MAX) NULL, -- JSON格式的响应头
    [ResponseBody] NVARCHAR(MAX) NULL, -- JSON格式的响应体（可选）
    [ResponseTime] INT NOT NULL, -- 毫秒
    [UserId] NVARCHAR(128) NULL,
    [UserAgent] NVARCHAR(MAX) NULL,
    [ClientIP] NVARCHAR(50) NULL,
    [ServerName] NVARCHAR(128) NULL,
    [CorrelationId] NVARCHAR(100) NULL,
    [Properties] NVARCHAR(MAX) NULL, -- JSON格式的额外属性
    CONSTRAINT [PK_ApiRequestLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 为ApiRequestLogs表创建索引以提高查询性能
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_Timestamp] ON [dbo].[ApiRequestLogs] ([Timestamp] DESC);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_RequestPath] ON [dbo].[ApiRequestLogs] ([RequestPath]);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_StatusCode] ON [dbo].[ApiRequestLogs] ([StatusCode]);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_UserId] ON [dbo].[ApiRequestLogs] ([UserId]);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_CorrelationId] ON [dbo].[ApiRequestLogs] ([CorrelationId]);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_RequestMethod] ON [dbo].[ApiRequestLogs] ([RequestMethod]);
CREATE NONCLUSTERED INDEX [IX_ApiRequestLogs_ClientIP] ON [dbo].[ApiRequestLogs] ([ClientIP]);