using System.Text;

namespace EveryRecord.Shared.Extensions;

public static class StringExtensions
{
    /// <param name="pascalCase">PascalCase字符串</param>
    extension(string pascalCase)
    {
        /// <summary>
        /// 将PascalCase字符串转换为camelCase
        /// </summary>
        /// <returns>小驼峰字符串</returns>
        public string ToCamelCase()
        {
            if (string.IsNullOrEmpty(pascalCase))
                return pascalCase;

            // 移除Controller后缀
            var cleanName = pascalCase.EndsWith("Controller") 
                ? pascalCase.Substring(0, pascalCase.Length - "Controller".Length) 
                : pascalCase;

            if (string.IsNullOrEmpty(cleanName))
                return cleanName;

            // 将首字母转换为小写
            return char.ToLowerInvariant(cleanName[0]) + cleanName.Substring(1);
        }

        /// <summary>
        /// 将方法名转换为路由段（移除Async后缀，转换为小驼峰）
        /// </summary>
        /// <returns>路由段</returns>
        public string MethodToRouteSegment()
        {
            if (string.IsNullOrEmpty(pascalCase))
                return pascalCase;

            // 移除Async后缀
            var cleanName = pascalCase.EndsWith("Async") 
                ? pascalCase.Substring(0, pascalCase.Length - "Async".Length) 
                : pascalCase;

            // 转换为小驼峰
            return ToCamelCase(cleanName);
        }

        /// <summary>
        /// 将版本号转换为路由段（如"2.0"转换为"v2"）
        /// </summary>
        /// <returns>版本路由段</returns>
        public string VersionToRouteSegment()
        {
            if (string.IsNullOrEmpty(pascalCase))
                return "v1";

            // 提取主版本号
            var versionParts = pascalCase.Split('.');
            if (versionParts.Length > 0 && int.TryParse(versionParts[0], out int majorVersion))
            {
                return $"v{majorVersion}";
            }

            return "v1";
        }

        /// <summary>
        /// 将PascalCase转换为kebab-case
        /// </summary>
        /// <returns>kebab-case字符串</returns>
        public string ToKebabCase()
        {
            if (string.IsNullOrEmpty(pascalCase))
                return pascalCase;

            var result = new StringBuilder();
            for (var i = 0; i < pascalCase.Length; i++)
            {
                var c = pascalCase[i];
            
                if (char.IsUpper(c) && i > 0)
                {
                    // 在大写字母前添加连字符
                    result.Append('-');
                }
            
                result.Append(char.ToLowerInvariant(c));
            }

            return result.ToString();
        }
    }
}