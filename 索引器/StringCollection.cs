using System;
using System.Collections.Generic;

/// <summary>
/// 字符串集合示例
/// 这个类演示了如何使用索引器创建一个类似List<string>的集合类
/// 包含动态扩展、元素查找和排序功能
/// </summary>
public class StringCollection
{
    // 私有字段：使用List<string>作为内部存储
    private List<string> items;

    /// <summary>
    /// 构造函数：初始化空的字符串集合
    /// </summary>
    public StringCollection()
    {
        items = new List<string>();
    }

    /// <summary>
    /// 构造函数：从现有集合初始化
    /// </summary>
    /// <param name="initialItems">初始字符串数组</param>
    public StringCollection(string[] initialItems)
    {
        items = new List<string>(initialItems ?? throw new ArgumentNullException(nameof(initialItems)));
    }

    /// <summary>
    /// 索引器：通过整数索引访问字符串元素
    /// 
    /// 这个索引器演示：
    /// 1. 基本的数组式访问
    /// 2. 边界检查和异常处理
    /// 3. 空值处理
    /// </summary>
    /// <param name="index">要访问的索引位置</param>
    /// <returns>指定位置的字符串</returns>
    public string this[int index]
    {
        get 
        {
            // 验证索引范围
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。当前集合包含 {items.Count} 个元素。");
            }
            
            return items[index];
        }
        
        set 
        {
            // 验证索引范围
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。当前集合包含 {items.Count} 个元素。");
            }
            
            // 验证value不为null（如果允许null，可以移除这个检查）
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value), "字符串不能为null");
            }
            
            items[index] = value;
        }
    }

    /// <summary>
    /// 字符串索引器：通过键查找字符串
    /// 
    /// 这个索引器演示：
    /// 1. 使用非整数类型作为索引
    /// 2. 查找功能的实现
    /// 3. 处理不存在键的情况
    /// </summary>
    /// <param name="key">要查找的键</param>
    /// <returns>找到的字符串，如果不存在则返回null</returns>
    public string this[string key]
    {
        get 
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("键不能为空或空白", nameof(key));
            }
            
            // 查找包含指定键的字符串
            foreach (string item in items)
            {
                // 简单的键值对解析（格式：key=value）
                int equalsIndex = item.IndexOf('=');
                if (equalsIndex > 0)
                {
                    string itemKey = item.Substring(0, equalsIndex).Trim();
                    if (itemKey.Equals(key, StringComparison.OrdinalIgnoreCase))
                    {
                        return item.Substring(equalsIndex + 1).Trim();
                    }
                }
            }
            
            return null; // 未找到
        }
        
        set 
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("键不能为空或空白", nameof(key));
            }
            
            // 查找并更新现有项，或添加新项
            for (int i = 0; i < items.Count; i++)
            {
                int equalsIndex = items[i].IndexOf('=');
                if (equalsIndex > 0)
                {
                    string itemKey = items[i].Substring(0, equalsIndex).Trim();
                    if (itemKey.Equals(key, StringComparison.OrdinalIgnoreCase))
                    {
                        // 更新现有项
                        items[i] = $"{key} = {value}";
                        return;
                    }
                }
            }
            
            // 添加新项
            items.Add($"{key} = {value}");
        }
    }

    /// <summary>
    /// 获取集合中的元素数量
    /// </summary>
    public int Count => items.Count;

    /// <summary>
    /// 添加字符串到集合
    /// </summary>
    /// <param name="item">要添加的字符串</param>
    public void Add(string item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        
        items.Add(item);
    }

    /// <summary>
    /// 移除指定索引处的元素
    /// </summary>
    /// <param name="index">要移除的索引</param>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= items.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        items.RemoveAt(index);
    }

    /// <summary>
    /// 清空集合中的所有元素
    /// </summary>
    public void Clear()
    {
        items.Clear();
    }

    /// <summary>
    /// 排序集合中的元素
    /// </summary>
    public void Sort()
    {
        items.Sort();
    }

    /// <summary>
    /// 检查集合是否包含指定的字符串
    /// </summary>
    /// <param name="item">要查找的字符串</param>
    /// <returns>如果找到返回true，否则返回false</returns>
    public bool Contains(string item)
    {
        return items.Contains(item);
    }

    /// <summary>
    /// 获取所有元素的字符串表示
    /// </summary>
    public override string ToString()
    {
        return $"StringCollection [{Count} 个元素]:\n  " + string.Join("\n  ", items);
    }
}

/// <summary>
/// 演示StringCollection类使用的主程序
/// </summary>
public class StringCollectionDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 字符串集合示例 ===\n");

        try
        {
            // 创建字符串集合
            StringCollection collection = new StringCollection();
            
            // 使用整数索引器添加元素
            Console.WriteLine("使用索引器添加元素：");
            collection.Add("第一个字符串");
            collection.Add("第二个字符串");
            collection.Add("第三个字符串");
            Console.WriteLine($"当前元素数量：{collection.Count}");

            // 使用整数索引器访问元素
            Console.WriteLine("\n使用整数索引器访问元素：");
            for (int i = 0; i < collection.Count; i++)
            {
                Console.WriteLine($"collection[{i}] = \"{collection[i]}\"");
            }

            // 使用字符串索引器设置键值对
            Console.WriteLine("\n使用字符串索引器设置配置项：");
            collection["用户名"] = "张三";
            collection["密码"] = "123456";
            collection["邮箱"] = "zhangsan@example.com";
            collection["年龄"] = "25";

            // 使用字符串索引器获取值
            Console.WriteLine("\n使用字符串索引器获取配置值：");
            Console.WriteLine($"用户名: {collection["用户名"]}");
            Console.WriteLine($"密码: {collection["密码"]}");
            Console.WriteLine($"邮箱: {collection["邮箱"]}");
            Console.WriteLine($"年龄: {collection["年龄"]}");
            Console.WriteLine($"不存在的键: {collection["不存在的键"] ?? "null"}");

            // 显示整个集合
            Console.WriteLine($"\n完整的集合内容：\n{collection}");

            // 演示索引器的修改功能
            Console.WriteLine("\n使用索引器修改元素：");
            collection[0] = "修改后的第一个字符串";
            Console.WriteLine($"修改后 collection[0] = \"{collection[0]}\"");

            // 演示错误处理
            Console.WriteLine("\n演示错误处理：");
            try
            {
                string value = collection[100]; // 超出范围
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
            }

            try
            {
                collection["测试键"] = null; // 设置null值
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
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
这个示例演示了索引器的高级用法：

1. 多重索引器：
   - 整数索引器：用于像数组一样访问元素
   - 字符串索引器：用于键值对查找

2. 索引器的优势：
   - 提供直观的访问语法
   - 支持多种索引类型
   - 可以添加复杂的业务逻辑
   - 提供类型安全

3. 设计要点：
   - 始终进行参数验证
   - 提供有意义的错误消息
   - 处理边界情况
   - 保持接口一致性

4. 应用场景：
   - 配置文件管理
   - 缓存系统
   - 数据访问层
   - 集合类的包装

5. 最佳实践：
   - 使用适当的索引类型
   - 提供清晰的文档
   - 考虑性能影响
   - 处理异常情况
*/
