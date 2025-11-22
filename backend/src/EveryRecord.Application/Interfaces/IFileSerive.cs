namespace EveryRecord.Application.Interfaces.Files;

public interface IFileService
{
    // 上传文件
    Task<string> UploadAsync(Stream fileStream, string fileName, string directory = "");
    
    // 下载文件
    Task<Stream> DownloadAsync(string filePath);
    
    // 删除文件
    Task<bool> DeleteAsync(string filePath);
    
    // 判断文件是否存在
    Task<bool> ExistsAsync(string filePath);
    
    // 获取文件信息
    Task<FileInfo> GetFileInfoAsync(string filePath);
    
    // 列出目录下所有文件
    Task<IEnumerable<string>> ListFilesAsync(string directory = "");
    
    // 复制文件
    Task<bool> CopyAsync(string sourcePath, string destPath);
    
    // 移动文件
    Task<bool> MoveAsync(string sourcePath, string destPath);
    
    // 获取文件大小
    Task<long> GetFileSizeAsync(string filePath);
}