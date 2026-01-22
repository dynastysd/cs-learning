using System;
using System.Diagnostics;

namespace NullableTypesTutorial
{
    /// <summary>
    /// 可空类型性能注意事项示例
    /// 本文件演示了可空类型的性能影响和优化技巧
    /// </summary>
    class PerformanceConsiderationsExamples
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 可空类型性能注意事项示例 ===\n");

            // 1. 内存占用对比
            Console.WriteLine("1. 内存占用对比:");
            MemoryUsageComparison();
            
            // 2. 访问性能对比
            Console.WriteLine("\n2. 访问性能对比:");
            AccessPerformanceComparison();
            
            // 3. 装箱拆箱性能
            Console.WriteLine("\n3. 装箱拆箱性能:");
            BoxingUnboxingPerformance();
            
            // 4. 循环中的性能影响
            Console.WriteLine("\n4. 循环中的性能影响:");
            LoopPerformanceImpact();
            
            // 5. 集合操作性能
            Console.WriteLine("\n5. 集合操作性能:");
            CollectionOperationPerformance();
            
            // 6. 最佳实践建议
            Console.WriteLine("\n6. 最佳实践建议:");
            BestPracticesRecommendations();

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 演示可空类型的内存使用情况
        /// </summary>
        static void MemoryUsageComparison()
        {
            const int iterations = 1000000;
            
            // 测试普通值类型的内存使用
            var sw1 = Stopwatch.StartNew();
            long normalMemoryBefore = GC.GetTotalMemory(true);
            
            int[] normalArray = new int[iterations];
            for (int i = 0; i < iterations; i++)
            {
                normalArray[i] = i;
            }
            
            long normalMemoryAfter = GC.GetTotalMemory(false);
            sw1.Stop();
            
            // 测试可空值类型的内存使用
            var sw2 = Stopwatch.StartNew();
            long nullableMemoryBefore = GC.GetTotalMemory(true);
            
            int?[] nullableArray = new int?[iterations];
            for (int i = 0; i < iterations; i++)
            {
                nullableArray[i] = i;
            }
            
            long nullableMemoryAfter = GC.GetTotalMemory(false);
            sw2.Stop();
            
            // 输出结果
            Console.WriteLine($"普通int数组创建时间: {sw1.ElapsedMilliseconds}ms");
            Console.WriteLine($"可空int数组创建时间: {sw2.ElapsedMilliseconds}ms");
            Console.WriteLine($"普通int内存增长: {normalMemoryAfter - normalMemoryBefore} bytes");
            Console.WriteLine($"可空int内存增长: {nullableMemoryAfter - nullableMemoryBefore} bytes");
            Console.WriteLine($"内存增长倍数: {(double)(nullableMemoryAfter - nullableMemoryBefore) / (normalMemoryAfter - normalMemoryBefore):F2}x");
        }

        /// <summary>
        /// 演示可空类型的访问性能
        /// </summary>
        static void AccessPerformanceComparison()
        {
            const int iterations = 10000000;
            
            int normalValue = 42;
            int? nullableValue = 42;
            
            // 测试普通值类型访问
            var sw1 = Stopwatch.StartNew();
            long normalSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                normalSum += normalValue;
            }
            sw1.Stop();
            
