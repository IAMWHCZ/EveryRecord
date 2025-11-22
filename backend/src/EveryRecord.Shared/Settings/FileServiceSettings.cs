namespace EveryRecord.Shared.Settings;

public class FileServiceSettings
{
    // 基础存储路径
    public string BasePath { get; set; } = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
    
    // 允许的文件扩展名
    public string[] AllowedExtensions { get; set; } = [".txt", ".pdf", ".docx", ".xlsx", ".png", ".jpg", ".jpeg"];
    
    // 最大文件大小 (MB)
    public int MaxFileSizeMb { get; set; } = 10;
    
    // 自动创建目录
    public bool AutoCreateDirectory { get; set; } = true;
}