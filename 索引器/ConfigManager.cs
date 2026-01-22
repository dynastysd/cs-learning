using System;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 配置文件管理器示例
/// 这个类演示了如何使用索引器创建实用的配置文件管理系统
/// 支持不同类型的配置项、类型转换和配置验证
/// </summary>
public class ConfigManager
{
    // 配置数据存储
    private Dictionary<string, string> rawData;
    private Dictionary<string, ConfigType> typeInfo;
    
    // 配置变更事件
    public event EventHandler<ConfigChangedEventArgs> ConfigChanged;

    /// <summary>
    /// 配置项的数据类型枚举
    /// </summary>
    public enum ConfigType
    {
        String,      // 字符串
        Integer,     // 整数
        Double,      // 浮点数
        Boolean,     // 布尔值
        DateTime,    // 日期时间
        Json,        // JSON对象
        ConnectionString,  // 连接字符串
        FilePath,    // 文件路径
        Url          // URL地址
    }

    /// <summary>
    /// 构造函数：初始化配置管理器
    /// </summary>
    public ConfigManager()
    {
        rawData = new Dictionary<string, string>();
        typeInfo = new Dictionary<string, ConfigType>();
        LoadDefaultConfigs();
    }

    /// <summary>
    /// 字符串索引器：支持键值对配置访问
    /// 
    /// 特点：
    /// 1. 自动类型转换和验证
    /// 2. 支持默认值
    /// 3. 配置变更通知
    /// 4. 完整的错误处理
    /// </summary>
    /// <param name="key">配置键</param>
    /// <returns>配置值的字符串表示</returns>
    public string this[string key]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("配置键不能为空或空白", nameof(key));
            
            if (rawData.TryGetValue(key, out string value))
            {
                return value;
            }
            
