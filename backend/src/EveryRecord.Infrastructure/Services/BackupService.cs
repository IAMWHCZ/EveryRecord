using System.Security;
using EveryRecord.Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EveryRecord.Infrastructure.Services;

public class BackupService:IBackupService
{
    public async Task<bool> BackupSqlServerAsync(string dbName, string backupPath, DbContext dbContext)
    {
        // 防呆：验证路径安全、防止路径穿越攻击
        if (string.IsNullOrWhiteSpace(backupPath) || Path.GetInvalidPathChars().Any(backupPath.Contains))
            throw new ArgumentException("Invalid backup path.");

        // 确保路径是预设白名单目录（如 AppData/Backups），避免任意路径写入
        var allowedBase = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YourApp", "Backups");
        if (!Path.GetFullPath(backupPath).StartsWith(Path.GetFullPath(allowedBase), StringComparison.OrdinalIgnoreCase))
            throw new SecurityException("Backup path is outside allowed directory.");

        var sql = $"BACKUP DATABASE [{dbName}] TO DISK = @path WITH INIT, COMPRESSION";
    
        try
        {
            var connection = dbContext.Database.GetDbConnection();
            if (connection.State != System.Data.ConnectionState.Open)
                await connection.OpenAsync();

            await using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.Add(new SqlParameter("@path", backupPath));
            await cmd.ExecuteNonQueryAsync();
            return true;
        }
        catch (Exception ex)
        {
            // 记录日志（可结合你的 Redmine 任务跟踪）
            // Log.Error($"Backup failed for {dbName}: {ex.Message}");
            return false;
        }
    }
}