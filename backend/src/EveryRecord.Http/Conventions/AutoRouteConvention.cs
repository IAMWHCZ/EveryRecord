using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.RegularExpressions;

namespace EveryRecord.Http.Conventions;

/// <summary>
/// 控制器级自动路由约定 - 为没有显式路由的action添加路由模板
/// </summary>
public class AutoRouteConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        // 只处理继承自AutoRouteControllerBase的控制器
        if (!controller.ControllerType.IsSubclassOf(typeof(AutoRouteControllerBase)))
            return;

        // 根据控制器命名空间确定API版本
        var kebabCaseControllerName = "";
        if (controller.ControllerType.Namespace != null)
        {
            var namespaceVersion = GetApiVersionFromNamespace(controller.ControllerType.Namespace);
            var controllerName = controller.ControllerName;
            kebabCaseControllerName = ToKebabCase(controllerName);

            var controllerRoute =
                // 为控制器添加版本化路由
                !string.IsNullOrEmpty(namespaceVersion) ? $"api/v{namespaceVersion}/{kebabCaseControllerName}" :
                // 没有版本信息的控制器使用标准路由
                $"api/{kebabCaseControllerName}";

            // 清除现有选择器并添加新的
            controller.Selectors.Clear();
            controller.Selectors.Add(new SelectorModel
            {
                AttributeRouteModel = new AttributeRouteModel
                {
                    Template = controllerRoute
                }
            });
        }

        // 为每个action添加路由
        foreach (var action in controller.Actions)
        {
            var (httpMethod, actionTemplate) = InferRouteInfo(action.ActionName);
            
            // 如果清理后的方法路由名与控制器名称一致，则不显示方法的路由名
            var finalTemplate = actionTemplate.Equals(kebabCaseControllerName, StringComparison.OrdinalIgnoreCase) ? "" : actionTemplate;

            action.Selectors.Clear();
            action.Selectors.Add(new SelectorModel
            {
                AttributeRouteModel = new AttributeRouteModel
                {
                    Template = finalTemplate
                },
                ActionConstraints = { new HttpMethodActionConstraint([httpMethod]) }
            });
        }
    }

    /// <summary>
    /// 根据方法名推断HTTP方法和路由模板
    /// </summary>
    private static (string httpMethod, string template) InferRouteInfo(string actionName)
    {
        var cleanedName = actionName;
        var httpMethod = "POST";

        if (actionName.StartsWith("Get", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "GET";
            cleanedName = actionName[3..];
        }
        else if (actionName.StartsWith("Post", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "POST";
            cleanedName = actionName[4..];
        }
        else if (actionName.StartsWith("Put", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "PUT";
            cleanedName = actionName[3..];
        }
        else if (actionName.StartsWith("Delete", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "DELETE";
            cleanedName = actionName[6..];
        }
        else if (actionName.StartsWith("Patch", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "PATCH";
            cleanedName = actionName[5..];
        }
        else if (actionName.StartsWith("Create", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "POST";
            cleanedName = actionName[6..];
        }
        else if (actionName.StartsWith("Update", StringComparison.OrdinalIgnoreCase))
        {
            httpMethod = "Patch";
            cleanedName = actionName[6..];
        }

        cleanedName = ToKebabCase(cleanedName);

        return string.IsNullOrEmpty(cleanedName) ? (httpMethod, "") : (httpMethod, cleanedName);
    }

    /// <summary>
    /// 转换为kebab-case格式（短横线命名）
    /// </summary>
    private static string ToKebabCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        // 移除前导数字和特殊字符
        name = Regex.Replace(name, "^[^a-zA-Z]*", "");
        if (string.IsNullOrEmpty(name))
            return "";

        // 将大写字母序列转换为小写，用短横线分隔
        name = Regex.Replace(name, "([A-Z]+)([A-Z][a-z])", "$1-$2");
        name = Regex.Replace(name, "([a-z])([A-Z])", "$1-$2");

        // 分割单词
        var words = name.Split('-', '_', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return "";

        // 所有单词都小写，用短横线连接
        return string.Join("-", words.Select(word => word.ToLowerInvariant()));
    }

    private string? GetApiVersionFromNamespace(string namespaceName)
    {
        if (string.IsNullOrEmpty(namespaceName))
            return null;

        if (namespaceName.Contains(".V1") || namespaceName.EndsWith(".V1"))
            return "1";
        if (namespaceName.Contains(".V2") || namespaceName.EndsWith(".V2"))
            return "2";
        if (namespaceName.Contains(".V3") || namespaceName.EndsWith(".V3"))
            return "3";

        return null;
    }
}