            return null; // 键不存在返回null
        }
        
        set
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("配置键不能为空或空白", nameof(key));
            
            string oldValue = rawData.ContainsKey(key) ? rawData[key] : null;
            rawData[key] = value ?? string.Empty;
            
            // 触发配置变更事件
            OnConfigChanged(new ConfigChangedEventArgs(key, oldValue, value));
        }
    }

    /// <summary>
    /// 泛型索引器：支持类型安全的配置访问
    /// </summary>
    /// <typeparam name="T">配置值的类型</typeparam>
    /// <param name="key">配置键</param>
    /// <returns>指定类型的配置值</returns>
    public T GetValue<T>(string key)
    {
        string stringValue = this[key];
        if (stringValue == null)
            return default(T);
        
        try
        {
            // 处理可空类型
            Type underlyingType = Nullable.GetUnderlyingType(typeof(T));
            if (underlyingType != null)
                return (T)Convert.ChangeType(stringValue, underlyingType);
            
            return (T)Convert.ChangeType(stringValue, typeof(T));
        }
        catch (Exception ex) when (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
        {
            throw new InvalidOperationException($"无法将配置项 '{key}' 的值 '{stringValue}' 转换为类型 {typeof(T).Name}", ex);
        }
    }

    /// <summary>
    /// 泛型索引器（set版本）：类型安全的配置设置
    /// </summary>
    /// <typeparam name="T">配置值的类型</typeparam>
    /// <param name="key">配置键</param>
    /// <param name="value">配置值</param>
    public void SetValue<T>(string key, T value)
    {
        this[key] = value?.ToString() ?? string.Empty;
    }

    /// <summary>
    /// 双索引器：支持按环境分类的配置访问
    /// </summary>
    /// <param name="environment">环境名称（开发、测试、生产等）</param>
    /// <param name="key">配置键</param>
    /// <returns>环境特定配置值</returns>
    public string this[string environment, string key]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(environment))
                throw new ArgumentException("环境名称不能为空或空白", nameof(environment));
            
            string envKey = $"{environment}.{key}";
            return this[envKey];
        }
        
        set
        {
            if (string.IsNullOrWhiteSpace(environment))
                throw new ArgumentException("环境名称不能为空或空白", nameof(environment));
            
            string envKey = $"{environment}.{key}";
            this[envKey] = value;
        }
    }

    /// <summary>
    /// 初始化默认配置
    /// </summary>
    private void LoadDefaultConfigs()
    {
        // 数据库配置
        this["database.host"] = "localhost";
        this["database.port"] = "5432";
        this["database.name"] = "myapp";
        this["database.username"] = "admin";
        this["database.password"] = "password";
        this["database.timeout"] = "30";
        
        // 应用程序配置
        this["app.name"] = "MyApplication";
        this["app.version"] = "1.0.0";
        this["app.debug"] = "true";
        this["app.max_connections"] = "100";
        this["app.log_level"] = "INFO";
        
        // 缓存配置
        this["cache.enabled"] = "true";
        this["cache.ttl"] = "3600";
        this["cache.provider"] = "Redis";
        
        // API配置
        this["api.base_url"] = "https://api.example.com";
        this["api.timeout"] = "30000";
        this["api.rate_limit"] = "1000";
        
        // 邮件配置
        this["smtp.host"] = "smtp.gmail.com";
        this["smtp.port"] = "587";
        this["smtp.username"] = "";
        this["smtp.password"] = "";
        this["smtp.enable_ssl"] = "true";
        
        // 设置配置类型信息
        typeInfo["database.port"] = ConfigType.Integer;
        typeInfo["database.timeout"] = ConfigType.Integer;
        typeInfo["app.debug"] = ConfigType.Boolean;
        typeInfo["app.max_connections"] = ConfigType.Integer;
        typeInfo["cache.ttl"] = ConfigType.Integer;
        typeInfo["smtp.port"] = ConfigType.Integer;
        typeInfo["smtp.enable_ssl"] = ConfigType.Boolean;
    }

    /// <summary>
    /// 验证配置项
    /// </summary>
    /// <param name="key">配置键</param>
    /// <returns>验证结果</returns>
    public ConfigValidationResult ValidateConfig(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return new ConfigValidationResult(false, "配置键不能为空");
        
        if (!rawData.ContainsKey(key))
            return new ConfigValidationResult(false, "配置项不存在");
        
        string value = rawData[key];
        
        // 检查是否为必需的配置项
        if (IsRequiredConfig(key) && string.IsNullOrWhiteSpace(value))
        {
            return new ConfigValidationResult(false, "必需的配置项不能为空");
        }
        
        // 类型特定验证
        if (typeInfo.TryGetValue(key, out ConfigType configType))
        {
            return ValidateByType(value, configType);
        }
        
        return new ConfigValidationResult(true, "验证通过");
    }

    /// <summary>
    /// 按类型验证配置值
    /// </summary>
    /// <param name="value">配置值</param>
    /// <param name="type">配置类型</param>
    /// <returns>验证结果</returns>
    private ConfigValidationResult ValidateByType(string value, ConfigType type)
    {
        try
        {
            switch (type)
            {
                case ConfigType.Integer:
                    int.Parse(value);
                    break;
                    
                case ConfigType.Double:
                    double.Parse(value);
                    break;
                    
                case ConfigType.Boolean:
                    bool.Parse(value);
                    break;
                    
                case ConfigType.DateTime:
                    DateTime.Parse(value);
                    break;
                    
                case ConfigType.Url:
                    new Uri(value);
                    break;
                    
                case ConfigType.ConnectionString:
                    if (!value.Contains("="))
                        throw new FormatException("连接字符串格式无效");
                    break;
                    
                case ConfigType.FilePath:
                    if (!string.IsNullOrWhiteSpace(value) && !Path.IsPathRooted(value))
                        throw new FormatException("文件路径必须是绝对路径");
                    break;
            }
            
            return new ConfigValidationResult(true, "验证通过");
        }
        catch (Exception ex)
        {
            return new ConfigValidationResult(false, $"验证失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查是否为必需的配置项
    /// </summary>
    /// <param name="key">配置键</param>
    /// <returns>如果为必需配置返回true</returns>
    private bool IsRequiredConfig(string key)
    {
        string[] requiredKeys = {
            "database.host", "database.name", "database.username",
            "app.name", "app.version"
        };
        
        return Array.Exists(requiredKeys, k => k == key);
    }

    /// <summary>
    /// 获取所有配置项
    /// </summary>
    public IReadOnlyDictionary<string, string> GetAllConfigs()
    {
        return new Dictionary<string, string>(rawData);
    }

    /// <summary>
    /// 按环境获取配置
    /// </summary>
    /// <param name="environment">环境名称</param>
    /// <returns>环境特定配置字典</returns>
    public Dictionary<string, string> GetConfigsByEnvironment(string environment)
    {
        var result = new Dictionary<string, string>();
        
        foreach (var kvp in rawData)
        {
            if (kvp.Key.StartsWith($"{environment}."))
            {
                string configKey = kvp.Key.Substring(environment.Length + 1);
                result[configKey] = kvp.Value;
            }
        }
        
        return result;
    }

    /// <summary>
    /// 导出配置到文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    public void ExportToFile(string filePath)
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("# 配置文件 - 自动生成");
            writer.WriteLine($"# 生成时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine();
            
            foreach (var kvp in rawData)
            {
                writer.WriteLine($"{kvp.Key}={kvp.Value}");
            }
        }
    }

    /// <summary>
    /// 从文件导入配置
    /// </summary>
    /// <param name="filePath">文件路径</param>
    public void ImportFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"配置文件不存在: {filePath}");
        
        rawData.Clear();
        
        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string trimmedLine = line.Trim();
            
            // 跳过空行和注释行
            if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("#"))
                continue;
            
            int equalsIndex = trimmedLine.IndexOf('=');
            if (equalsIndex > 0)
            {
                string key = trimmedLine.Substring(0, equalsIndex).Trim();
                string value = trimmedLine.Substring(equalsIndex + 1).Trim();
                rawData[key] = value;
            }
        }
    }

    /// <summary>
    /// 触发配置变更事件
    /// </summary>
    /// <param name="e">事件参数</param>
    protected virtual void OnConfigChanged(ConfigChangedEventArgs e)
    {
        ConfigChanged?.Invoke(this, e);
    }

    /// <summary>
    /// 获取配置统计信息
    /// </summary>
    public string GetStatistics()
    {
        int totalConfigs = rawData.Count;
        int requiredConfigs = 0;
        int validatedConfigs = 0;
        
        foreach (var kvp in rawData)
        {
            if (IsRequiredConfig(kvp.Key))
                requiredConfigs++;
            
            var result = ValidateConfig(kvp.Key);
            if (result.IsValid)
                validatedConfigs++;
        }
        
        return $"配置统计:\n" +
               $"  总配置项: {totalConfigs}\n" +
               $"  必需配置: {requiredConfigs}\n" +
               $"  验证通过: {validatedConfigs}\n" +
               $"  验证率: {(validatedConfigs * 100.0 / totalConfigs):F1}%";
    }

    /// <summary>
    /// 重写ToString方法
    /// </summary>
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("配置管理器内容:");
        
        // 按配置类型分组显示
        var groupedConfigs = new Dictionary<ConfigType, List<string>>();
        
        foreach (var kvp in rawData)
        {
            ConfigType type = typeInfo.ContainsKey(kvp.Key) ? typeInfo[kvp.Key] : ConfigType.String;
            
            if (!groupedConfigs.ContainsKey(type))
                groupedConfigs[type] = new List<string>();
            
            groupedConfigs[type].Add($"{kvp.Key}={kvp.Value}");
        }
        
        foreach (var group in groupedConfigs)
        {
            sb.AppendLine($"\n{group.Key} 配置:");
            foreach (string config in group.Value)
            {
                sb.AppendLine($"  {config}");
            }
        }
        
        return sb.ToString();
    }
}

