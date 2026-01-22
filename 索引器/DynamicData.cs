using System;
using System.Collections.Generic;

/// <summary>
/// 动态数据访问示例
/// 这个类演示了如何使用不同类型的索引器，包括泛型索引器和动态数据处理
/// 支持多种索引类型和灵活的数据访问方式
/// </summary>
public class DynamicData
{
    // 存储不同类型的数据
    private Dictionary<string, object> data;
    private List<string> tags;
    private Dictionary<string, List<string>> categories;

    /// <summary>
    /// 泛型索引器：支持任意类型的数据存储和检索
    /// 
    /// 特点：
    /// 1. 使用泛型参数T支持类型安全
    /// 2. 运行时类型检查和转换
    /// 3. 支持默认值处理
    /// 4. 灵活的动态数据访问
    /// </summary>
    /// <typeparam name="T">要检索的数据类型</typeparam>
    /// <param name="key">数据键</param>
    /// <returns>指定类型的值，如果类型不匹配或键不存在则返回默认值</returns>
    public T GetValue<T>(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("键不能为空或空白", nameof(key));
        
        if (data.TryGetValue(key, out object value))
        {
            try
            {
                // 尝试将值转换为指定类型
                if (value is T typedValue)
                {
                    return typedValue;
                }
                
                // 如果类型不匹配，尝试使用Convert类转换
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (Exception ex) when (ex is InvalidCastException || ex is FormatException)
            {
                // 类型转换失败，返回类型的默认值
                return default(T);
            }
        }
        
        return default(T); // 键不存在，返回默认值
    }

    /// <summary>
    /// 泛型索引器（set版本）：支持类型安全的数据存储
    /// </summary>
    /// <typeparam name="T">要存储的数据类型</typeparam>
    /// <param name="key">数据键</param>
    /// <param name="value">要存储的值</param>
    public void SetValue<T>(string key, T value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("键不能为空或空白", nameof(key));
        
        data[key] = value;
    }

    /// <summary>
    /// 字符串索引器：支持动态属性访问
    /// </summary>
    /// <param name="propertyName">属性名</param>
    /// <returns>属性值（object类型）</returns>
    public object this[string propertyName]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                throw new ArgumentException("属性名不能为空或空白", nameof(propertyName));
            
            return GetValue<object>(propertyName);
        }
        set
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                throw new ArgumentException("属性名不能为空或空白", nameof(propertyName));
            
