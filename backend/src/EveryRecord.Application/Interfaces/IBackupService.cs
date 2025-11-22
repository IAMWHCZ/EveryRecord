using Microsoft.EntityFrameworkCore;

namespace EveryRecord.Application.Interfaces;

public interface IBackupService
{
    Task<bool> BackupSqlServerAsync(string dbName, string backupPath, DbContext dbContext);
}