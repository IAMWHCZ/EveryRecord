namespace EveryRecord.Application.Jobs
{
    [TickerFunction(functionName: "Send Notifications", cronExpression: "0 * * * *")]
    internal class DatabaseBackupJob
    {
    }
}
