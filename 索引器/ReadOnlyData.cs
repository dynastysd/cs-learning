using System;
using System.Collections.Generic;

/// <summary>
/// 只读数据访问示例
/// 这个类演示了如何使用只读索引器，提供数据访问而不允许修改
/// 常用于配置信息、静态数据或只读缓存
/// </summary>
public class ReadOnlyData
{
    // 私有字段：存储只读数据
    private readonly Dictionary<string, string> data;
    
    // 只读数组数据
    private readonly string[] categories;
    private readonly int[] priorities;

    /// <summary>
    /// 构造函数：初始化只读数据
    /// </summary>
    /// <param name="initialData">初始数据字典</param>
    /// <param name="categories">类别数组</param>
    /// <param name="priorities">优先级数组</param>
    public ReadOnlyData(Dictionary<string, string> initialData, 
                       string[] categories, 
                       int[] priorities)
    {
        // 使用Dictionary的构造函数创建只读副本
        this.data = new Dictionary<string, string>(initialData ?? throw new ArgumentNullException(nameof(initialData)));
        
        // 使用数组的克隆方法创建只读副本
        this.categories = (categories ?? throw new ArgumentNullException(nameof(categories))).Clone() as string[];
        this.priorities = (priorities ?? throw new ArgumentNullException(nameof(priorities))).Clone() as int[];
    }

    /// <summary>
    /// 只读字符串索引器：通过键访问配置数据
    /// 
    /// 特点：
    /// 1. 只有get访问器，没有set访问器
    /// 2. 封装了内部Dictionary的访问
    /// 3. 提供安全的键值查找
    /// 4. 不允许修改内部数据
    /// </summary>
    /// <param name="key">配置键</param>
    /// <returns>配置值，如果键不存在则返回null</returns>
    public string this[string key]
    {
        get 
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("键不能为空或空白", nameof(key));
            }
            
            // 尝试获取值，如果不存在返回null而不是抛出异常
            if (data.TryGetValue(key, out string value))
            {
                return value;
            }
            
            return null; // 键不存在时返回null
        }
    }

    /// <summary>
    /// 只读整数索引器：通过索引访问类别数组
    /// 
    /// 演示只读数组访问：
    /// 1. 提供数组式访问但不允许修改
    /// 2. 包含完整的边界检查
    /// 3. 返回数组元素的副本
    /// </summary>
    /// <param name="index">数组索引</param>
    /// <returns>类别名称</returns>
    public string this[int index]
    {
        get 
        {
            if (index < 0 || index >= categories.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。类别数组包含 {categories.Length} 个元素。");
            }
            
            // 返回数组元素的副本而不是引用
            return categories[index];
        }
    }

    /// <summary>
    /// 只读双索引器：通过类别名称和优先级范围查找数据
    /// 
    /// 演示复杂的只读索引器：
    /// 1. 使用字符串和整数组合作为索引
    /// 2. 实现复杂的查找逻辑
    /// 3. 返回计算结果而非原始数据
    /// </summary>
    /// <param name="category">类别名称</param>
    /// <param name="priority">优先级</param>
    /// <returns>匹配的数据描述</returns>
    public string this[string category, int priority]
    {
        get 
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException("类别不能为空或空白", nameof(category));
            }
            
            if (priority < 1 || priority > 10)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(priority), 
                    "优先级必须在1-10之间");
            }
            
            // 查找匹配的配置项
            foreach (var kvp in data)
            {
                if (kvp.Key.StartsWith($"{category}_") && 
                    kvp.Value.StartsWith($"P{priority}"))
                {
                    return $"类别 '{category}' 优先级 {priority} 的配置: {kvp.Value}";
                }
            }
            
            return $"未找到类别 '{category}' 优先级 {priority} 的配置";
        }
    }

    /// <summary>
    /// 获取类别数组的长度（只读属性）
    /// </summary>
    public int CategoryCount => categories.Length;

    /// <summary>
    /// 获取优先级数组的长度（只读属性）
    /// </summary>
    public int PriorityCount => priorities.Length;

    /// <summary>
    /// 获取所有配置键（只读集合）
    /// </summary>
    public IReadOnlyCollection<string> Keys => data.Keys;

    /// <summary>
    /// 获取所有配置值（只读集合）
    /// </summary>
    public IReadOnlyCollection<string> Values => data.Values;

    /// <summary>
    /// 检查是否包含指定的键
    /// </summary>
    /// <param name="key">要查找的键</param>
    /// <returns>如果包含返回true，否则返回false</returns>
    public bool ContainsKey(string key)
    {
        return data.ContainsKey(key);
    }

    /// <summary>
    /// 尝试获取配置值
    /// </summary>
    /// <param name="key">配置键</param>
    /// <param name="value">输出参数，配置值</param>
    /// <returns>如果找到返回true，否则返回false</returns>
    public bool TryGetValue(string key, out string value)
    {
        return data.TryGetValue(key, out value);
    }

    /// <summary>
    /// 获取只读数据统计信息
    /// </summary>
    public string GetStatistics()
    {
        return $"只读数据统计:\n" +
               $"  配置项数量: {data.Count}\n" +
               $"  类别数量: {CategoryCount}\n" +
               $"  优先级数量: {PriorityCount}";
    }

    /// <summary>
    /// 重写ToString方法
    /// </summary>
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("ReadOnlyData 内容:");
        sb.AppendLine("配置数据:");
        foreach (var kvp in data)
        {
            sb.AppendLine($"  {kvp.Key} = {kvp.Value}");
        }
        
        sb.AppendLine("类别数组:");
        for (int i = 0; i < categories.Length; i++)
        {
            sb.AppendLine($"  [{i}] = {categories[i]}");
        }
        
        sb.AppendLine("优先级数组:");
        for (int i = 0; i < priorities.Length; i++)
        {
            sb.AppendLine($"  [{i}] = {priorities[i]}");
        }
        
        return sb.ToString();
    }
}

