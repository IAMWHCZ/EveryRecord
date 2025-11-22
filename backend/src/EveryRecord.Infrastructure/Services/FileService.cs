using EveryRecord.Application.Interfaces.Files;
using EveryRecord.Shared.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EveryRecord.Infrastructure.Services;

public class FileService:IFileService
{
     private readonly FileServiceSettings _options;
    private readonly ILogger<FileService> _logger;

    public FileService(IOptions<FileServiceSettings> options, ILogger<FileService> logger)
    {
        _options = options.Value;
        _logger = logger;
        
        if (_options.AutoCreateDirectory && !Directory.Exists(_options.BasePath))
        {
            Directory.CreateDirectory(_options.BasePath);
            _logger.LogInformation("创建基础目录: {BasePath}", _options.BasePath);
        }
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string directory = "")
    {
        try
        {
            // 验证文件名
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("文件名不能为空", nameof(fileName));

            // 验证文件扩展名
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!_options.AllowedExtensions.Contains(extension))
                throw new InvalidOperationException($"不支持的文件类型: {extension}");

            // 验证文件大小
            if (fileStream.Length > _options.MaxFileSizeMb * 1024 * 1024)
                throw new InvalidOperationException($"文件大小超过限制: {_options.MaxFileSizeMb}MB");

            // 构建完整路径
            var targetDirectory = Path.Combine(_options.BasePath, directory);
            if (_options.AutoCreateDirectory && !Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }

            // 生成唯一文件名避免冲突
            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            var fullPath = Path.Combine(targetDirectory, uniqueFileName);

            // 保存文件
            await using (var fileStreamOutput = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                await fileStream.CopyToAsync(fileStreamOutput);
            }

            _logger.LogInformation("文件上传成功: {FileName} -> {FullPath}", fileName, fullPath);
            
            // 返回相对路径
            return Path.Combine(directory, uniqueFileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文件上传失败: {FileName}", fileName);
            throw;
        }
    }

    public async Task<Stream> DownloadAsync(string filePath)
    {
        try
        {
            var fullPath = Path.Combine(_options.BasePath, filePath);
            
            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("文件不存在: {FilePath}", filePath);
                throw new FileNotFoundException("文件不存在", filePath);
            }

            var memoryStream = new MemoryStream();
            await using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await fileStream.CopyToAsync(memoryStream);
            }

            memoryStream.Position = 0;
            _logger.LogInformation("文件下载成功: {FilePath}", filePath);
            return memoryStream;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文件下载失败: {FilePath}", filePath);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string filePath)
    {
        try
        {
            var fullPath = Path.Combine(_options.BasePath, filePath);
            
            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("尝试删除不存在的文件: {FilePath}", filePath);
                return false;
            }

            await Task.Run(() => File.Delete(fullPath));
            _logger.LogInformation("文件删除成功: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文件删除失败: {FilePath}", filePath);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(string filePath)
    {
        var fullPath = Path.Combine(_options.BasePath, filePath);
        return await Task.Run(() => File.Exists(fullPath));
    }

    public async Task<FileInfo> GetFileInfoAsync(string filePath)
    {
        var fullPath = Path.Combine(_options.BasePath, filePath);
        
        return await Task.Run(() =>
        {
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("文件不存在", filePath);

            return new FileInfo(fullPath);
        });
    }

    public async Task<IEnumerable<string>> ListFilesAsync(string directory = "")
    {
        try
        {
            var targetDirectory = Path.Combine(_options.BasePath, directory);
            
            if (!Directory.Exists(targetDirectory))
                return new List<string>();

            var files = await Task.Run(() => Directory.GetFiles(targetDirectory));
            
            // 返回相对路径

            return files.Select(file => file[(_options.BasePath.Length + 1)..]).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "列出文件失败: {Directory}", directory);
            throw;
        }
    }

    public async Task<bool> CopyAsync(string sourcePath, string destPath)
    {
        try
        {
            var sourceFullPath = Path.Combine(_options.BasePath, sourcePath);
            var destFullPath = Path.Combine(_options.BasePath, destPath);

            if (!File.Exists(sourceFullPath))
            {
                _logger.LogWarning("源文件不存在: {SourcePath}", sourcePath);
                return false;
            }

            // 确保目标目录存在
            var destDirectory = Path.GetDirectoryName(destFullPath);
            if (_options.AutoCreateDirectory && !string.IsNullOrEmpty(destDirectory) && !Directory.Exists(destDirectory))
            {
                Directory.CreateDirectory(destDirectory);
            }

            await Task.Run(() => File.Copy(sourceFullPath, destFullPath, true));
            _logger.LogInformation("文件复制成功: {SourcePath} -> {DestPath}", sourcePath, destPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文件复制失败: {SourcePath} -> {DestPath}", sourcePath, destPath);
            throw;
        }
    }

    public async Task<bool> MoveAsync(string sourcePath, string destPath)
    {
        try
        {
            var sourceFullPath = Path.Combine(_options.BasePath, sourcePath);
            var destFullPath = Path.Combine(_options.BasePath, destPath);

            if (!File.Exists(sourceFullPath))
            {
                _logger.LogWarning("源文件不存在: {SourcePath}", sourcePath);
                return false;
            }

            // 确保目标目录存在
            var destDirectory = Path.GetDirectoryName(destFullPath);
            if (_options.AutoCreateDirectory && !string.IsNullOrEmpty(destDirectory) && !Directory.Exists(destDirectory))
            {
                Directory.CreateDirectory(destDirectory);
            }

            await Task.Run(() => File.Move(sourceFullPath, destFullPath, true));
            _logger.LogInformation("文件移动成功: {SourcePath} -> {DestPath}", sourcePath, destPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文件移动失败: {SourcePath} -> {DestPath}", sourcePath, destPath);
            throw;
        }
    }

    public async Task<long> GetFileSizeAsync(string filePath)
    {
        var fileInfo = await GetFileInfoAsync(filePath);
        return fileInfo.Length;
    }
}