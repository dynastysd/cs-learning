using System;
using System.Collections.Generic;
using System.Linq;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 泛型列表（List<T>）完整教程示例
    /// 动态数组的创建、操作、性能特点和使用场景
    /// </summary>
    public class ListT
    {
        public static void RunListExamples()
        {
            Console.WriteLine("=== C# 泛型列表（List<T>）教程 ===\n");

            // 1. List<T>基础示例
            BasicListOperations();

            // 2. 动态数组特性
            DynamicArrayFeatures();

            // 3. 常用方法和属性
            CommonMethodsAndProperties();

            // 4. 高级操作
            AdvancedOperations();

            // 5. 性能特点和使用场景
            PerformanceAndUseCases();

            // 6. 与其他数据结构的对比
            ComparisonWithOtherStructures();
        }

        /// <summary>
        /// List<T>基础操作示例
        /// </summary>
        static void BasicListOperations()
        {
            Console.WriteLine("--- List<T>基础操作示例 ---");

            // 1.1 创建和初始化List
            // 方式1：创建空列表
            List<string> fruits = new List<string>();
            Console.WriteLine($"初始空列表容量: {fruits.Capacity}, 实际元素数: {fruits.Count}");

            // 方式2：指定初始容量
            List<int> numbers = new List<int>(10); // 初始容量为10
            Console.WriteLine($"指定初始容量的列表容量: {numbers.Capacity}");

            // 方式3：使用集合初始化器
            List<string> colors = new List<string> { "红色", "绿色", "蓝色", "黄色" };
            Console.WriteLine($"使用初始化器的列表: [{string.Join(", ", colors)}]");

            // 方式4：从现有集合创建
            string[] array = { "苹果", "香蕉", "橙子" };
            List<string> fruitsFromArray = new List<string>(array);
            Console.WriteLine($"从数组创建的列表: [{string.Join(", ", fruitsFromArray)}]");

            // 1.2 添加元素
            fruits.Add("苹果"); // 添加到末尾
            fruits.Add("香蕉");
            fruits.Add("橙子");
            Console.WriteLine($"添加元素后: [{string.Join(", ", fruits)}]");

            // 添加多个元素
            fruits.AddRange(new[] { "葡萄", "草莓", "桃子" });
            Console.WriteLine($"添加多个元素后: [{string.Join(", ", fruits)}]");

            // 1.3 插入元素
            fruits.Insert(1, "猕猴桃"); // 在索引1处插入
            Console.WriteLine($"插入元素后: [{string.Join(", ", fruits)}]");

            // 插入多个元素
            fruits.InsertRange(2, new[] { "菠萝", "芒果" });
            Console.WriteLine($"插入多个元素后: [{string.Join(", ", fruits)}]");

            // 1.4 访问元素
            Console.WriteLine($"第一个元素: {fruits[0]}");
            Console.WriteLine($"最后一个元素: {fruits[fruits.Count - 1]}");

            // 1.5 修改元素
            fruits[0] = "大苹果";
            Console.WriteLine($"修改后第一个元素: {fruits[0]}");

            // 1.6 删除元素
            fruits.Remove("香蕉"); // 删除第一个匹配项
            Console.WriteLine($"删除'香蕉'后: [{string.Join(", ", fruits)}]");

            fruits.RemoveAt(0); // 删除指定索引处的元素
            Console.WriteLine($"删除索引0处的元素后: [{string.Join(", ", fruits)}]");

            fruits.RemoveRange(0, 2); // 删除指定范围的元素
            Console.WriteLine($"删除前两个元素后: [{string.Join(", ", fruits)}]");

            // 1.7 清空列表
            fruits.Clear(); // 清空所有元素
            Console.WriteLine($"清空后: 容量={fruits.Capacity}, 元素数={fruits.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// 动态数组特性示例
        /// </summary>
        static void DynamicArrayFeatures()
        {
            Console.WriteLine("--- 动态数组特性示例 ---");

            // 2.1 自动扩容机制
            List<int> dynamicList = new List<int>(2); // 初始容量为2
            Console.WriteLine($"初始容量: {dynamicList.Capacity}");

            dynamicList.Add(1);
            Console.WriteLine($"添加1个元素后容量: {dynamicList.Capacity}");

            dynamicList.Add(2);
            Console.WriteLine($"添加2个元素后容量: {dynamicList.Capacity}");

            dynamicList.Add(3); // 触发扩容
            Console.WriteLine($"添加第3个元素后容量: {dynamicList.Capacity}");

            // 2.2 容量和计数的关系
            Console.WriteLine($"\n当前列表: [{string.Join(", ", dynamicList)}]");
            Console.WriteLine($"Capacity (容量): {dynamicList.Capacity} - 内部数组大小");
            Console.WriteLine($"Count (计数): {dynamicList.Count} - 实际元素数量");

            // 2.3 手动设置容量
            List<string> list = new List<string> { "A", "B", "C" };
            Console.WriteLine($"\n设置前 - 容量: {list.Capacity}, 计数: {list.Count}");
            
            list.TrimExcess(); // 移除多余的容量（如果使用率低于90%）
            Console.WriteLine($"TrimExcess后 - 容量: {list.Capacity}, 计数: {list.Count}");

            list.Capacity = 10; // 手动设置容量
            Console.WriteLine($"手动设置容量后 - 容量: {list.Capacity}, 计数: {list.Count}");

            // 2.4 动态增长的特点
            Console.WriteLine("\n动态增长特点:");
            Console.WriteLine("- 初始容量不足时会自动扩容");
            Console.WriteLine("- 通常按2倍增长（但不是绝对的）");
            Console.WriteLine("- 扩容时会创建新的内部数组并复制元素");
            Console.WriteLine("- 频繁扩容会影响性能，建议预估大小");

            // 2.5 验证容量增长
            Console.WriteLine("\n容量增长验证:");
            List<int> growthTest = new List<int>(1);
            for (int i = 0; i < 20; i++)
            {
                growthTest.Add(i);
                if (i == 0 || growthTest.Capacity != growthTest.Count) // 只在容量变化时输出
                {
                    Console.WriteLine($"添加{i}个元素后: 容量={growthTest.Capacity}, 计数={growthTest.Count}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 常用方法和属性示例
        /// </summary>
        static void CommonMethodsAndProperties()
        {
            Console.WriteLine("--- List<T>常用方法和属性 ---");

            List<int> numbers = new List<int> { 64, 34, 25, 12, 22, 11, 90 };
            Console.WriteLine($"原始列表: [{string.Join(", ", numbers)}]");

            // 3.1 查找操作
            Console.WriteLine($"\n查找操作:");
            int index = numbers.IndexOf(25); // 查找元素的索引
            Console.WriteLine($"25的索引: {index}");

            int lastIndex = numbers.LastIndexOf(25); // 从后往前查找
            Console.WriteLine($"25的最后索引: {lastIndex}");

            bool contains = numbers.Contains(22); // 检查是否包含
            Console.WriteLine($"是否包含22: {contains}");

            // 3.2 排序操作
            Console.WriteLine($"\n排序操作:");
            numbers.Sort(); // 默认升序排序
            Console.WriteLine($"排序后: [{string.Join(", ", numbers)}]");

            // 使用自定义比较器降序排序
            numbers.Sort((x, y) => y.CompareTo(x));
            Console.WriteLine($"降序排序: [{string.Join(", ", numbers)}]");

            // 3.3 反转操作
            Console.WriteLine($"\n反转操作:");
            numbers.Reverse();
            Console.WriteLine($"反转后: [{string.Join(", ", numbers)}]");

            // 3.4 查找符合条件的元素
            Console.WriteLine($"\n查找符合条件的元素:");
            int firstEven = numbers.Find(n => n % 2 == 0); // 查找第一个偶数
            Console.WriteLine($"第一个偶数: {firstEven}");

            int lastEven = numbers.FindLast(n => n % 2 == 0); // 查找最后一个偶数
            Console.WriteLine($"最后一个偶数: {lastEven}");

            List<int> allEven = numbers.FindAll(n => n % 2 == 0); // 查找所有偶数
            Console.WriteLine($"所有偶数: [{string.Join(", ", allEven)}]");

            // 3.5 检查条件
            Console.WriteLine($"\n条件检查:");
            bool allPositive = numbers.TrueForAll(n => n > 0); // 检查所有元素是否都大于0
            Console.WriteLine($"所有元素都大于0: {allPositive}");

            bool hasNegative = numbers.Exists(n => n < 0); // 检查是否存在负数
            Console.WriteLine($"存在负数: {hasNegative}");

            // 3.6 转换操作
            Console.WriteLine($"\n转换操作:");
            List<string> numberStrings = numbers.ConvertAll(n => $"数字{n}");
            Console.WriteLine($"转换为字符串: [{string.Join(", ", numberStrings)}]");

            // 3.7 容量相关属性
            Console.WriteLine($"\n容量相关属性:");
            Console.WriteLine($"容量: {numbers.Capacity}");
            Console.WriteLine($"计数: {numbers.Count}");
            Console.WriteLine($"是否为空: {numbers.Count == 0}");
            Console.WriteLine($"是否已满: {numbers.Count == numbers.Capacity}");

            // 3.8 转换为数组
            Console.WriteLine($"\n转换为数组:");
            int[] array = numbers.ToArray();
            Console.WriteLine($"转换为数组: [{string.Join(", ", array)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 高级操作示例
        /// </summary>
        static void AdvancedOperations()
        {
            Console.WriteLine("--- List<T>高级操作示例 ---");

            // 4.1 使用LINQ进行复杂查询
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "笔记本电脑", Price = 5999, Category = "电子产品" },
                new Product { Id = 2, Name = "手机", Price = 2999, Category = "电子产品" },
                new Product { Id = 3, Name = "桌子", Price = 599, Category = "家具" },
                new Product { Id = 4, Name = "椅子", Price = 299, Category = "家具" },
                new Product { Id = 5, Name = "耳机", Price = 199, Category = "电子产品" }
            };

            Console.WriteLine("产品列表:");
            products.ForEach(p => Console.WriteLine($"  {p.Name} - {p.Price}元 - {p.Category}"));

            // 4.2 复杂查询示例
            Console.WriteLine($"\n电子产品平均价格: {products.Where(p => p.Category == "电子产品").Average(p => p.Price):F2}元");

            var topProducts = products.OrderByDescending(p => p.Price).Take(2);
            Console.WriteLine("价格最高的两件产品:");
            foreach (var product in topProducts)
            {
                Console.WriteLine($"  {product.Name} - {product.Price}元");
            }

            // 4.3 分组操作
            var groupedByCategory = products.GroupBy(p => p.Category);
            Console.WriteLine($"\n按类别分组:");
            foreach (var group in groupedByCategory)
            {
                Console.WriteLine($"  {group.Key}:");
                foreach (var product in group)
                {
                    Console.WriteLine($"    {product.Name}");
                }
            }

            // 4.4 使用Predicate委托
            Console.WriteLine($"\n使用Predicate委托:");
            Predicate<Product> expensiveProduct = p => p.Price > 1000;
            Product foundProduct = products.Find(expensiveProduct);
            Console.WriteLine($"找到的昂贵产品: {foundProduct?.Name}");

            // 4.5 批量操作
            Console.WriteLine($"\n批量操作:");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"原始列表: [{string.Join(", ", numbers)}]");

            // 删除所有偶数
            numbers.RemoveAll(n => n % 2 == 0);
            Console.WriteLine($"删除偶数后: [{string.Join(", ", numbers)}]");

            // 恢复原列表进行其他操作
            numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            // 只保留指定范围的元素
            numbers.RemoveRange(0, 3); // 删除前3个元素
            Console.WriteLine($"删除前3个元素后: [{string.Join(", ", numbers)}]");

            // 4.6 自定义比较器
            Console.WriteLine($"\n自定义比较器:");
            List<string> words = new List<string> { "apple", "APPLE", "Banana", "banana", "Cherry" };
            Console.WriteLine($"原始: [{string.Join(", ", words)}]");

            words.Sort(StringComparer.OrdinalIgnoreCase); // 不区分大小写排序
            Console.WriteLine($"不区分大小写排序: [{string.Join(", ", words)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和使用场景
        /// </summary>
        static void PerformanceAndUseCases()
        {
            Console.WriteLine("--- List<T>性能特点和使用场景 ---");

            // 5.1 性能特点
            Console.WriteLine("List<T>的性能特点:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 随机访问");
            Console.WriteLine("  - O(1) 末尾添加操作");
            Console.WriteLine("  - 动态扩容，灵活大小");
            Console.WriteLine("  - 丰富的内置方法");
            Console.WriteLine("  - 泛型类型安全");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 数组中间的插入/删除操作较慢（O(n)）");
            Console.WriteLine("  - 扩容时有性能开销");
            Console.WriteLine("  - 内存开销比数组大");

            // 5.2 使用场景
            Console.WriteLine("\n适合使用List<T>的场景:");
            Console.WriteLine("✓ 元素数量不确定或经常变化");
            Console.WriteLine("✓ 需要频繁在末尾添加元素");
            Console.WriteLine("✓ 需要随机访问元素");
            Console.WriteLine("✓ 需要排序、搜索等操作");
            Console.WriteLine("✓ 需要类型安全的集合");

            // 5.3 性能测试
            Console.WriteLine($"\n性能测试示例:");

            const int SIZE = 100000;
            List<int> testList = new List<int>(SIZE); // 预分配容量
            Random random = new Random();

            // 测试添加性能
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < SIZE; i++)
            {
                testList.Add(random.Next(1000));
            }
            stopwatch.Stop();
            Console.WriteLine($"添加{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试随机访问性能
            stopwatch.Restart();
            int sum = 0;
            for (int i = 0; i < 10000; i++)
            {
                int index = random.Next(SIZE);
                sum += testList[index];
            }
            stopwatch.Stop();
            Console.WriteLine($"随机访问10000次耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试排序性能
            List<int> sortTest = new List<int>(testList);
            stopwatch.Restart();
            sortTest.Sort();
            stopwatch.Stop();
            Console.WriteLine($"排序{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 5.4 最佳实践
            Console.WriteLine($"\n最佳实践建议:");
            Console.WriteLine("1. 如果知道大致元素数量，指定初始容量以减少扩容次数");
            Console.WriteLine("2. 对于大量添加操作，考虑使用Array.Resize或预分配数组");
            Console.WriteLine("3. 频繁插入/删除操作时，考虑使用LinkedList");
            Console.WriteLine("4. 大量查找操作时，考虑使用HashSet或Dictionary");
            Console.WriteLine("5. 使用TrimExcess()在确定不再添加元素时释放多余内存");

            Console.WriteLine();
        }

        /// <summary>
        /// 与其他数据结构的对比
        /// </summary>
        static void ComparisonWithOtherStructures()
        {
            Console.WriteLine("--- List<T>与其他数据结构对比 ---");

            // 6.1 与数组的对比
            Console.WriteLine("List<T> vs 数组:");
            Console.WriteLine("┌─────────────────┬──────────────┬──────────────┐");
            Console.WriteLine("│     操作        │    数组      │   List<T>    │");
            Console.WriteLine("├─────────────────┼──────────────┼──────────────┤");
            Console.WriteLine("│  随机访问       │    O(1)      │    O(1)      │");
            Console.WriteLine("│  大小调整       │   不支持     │   支持       │");
            Console.WriteLine("│  末尾添加       │   不支持     │    O(1)      │");
            Console.WriteLine("│  中间插入       │   不支持     │    O(n)      │");
            Console.WriteLine("│  内存使用       │    较少      │    较多      │");
            Console.WriteLine("│  预定义大小     │    需要      │   不需要     │");
            Console.WriteLine("└─────────────────┴──────────────┴──────────────┘");

            // 6.2 何时选择其他数据结构
            Console.WriteLine($"\n选择其他数据结构的时机:");
            Console.WriteLine("选择数组: 元素数量固定且已知");
            Console.WriteLine("选择Dictionary<K,V>: 需要键值对关联");
            Console.WriteLine("选择HashSet<T>: 需要去重和快速查找");
            Console.WriteLine("选择Queue<T>: 需要先进先出处理");
            Console.WriteLine("选择Stack<T>: 需要后进先出处理");
            Console.WriteLine("选择LinkedList<T>: 频繁在中间插入/删除");

            // 6.3 性能决策指南
            Console.WriteLine($"\n性能决策指南:");
            Console.WriteLine("如果主要操作是:");
            Console.WriteLine("• 随机访问 → List<T> 或 数组");
            Console.WriteLine("• 末尾添加 → List<T>");
            Console.WriteLine("• 中间插入/删除 → LinkedList<T>");
            Console.WriteLine("• 键值查找 → Dictionary<K,V>");
            Console.WriteLine("• 去重 → HashSet<T>");
            Console.WriteLine("• 顺序处理 → Queue<T> 或 Stack<T>");

            Console.WriteLine();
        }

        /// <summary>
        /// 产品类用于演示复杂对象操作
        /// </summary>
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string Category { get; set; }

            public override string ToString()
            {
                return $"{Name} - {Price}元";
            }
        }
    }
}