/// <summary>
/// 配置验证结果
/// </summary>
public class ConfigValidationResult
{
    public bool IsValid { get; }
    public string Message { get; }
    
    public ConfigValidationResult(bool isValid, string message)
    {
        IsValid = isValid;
        Message = message;
    }
}

/// <summary>
/// 配置变更事件参数
/// </summary>
public class ConfigChangedEventArgs : EventArgs
{
    public string Key { get; }
    public string OldValue { get; }
    public string NewValue { get; }
    public DateTime Timestamp { get; }
    
    public ConfigChangedEventArgs(string key, string oldValue, string newValue)
    {
        Key = key;
        OldValue = oldValue;
        NewValue = newValue;
        Timestamp = DateTime.Now;
    }
}

/// <summary>
/// 演示ConfigManager类使用的主程序
/// </summary>
public class ConfigManagerDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 配置文件管理器示例 ===\n");

        try
        {
            // 创建配置管理器
            ConfigManager configManager = new ConfigManager();
            Console.WriteLine("创建配置管理器成功");

            // 订阅配置变更事件
            configManager.ConfigChanged += (sender, e) =>
            {
                Console.WriteLine($"  配置变更: {e.Key} '{e.OldValue}' -> '{e.NewValue}' ({e.Timestamp:HH:mm:ss})");
            };

            // 使用字符串索引器访问配置
            Console.WriteLine("\n使用字符串索引器访问配置：");
            Console.WriteLine($"  数据库主机: {configManager["database.host"]}");
            Console.WriteLine($"  应用名称: {configManager["app.name"]}");
            Console.WriteLine($"  调试模式: {configManager["app.debug"]}");

            // 使用泛型索引器访问配置
            Console.WriteLine("\n使用泛型索引器访问配置：");
            string appName = configManager.GetValue<string>("app.name");
            bool isDebug = configManager.GetValue<bool>("app.debug");
            int maxConnections = configManager.GetValue<int>("app.max_connections");
            
            Console.WriteLine($"  应用名称: {appName}");
            Console.WriteLine($"  调试模式: {isDebug}");
            Console.WriteLine($"  最大连接数: {maxConnections}");

            // 修改配置并触发事件
            Console.WriteLine("\n修改配置（将触发事件）：");
            configManager["app.debug"] = "false";
            configManager.SetValue("app.max_connections", 200);

            // 使用环境特定索引器
            Console.WriteLine("\n使用环境特定索引器：");
            configManager["development", "api.timeout"] = "5000";
            configManager["production", "api.timeout"] = "30000";
            
            Console.WriteLine($"  开发环境API超时: {configManager["development", "api.timeout"]}");
            Console.WriteLine($"  生产环境API超时: {configManager["production", "api.timeout"]}");

            // 验证配置
            Console.WriteLine("\n验证配置：");
            string[] testKeys = { "database.host", "database.port", "app.debug", "invalid_key" };
            foreach (string key in testKeys)
            {
                var result = configManager.ValidateConfig(key);
                Console.WriteLine($"  {key}: {(result.IsValid ? "✓" : "✗")} {result.Message}");
            }

            // 导出配置到文件
            string configFile = "app_config.txt";
            configManager.ExportToFile(configFile);
            Console.WriteLine($"\n配置已导出到文件: {configFile}");

            // 获取配置统计
            Console.WriteLine($"\n{configManager.GetStatistics()}");

            // 显示完整配置内容
            Console.WriteLine($"\n{configManager}");

            // 演示错误处理
            Console.WriteLine("\n演示错误处理：");
            try
            {
                int invalidPort = configManager.GetValue<int>("database.host"); // 类型不匹配
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  捕获异常: {ex.Message}");
            }

            try
            {
                string value = configManager[""]; // 空键
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  捕获异常: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"程序执行出错：{ex.Message}");
        }

        Console.WriteLine("\n=== 示例结束 ===");
    }
}

/* 
使用说明：
这个示例演示了实用配置管理系统的设计：

1. 索引器设计：
   - 字符串索引器：基本的键值对访问
   - 泛型索引器：类型安全的访问
   - 双索引器：环境特定配置

2. 高级特性：
   - 类型验证和转换
   - 配置变更事件通知
   - 环境特定配置支持
   - 文件导入导出

3. 应用场景：
   - 应用程序配置管理
   - 多环境部署配置
   - 用户偏好设置
   - 系统参数管理

4. 设计优势：
   - 类型安全的配置访问
   - 灵活的配置验证机制
   - 事件驱动的配置变更通知
   - 支持配置文件的导入导出

5. 安全性考虑：
   - 敏感信息（如密码）需要额外保护
   - 配置验证防止无效值
   - 支持配置加密存储
   - 访问控制和审计

6. 扩展可能：
   - 添加配置缓存机制
   - 支持动态配置重新加载
   - 添加配置模板功能
   - 支持配置版本控制

7. 最佳实践：
   - 提供默认值和回退机制
   - 定期验证配置有效性
   - 记录配置变更历史
   - 支持配置的加密和签名
*/