            SetValue(propertyName, value);
        }
    }

    /// <summary>
    /// 整数索引器：支持按索引访问存储的数据项
    /// </summary>
    /// <param name="index">索引位置</param>
    /// <returns>指定位置的键值对</returns>
    public KeyValuePair<string, object> this[int index]
    {
        get
        {
            if (index < 0 || index >= data.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。数据包含 {data.Count} 个项。");
            }
            
            int currentIndex = 0;
            foreach (var kvp in data)
            {
                if (currentIndex == index)
                    return kvp;
                currentIndex++;
            }
            
            throw new InvalidOperationException("未找到指定索引的数据项");
        }
    }

    /// <summary>
    /// 双索引器：支持按标签和类别查找
    /// </summary>
    /// <param name="tag">标签</param>
    /// <param name="category">类别</param>
    /// <returns>匹配的字符串列表</returns>
    public List<string> this[string tag, string category]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(tag))
                throw new ArgumentException("标签不能为空或空白", nameof(tag));
            
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("类别不能为空或空白", nameof(category));
            
            var result = new List<string>();
            
            if (categories.TryGetValue(category, out List<string> categoryItems))
            {
                foreach (var item in categoryItems)
                {
                    if (tags.Contains($"{tag}:{item}"))
                    {
                        result.Add(item);
                    }
                }
            }
            
            return result;
        }
    }

    /// <summary>
    /// 枚举索引器：支持按枚举值访问预定义配置
    /// </summary>
    /// <param name="configType">配置类型枚举</param>
    /// <returns>配置值</returns>
    public string this[ConfigType configType]
    {
        get
        {
            string key = configType.ToString().ToLower();
            return GetValue<string>(key) ?? "未配置";
        }
    }

    /// <summary>
    /// 构造函数：初始化动态数据
    /// </summary>
    public DynamicData()
    {
        data = new Dictionary<string, object>();
        tags = new List<string>();
        categories = new Dictionary<string, List<string>>();
        
        // 初始化一些默认数据
        InitializeDefaultData();
    }

    /// <summary>
    /// 初始化默认数据
    /// </summary>
    private void InitializeDefaultData()
    {
        // 设置一些默认属性
        SetValue("name", "DynamicData");
        SetValue("version", 1.0);
        SetValue("created", DateTime.Now);
        SetValue("enabled", true);
        SetValue("max_connections", 100);
        
        // 添加一些标签
        tags.Add("type:system");
        tags.Add("level:info");
        tags.Add("module:core");
        
        // 添加分类数据
        categories["system"] = new List<string> { "config", "log", "cache" };
        categories["user"] = new List<string> { "profile", "settings", "preferences" };
        categories["data"] = new List<string> { "temp", "persistent", "backup" };
    }

    /// <summary>
    /// 添加标签
    /// </summary>
    /// <param name="tag">要添加的标签</param>
    public void AddTag(string tag)
    {
        if (!string.IsNullOrWhiteSpace(tag) && !tags.Contains(tag))
        {
            tags.Add(tag);
        }
    }

    /// <summary>
    /// 移除标签
    /// </summary>
    /// <param name="tag">要移除的标签</param>
    public void RemoveTag(string tag)
    {
        tags.Remove(tag);
    }

    /// <summary>
    /// 添加类别项
    /// </summary>
    /// <param name="category">类别</param>
    /// <param name="item">项目</param>
    public void AddCategoryItem(string category, string item)
    {
        if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(item))
            return;
        
        if (!categories.ContainsKey(category))
        {
            categories[category] = new List<string>();
        }
        
        if (!categories[category].Contains(item))
        {
            categories[category].Add(item);
        }
    }

    /// <summary>
    /// 获取所有键
    /// </summary>
    public IReadOnlyCollection<string> Keys => data.Keys;

    /// <summary>
    /// 获取所有标签
    /// </summary>
    public IReadOnlyCollection<string> Tags => tags;

    /// <summary>
    /// 获取数据项数量
    /// </summary>
    public int Count => data.Count;

    /// <summary>
    /// 检查是否包含指定的键
    /// </summary>
    /// <param name="key">要检查的键</param>
    /// <returns>如果包含返回true，否则返回false</returns>
    public bool ContainsKey(string key)
    {
        return data.ContainsKey(key);
    }

    /// <summary>
    /// 清除所有数据
    /// </summary>
    public void Clear()
    {
        data.Clear();
        tags.Clear();
        categories.Clear();
    }

    /// <summary>
    /// 获取数据统计信息
    /// </summary>
    public string GetStatistics()
    {
        return $"动态数据统计:\n" +
               $"  数据项数量: {Count}\n" +
               $"  标签数量: {tags.Count}\n" +
               $"  类别数量: {categories.Count}";
    }

    /// <summary>
    /// 重写ToString方法
    /// </summary>
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("DynamicData 内容:");
        
        sb.AppendLine("数据项:");
        foreach (var kvp in data)
        {
            sb.AppendLine($"  {kvp.Key} = {kvp.Value} ({kvp.Value?.GetType().Name})");
        }
        
        sb.AppendLine("标签:");
        foreach (var tag in tags)
        {
            sb.AppendLine($"  {tag}");
        }
        
        sb.AppendLine("分类:");
        foreach (var kvp in categories)
        {
            sb.AppendLine($"  {kvp.Key}: {string.Join(", ", kvp.Value)}");
        }
        
        return sb.ToString();
    }
}

/// <summary>
/// 配置类型枚举
/// </summary>
public enum ConfigType
{
    /// <summary>数据库配置</summary>
    Database,
    
    /// <summary>缓存配置</summary>
    Cache,
    
    /// <summary>日志配置</summary>
    Logging,
    
    /// <summary>安全配置</summary>
    Security,
    
    /// <summary>网络配置</summary>
    Network
}