/// <summary>
/// 演示ReadOnlyData类使用的主程序
/// </summary>
public class ReadOnlyDataDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 只读索引器示例 ===\n");

        try
        {
            // 准备只读数据
            var configData = new Dictionary<string, string>
            {
                ["database_host"] = "P1 localhost",
                ["database_port"] = "P1 5432",
                ["cache_timeout"] = "P2 3600",
                ["log_level"] = "P3 INFO",
                ["api_timeout"] = "P2 30000"
            };

            string[] categories = { "database", "cache", "api", "log" };
            int[] priorities = { 1, 2, 3, 4, 5 };

            // 创建只读数据实例
            ReadOnlyData readOnlyData = new ReadOnlyData(configData, categories, priorities);
            Console.WriteLine("创建只读数据实例成功");

            // 使用字符串索引器访问配置数据
            Console.WriteLine("\n使用字符串索引器访问配置数据：");
            string[] configKeys = { "database_host", "database_port", "cache_timeout", "unknown_key" };
            
            foreach (string key in configKeys)
            {
                string value = readOnlyData[key];
                Console.WriteLine($"  {key} = {value ?? "null"}");
            }

            // 使用整数索引器访问类别数组
            Console.WriteLine("\n使用整数索引器访问类别数组：");
            for (int i = 0; i < readOnlyData.CategoryCount; i++)
            {
                string category = readOnlyData[i];
                Console.WriteLine($"  类别[{i}] = {category}");
            }

            // 使用双索引器进行复杂查找
            Console.WriteLine("\n使用双索引器查找配置：");
            string[,] searches = {
                { "database", "1" },
                { "cache", "2" },
                { "unknown", "3" }
            };

            for (int i = 0; i < searches.GetLength(0); i++)
            {
                string category = searches[i, 0];
                int priority = int.Parse(searches[i, 1]);
                string result = readOnlyData[category, priority];
                Console.WriteLine($"  {result}");
            }

            // 演示只读特性 - 这些操作会导致编译错误（如果取消注释）：
            /*
            // readOnlyData["database_host"] = "new_value";        // 编译错误：索引器是只读的
            // readOnlyData[0] = "new_category";                    // 编译错误：索引器是只读的
            // readOnlyData["database", 1] = "new_result";          // 编译错误：索引器是只读的
            */

            // 使用辅助方法
            Console.WriteLine("\n使用辅助方法：");
            Console.WriteLine($"  包含 'database_host' 键: {readOnlyData.ContainsKey("database_host")}");
            Console.WriteLine($"  包含 'unknown_key' 键: {readOnlyData.ContainsKey("unknown_key")}");
            
            if (readOnlyData.TryGetValue("cache_timeout", out string timeout))
            {
                Console.WriteLine($"  尝试获取缓存超时: {timeout}");
            }

            if (!readOnlyData.TryGetValue("unknown_key", out string unknown))
            {
                Console.WriteLine($"  尝试获取未知键: 未找到");
            }

            // 显示统计信息
            Console.WriteLine($"\n{readOnlyData.GetStatistics()}");

            // 显示完整内容
            Console.WriteLine($"\n{readOnlyData}");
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
这个示例演示了只读索引器的用法：

1. 只读索引器特点：
   - 只有get访问器，没有set访问器
   - 确保数据不被意外修改
   - 提供安全的只读访问
   - 适合配置信息和静态数据

2. 设计优势：
   - 封装数据访问逻辑
   - 防止数据被恶意或意外修改
   - 提供灵活的查找方式
   - 支持复杂的查询逻辑

3. 应用场景：
   - 配置管理系统
   - 只读缓存
   - 静态数据访问
   - 安全敏感数据访问

4. 最佳实践：
   - 使用readonly字段存储内部数据
   - 提供克隆副本而不是直接引用
   - 使用IReadOnlyCollection接口
   - 文档化索引器的只读特性

5. 安全性考虑：
   - 防止数据被意外修改
   - 提供类型安全访问
   - 支持线程安全的只读访问
   - 减少内存泄漏风险

6. 性能考虑：
   - 只读访问通常更快
   - 避免不必要的复制
   - 支持高效的查找算法
   - 可以添加缓存机制

7. 扩展可能：
   - 添加数据验证
   - 支持数据版本控制
   - 添加数据加密
   - 支持分布式只读数据
*/
