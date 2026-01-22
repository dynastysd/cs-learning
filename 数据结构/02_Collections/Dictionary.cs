using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 字典（Dictionary<K,V>）完整教程示例
    /// 键值对存储、快速查找、哈希表实现和使用场景
    /// </summary>
    public class DictionaryDemo
    {
        public static void RunDictionaryExamples()
        {
            Console.WriteLine("=== C# 字典（Dictionary<K,V>）教程 ===\n");

            // 1. 基础操作示例
            BasicDictionaryOperations();

            // 2. 哈希表特性
            HashTableFeatures();

            // 3. 常用方法和属性
            CommonMethodsAndProperties();

            // 4. 高级操作和复杂场景
            AdvancedOperations();

            // 5. 性能特点和优化
            PerformanceAndOptimization();

            // 6. 与其他数据结构对比
            ComparisonWithOtherStructures();

            // 7. 实际应用场景
            RealWorldApplications();

            // 8. 线程安全注意事项
            ThreadSafetyConsiderations();
        }

        /// <summary>
        /// Dictionary基础操作示例
        /// </summary>
        static void BasicDictionaryOperations()
        {
            Console.WriteLine("--- Dictionary<K,V>基础操作示例 ---");

            // 1.1 创建和初始化字典
            // 方式1：创建空字典
            Dictionary<string, int> ageDict = new Dictionary<string, int>();
            Console.WriteLine($"初始字典键值对数量: {ageDict.Count}");

            // 方式2：指定初始容量
            Dictionary<string, string> cityDict = new Dictionary<string, string>(100);
            Console.WriteLine($"指定初始容量的字典容量: {cityDict.Count}");

            // 方式3：使用集合初始化器
            Dictionary<string, double> priceDict = new Dictionary<string, double>
            {
                { "苹果", 5.5 },
                { "香蕉", 3.2 },
                { "橙子", 4.8 },
                { "葡萄", 12.0 }
            };
            Console.WriteLine($"价格字典: [{string.Join(", ", priceDict.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 方式4：使用索引初始化器（C# 6.0+）
            Dictionary<string, string> countryDict = new Dictionary<string, string>
            {
                ["中国"] = "北京",
                ["美国"] = "华盛顿",
                ["日本"] = "东京",
                ["英国"] = "伦敦"
            };
            Console.WriteLine($"国家首都: [{string.Join(", ", countryDict.Select(kv => $"{kv.Key}->{kv.Value}"))}]");

            // 1.2 添加键值对
            ageDict.Add("张三", 25); // 添加新键值对
            ageDict.Add("李四", 30);
            ageDict.Add("王五", 28);
            Console.WriteLine($"添加后: [{string.Join(", ", ageDict.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 使用索引器添加或修改
            ageDict["赵六"] = 35; // 添加新键值对
            ageDict["张三"] = 26; // 修改现有键的值
            Console.WriteLine($"修改后: [{string.Join(", ", ageDict.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 1.3 访问键值对
            Console.WriteLine($"\n访问操作:");
            if (ageDict.ContainsKey("李四")) // 检查键是否存在
            {
                int age = ageDict["李四"]; // 通过键获取值
                Console.WriteLine($"李四的年龄: {age}");
            }

            // 使用TryGetValue安全获取值
            if (ageDict.TryGetValue("王五", out int wangAge))
            {
                Console.WriteLine($"王五的年龄: {wangAge}");
            }
            else
            {
                Console.WriteLine("王五不存在");
            }

            // 1.4 遍历字典
            Console.WriteLine($"\n遍历字典:");
            foreach (KeyValuePair<string, int> kvp in ageDict)
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}岁");
            }

            // 只遍历键
            Console.WriteLine($"\n只遍历键:");
            foreach (string name in ageDict.Keys)
            {
                Console.WriteLine($"  键: {name}");
            }

            // 只遍历值
            Console.WriteLine($"\n只遍历值:");
            foreach (int age in ageDict.Values)
            {
                Console.WriteLine($"  值: {age}岁");
            }

            // 1.5 删除键值对
            bool removed = ageDict.Remove("李四"); // 删除指定键的键值对
            Console.WriteLine($"\n删除李四: {removed}");
            Console.WriteLine($"删除后: [{string.Join(", ", ageDict.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 1.6 清空字典
            ageDict.Clear(); // 清空所有键值对
            Console.WriteLine($"清空后键值对数量: {ageDict.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// 哈希表特性示例
        /// </summary>
        static void HashTableFeatures()
        {
            Console.WriteLine("--- 哈希表特性示例 ---");

            // 2.1 哈希表的基本原理
            Dictionary<int, string> hashDemo = new Dictionary<int, string>();
            
            Console.WriteLine("哈希表工作原理:");
            Console.WriteLine("- 通过键的哈希值快速定位存储位置");
            Console.WriteLine("- 查找、添加、删除操作平均时间复杂度为O(1)");
            Console.WriteLine("- 需要良好的哈希函数来避免哈希冲突");

            // 2.2 演示哈希冲突处理
            Console.WriteLine($"\n演示键的存储:");
            Dictionary<string, int> wordCount = new Dictionary<string, int>
            {
                ["apple"] = 10,
                ["banana"] = 5,
                ["orange"] = 8,
                ["grape"] = 3
            };

            foreach (var kvp in wordCount)
            {
                // 演示哈希值计算
                int hashCode = kvp.Key.GetHashCode();
                Console.WriteLine($"键: {kvp.Key,-8} -> 哈希值: {hashCode,-12} -> 值: {kvp.Value}");
            }

            // 2.3 自定义哈希函数
            Console.WriteLine($"\n自定义哈希函数示例:");
            Dictionary<CustomKey, string> customDict = new Dictionary<CustomKey, string>();
            customDict.Add(new CustomKey { Id = 1, Name = "A" }, "值A");
            customDict.Add(new CustomKey { Id = 2, Name = "B" }, "值B");

            Console.WriteLine($"自定义键字典: {customDict.Count}个键值对");

            // 2.4 容量和性能
            Console.WriteLine($"\n容量和性能关系:");
            Dictionary<int, int> perfDict = new Dictionary<int, int>(2); // 小初始容量
            
            for (int i = 0; i < 10; i++)
            {
                perfDict[i] = i * 10;
                if (i == 0 || perfDict.Count != perfDict.Count) // 简化输出
                {
                    Console.WriteLine($"添加{i + 1}个元素 - 实际大小: {perfDict.Count}");
                }
            }

            // 2.5 哈希表的优势和劣势
            Console.WriteLine($"\n哈希表特性总结:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 平均时间复杂度的查找、添加、删除");
            Console.WriteLine("  - 键必须唯一，自动去重");
            Console.WriteLine("  - 灵活的键类型支持");
            Console.WriteLine("  - 丰富的内置方法");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 内存开销相对较大");
            Console.WriteLine("  - 需要良好的哈希函数");
            Console.WriteLine("  - 哈希冲突可能影响性能");
            Console.WriteLine("  - 不保持插入顺序");
            Console.WriteLine("  - 遍历顺序不确定");

            Console.WriteLine();
        }

        /// <summary>
        /// 常用方法和属性示例
        /// </summary>
        static void CommonMethodsAndProperties()
        {
            Console.WriteLine("--- Dictionary常用方法和属性 ---");

            Dictionary<string, int> scoreDict = new Dictionary<string, int>
            {
                ["数学"] = 95,
                ["语文"] = 87,
                ["英语"] = 92,
                ["物理"] = 89,
                ["化学"] = 94
            };

            Console.WriteLine($"成绩字典: [{string.Join(", ", scoreDict.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 3.1 查找方法
            Console.WriteLine($"\n查找方法:");
            Console.WriteLine($"包含键'数学': {scoreDict.ContainsKey("数学")}");
            Console.WriteLine($"包含值95: {scoreDict.ContainsValue(95)}");
            Console.WriteLine($"总键值对数量: {scoreDict.Count}");
            Console.WriteLine($"是否为空: {scoreDict.Count == 0}");

            // 3.2 安全访问方法
            Console.WriteLine($"\n安全访问方法:");
            if (scoreDict.TryGetValue("数学", out int mathScore))
            {
                Console.WriteLine($"数学成绩: {mathScore}");
            }

            // 3.3 批量操作
            Console.WriteLine($"\n批量操作:");

            // 获取所有键
            var keys = scoreDict.Keys.ToList();
            Console.WriteLine($"所有科目: [{string.Join(", ", keys)}]");

            // 获取所有值
            var values = scoreDict.Values.ToList();
            Console.WriteLine($"所有成绩: [{string.Join(", ", values)}]");

            // 转换为其他集合
            var list = scoreDict.ToList();
            Console.WriteLine($"转换为List: {list.Count}个键值对");

            var array = scoreDict.ToArray();
            Console.WriteLine($"转换为数组: {array.Length}个键值对");

            // 3.4 LINQ查询
            Console.WriteLine($"\nLINQ查询:");
            var highScores = scoreDict.Where(kv => kv.Value >= 90);
            Console.WriteLine("90分以上的科目:");
            foreach (var subject in highScores)
            {
                Console.WriteLine($"  {subject.Key}: {subject.Value}");
            }

            var averageScore = scoreDict.Values.Average();
            Console.WriteLine($"平均分: {averageScore:F1}");

            var maxSubject = scoreDict.OrderByDescending(kv => kv.Value).First();
            Console.WriteLine($"最高分科目: {maxSubject.Key} - {maxSubject.Value}分");

            // 3.5 修改操作
            Console.WriteLine($"\n修改操作:");
            Console.WriteLine($"修改前数学成绩: {scoreDict["数学"]}");
            scoreDict["数学"] = 98; // 修改值
            Console.WriteLine($"修改后数学成绩: {scoreDict["数学"]}");

            // 使用AddOrUpdate模式
            if (!scoreDict.ContainsKey("生物"))
            {
                scoreDict.Add("生物", 85);
            }

            Console.WriteLine($"添加生物后: {scoreDict.Count}个科目");

            Console.WriteLine();
        }

        /// <summary>
        /// 高级操作和复杂场景示例
        /// </summary>
        static void AdvancedOperations()
        {
            Console.WriteLine("--- Dictionary高级操作示例 ---");

            // 4.1 嵌套字典
            Console.WriteLine("嵌套字典示例:");
            Dictionary<string, Dictionary<string, int>> studentScores = new Dictionary<string, Dictionary<string, int>>
            {
                ["张三"] = new Dictionary<string, int> { ["数学"] = 95, ["语文"] = 87 },
                ["李四"] = new Dictionary<string, int> { ["数学"] = 89, ["语文"] = 92 }
            };

            Console.WriteLine("学生成绩表:");
            foreach (var student in studentScores)
            {
                Console.Write($"  {student.Key}: ");
                foreach (var subject in student.Value)
                {
                    Console.Write($"{subject.Key}:{subject.Value} ");
                }
                Console.WriteLine();
            }

            // 4.2 值类型字典 vs 引用类型字典
            Console.WriteLine($"\n值类型 vs 引用类型:");
            Dictionary<int, int> intDict = new Dictionary<int, int> { [1] = 100 };
            Dictionary<string, string> stringDict = new Dictionary<string, string> { ["key"] = "value" };

            Console.WriteLine($"int字典键类型: {intDict.Keys.First().GetType().Name}");
            Console.WriteLine($"string字典键类型: {stringDict.Keys.First().GetType().Name}");

            // 4.3 自定义比较器
            Console.WriteLine($"\n自定义比较器示例:");
            var caseInsensitiveDict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            caseInsensitiveDict["Apple"] = 1;
            caseInsensitiveDict["apple"] = 2; // 这会覆盖上面的值
            caseInsensitiveDict["APPLE"] = 3; // 这会覆盖上面的值

            Console.WriteLine($"不区分大小写字典: {caseInsensitiveDict.Count}个键值对");
            Console.WriteLine($"键值: {caseInsensitiveDict.First().Key} = {caseInsensitiveDict.First().Value}");

            // 4.4 字典的序列化和反序列化
            Console.WriteLine($"\n字典操作技巧:");

            // 合并字典
            var dict1 = new Dictionary<string, int> { ["A"] = 1, ["B"] = 2 };
            var dict2 = new Dictionary<string, int> { ["C"] = 3, ["D"] = 4 };
            
            var merged = new Dictionary<string, int>(dict1);
            foreach (var kvp in dict2)
            {
                merged[kvp.Key] = kvp.Value; // 或使用 Add 如果确定没有重复键
            }
            Console.WriteLine($"合并后字典: {merged.Count}个键值对");

            // 过滤字典
            var filtered = merged.Where(kv => kv.Value > 2).ToDictionary(kv => kv.Key, kv => kv.Value);
            Console.WriteLine($"过滤后字典: [{string.Join(", ", filtered.Select(kv => $"{kv.Key}:{kv.Value}"))}]");

            // 4.5 字典作为查找表
            Console.WriteLine($"\n字典作为查找表:");
            Dictionary<string, Func<int, int>> mathOperations = new Dictionary<string, Func<int, int>>
            {
                ["平方"] = x => x * x,
                ["立方"] = x => x * x * x,
                ["开方"] = x => (int)Math.Sqrt(x)
            };

            int number = 16;
            Console.WriteLine($"数字{number}的各种操作:");
            foreach (var operation in mathOperations)
            {
                int result = operation.Value(number);
                Console.WriteLine($"  {operation.Key}: {result}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和优化示例
        /// </summary>
        static void PerformanceAndOptimization()
        {
            Console.WriteLine("--- Dictionary性能特点和优化 ---");

            // 5.1 性能特点
            Console.WriteLine("Dictionary性能特点:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 平均时间复杂度的查找、添加、删除");
            Console.WriteLine("  - 键唯一性自动保证");
            Console.WriteLine("  - 灵活的键类型");
            Console.WriteLine("  - 丰富的内置方法");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 内存开销比数组和List大");
            Console.WriteLine("  - 哈希冲突影响性能");
            Console.WriteLine("  - 不保持插入顺序");
            Console.WriteLine("  - 遍历性能比数组慢");

            // 5.2 性能测试
            Console.WriteLine($"\n性能测试:");

            const int SIZE = 10000;
            Dictionary<int, int> perfDict = new Dictionary<int, int>(SIZE);
            Random random = new Random();

            // 测试添加性能
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < SIZE; i++)
            {
                perfDict[i] = random.Next(1000);
            }
            stopwatch.Stop();
            Console.WriteLine($"添加{SIZE}个键值对耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试查找性能
            stopwatch.Restart();
            int sum = 0;
            for (int i = 0; i < 10000; i++)
            {
                int key = random.Next(SIZE);
                if (perfDict.TryGetValue(key, out int value))
                {
                    sum += value;
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"查找10000次耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 5.3 优化建议
            Console.WriteLine($"\n优化建议:");
            Console.WriteLine("1. 预估字典大小，指定初始容量以减少重新哈希的次数");
            Console.WriteLine("2. 使用有效的哈希函数，避免哈希冲突");
            Console.WriteLine("3. 对于频繁的增删操作，考虑ConcurrentDictionary");
            Console.WriteLine("4. 对于只读场景，考虑使用ImmutableDictionary");
            Console.WriteLine("5. 对于小型字典（<100个元素），List<KeyValuePair>可能更快");
            Console.WriteLine("6. 使用TryGetValue代替ContainsKey + [] 来减少查找次数");

            // 5.4 容量优化示例
            Console.WriteLine($"\n容量优化示例:");
            Dictionary<int, string> smallDict = new Dictionary<int, string>(10);
            for (int i = 0; i < 5; i++)
            {
                smallDict[i] = $"值{i}";
            }
            Console.WriteLine($"小字典 - 容量: {smallDict.Count}个键值对");

            // 5.5 避免内存泄漏
            Console.WriteLine($"\n内存管理:");
            Console.WriteLine("- 及时清理不再使用的字典引用");
            Console.WriteLine("- 对于大型字典，考虑使用弱引用(WeakReference)");
            Console.WriteLine("- 避免在字典中存储大量引用类型对象");

            Console.WriteLine();
        }

        /// <summary>
        /// 与其他数据结构对比
        /// </summary>
        static void ComparisonWithOtherStructures()
        {
            Console.WriteLine("--- Dictionary与其他数据结构对比 ---");

            // 6.1 性能对比表
            Console.WriteLine("性能对比表:");
            Console.WriteLine("┌─────────────────┬──────────┬──────────┬──────────┬──────────┐");
            Console.WriteLine("│     操作        │ Dictionary│  List<T> │  HashSet │  数组    │");
            Console.WriteLine("├─────────────────┼──────────┼──────────┼──────────┼──────────┤");
            Console.WriteLine("│  查找           │   O(1)   │   O(n)   │   O(1)   │   O(n)   │");
            Console.WriteLine("│  添加           │   O(1)   │   O(1)*  │   O(1)   │  不支持  │");
            Console.WriteLine("│  删除           │   O(1)   │   O(n)   │   O(1)   │  不支持  │");
            Console.WriteLine("│  遍历           │   O(n)   │   O(n)   │   O(n)   │   O(n)   │");
            Console.WriteLine("│  内存使用       │   高     │   中     │   中     │   低     │");
            Console.WriteLine("└─────────────────┴──────────┴──────────┴──────────┴──────────┘");
            Console.WriteLine("* 添加到List末尾是O(1)，插入中间是O(n)");

            // 6.2 选择指南
            Console.WriteLine($"\n选择指南:");
            Console.WriteLine("选择Dictionary<K,V>的情况:");
            Console.WriteLine("✓ 需要键值对关联");
            Console.WriteLine("✓ 需要快速按键查找");
            Console.WriteLine("✓ 键需要唯一性");
            Console.WriteLine("✓ 需要添加/删除键值对");
            Console.WriteLine("✓ 键可以是任意类型");

            Console.WriteLine("\n选择List<T>的情况:");
            Console.WriteLine("✓ 只需要值集合");
            Console.WriteLine("✓ 需要保持插入顺序");
            Console.WriteLine("✓ 经常通过索引访问");
            Console.WriteLine("✓ 允许重复值");

            Console.WriteLine("\n选择HashSet<T>的情况:");
            Console.WriteLine("✓ 需要去重功能");
            Console.WriteLine("✓ 只关心键是否存在");
            Console.WriteLine("✓ 需要集合运算(并集、交集等)");

            Console.WriteLine("\n选择数组的情况:");
            Console.WriteLine("✓ 元素数量固定");
            Console.WriteLine("✓ 需要高性能随机访问");
            Console.WriteLine("✓ 内存使用要求严格");

            Console.WriteLine();
        }

        /// <summary>
        /// 实际应用场景示例
        /// </summary>
        static void RealWorldApplications()
        {
            Console.WriteLine("--- Dictionary实际应用场景 ---");

            // 7.1 配置管理
            Console.WriteLine("配置管理示例:");
            Dictionary<string, string> config = new Dictionary<string, string>
            {
                ["Database"] = "localhost",
                ["Port"] = "5432",
                ["Username"] = "admin",
                ["Password"] = "secret"
            };

            Console.WriteLine("应用配置:");
            foreach (var setting in config)
            {
                Console.WriteLine($"  {setting.Key}: {setting.Value}");
            }

            // 7.2 缓存实现
            Console.WriteLine($"\n简单缓存实现:");
            var cache = new Dictionary<string, object>();
            cache["user_123"] = new { Name = "张三", Age = 25 };
            cache["product_456"] = new { Name = "笔记本电脑", Price = 5999 };

            if (cache.TryGetValue("user_123", out object userData))
            {
                Console.WriteLine($"缓存的用户数据: {userData}");
            }

            // 7.3 统计计数
            Console.WriteLine($"\n词频统计:");
            string text = "apple banana apple orange banana apple";
            string[] words = text.Split(' ');
            
            Dictionary<string, int> wordCount = new Dictionary<string, int>();
            foreach (string word in words)
            {
                if (wordCount.ContainsKey(word))
                {
                    wordCount[word]++;
                }
                else
                {
                    wordCount[word] = 1;
                }
            }

            Console.WriteLine("词频统计结果:");
            foreach (var kvp in wordCount.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}次");
            }

            // 7.4 映射转换
            Console.WriteLine($"\n数据映射:");
            Dictionary<string, int> scoreToGrade = new Dictionary<string, int>
            {
                ["A"] = 90,
                ["B"] = 80,
                ["C"] = 70,
                ["D"] = 60
            };

            string inputScore = "B";
            if (scoreToGrade.TryGetValue(inputScore, out int grade))
            {
                Console.WriteLine($"分数{inputScore}对应等级: {grade}分");
            }

            // 7.5 路由表
            Console.WriteLine($"\n简单路由表:");
            Dictionary<string, string> routes = new Dictionary<string, string>
            {
                ["/home"] = "HomeController",
                ["/about"] = "AboutController",
                ["/contact"] = "ContactController"
            };

            string requestPath = "/about";
            if (routes.TryGetValue(requestPath, out string controller))
            {
                Console.WriteLine($"请求{requestPath}映射到: {controller}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 线程安全注意事项
        /// </summary>
        static void ThreadSafetyConsiderations()
        {
            Console.WriteLine("--- Dictionary线程安全注意事项 ---");

            Console.WriteLine("Dictionary不是线程安全的!");
            Console.WriteLine("在多线程环境中使用Dictionary的风险:");
            Console.WriteLine("✗ 多个线程同时修改可能导致数据损坏");
            Console.WriteLine("✗ 遍历时修改可能导致异常");
            Console.WriteLine("✗ 哈希表结构可能被破坏");

            Console.WriteLine($"\n多线程环境解决方案:");
            Console.WriteLine("1. 使用lock关键字进行同步");
            Console.WriteLine("2. 使用ConcurrentDictionary<TKey, TValue>");
            Console.WriteLine("3. 使用ReadOnlyDictionary包装只读字典");
            Console.WriteLine("4. 为每个线程创建独立的字典实例");

            // 演示ConcurrentDictionary的使用
            Console.WriteLine($"\nConcurrentDictionary示例:");
            var concurrentDict = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
            
            // 线程安全的添加
            concurrentDict.TryAdd("key1", 100);
            concurrentDict.AddOrUpdate("key1", 0, (key, oldValue) => oldValue + 50);
            
            Console.WriteLine($"ConcurrentDictionary: {concurrentDict["key1"]}");

            Console.WriteLine($"\n线程安全最佳实践:");
            Console.WriteLine("✓ 在多线程写入场景使用ConcurrentDictionary");
            Console.WriteLine("✓ 只读场景可以使用ReadOnlyDictionary");
            Console.WriteLine("✓ 复杂同步需求时考虑使用ReaderWriterLockSlim");
            Console.WriteLine("✓ 避免在foreach遍历时修改字典");

            Console.WriteLine();
        }

        /// <summary>
        /// 自定义键类，用于演示哈希函数
        /// </summary>
        public class CustomKey
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override bool Equals(object obj)
            {
                if (obj is CustomKey other)
                {
                    return Id == other.Id && Name == other.Name;
                }
                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Id, Name);
            }

            public override string ToString()
            {
                return $"CustomKey(Id:{Id}, Name:{Name})";
            }
        }
    }
}
