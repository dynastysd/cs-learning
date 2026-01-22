using System;
using System.Collections;
using System.Collections.Generic;

namespace IteratorTutorial
{
    /// <summary>
    /// yield关键字迭代器示例
    /// 演示yield return和yield break的使用方法以及延迟执行的特点
    /// </summary>
    public class YieldIterator : IEnumerable<int>, IEnumerable
    {
        /// <summary>
        /// 简单的yield return示例 - 生成一个数字序列
        /// 这个方法展示了最基本的yield用法
        /// </summary>
        /// <param name="count">要生成的数字个数</param>
        /// <returns>数字序列的迭代器</returns>
        public static IEnumerable<int> GenerateNumbers(int count)
        {
            Console.WriteLine($"  GenerateNumbers方法开始执行，count={count}");
            
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"  生成数字: {i}");
                // yield return会暂停方法执行，直到调用者请求下一个元素
                yield return i;
                Console.WriteLine($"  数字 {i} 已经返回给调用者");
            }
            
            Console.WriteLine("  GenerateNumbers方法执行完成");
        }

        /// <summary>
        /// 使用yield break提前终止迭代
        /// 演示如何在满足特定条件时提前结束迭代
        /// </summary>
        /// <param name="maxValue">最大值</param>
        /// <param name="stopAt">停止条件</param>
        /// <returns>数字序列迭代器</returns>
        public static IEnumerable<int> GenerateNumbersUntil(int maxValue, int stopAt)
        {
            Console.WriteLine($"  GenerateNumbersUntil开始执行，maxValue={maxValue}, stopAt={stopAt}");
            
            for (int i = 0; i <= maxValue; i++)
            {
                Console.WriteLine($"  检查数字: {i}");
                
                if (i == stopAt)
                {
                    Console.WriteLine($"  遇到停止条件 {stopAt}，使用yield break终止迭代");
                    // yield break会立即终止迭代
                    yield break;
                }
                
                Console.WriteLine($"  返回数字: {i}");
                yield return i;
            }
            
            Console.WriteLine("  GenerateNumbersUntil方法执行完成");
        }

        /// <summary>
        /// 生成斐波那契数列的迭代器
        /// 演示如何用yield实现复杂的数学序列
        /// </summary>
        /// <param name="count">要生成的斐波那契数个数</param>
        /// <returns>斐波那契数列迭代器</returns>
        public static IEnumerable<int> GenerateFibonacci(int count)
        {
            Console.WriteLine($"  GenerateFibonacci开始生成 {count} 个斐波那契数");
            
            if (count <= 0)
                yield break;
            
            // 前两个斐波那契数
            int a = 0, b = 1;
            
            Console.WriteLine($"  返回斐波那契数 0: {a}");
            yield return a; // 返回第一个数
            
            if (count == 1)
                yield break;
            
            Console.WriteLine($"  返回斐波那契数 1: {b}");
            yield return b; // 返回第二个数
            
            // 生成后续的斐波那契数
            for (int i = 2; i < count; i++)
            {
                int next = a + b;
                Console.WriteLine($"  返回斐波那契数 {i}: {next}");
                yield return next;
                
                // 更新前两个数
                a = b;
                b = next;
            }
            
            Console.WriteLine("  斐波那契数列生成完成");
        }

        /// <summary>
        /// 无限序列生成器 - 演示如何创建无限序列
        /// 注意：调用者必须控制迭代次数，避免无限循环
        /// </summary>
        /// <param name="startValue">起始值</param>
        /// <param name="step">步长</param>
        /// <returns>无限递增序列</returns>
        public static IEnumerable<int> GenerateInfiniteSequence(int startValue = 0, int step = 1)
        {
            Console.WriteLine($"  开始生成无限序列，起始值={startValue}, 步长={step}");
            
            int current = startValue;
            while (true)
            {
                Console.WriteLine($"  返回无限序列值: {current}");
                yield return current;
                current += step;
            }
            // 注意：这里不会执行到，因为是无限循环
        }

        /// <summary>
        /// 延迟执行的演示 - 展示yield的延迟特性
        /// </summary>
        /// <param name="data">数据源</param>
        /// <returns>过滤后的数据迭代器</returns>
        public static IEnumerable<string> FilterDataWithDelay(string[] data)
        {
            Console.WriteLine($"  FilterDataWithDelay方法开始执行，有 {data.Length} 个数据项");
            
            foreach (var item in data)
            {
                Console.WriteLine($"  处理数据项: '{item}'");
                
                // 模拟一些处理时间
                System.Threading.Thread.Sleep(100);
                
                // 只返回非空且长度大于2的字符串
                if (!string.IsNullOrEmpty(item) && item.Length > 2)
                {
                    Console.WriteLine($"  过滤后返回: '{item}'");
                    yield return item;
                }
                else
                {
                    Console.WriteLine($"  过滤掉: '{item}'（不符合条件）");
                }
            }
            
            Console.WriteLine("  FilterDataWithDelay方法执行完成");
        }

        /// <summary>
        /// 嵌套yield示例 - 展示如何在迭代器中使用另一个迭代器
        /// </summary>
        /// <param name="ranges">范围数组，每个元素是[start, end]</param>
        /// <returns>所有范围内的数字序列</returns>
        public static IEnumerable<int> GenerateNestedRanges((int start, int end)[] ranges)
        {
            Console.WriteLine($"  开始生成嵌套范围，共有 {ranges.Length} 个范围");
            
            foreach (var range in ranges)
            {
                Console.WriteLine($"  处理范围 [{range.start}, {range.end}]");
                
                for (int i = range.start; i <= range.end; i++)
                {
                    Console.WriteLine($"    从范围返回数字: {i}");
                    yield return i;
                }
            }
            
            Console.WriteLine("  嵌套范围生成完成");
        }

        /// <summary>
        /// 实现IEnumerable接口的示例
        /// 展示如何创建一个完整的可枚举类
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            // 返回一个使用yield定义的迭代器
            return GetNumbers();
        }

        /// <summary>
        /// 实现泛型IEnumerable接口的示例
        /// </summary>
        IEnumerator<int> IEnumerable<int>.GetEnumerator()
        {
            return GetNumbers();
        }

        /// <summary>
        /// 内部迭代器实现 - 使用yield生成数字
        /// </summary>
        /// <returns>数字迭代器</returns>
        private IEnumerator<int> GetNumbers()
        {
            Console.WriteLine("  YieldIterator实例的迭代器开始");
            
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"  YieldIterator返回数字: {i}");
                yield return i;
            }
            
            Console.WriteLine("  YieldIterator实例的迭代器结束");
        }

        /// <summary>
        /// 状态保持演示 - 展示yield如何保持方法状态
        /// </summary>
        /// <param name="iterations">迭代次数</param>
        /// <returns>状态保持迭代器</returns>
        public static IEnumerable<string> StatePreservationDemo(int iterations)
        {
            Console.WriteLine($"  StatePreservationDemo开始，迭代 {iterations} 次");
            
            string prefix = "状态项";
            int counter = 0;
            
            for (int i = 0; i < iterations; i++)
            {
                counter++;
                Console.WriteLine($"  迭代 {i}: counter={counter}, prefix='{prefix}'");
                
                // 每次yield都会保持局部变量的状态
                yield return $"{prefix}_{counter}";
                
                // 修改局部变量
                prefix = $"修改后_{counter}";
                counter *= 2;
                
                Console.WriteLine($"  迭代 {i}: 修改后 counter={counter}, prefix='{prefix}'");
            }
            
            Console.WriteLine("  StatePreservationDemo结束");
        }

        /// <summary>
        /// 异常处理的yield示例
        /// </summary>
        /// <param name="shouldThrow">是否抛出异常</param>
        /// <returns>可能包含异常的迭代器</returns>
        public static IEnumerable<int> ExceptionHandlingDemo(bool shouldThrow)
        {
            Console.WriteLine($"  ExceptionHandlingDemo开始，shouldThrow={shouldThrow}");
            
            try
            {
                for (int i = 0; i < 5; i++)
                {
                    if (shouldThrow && i == 2)
                    {
                        Console.WriteLine($"  在元素 {i} 处抛出异常");
                        throw new InvalidOperationException($"在第 {i} 个元素处发生异常");
                    }
                    
                    Console.WriteLine($"  返回元素: {i}");
                    yield return i;
                }
            }
            finally
            {
                Console.WriteLine("  ExceptionHandlingDemo的finally块执行");
            }
            
            Console.WriteLine("  ExceptionHandlingDemo正常结束");
        }

        /// <summary>
        /// yield关键字演示类
        /// </summary>
        public class YieldIteratorDemo
        {
            /// <summary>
            /// 演示基本的yield return使用
            /// </summary>
            public static void DemonstrateBasicYield()
            {
                Console.WriteLine("=== 基本yield return演示 ===");
                
                Console.WriteLine("创建迭代器（此时方法还未执行）:");
                var numbers = GenerateNumbers(3);
                
                Console.WriteLine("\n开始遍历迭代器:");
                foreach (var number in numbers)
                {
                    Console.WriteLine($"  主循环收到: {number}");
                }
                
                Console.WriteLine("\n遍历完成\n");
            }

            /// <summary>
            /// 演示yield break的使用
            /// </summary>
            public static void DemonstrateYieldBreak()
            {
                Console.WriteLine("=== yield break演示 ===");
                
                Console.WriteLine("生成数字直到遇到5:");
                foreach (var number in GenerateNumbersUntil(10, 5))
                {
                    Console.WriteLine($"  主循环收到: {number}");
                }
                
                Console.WriteLine("yield break演示完成\n");
            }

            /// <summary>
            /// 演示斐波那契数列生成
            /// </summary>
            public static void DemonstrateFibonacci()
            {
                Console.WriteLine("=== 斐波那契数列演示 ===");
                
                Console.WriteLine("生成前8个斐波那契数:");
                foreach (var number in GenerateFibonacci(8))
                {
                    Console.WriteLine($"  斐波那契数: {number}");
                }
                
                Console.WriteLine("斐波那契演示完成\n");
            }

            /// <summary>
            /// 演示延迟执行特性
            /// </summary>
            public static void DemonstrateLazyExecution()
            {
                Console.WriteLine("=== 延迟执行演示 ===");
                
                Console.WriteLine("创建数据过滤迭代器:");
                var data = new[] { "A", "BB", "", "CCC", "DD", "E" };
                var filteredData = FilterDataWithDelay(data);
                
                Console.WriteLine("\n开始遍历（此时才真正开始执行）:");
                foreach (var item in filteredData)
                {
                    Console.WriteLine($"  主循环收到: '{item}'");
                }
                
                Console.WriteLine("延迟执行演示完成\n");
            }

            /// <summary>
            /// 演示嵌套yield
            /// </summary>
            public static void DemonstrateNestedYield()
            {
                Console.WriteLine("=== 嵌套yield演示 ===");
                
                var ranges = new[] { (1, 3), (10, 12), (20, 21) };
                Console.WriteLine($"处理 {ranges.Length} 个范围: [{string.Join("], [", ranges)}]");
                
                foreach (var number in GenerateNestedRanges(ranges))
                {
                    Console.WriteLine($"  收到数字: {number}");
                }
                
                Console.WriteLine("嵌套yield演示完成\n");
            }

            /// <summary>
            /// 演示状态保持
            /// </summary>
            public static void DemonstrateStatePreservation()
            {
                Console.WriteLine("=== 状态保持演示 ===");
                
                foreach (var item in StatePreservationDemo(4))
                {
                    Console.WriteLine($"  主循环收到: {item}");
                }
                
                Console.WriteLine("状态保持演示完成\n");
            }

            /// <summary>
            /// 演示异常处理
            /// </summary>
            public static void DemonstrateExceptionHandling()
            {
                Console.WriteLine("=== 异常处理演示 ===");
                
                Console.WriteLine("演示1: 不抛出异常");
                try
                {
                    foreach (var number in ExceptionHandlingDemo(false))
                    {
                        Console.WriteLine($"  收到数字: {number}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  捕获异常: {ex.Message}");
                }
                
                Console.WriteLine("\n演示2: 抛出异常");
                try
                {
                    foreach (var number in ExceptionHandlingDemo(true))
                    {
                        Console.WriteLine($"  收到数字: {number}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  捕获异常: {ex.Message}");
                }
                
                Console.WriteLine("异常处理演示完成\n");
            }

            /// <summary>
            /// 演示实例迭代器
            /// </summary>
            public static void DemonstrateInstanceIterator()
            {
                Console.WriteLine("=== 实例迭代器演示 ===");
                
                var iterator = new YieldIterator();
                Console.WriteLine("创建了YieldIterator实例");
                
                Console.WriteLine("开始遍历实例:");
                foreach (var number in iterator)
                {
                    Console.WriteLine($"  收到数字: {number}");
                }
                
                Console.WriteLine("实例迭代器演示完成\n");
            }

            /// <summary>
            /// 演示无限序列（带限制）
            /// </summary>
            public static void DemonstrateInfiniteSequence()
            {
                Console.WriteLine("=== 无限序列演示 ===");
                
                Console.WriteLine("生成前10个无限序列值:");
                var infiniteSequence = GenerateInfiniteSequence(100, 10);
                
                int count = 0;
                foreach (var number in infiniteSequence)
                {
                    Console.WriteLine($"  无限序列值: {number}");
                    count++;
                    if (count >= 10) // 限制只取前10个，避免无限循环
                        break;
                }
                
                Console.WriteLine("无限序列演示完成\n");
            }

            /// <summary>
            /// 运行所有yield演示
            /// </summary>
            public static void RunAllDemos()
            {
                Console.WriteLine("===== yield关键字完整演示 =====\n");
                
                DemonstrateBasicYield();
                DemonstrateYieldBreak();
                DemonstrateFibonacci();
                DemonstrateLazyExecution();
                DemonstrateNestedYield();
                DemonstrateStatePreservation();
                DemonstrateExceptionHandling();
                DemonstrateInstanceIterator();
                DemonstrateInfiniteSequence();
                
                Console.WriteLine("===== 所有yield演示完成 =====");
            }
        }
    }
}
