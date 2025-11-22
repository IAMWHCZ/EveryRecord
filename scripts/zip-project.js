#!/usr/bin/env node

const fs = require('fs-extra');
const path = require('path');
const archiver = require('archiver');

// 主函数
async function zipProject() {
    try {
        // 设置路径
        const projectRoot = path.resolve(__dirname, '..');
        const gitignorePath = path.join(projectRoot, '.gitignore');
        const outputPath = path.join(projectRoot, `EveryRecord_${new Date().toISOString().slice(0, 10)}.zip`);

        // 读取.gitignore规则
        console.log('正在读取.gitignore文件...');
        const ignorePatterns = await readGitignore(gitignorePath);
        console.log(`已读取 ${ignorePatterns.length} 条忽略规则`);

        // 创建输出流
        const output = fs.createWriteStream(outputPath);
        const archive = archiver('zip', {
            zlib: { level: 9 } // 最高压缩级别
        });

        // 事件监听
        output.on('close', () => {
            console.log(`压缩完成，总大小: ${(archive.pointer() / 1024 / 1024).toFixed(2)} MB`);
            console.log(`压缩文件已保存至: ${outputPath}`);
        });

        archive.on('error', (err) => {
            throw err;
        });

        // 监听进度
        let processedFiles = 0;
        archive.on('entry', () => {
            processedFiles++;
            if (processedFiles % 100 === 0) {
                console.log(`已处理 ${processedFiles} 个文件...`);
            }
        });

        // 管道连接
        archive.pipe(output);

        // 添加文件，排除.gitignore匹配的文件
        console.log('开始压缩项目文件...');
        await addFilesWithIgnore(archive, projectRoot, '', ignorePatterns);

        // 完成压缩
        await archive.finalize();

    } catch (error) {
        console.error('压缩过程中出现错误:', error);
        process.exit(1);
    }
}

// 读取.gitignore文件并解析规则
async function readGitignore(gitignorePath) {
    try {
        if (!await fs.pathExists(gitignorePath)) {
            console.warn('未找到.gitignore文件，将不排除任何文件');
            return [];
        }

        const content = await fs.readFile(gitignorePath, 'utf8');
        const patterns = content.split('\n')
            .map(line => line.trim())
            .filter(line => line && !line.startsWith('#')); // 过滤空行和注释

        return patterns;
    } catch (error) {
        console.warn('读取.gitignore文件失败:', error.message);
        return [];
    }
}

// 判断文件是否应该被忽略
function shouldIgnore(filePath, ignorePatterns) {
    const relativePath = path.relative(path.resolve(__dirname, '..'), filePath).replace(/\\/g, '/');
    
    // 总是忽略.git目录
    if (relativePath.startsWith('.git/') || relativePath === '.git') {
        return true;
    }

    // 检查每个忽略模式
    for (const pattern of ignorePatterns) {
        if (matchPattern(relativePath, pattern)) {
            return true;
        }
    }

    return false;
}

// 匹配文件路径和忽略模式
function matchPattern(filePath, pattern) {
    // 转换glob模式为正则表达式
    let regexPattern = pattern
        .replace(/\./g, '\\.')
        .replace(/\*/g, '.*')
        .replace(/\?/g, '.')
        .replace(/\[([^\]]+)\]/g, '([$1])');

    // 处理**模式
    regexPattern = regexPattern.replace(/\*\*/g, '.*');

    // 如果模式不是以/开头，则匹配任何位置；否则匹配相对于根目录的位置
    if (!pattern.startsWith('/')) {
        regexPattern = `.*${regexPattern}`;
    } else {
        regexPattern = regexPattern.substring(1); // 移除开头的/
    }

    // 确保完全匹配
    if (!pattern.endsWith('/')) {
        regexPattern = `${regexPattern}$`;
    } else {
        regexPattern = `${regexPattern}.*`;
    }

    const regex = new RegExp(regexPattern, 'i');
    return regex.test(filePath);
}

// 递归添加文件，排除忽略的文件
async function addFilesWithIgnore(archive, dirPath, relativePathInArchive, ignorePatterns) {
    const entries = await fs.readdir(dirPath, { withFileTypes: true });

    for (const entry of entries) {
        const fullPath = path.join(dirPath, entry.name);
        const archivePath = path.join(relativePathInArchive, entry.name).replace(/\\/g, '/');

        // 检查是否应该忽略
        if (shouldIgnore(fullPath, ignorePatterns)) {
            console.log(`忽略: ${fullPath}`);
            continue;
        }

        if (entry.isDirectory()) {
            // 递归处理子目录
            await addFilesWithIgnore(archive, fullPath, archivePath, ignorePatterns);
        } else {
            // 添加文件到压缩包
            archive.file(fullPath, { name: archivePath });
        }
    }
}

// 执行脚本
zipProject();