/// <summary>
/// 演示DynamicData类使用的主程序
/// </summary>
public class DynamicDataDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 动态索引器示例 ===\n");

        try
        {
            // 创建动态数据实例
            DynamicData dynamicData = new DynamicData();
            Console.WriteLine("创建动态数据实例成功");

            // 使用泛型索引器存储和获取数据
            Console.WriteLine("\n使用泛型索引器：");
            dynamicData.SetValue("user_name", "张三");
            dynamicData.SetValue("user_age", 25);
            dynamicData.SetValue("user_active", true);
            dynamicData.SetValue("login_count", 42);
            
            string userName = dynamicData.GetValue<string>("user_name");
            int userAge = dynamicData.GetValue<int>("user_age");
            bool isActive = dynamicData.GetValue<bool>("user_active");
            
            Console.WriteLine($"  用户名: {userName}");
            Console.WriteLine($"  年龄: {userAge}");
            Console.WriteLine($"  是否激活: {isActive}");
            Console.WriteLine($"  登录次数: {dynamicData.GetValue<int>("login_count")}");

            // 使用字符串索引器（动态属性访问）
            Console.WriteLine("\n使用字符串索引器（动态属性访问）：");
            dynamicData["last_login"] = DateTime.Now.AddDays(-1);
            dynamicData["ip_address"] = "192.168.1.100";
            
            Console.WriteLine($"  最后登录: {dynamicData["last_login"]}");
            Console.WriteLine($"  IP地址: {dynamicData["ip_address"]}");

            // 使用整数索引器
            Console.WriteLine("\n使用整数索引器（按索引访问键值对）：");
            for (int i = 0; i < Math.Min(5, dynamicData.Count); i++)
            {
                var kvp = dynamicData[i];
                Console.WriteLine($"  [{i}] {kvp.Key} = {kvp.Value}");
            }

            // 使用枚举索引器
            Console.WriteLine("\n使用枚举索引器：");
            ConfigType[] configTypes = { ConfigType.Database, ConfigType.Cache, ConfigType.Logging };
            foreach (var configType in configTypes)
            {
                Console.WriteLine($"  {configType}: {dynamicData[configType]}");
            }

            // 添加标签和分类数据
            Console.WriteLine("\n添加标签和分类数据：");
            dynamicData.AddTag("user:authenticated");
            dynamicData.AddTag("session:active");
            dynamicData.AddTag("priority:high");
            
            dynamicData.AddCategoryItem("permissions", "read");
            dynamicData.AddCategoryItem("permissions", "write");
            dynamicData.AddCategoryItem("permissions", "execute");
            
            Console.WriteLine($"  标签数量: {dynamicData.Tags.Count}");
            Console.WriteLine($"  标签: {string.Join(", ", dynamicData.Tags)}");

            // 使用双索引器查找
            Console.WriteLine("\n使用双索引器查找：");
            var foundItems = dynamicData["user", "permissions"];
            Console.WriteLine($"  用户权限项: {string.Join(", ", foundItems)}");

            // 演示类型转换和错误处理
            Console.WriteLine("\n演示类型转换和错误处理：");
            int invalidInt = dynamicData.GetValue<int>("user_name"); // 类型不匹配
            Console.WriteLine($"  类型不匹配时的默认值: {invalidInt}");
            
            string nonExistent = dynamicData.GetValue<string>("non_existent_key");
            Console.WriteLine($"  不存在键的默认值: {nonExistent ?? "null"}");

            // 尝试使用不存在的索引
            try
            {
                var kvp = dynamicData[100]; // 超出范围
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"  捕获异常: {ex.Message}");
            }

            // 显示完整统计信息
            Console.WriteLine($"\n{dynamicData.GetStatistics()}");
            
            // 显示完整内容
            Console.WriteLine($"\n{dynamicData}");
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
这个示例演示了动态索引器的高级用法：

1. 泛型索引器特点：
   - 支持任意类型的数据存储和检索
   - 运行时类型检查和转换
   - 类型安全的动态数据访问
   - 支持默认值处理

2. 多种索引器支持：
   - 字符串索引器：动态属性访问
   - 整数索引器：按索引访问键值对
   - 双索引器：按标签和类别查找
   - 枚举索引器：预定义配置访问

3. 应用场景：
   - 动态配置系统
   - 灵活的数据模型
   - 插件系统
   - 动态属性访问

4. 设计优势：
   - 高度灵活的数据访问方式
   - 类型安全的泛型支持
   - 支持多种查询模式
   - 运行时类型检查

5. 性能考虑：
   - 泛型索引器提供更好的性能
   - 避免装箱拆箱操作
   - 支持高效的查找算法
   - 可以添加缓存机制

6. 错误处理：
   - 类型转换失败处理
   - 键不存在时的默认值
   - 索引越界检查
   - 参数验证

7. 扩展可能：
   - 添加数据验证
   - 支持序列化
   - 添加事件通知
   - 支持数据绑定

8. 最佳实践：
   - 使用泛型提高类型安全
   - 提供清晰的错误处理
   - 文档化索引器行为
   - 考虑性能影响
*/
