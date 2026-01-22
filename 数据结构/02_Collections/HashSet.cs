using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 哈希集合（HashSet<T>）完整教程示例
    /// 去重集合、快速查找、集合运算和性能特点
    /// </summary>
    public class HashSetDemo
    {
        public static void RunHashSetExamples()
        {
            Console.WriteLine("=== C# 哈希集合（HashSet<T>）教程 ===\n");

            // 1. 基础操作示例
            BasicHashSetOperations();

            // 2. 去重功能演示
            DeduplicationFeatures();

            // 3. 集合运算
            SetOperations();

            // 4. 哈希表特性
            HashTableFeatures();

            // 5. 常用方法和属性
            CommonMethodsAndProperties();

            // 6. 性能特点和优化
            PerformanceAndOptimization();

            // 7. 与其他数据结构对比
            ComparisonWithOtherStructures();

            // 8. 实际应用场景
            RealWorldApplications();

            // 9. 线程安全注意事项
            ThreadSafetyConsiderations();
        }

        /// <summary>
        /// HashSet基础操作示例
        /// </summary>
        static void BasicHashSetOperations()
        {
            Console.WriteLine("--- HashSet<T>基础操作示例 ---");

            // 1.1 创建和初始化HashSet
            // 方式1：创建空HashSet
            HashSet<int> numbers = new HashSet<int>();
            Console.WriteLine($"初始HashSet元素数量: {numbers.Count}");

            // 方式2：指定初始容量
            HashSet<string> words = new HashSet<string>(100);
            Console.WriteLine($"指定初始容量的HashSet容量: {words.Count}");

            // 方式3：使用集合初始化器
            HashSet<string> colors = new HashSet<string> { "红色", "绿色", "蓝色", "黄色" };
            Console.WriteLine($"颜色集合: [{string.Join(", ", colors)}]");

            // 方式4：从现有集合创建
            int[] array = { 1, 2, 3, 4, 5 };
            HashSet<int> numbersFromArray = new HashSet<int>(array);
            Console.WriteLine($"从数组创建的HashSet: [{string.Join(", ", numbersFromArray)}]");

            // 1.2 添加元素
            numbers.Add(1);
            numbers.Add(2);
            numbers.Add(3);
            Console.WriteLine($"添加元素后: [{string.Join(", ", numbers)}]");

            // 尝试添加重复元素（会被忽略）
            bool added = numbers.Add(2); // 尝试添加重复元素
            Console.WriteLine($"尝试添加重复元素2: {added} (false表示添加失败，已存在)");

            numbers.Add(4);
            numbers.Add(5);
            Console.WriteLine($"添加更多元素后: [{string.Join(", ", numbers)}]");

            // 1.3 检查元素是否存在
            Console.WriteLine($"\n检查元素存在性:");
            Console.WriteLine($"HashSet包含3: {numbers.Contains(3)}");
            Console.WriteLine($"HashSet包含10: {numbers.Contains(10)}");

            // 1.4 遍历HashSet
            Console.WriteLine($"\n遍历HashSet:");
            foreach (int number in numbers)
            {
                Console.WriteLine($"  元素: {number}");
            }

            // 1.5 删除元素
            bool removed = numbers.Remove(3); // 删除指定元素
            Console.WriteLine($"\n删除元素3: {removed}");
            Console.WriteLine($"删除后: [{string.Join(", ", numbers)}]");

            // 删除不存在的元素
            removed = numbers.Remove(10); // 尝试删除不存在的元素
            Console.WriteLine($"尝试删除不存在的元素10: {removed}");

            // 1.6 清空HashSet
            numbers.Clear(); // 清空所有元素
            Console.WriteLine($"清空后元素数量: {numbers.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// 去重功能演示
        /// </summary>
        static void DeduplicationFeatures()
        {
            Console.WriteLine("--- HashSet去重功能演示 ---");

            // 2.1 数组去重示例
            Console.WriteLine("数组去重示例:");
            int[] duplicateArray = { 1, 2, 3, 2, 4, 1, 5, 3, 6, 4 };
            Console.WriteLine($"原始数组: [{string.Join(", ", duplicateArray)}]");

            HashSet<int> uniqueNumbers = new HashSet<int>(duplicateArray);
            Console.WriteLine($"去重后HashSet: [{string.Join(", ", uniqueNumbers)}]");

            // 2.2 字符串去重示例
            Console.WriteLine($"\n字符串去重示例:");
            string[] duplicateWords = { "apple", "banana", "apple", "orange", "banana", "grape" };
            Console.WriteLine($"原始字符串数组: [{string.Join(", ", duplicateWords)}]");

            HashSet<string> uniqueWords = new HashSet<string>(duplicateWords);
            Console.WriteLine($"去重后HashSet: [{string.Join(", ", uniqueWords)}]");

            // 2.3 大数据去重性能
            Console.WriteLine($"\n大数据去重性能测试:");
            const int SIZE = 100000;
            Random random = new Random();
            
            // 生成包含大量重复元素的数据
            int[] largeArray = new int[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                largeArray[i] = random.Next(0, SIZE / 10); // 10%的唯一值，90%重复
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            HashSet<int> uniqueLargeSet = new HashSet<int>(largeArray);
            stopwatch.Stop();

            Console.WriteLine($"大数据集大小: {SIZE}");
            Console.WriteLine($"去重后大小: {uniqueLargeSet.Count}");
            Console.WriteLine($"去重耗时: {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"去重比例: {(double)uniqueLargeSet.Count / SIZE:P2}");

            // 2.4 自定义类型去重
            Console.WriteLine($"\n自定义类型去重:");
            HashSet<Product> products = new HashSet<Product>
            {
                new Product { Id = 1, Name = "笔记本电脑", Price = 5999 },
                new Product { Id = 1, Name = "笔记本电脑", Price = 5999 }, // 重复产品
                new Product { Id = 2, Name = "手机", Price = 2999 },
                new Product { Id = 1, Name = "笔记本电脑", Price = 5999 }, // 又一个重复
            };

            Console.WriteLine($"产品去重前有4个，去重后有{products.Count}个:");
            foreach (var product in products)
            {
                Console.WriteLine($"  {product.Name} - {product.Price}元");
            }

            // 2.5 去重vs其他方法性能对比
            Console.WriteLine($"\n去重方法性能对比:");
            int[] testData = Enumerable.Range(1, 10000).SelectMany(x => new[] { x, x, x }).ToArray();
            
            // 方法1：HashSet去重
            stopwatch.Restart();
            var hashSetResult = new HashSet<int>(testData);
            stopwatch.Stop();
            Console.WriteLine($"HashSet去重耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 方法2：LINQ Distinct去重
            stopwatch.Restart();
            var linqResult = testData.Distinct().ToArray();
            stopwatch.Stop();
            Console.WriteLine($"LINQ Distinct耗时: {stopwatch.ElapsedMilliseconds}ms");

            Console.WriteLine($"结果一致性: {hashSetResult.Count == linqResult.Length}");

            Console.WriteLine();
        }

        /// <summary>
        /// 集合运算示例
        /// </summary>
        static void SetOperations()
        {
            Console.WriteLine("--- HashSet集合运算示例 ---");

            // 3.1 创建测试集合
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
            HashSet<int> setC = new HashSet<int> { 1, 3, 5, 7, 9 };

            Console.WriteLine($"集合A: [{string.Join(", ", setA)}]");
            Console.WriteLine($"集合B: [{string.Join(", ", setB)}]");
            Console.WriteLine($"集合C: [{string.Join(", ", setC)}]");

            // 3.2 并集运算 (Union)
            Console.WriteLine($"\n并集运算 (Union):");
            HashSet<int> unionAB = new HashSet<int>(setA);
            unionAB.UnionWith(setB); // setA ∪ setB
            Console.WriteLine($"A ∪ B: [{string.Join(", ", unionAB)}]");

            // 使用+运算符语法（不直接支持，但可以模拟）
            var unionResult = setA.Concat(setB).Distinct().ToArray();
            Console.WriteLine($"A + B: [{string.Join(", ", unionResult)}]");

            // 3.3 交集运算 (Intersection)
            Console.WriteLine($"\n交集运算 (Intersection):");
            HashSet<int> intersectionAB = new HashSet<int>(setA);
            intersectionAB.IntersectWith(setB); // setA ∩ setB
            Console.WriteLine($"A ∩ B: [{string.Join(", ", intersectionAB)}]");

            // 多集合交集
            HashSet<int> intersectionABC = new HashSet<int>(setA);
            intersectionABC.IntersectWith(setB);
            intersectionABC.IntersectWith(setC);
            Console.WriteLine($"A ∩ B ∩ C: [{string.Join(", ", intersectionABC)}]");

            // 3.4 差集运算 (Except)
            Console.WriteLine($"\n差集运算 (Except):");
            HashSet<int> exceptAB = new HashSet<int>(setA);
            exceptAB.ExceptWith(setB); // setA - setB
            Console.WriteLine($"A - B: [{string.Join(", ", exceptAB)}]");

            HashSet<int> exceptBA = new HashSet<int>(setB);
            exceptBA.ExceptWith(setA); // setB - setA
            Console.WriteLine($"B - A: [{string.Join(", ", exceptBA)}]");

            // 3.5 对称差集运算 (SymmetricExcept)
            Console.WriteLine($"\n对称差集运算 (SymmetricExcept):");
            HashSet<int> symmetricExceptAB = new HashSet<int>(setA);
            symmetricExceptAB.SymmetricExceptWith(setB); // (A - B) ∪ (B - A)
            Console.WriteLine($"A △ B: [{string.Join(", ", symmetricExceptAB)}]");

            // 3.6 检查集合关系
            Console.WriteLine($"\n集合关系检查:");
            Console.WriteLine($"A是否为B的子集: {setA.IsSubsetOf(setB)}");
            Console.WriteLine($"A是否为B的真子集: {setA.IsProperSubsetOf(setB)}");
            Console.WriteLine($"A是否为B的超集: {setA.IsSupersetOf(setB)}");
            Console.WriteLine($"A和B是否相交: {setA.Overlaps(setB)}");
            Console.WriteLine($"A和B是否相等: {setA.SetEquals(setB)}");

            // 3.7 实际应用：标签系统
            Console.WriteLine($"\n实际应用：标签系统示例:");
            HashSet<string> user1Tags = new HashSet<string> { "编程", "音乐", "旅行" };
            HashSet<string> user2Tags = new HashSet<string> { "编程", "摄影", "美食" };
            HashSet<string> user3Tags = new HashSet<string> { "音乐", "摄影", "旅行" };

            Console.WriteLine($"用户1标签: [{string.Join(", ", user1Tags)}]");
            Console.WriteLine($"用户2标签: [{string.Join(", ", user2Tags)}]");
            Console.WriteLine($"用户3标签: [{string.Join(", ", user3Tags)}]");

            // 共同兴趣
            var commonInterests = new HashSet<string>(user1Tags);
            commonInterests.IntersectWith(user2Tags);
            Console.WriteLine($"用户1和用户2的共同兴趣: [{string.Join(", ", commonInterests)}]");

            // 所有标签
            var allTags = new HashSet<string>(user1Tags);
            allTags.UnionWith(user2Tags);
            allTags.UnionWith(user3Tags);
            Console.WriteLine($"所有用户的所有标签: [{string.Join(", ", allTags)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 哈希表特性示例
        /// </summary>
        static void HashTableFeatures()
        {
            Console.WriteLine("--- HashSet哈希表特性示例 ---");

            // 4.1 哈希表基本原理
            Console.WriteLine("HashSet基于哈希表实现:");
            Console.WriteLine("- 通过元素的哈希值快速定位");
            Console.WriteLine("- 查找、添加、删除操作平均时间复杂度为O(1)");
            Console.WriteLine("- 自动处理哈希冲突");
            Console.WriteLine("- 不保持插入顺序");

            // 4.2 演示哈希值计算
            Console.WriteLine($"\n演示哈希值计算:");
            string[] words = { "apple", "banana", "orange", "grape" };
            foreach (string word in words)
            {
                int hashCode = word.GetHashCode();
                Console.WriteLine($"'{word}' -> 哈希值: {hashCode}");
            }

            // 4.3 自定义类型的哈希函数
            Console.WriteLine($"\n自定义类型哈希函数:");
            HashSet<CustomItem> customItems = new HashSet<CustomItem>
            {
                new CustomItem { Id = 1, Name = "A" },
                new CustomItem { Id = 2, Name = "B" },
                new CustomItem { Id = 1, Name = "A" } // 这个会被认为重复
            };

            Console.WriteLine($"自定义类型HashSet大小: {customItems.Count} (应该是2，去重了重复项)");

            // 4.4 容量和性能
            Console.WriteLine($"\nHashSet容量特性:");
            HashSet<int> perfSet = new HashSet<int>(4); // 小的初始容量
            
            for (int i = 0; i < 20; i++)
            {
                perfSet.Add(i * 10);
            }
            Console.WriteLine($"添加20个元素后，HashSet有{perfSet.Count}个元素");

            // 4.5 哈希表的优势和劣势
            Console.WriteLine($"\nHashSet哈希表特性总结:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 平均时间复杂度的查找、添加、删除");
            Console.WriteLine("  - 自动去重");
            Console.WriteLine("  - 支持高效的集合运算");
            Console.WriteLine("  - 内存使用相对合理");
            Console.WriteLine("  - 灵活的哈希函数支持");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 不保持插入顺序");
            Console.WriteLine("  - 不支持索引访问");
            Console.WriteLine("  - 哈希冲突可能影响性能");
            Console.WriteLine("  - 遍历性能比数组慢");
            Console.WriteLine("  - 不支持重复元素");

            Console.WriteLine();
        }

        /// <summary>
        /// 常用方法和属性示例
        /// </summary>
        static void CommonMethodsAndProperties()
        {
            Console.WriteLine("--- HashSet常用方法和属性 ---");

            HashSet<string> languages = new HashSet<string>
            {
                "C#", "Java", "Python", "JavaScript", "TypeScript"
            };

            Console.WriteLine($"编程语言集合: [{string.Join(", ", languages)}]");

            // 5.1 基础属性
            Console.WriteLine($"\n基础属性:");
            Console.WriteLine($"元素数量: {languages.Count}");
            Console.WriteLine($"是否为空: {languages.Count == 0}");

            // 5.2 查找和检查方法
            Console.WriteLine($"\n查找和检查方法:");
            Console.WriteLine($"包含'C#': {languages.Contains("C#")}");
            Console.WriteLine($"包含'Go': {languages.Contains("Go")}");

            // 5.3 集合运算方法
            Console.WriteLine($"\n集合运算方法:");

            HashSet<string> webLanguages = new HashSet<string>
            {
                "JavaScript", "TypeScript", "HTML", "CSS"
            };

            // 创建副本进行运算
            HashSet<string> union = new HashSet<string>(languages);
            union.UnionWith(webLanguages);
            Console.WriteLine($"编程语言 ∪ Web语言: [{string.Join(", ", union)}]");

            HashSet<string> intersection = new HashSet<string>(languages);
            intersection.IntersectWith(webLanguages);
            Console.WriteLine($"编程语言 ∩ Web语言: [{string.Join(", ", intersection)}]");

            // 5.4 修改操作
            Console.WriteLine($"\n修改操作:");
            languages.Add("Go"); // 添加新元素
            languages.Add("Rust"); // 添加新元素
            Console.WriteLine($"添加Go和Rust后: [{string.Join(", ", languages)}]");

            bool removed = languages.Remove("Java"); // 删除元素
            Console.WriteLine($"删除Java: {removed}");
            Console.WriteLine($"删除Java后: [{string.Join(", ", languages)}]");

            // 5.5 转换为其他集合
            Console.WriteLine($"\n转换为其他集合:");
            string[] languageArray = languages.ToArray();
            List<string> languageList = languages.ToList();
            Console.WriteLine($"转换为数组: [{string.Join(", ", languageArray)}]");
            Console.WriteLine($"转换为List: {languageList.Count}个元素");

            // 5.6 LINQ查询
            Console.WriteLine($"\nLINQ查询:");
            var sortedLanguages = languages.OrderBy(x => x);
            Console.WriteLine($"按字母排序: [{string.Join(", ", sortedLanguages)}]");

            var longNames = languages.Where(x => x.Length > 5);
            Console.WriteLine($"名称长度>5的语言: [{string.Join(", ", longNames)}]");

            var startsWithJ = languages.Any(x => x.StartsWith("J"));
            Console.WriteLine($"是否有以J开头的语言: {startsWithJ}");

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和优化示例
        /// </summary>
        static void PerformanceAndOptimization()
        {
            Console.WriteLine("--- HashSet性能特点和优化 ---");

            // 6.1 性能特点
            Console.WriteLine("HashSet性能特点:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 平均时间复杂度的查找、添加、删除");
            Console.WriteLine("  - 自动去重");
            Console.WriteLine("  - 高效的集合运算");
            Console.WriteLine("  - 内存使用相对合理");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 不保持插入顺序");
            Console.WriteLine("  - 不支持索引访问");
            Console.WriteLine("  - 遍历性能比数组慢");

            // 6.2 性能测试
            Console.WriteLine($"\n性能测试:");

            const int SIZE = 10000;
            Random random = new Random();

            // 测试添加性能
            HashSet<int> perfSet = new HashSet<int>(SIZE);
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < SIZE; i++)
            {
                perfSet.Add(random.Next(SIZE));
            }
            stopwatch.Stop();
            Console.WriteLine($"添加{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试查找性能
            stopwatch.Restart();
            int foundCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                if (perfSet.Contains(random.Next(SIZE)))
                {
                    foundCount++;
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"查找10000次耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试去重性能
            int[] duplicateData = new int[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                duplicateData[i] = random.Next(SIZE / 10); // 大量重复数据
            }

            stopwatch.Restart();
            HashSet<int> uniqueSet = new HashSet<int>(duplicateData);
            stopwatch.Stop();
            Console.WriteLine($"从{SIZE}个元素中去除重复，剩余{uniqueSet.Count}个，耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 6.3 优化建议
            Console.WriteLine($"\n优化建议:");
            Console.WriteLine("1. 预估集合大小，指定初始容量以减少重新哈希的次数");
            Console.WriteLine("2. 对于频繁的增删操作，考虑ConcurrentBag");
            Console.WriteLine("3. 对于小型集合（<100个元素），List可能性能更好");
            Console.WriteLine("4. 对于有序需求，考虑使用SortedSet");
            Console.WriteLine("5. 确保自定义类型正确实现Equals和GetHashCode");
            Console.WriteLine("6. 对于大量去重操作，HashSet比LINQ Distinct更高效");

            // 6.4 不同数据量下的性能对比
            Console.WriteLine($"\n不同数据量下的性能对比:");
            int[] sizes = { 100, 1000, 10000, 100000 };
            
            foreach (int size in sizes)
            {
                int[] testData = Enumerable.Range(1, size).SelectMany(x => new[] { x, x }).ToArray();
                
                stopwatch.Restart();
                var hashSetResult = new HashSet<int>(testData);
                stopwatch.Stop();
                
                Console.WriteLine($"数据量{size}: 去重后{hashSetResult.Count}个，耗时{stopwatch.ElapsedMilliseconds}ms");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 与其他数据结构对比
        /// </summary>
        static void ComparisonWithOtherStructures()
        {
            Console.WriteLine("--- HashSet与其他数据结构对比 ---");

            // 7.1 性能对比表
            Console.WriteLine("性能对比表:");
            Console.WriteLine("┌─────────────────┬──────────┬──────────┬──────────┬──────────┐");
            Console.WriteLine("│     操作        │ HashSet  │  List<T> │ Dictionary│  数组    │");
            Console.WriteLine("├─────────────────┼──────────┼──────────┼──────────┼──────────┤");
            Console.WriteLine("│  查找           │   O(1)   │   O(n)   │   O(1)   │   O(n)   │");
            Console.WriteLine("│  添加           │   O(1)   │   O(1)*  │   O(1)   │  不支持  │");
            Console.WriteLine("│  删除           │   O(1)   │   O(n)   │   O(1)   │  不支持  │");
            Console.WriteLine("│  去重           │   自动   │   手动   │   键去重  │   手动   │");
            Console.WriteLine("│  集合运算       │   高效   │   低效   │   不支持  │   不支持  │");
            Console.WriteLine("│  内存使用       │   中     │   中     │   高     │   低     │");
            Console.WriteLine("└─────────────────┴──────────┴──────────┴──────────┴──────────┘");
            Console.WriteLine("* 添加到List末尾是O(1)，插入中间是O(n)");

            // 7.2 选择指南
            Console.WriteLine($"\n选择指南:");
            Console.WriteLine("选择HashSet<T>的情况:");
            Console.WriteLine("✓ 需要去重功能");
            Console.WriteLine("✓ 需要快速检查元素是否存在");
            Console.WriteLine("✓ 需要进行集合运算(并集、交集、差集等)");
            Console.WriteLine("✓ 不需要保持插入顺序");
            Console.WriteLine("✓ 不需要通过索引访问元素");

            Console.WriteLine("\n选择List<T>的情况:");
            Console.WriteLine("✓ 需要保持插入顺序");
            Console.WriteLine("✓ 需要通过索引访问元素");
            Console.WriteLine("✓ 允许重复元素");
            Console.WriteLine("✓ 需要在列表中间插入/删除");
            Console.WriteLine("✓ 集合规模较小(<100个元素)");

            Console.WriteLine("\n选择Dictionary<K,V>的情况:");
            Console.WriteLine("✓ 需要键值对关联");
            Console.WriteLine("✓ 需要按键快速查找值");
            Console.WriteLine("✓ 键需要唯一性，值可以重复");
            Console.WriteLine("✓ 需要遍历键或值");

            Console.WriteLine("\n选择数组的情况:");
            Console.WriteLine("✓ 元素数量固定且已知");
            Console.WriteLine("✓ 需要高性能随机访问");
            Console.WriteLine("✓ 内存使用要求严格");
            Console.WriteLine("✓ 不需要动态大小调整");

            Console.WriteLine();
        }

        /// <summary>
        /// 实际应用场景示例
        /// </summary>
        static void RealWorldApplications()
        {
            Console.WriteLine("--- HashSet实际应用场景 ---");

            // 8.1 权限管理
            Console.WriteLine("权限管理示例:");
            HashSet<string> userPermissions = new HashSet<string>
            {
                "read", "write", "delete", "admin"
            };
            HashSet<string> requiredPermissions = new HashSet<string>
            {
                "read", "write"
            };

            bool hasPermission = userPermissions.IsSupersetOf(requiredPermissions);
            Console.WriteLine($"用户权限: [{string.Join(", ", userPermissions)}]");
            Console.WriteLine($"所需权限: [{string.Join(", ", requiredPermissions)}]");
            Console.WriteLine($"有足够权限: {hasPermission}");

            // 8.2 数据去重和验证
            Console.WriteLine($"\n数据去重和验证:");
            string[] inputData = { "user1", "user2", "user1", "user3", "user2", "user4" };
            HashSet<string> uniqueUsers = new HashSet<string>(inputData);
            
            Console.WriteLine($"输入数据: [{string.Join(", ", inputData)}]");
            Console.WriteLine($"去重后用户: [{string.Join(", ", uniqueUsers)}]");
            Console.WriteLine($"发现重复: {inputData.Length - uniqueUsers.Count}个");

            // 8.3 黑名单过滤
            Console.WriteLine($"\n黑名单过滤:");
            HashSet<string> blacklist = new HashSet<string>
            {
                "spam@example.com", "hacker@bad.com", "fake@scam.com"
            };
            string[] incomingEmails = {
                "user@good.com", "spam@example.com", "friend@company.com", 
                "hacker@bad.com", "colleague@work.com"
            };

            Console.WriteLine($"黑名单: [{string.Join(", ", blacklist)}]");
            Console.WriteLine($"过滤结果:");
            foreach (string email in incomingEmails)
            {
                bool isBlocked = blacklist.Contains(email);
                Console.WriteLine($"  {email}: {(isBlocked ? "❌ 拦截" : "✅ 允许")}");
            }

            // 8.4 标签系统
            Console.WriteLine($"\n标签系统:");
            var article1Tags = new HashSet<string> { "技术", "编程", "C#" };
            var article2Tags = new HashSet<string> { "技术", "设计", "UI" };
            var article3Tags = new HashSet<string> { "编程", "算法", "数据结构" };

            Console.WriteLine($"文章1标签: [{string.Join(", ", article1Tags)}]");
            Console.WriteLine($"文章2标签: [{string.Join(", ", article2Tags)}]");
            Console.WriteLine($"文章3标签: [{string.Join(", ", article3Tags)}]");

            // 查找相关文章
            var allTags = new HashSet<string>(article1Tags);
            allTags.UnionWith(article2Tags);
            allTags.UnionWith(article3Tags);
            Console.WriteLine($"所有标签: [{string.Join(", ", allTags)}]");

            // 8.5 缓存去重
            Console.WriteLine($"\n缓存去重示例:");
            HashSet<string> cachedPages = new HashSet<string>
            {
                "/home", "/about", "/contact", "/products"
            };
            string[] pageRequests = { "/home", "/products", "/services", "/about", "/contact" };

            int cacheHits = 0;
            foreach (string page in pageRequests)
            {
                if (cachedPages.Contains(page))
                {
                    cacheHits++;
                    Console.WriteLine($"缓存命中: {page}");
                }
                else
                {
                    Console.WriteLine($"缓存未命中: {page}");
                }
            }
            Console.WriteLine($"缓存命中率: {(double)cacheHits / pageRequests.Length:P2}");

            Console.WriteLine();
        }

        /// <summary>
        /// 线程安全注意事项
        /// </summary>
        static void ThreadSafetyConsiderations()
        {
            Console.WriteLine("--- HashSet线程安全注意事项 ---");

            Console.WriteLine("HashSet不是线程安全的!");
            Console.WriteLine("在多线程环境中使用HashSet的风险:");
            Console.WriteLine("✗ 多个线程同时修改可能导致数据损坏");
            Console.WriteLine("✗ 遍历时修改可能导致异常");
            Console.WriteLine("✗ 哈希表结构可能被破坏");

            Console.WriteLine($"\n多线程环境解决方案:");
            Console.WriteLine("1. 使用lock关键字进行同步");
            Console.WriteLine("2. 使用ConcurrentBag<T> (无序集合)");
            Console.WriteLine("3. 使用ReadOnlyHashSet包装只读集合");
            Console.WriteLine("4. 为每个线程创建独立的HashSet实例");

            // 演示ConcurrentBag的使用
            Console.WriteLine($"\nConcurrentBag示例:");
            var concurrentBag = new System.Collections.Concurrent.ConcurrentBag<string>();
            
            // 线程安全的添加
            concurrentBag.Add("item1");
            concurrentBag.Add("item2");
            concurrentBag.Add("item3");
            
            Console.WriteLine($"ConcurrentBag大小: {concurrentBag.Count}");

            Console.WriteLine($"\n线程安全最佳实践:");
            Console.WriteLine("✓ 在多线程写入场景使用ConcurrentBag");
            Console.WriteLine("✓ 只读场景可以使用ReadOnlyCollection");
            Console.WriteLine("✓ 复杂同步需求时考虑使用ReaderWriterLockSlim");
            Console.WriteLine("✓ 避免在foreach遍历时修改HashSet");

            Console.WriteLine();
        }

        /// <summary>
        /// 自定义产品类，用于演示去重
        /// </summary>
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }

            public override bool Equals(object obj)
            {
                if (obj is Product other)
                {
                    return Id == other.Id && Name == other.Name && Price == other.Price;
                }
                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Id, Name, Price);
            }

            public override string ToString()
            {
                return $"{Name} - {Price}元";
            }
        }

        /// <summary>
        /// 自定义项类，用于演示哈希函数
        /// </summary>
        public class CustomItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override bool Equals(object obj)
            {
                if (obj is CustomItem other)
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
                return $"CustomItem(Id:{Id}, Name:{Name})";
            }
        }
    }
}