            // 测试可空值类型访问（HasValue检查）
            var sw2 = Stopwatch.StartNew();
            long nullableSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                if (nullableValue.HasValue)
                    nullableSum += nullableValue.Value;
            }
            sw2.Stop();
            
            // 测试可空值类型访问（空合并操作符）
            var sw3 = Stopwatch.StartNew();
            long coalescingSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                coalescingSum += nullableValue ?? 0;
            }
            sw3.Stop();
            
            // 测试null值的访问
            int? nullValue = null;
            var sw4 = Stopwatch.StartNew();
            long nullSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                if (nullValue.HasValue)
                    nullSum += nullValue.Value;
            }
            sw4.Stop();
            
            Console.WriteLine($"普通值访问: {sw1.ElapsedMilliseconds}ms (sum: {normalSum})");
            Console.WriteLine($"可空值HasValue访问: {sw2.ElapsedMilliseconds}ms (sum: {nullableSum})");
            Console.WriteLine($"可空值空合并访问: {sw3.ElapsedMilliseconds}ms (sum: {coalescingSum})");
            Console.WriteLine($"null值访问: {sw4.ElapsedMilliseconds}ms (sum: {nullSum})");
            
            // 性能分析
            Console.WriteLine($"\n性能相对比率:");
            Console.WriteLine($"可空类型 vs 普通类型 (HasValue): {(double)sw2.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
            Console.WriteLine($"可空类型 vs 普通类型 (空合并): {(double)sw3.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
            Console.WriteLine($"null检查开销: {sw4.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// 演示装箱拆箱性能影响
        /// </summary>
        static void BoxingUnboxingPerformance()
        {
            const int iterations = 1000000;
            
            int normalInt = 42;
            int? nullableInt = 42;
            
            // 测试普通int的装箱
            var sw1 = Stopwatch.StartNew();
            object normalBoxed = null;
            for (int i = 0; i < iterations; i++)
            {
                normalBoxed = normalInt;  // 装箱
            }
            int normalUnboxed = (int)normalBoxed;  // 拆箱
            sw1.Stop();
            
            // 测试可空类型的装箱
            var sw2 = Stopwatch.StartNew();
            object nullableBoxed = null;
            for (int i = 0; i < iterations; i++)
            {
                nullableBoxed = nullableInt;  // 装箱
            }
            int? nullableUnboxed = (int?)nullableBoxed;  // 拆箱
            sw2.Stop();
            
            // 测试null可空类型的处理
            int? nullNullable = null;
            var sw3 = Stopwatch.StartNew();
            object nullBoxed = null;
            for (int i = 0; i < iterations; i++)
            {
                nullBoxed = nullNullable;  // 装箱null
            }
            int? nullUnboxed = (int?)nullBoxed;  // 拆箱
            sw3.Stop();
            
            Console.WriteLine($"普通int装箱拆箱: {sw1.ElapsedMilliseconds}ms");
            Console.WriteLine($"可空int装箱拆箱: {sw2.ElapsedMilliseconds}ms");
            Console.WriteLine($"null可空类型处理: {sw3.ElapsedMilliseconds}ms");
            
            Console.WriteLine($"\n装箱性能影响:");
            Console.WriteLine($"可空类型 vs 普通类型: {(double)sw2.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
        }

        /// <summary>
        /// 演示循环中的性能影响
        /// </summary>
        static void LoopPerformanceImpact()
        {
            const int iterations = 5000000;
            const int arraySize = 1000;
            
            // 创建测试数据
            int?[] testData = new int?[arraySize];
            for (int i = 0; i < arraySize; i++)
            {
                testData[i] = (i % 3 == 0) ? i : null;  // 33%的值为null
            }
            
            // 方法1: 使用HasValue检查
            var sw1 = Stopwatch.StartNew();
            long sum1 = 0;
            for (int i = 0; i < iterations; i++)
            {
                for (int j = 0; j < arraySize; j++)
                {
                    if (testData[j].HasValue)
                    {
                        sum1 += testData[j].Value;
                    }
                }
            }
            sw1.Stop();
            
            // 方法2: 使用空合并操作符
            var sw2 = Stopwatch.StartNew();
            long sum2 = 0;
            for (int i = 0; i < iterations; i++)
            {
                for (int j = 0; j < arraySize; j++)
                {
                    sum2 += testData[j] ?? 0;
                }
            }
            sw2.Stop();
            
            // 方法3: 先过滤再计算
            var sw3 = Stopwatch.StartNew();
            long sum3 = 0;
            for (int i = 0; i < iterations; i++)
            {
                foreach (var item in testData)
                {
                    if (item.HasValue)
                        sum3 += item.Value;
                }
            }
            sw3.Stop();
            
            Console.WriteLine($"HasValue检查: {sw1.ElapsedMilliseconds}ms (sum: {sum1})");
            Console.WriteLine($"空合并操作符: {sw2.ElapsedMilliseconds}ms (sum: {sum2})");
            Console.WriteLine($"foreach过滤: {sw3.ElapsedMilliseconds}ms (sum: {sum3})");
            
            Console.WriteLine($"\n循环性能对比:");
            Console.WriteLine($"空合并 vs HasValue: {(double)sw2.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
            Console.WriteLine($"foreach vs for: {(double)sw3.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
        }

        /// <summary>
        /// 演示集合操作性能
        /// </summary>
        static void CollectionOperationPerformance()
        {
            const int iterations = 1000000;
            const int collectionSize = 100;
            
            // 创建测试集合
            var normalList = new System.Collections.Generic.List<int>();
            var nullableList = new System.Collections.Generic.List<int?>();
            
            for (int i = 0; i < collectionSize; i++)
            {
                normalList.Add(i);
                nullableList.Add((i % 2 == 0) ? i : (int?)null);
            }
            
            // 测试查找操作
            var sw1 = Stopwatch.StartNew();
            int normalCount = 0;
            for (int i = 0; i < iterations; i++)
            {
                normalCount = normalList.Count(x => x > 50);
            }
            sw1.Stop();
            
            var sw2 = Stopwatch.StartNew();
            int nullableCount = 0;
            for (int i = 0; i < iterations; i++)
            {
                nullableCount = nullableList.Count(x => x.HasValue && x.Value > 50);
            }
            sw2.Stop();
            
            // 测试聚合操作
            var sw3 = Stopwatch.StartNew();
            int normalSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                normalSum = normalList.Sum();
            }
            sw3.Stop();
            
            var sw4 = Stopwatch.StartNew();
            int nullableSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                nullableSum = nullableList.Where(x => x.HasValue).Sum(x => x.Value);
            }
            sw4.Stop();
            
            Console.WriteLine($"普通List.Count: {sw1.ElapsedMilliseconds}ms (count: {normalCount})");
            Console.WriteLine($"可空List.Count: {sw2.ElapsedMilliseconds}ms (count: {nullableCount})");
            Console.WriteLine($"普通List.Sum: {sw3.ElapsedMilliseconds}ms (sum: {normalSum})");
            Console.WriteLine($"可空List.Sum: {sw4.ElapsedMilliseconds}ms (sum: {nullableSum})");
            
            Console.WriteLine($"\n集合操作性能对比:");
            Console.WriteLine($"Count操作: 可空类型慢 {(double)sw2.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
            Console.WriteLine($"Sum操作: 可空类型慢 {(double)sw4.ElapsedMilliseconds / sw3.ElapsedMilliseconds:F2}x");
        }

        /// <summary>
        /// 演示最佳实践建议
        /// </summary>
        static void BestPracticesRecommendations()
        {
            Console.WriteLine("可空类型性能最佳实践建议:");
            Console.WriteLine();
            
            Console.WriteLine("1. 避免过度使用可空类型");
            Console.WriteLine("   - 仅在确实需要表示'无值'的情况下使用");
            Console.WriteLine("   - 不要将所有值类型都设为可空类型");
            Console.WriteLine();
            
            Console.WriteLine("2. 选择合适的检查方式");
            Console.WriteLine("   - 频繁访问: 使用HasValue属性");
            Console.WriteLine("   - 提供默认值: 使用空合并操作符??");
            Console.WriteLine("   - 简单判断: 直接与null比较");
            Console.WriteLine();
            
            Console.WriteLine("3. 避免在循环中进行不必要的检查");
            Console.WriteLine("   - 预先过滤null值");
            Console.WriteLine("   - 使用foreach而不是for循环");
            Console.WriteLine();
            
            Console.WriteLine("4. 考虑内存和性能开销");
            Console.WriteLine("   - 可空类型占用更多内存");
            Console.WriteLine("   - 访问可空类型比普通类型慢");
            Console.WriteLine("   - 装箱时会有额外开销");
            Console.WriteLine();
            
            Console.WriteLine("5. 使用性能优化技巧");
            
            // 示例：优化前后的代码对比
            Console.WriteLine("\n优化示例:");
            
            const int testSize = 10000;
            int?[] data = new int?[testSize];
            for (int i = 0; i < testSize; i++)
            {
                data[i] = i % 2 == 0 ? i : null;
            }
            
            // 优化前：每次都检查HasValue
            var swBefore = Stopwatch.StartNew();
            long sumBefore = 0;
            for (int i = 0; i < 1000; i++)
            {
                foreach (var item in data)
                {
                    if (item.HasValue)
                        sumBefore += item.Value;
                }
            }
            swBefore.Stop();
            
            // 优化后：预先过滤
            var swAfter = Stopwatch.StartNew();
            long sumAfter = 0;
            var validValues = new System.Collections.Generic.List<int>();
            foreach (var item in data)
            {
                if (item.HasValue)
                    validValues.Add(item.Value);
            }
            for (int i = 0; i < 1000; i++)
            {
                foreach (var value in validValues)
                {
                    sumAfter += value;
                }
            }
            swAfter.Stop();
            
            Console.WriteLine($"优化前时间: {swBefore.ElapsedMilliseconds}ms");
            Console.WriteLine($"优化后时间: {swAfter.ElapsedMilliseconds}ms");
            Console.WriteLine($"性能提升: {(double)swBefore.ElapsedMilliseconds / swAfter.ElapsedMilliseconds:F2}x");
            
            Console.WriteLine("\n6. 在高性能场景下的替代方案");
            Console.WriteLine("   - 使用特殊值表示'无值'（如-1, 0等）");
            Console.WriteLine("   - 使用bool标志配合值类型");
            Console.WriteLine("   - 考虑使用Option<T>模式（需要额外库支持）");
        }

        /// <summary>
        /// 演示结构体和类的性能差异
        /// </summary>
        static void StructVsClassPerformance()
        {
            const int iterations = 1000000;
            
            // 测试结构体版本
            var sw1 = Stopwatch.StartNew();
            MyStruct? structValue = new MyStruct { Value = 42 };
            long structSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                if (structValue.HasValue)
                    structSum += structValue.Value.Value;
            }
            sw1.Stop();
            
            // 测试类版本
            var sw2 = Stopwatch.StartNew();
            MyClass classValue = new MyClass { Value = 42 };
            long classSum = 0;
            for (int i = 0; i < iterations; i++)
            {
                if (classValue != null)
                    classSum += classValue.Value;
            }
            sw2.Stop();
            
            Console.WriteLine($"结构体可空版本: {sw1.ElapsedMilliseconds}ms");
            Console.WriteLine($"类版本: {sw2.ElapsedMilliseconds}ms");
            Console.WriteLine($"性能比率: {(double)sw2.ElapsedMilliseconds / sw1.ElapsedMilliseconds:F2}x");
        }
    }

    /// <summary>
    /// 用于测试的结构体
    /// </summary>
    public struct MyStruct
    {
        public int Value { get; set; }
    }

    /// <summary>
    /// 用于测试的类
    /// </summary>
    public class MyClass
    {
        public int Value { get; set; }
    }

    /// <summary>
    /// 可空类型性能测试工具类
    /// </summary>
    public static class NullablePerformanceUtils
    {
        /// <summary>
        /// 安全地计算可空整数的和
        /// </summary>
        public static int SumNullableInts(this System.Collections.Generic.IEnumerable<int?> values)
        {
            int sum = 0;
            foreach (var value in values)
            {
                if (value.HasValue)
                    sum += value.Value;
            }
            return sum;
        }

        /// <summary>
        /// 高性能的求和方法（预先过滤）
        /// </summary>
        public static int SumNullableIntsFast(this System.Collections.Generic.IEnumerable<int?> values)
        {
            var validValues = new System.Collections.Generic.List<int>();
            foreach (var value in values)
            {
                if (value.HasValue)
                    validValues.Add(value.Value);
            }
            return validValues.Sum();
        }

        /// <summary>
        /// 检查所有值是否有有效值
        /// </summary>
        public static bool AllHaveValues<T>(this System.Collections.Generic.IEnumerable<T?> values) where T : struct
        {
            foreach (var value in values)
            {
                if (!value.HasValue)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// 批量处理可空值（避免多次HasValue检查）
        /// </summary>
        public static System.Collections.Generic.List<T> GetValidValues<T>(this System.Collections.Generic.IEnumerable<T?> nullableValues) where T : struct
        {
            var result = new System.Collections.Generic.List<T>();
            foreach (var nullable in nullableValues)
            {
                if (nullable.HasValue)
                    result.Add(nullable.Value);
            }
            return result;
        }
    }
}
