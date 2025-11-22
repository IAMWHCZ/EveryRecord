-- 创建日志表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Logs' AND xtype='U')
BEGIN
    CREATE TABLE [Logs] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Message] NVARCHAR(128) NOT NULL,
        [MessageTemplate] NVARCHAR(256) NULL,
        [Level] NVARCHAR(128) NOT NULL DEFAULT 'Information',
        [TimeStamp] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [Exception] NVARCHAR(1024) NULL,
        [UserId] NVARCHAR(128) NULL,
        [RequestPath] NVARCHAR(256) NULL,
        [RequestMethod] NVARCHAR(10) NULL,
        [SourceContext] NVARCHAR(256) NULL,
        [MachineName] NVARCHAR(128) NULL,
        [ThreadId] INT NULL,
        [Application] NVARCHAR(128) NULL,
        [Environment] NVARCHAR(50) NULL
    );

    -- 创建索引优化查询性能
    CREATE INDEX IX_Logs_Timestamp ON [Logs] ([TimeStamp] DESC);
    CREATE INDEX IX_Logs_Level ON [Logs] ([Level]);
    CREATE INDEX IX_Logs_UserId ON [Logs] ([UserId]);
    CREATE INDEX IX_Logs_RequestPath ON [Logs] ([RequestPath]);
END
GO

-- 创建日志清理存储过程（可选）
IF EXISTS (SELECT * FROM sysobjects WHERE name='sp_CleanupOldLogs' AND xtype='P')
    DROP PROCEDURE [sp_CleanupOldLogs];
GO

CREATE PROCEDURE [sp_CleanupOldLogs]
    @DaysToKeep INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CutoffDate DATETIME = DATEADD(DAY, -@DaysToKeep, GETUTCDATE());
    
    DELETE FROM [Logs]
    WHERE [TimeStamp] < @CutoffDate;
    
    SELECT @@ROWCOUNT AS DeletedRows;
END
GO