using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MultithreadingTutorial
{
    /// <summary>
    /// 并行编程示例类
    /// 演示如何使用System.Threading.Tasks.Parallel类进行并行编程
    /// Parallel.For、Parallel.ForEach等方法简化了并行循环的实现
    /// </summary>
    public class ParallelProgrammingExample
    {
        /// <summary>
        /// 基础Parallel.For示例
        /// 演示并行for循环的使用方法
        /// </summary>
        public static void DemonstrateParallelFor()
        {
            Console.WriteLine("=== Parallel.For基础示例 ===");
            
            int[] numbers = Enumerable.Range(1, 20).ToArray();
            int[] results = new int[numbers.Length];
            
            Console.WriteLine("开始并行计算每个数的平方...");
            
            // 使用Parallel.For并行计算每个数的平方
            Parallel.For(0, numbers.Length, i =>
            {
                int number = numbers[i];
                int square = number * number;
                results[i] = square;
                
                Console.WriteLine($"线程 {Task.CurrentId ?? 0} 计算: {number}² = {square}");
            });
            
            Console.WriteLine("计算完成，结果:");
            for (int i = 0; i < results.Length; i++)
            {
                Console.WriteLine($"{numbers[i]}² = {results[i]}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Parallel.For与普通for循环性能对比
        /// </summary>
        public static void DemonstrateParallelForPerformance()
        {
            Console.WriteLine("=== Parallel.For性能对比 ===");
            
            int itemCount = 1000;
            int[] data = Enumerable.Range(1, itemCount).ToArray();
            int[] results = new int[itemCount];
            
            // 普通for循环
            Console.WriteLine("执行普通for循环...");
            Stopwatch stopwatch = Stopwatch.StartNew();
            
            for (int i = 0; i < data.Length; i++)
            {
                // 模拟计算密集型操作
                int result = 0;
                for (int j = 0; j < 1000; j++)
                {
                    result += data[i] * data[i];
                }
                results[i] = result;
            }
            
            stopwatch.Stop();
            Console.WriteLine($"普通for循环耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            // 重置结果数组
            Array.Clear(results, 0, results.Length);
            
            // Parallel.For并行循环
            Console.WriteLine("执行Parallel.For并行循环...");
            stopwatch.Restart();
            
            Parallel.For(0, data.Length, i =>
            {
                // 模拟计算密集型操作
                int result = 0;
                for (int j = 0; j < 1000; j++)
                {
                    result += data[i] * data[i];
                }
                results[i] = result;
            });
            
            stopwatch.Stop();
            Console.WriteLine($"Parallel.For循环耗时: {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"性能提升: {(stopwatch.ElapsedMilliseconds > 0 ? (double)stopwatch.ElapsedMilliseconds / stopwatch.ElapsedMilliseconds : 1):F2}倍\n");
        }

        /// <summary>
        /// Parallel.ForEach示例
        /// 演示并行foreach循环的使用
        /// </summary>
        public static void DemonstrateParallelForEach()
        {
            Console.WriteLine("=== Parallel.ForEach示例 ===");
            
            var names = new List<string> { "Alice", "Bob", "Charlie", "David", "Eve", "Frank", "Grace" };
            
            Console.WriteLine("开始并行处理名称列表...");
            
            Parallel.ForEach(names, name =>
            {
                string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                Console.WriteLine($"[{threadInfo}] 开始处理: {name}");
                
                // 模拟处理时间
                int delay = new Random().Next(500, 1500);
                System.Threading.Thread.Sleep(delay);
                
                string processedName = name.ToUpper();
                Console.WriteLine($"[{threadInfo}] 完成处理: {name} -> {processedName}");
            });
            
            Console.WriteLine("所有名称处理完成！\n");
        }

        /// <summary>
        /// Parallel.ForEach处理集合数据
        /// </summary>
        public static void DemonstrateParallelForEachWithData()
        {
            Console.WriteLine("=== Parallel.ForEach数据处理示例 ===");
            
            var products = GenerateSampleProducts();
            
            Console.WriteLine($"开始处理 {products.Count} 个产品...");
            
            // 并行计算产品折扣价格
            var discountedProducts = new List<Product>();
            
            Parallel.ForEach(products, product =>
            {
                string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                Console.WriteLine($"[{threadInfo}] 处理产品: {product.Name}");
                
                // 模拟价格计算
                System.Threading.Thread.Sleep(100);
                
                double discountedPrice = product.Price * 0.9; // 10%折扣
                var discountedProduct = new Product
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = discountedPrice,
                    Category = product.Category
                };
                
                lock (discountedProducts)
                {
                    discountedProducts.Add(discountedProduct);
                }
                
                Console.WriteLine($"[{threadInfo}] {product.Name}: {product.Price:C} -> {discountedPrice:C}");
            });
            
            Console.WriteLine($"\n处理完成，共处理 {discountedProducts.Count} 个产品");
            Console.WriteLine("按类别分组统计:");
            
            var categoryStats = discountedProducts
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count(), TotalValue = g.Sum(p => p.Price) });
            
            foreach (var stat in categoryStats)
            {
                Console.WriteLine($"  {stat.Category}: {stat.Count} 个产品，总价值 {stat.TotalValue:C}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 使用ParallelOptions配置并行选项
        /// </summary>
        public static void DemonstrateParallelOptions()
        {
            Console.WriteLine("=== ParallelOptions配置示例 ===");
            
            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = 2 // 限制最大并行度为2
            };
            
            int[] numbers = Enumerable.Range(1, 10).ToArray();
            Console.WriteLine($"使用MaxDegreeOfParallelism = {options.MaxDegreeOfParallelism} 处理数据...");
            
            Parallel.ForEach(numbers, options, number =>
            {
                string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                Console.WriteLine($"[{threadInfo}] 开始处理: {number}");
                
                System.Threading.Thread.Sleep(500);
                
                Console.WriteLine($"[{threadInfo}] 完成处理: {number}");
            });
            
            Console.WriteLine("ParallelOptions示例完成！\n");
        }

        /// <summary>
        /// Parallel.For循环的中断和退出
        /// </summary>
        public static void DemonstrateParallelForBreak()
        {
            Console.WriteLine("=== Parallel.For中断和退出示例 ===");
            
            int[] numbers = Enumerable.Range(1, 100).ToArray();
            int sum = 0;
            object lockObject = new object();
            
            Console.WriteLine("并行查找第一个大于50的数...");
            
            Parallel.For(0, numbers.Length, (i, loopState) =>
            {
                int number = numbers[i];
                string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                
                Console.WriteLine($"[{threadInfo}] 检查: {number}");
                
                // 模拟检查时间
                System.Threading.Thread.Sleep(50);
                
                if (number > 50)
                {
                    Console.WriteLine($"[{threadInfo}] 找到第一个大于50的数: {number}");
                    
                    lock (lockObject)
                    {
                        sum = number;
                    }
                    
                    // 中断循环
                    loopState.Break();
                    return;
                }
            });
            
            Console.WriteLine($"找到的目标值: {sum}\n");
        }

        /// <summary>
        /// Parallel.For的局部状态示例
        /// </summary>
        public static void DemonstrateParallelForLocal()
        {
            Console.WriteLine("=== Parallel.For局部状态示例 ===");
            
            int[] numbers = Enumerable.Range(1, 20).ToArray();
            int totalSum = 0;
            object sumLock = new object();
            
            Console.WriteLine("使用局部状态并行计算总和...");
            
            Parallel.For(0, numbers.Length,
                // 初始化本地状态
                () => 0,
                // 循环体
                (i, loopState, localSum) =>
                {
                    int number = numbers[i];
                    localSum += number;
                    
                    string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                    Console.WriteLine($"[{threadInfo}] 处理 {number}，局部和: {localSum}");
                    
                    // 模拟处理时间
                    System.Threading.Thread.Sleep(100);
                    
                    return localSum;
                },
                // 完成时合并结果
                localSum =>
                {
                    lock (sumLock)
                    {
                        totalSum += localSum;
                    }
                });
            
            int expectedSum = numbers.Sum();
            Console.WriteLine($"计算结果: {totalSum}");
            Console.WriteLine($"期望结果: {expectedSum}");
            Console.WriteLine($"结果正确: {totalSum == expectedSum}\n");
        }

        /// <summary>
        /// Parallel.ForEach的局部状态示例
        /// </summary>
        public static void DemonstrateParallelForEachLocal()
        {
            Console.WriteLine("=== Parallel.ForEach局部状态示例 ===");
            
            var words = new List<string> 
            { 
                "apple", "banana", "cherry", "date", "elderberry", 
                "fig", "grape", "honeydew", "kiwi", "lemon" 
            };
            
            var wordLengths = new Dictionary<string, int>();
            object dictLock = new object();
            
            Console.WriteLine("并行统计单词长度...");
            
            Parallel.ForEach(words,
                // 初始化本地状态
                () => new Dictionary<string, int>(),
                // 循环体
                (word, loopState, localDict) =>
                {
                    localDict[word] = word.Length;
                    
                    string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                    Console.WriteLine($"[{threadInfo}] 单词: {word}, 长度: {word.Length}");
                    
                    System.Threading.Thread.Sleep(100);
                    
                    return localDict;
                },
                // 完成时合并结果
                localDict =>
                {
                    lock (dictLock)
                    {
                        foreach (var kvp in localDict)
                        {
                            wordLengths[kvp.Key] = kvp.Value;
                        }
                    }
                });
            
            Console.WriteLine("\n单词长度统计结果:");
            foreach (var kvp in wordLengths.OrderBy(x => x.Key))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value} 个字符");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 异常处理在Parallel循环中
        /// </summary>
        public static void DemonstrateParallelExceptionHandling()
        {
            Console.WriteLine("=== Parallel循环异常处理 ===");
            
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            try
            {
                Console.WriteLine("执行可能抛出异常的并行循环...");
                
                Parallel.For(0, numbers.Length, i =>
                {
                    int number = numbers[i];
                    string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                    
                    Console.WriteLine($"[{threadInfo}] 处理数字: {number}");
                    
                    // 模拟可能抛出异常的操作
                    if (number == 5)
                    {
                        throw new InvalidOperationException($"线程 {threadInfo} 在处理数字 {number} 时抛出异常");
                    }
                    
                    System.Threading.Thread.Sleep(200);
                });
            }
            catch (AggregateException ae)
            {
                Console.WriteLine($"捕获到 {ae.InnerExceptions.Count} 个异常:");
                foreach (Exception ex in ae.InnerExceptions)
                {
                    Console.WriteLine($"  - {ex.Message}");
                }
            }
            
            Console.WriteLine("异常处理示例完成！\n");
        }

        /// <summary>
        /// 并行 LINQ (PLINQ) 示例
        /// </summary>
        public static void DemonstratePLINQ()
        {
            Console.WriteLine("=== PLINQ并行查询示例 ===");
            
            var numbers = Enumerable.Range(1, 50).ToArray();
            
            Console.WriteLine("使用PLINQ并行查询偶数并计算平方...");
            
            // 使用AsParallel()启用并行查询
            var evenSquares = numbers
                .AsParallel()
                .Where(n => n % 2 == 0)
                .Select(n =>
                {
                    string threadInfo = $"线程 {Task.CurrentId ?? 0}";
                    int square = n * n;
                    Console.WriteLine($"[{threadInfo}] 计算: {n}² = {square}");
                    
                    System.Threading.Thread.Sleep(100);
                    return new { Number = n, Square = square };
                })
                .ToArray();
            
            Console.WriteLine("PLINQ查询结果:");
            foreach (var result in evenSquares.OrderBy(x => x.Number))
            {
                Console.WriteLine($"{result.Number}² = {result.Square}");
            }
            
            Console.WriteLine($"共找到 {evenSquares.Length} 个偶数");
            Console.WriteLine("PLINQ示例完成！\n");
        }

        /// <summary>
        /// 生成示例产品数据
        /// </summary>
        private static List<Product> GenerateSampleProducts()
        {
            var products = new List<Product>();
            var categories = new[] { "电子产品", "服装", "图书", "家居" };
            var productNames = new[] { "手机", "电脑", "T恤", "牛仔裤", "小说", "杂志", "沙发", "桌子" };
            
            for (int i = 1; i <= 20; i++)
            {
                products.Add(new Product
                {
                    Id = i,
                    Name = $"{productNames[i % productNames.Length]}-{i}",
                    Price = Math.Round(new Random().NextDouble() * 1000 + 50, 2),
                    Category = categories[i % categories.Length]
                });
            }
            
            return products;
        }

        /// <summary>
        /// 运行所有并行编程示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行并行编程示例...\n");
            
            DemonstrateParallelFor();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForPerformance();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForEach();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForEachWithData();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelOptions();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForBreak();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForLocal();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelForEachLocal();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateParallelExceptionHandling();
            System.Threading.Thread.Sleep(1000);
            
            DemonstratePLINQ();
            
            Console.WriteLine("所有并行编程示例执行完成！");
        }
    }

    /// <summary>
    /// 产品类
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
    }
}
