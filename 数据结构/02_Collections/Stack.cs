using System;
using System.Collections.Generic;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 栈（Stack<T>）完整教程示例
    /// 后进先出(LIFO)数据结构、递归模拟和撤销操作应用
    /// </summary>
    public class StackDemo
    {
        public static void RunStackExamples()
        {
            Console.WriteLine("=== C# 栈（Stack<T>）教程 ===\n");

            // 1. 基础操作示例
            BasicStackOperations();

            // 2. LIFO特性演示
            LIFOCharacteristics();

            // 3. 实际应用场景
            RealWorldApplications();

            // 4. 性能特点和优化
            PerformanceAndOptimization();

            // 5. 线程安全注意事项
            ThreadSafetyConsiderations();
        }

        /// <summary>
        /// 栈基础操作示例
        /// </summary>
        static void BasicStackOperations()
        {
            Console.WriteLine("--- Stack<T>基础操作示例 ---");

            // 1.1 创建和初始化栈
            // 方式1：创建空栈
            Stack<string> books = new Stack<string>();
            Console.WriteLine($"初始栈元素数量: {books.Count}");

            // 方式2：指定初始容量
            Stack<int> numbers = new Stack<int>(100);
            Console.WriteLine($"指定初始容量的栈容量: {numbers.Count}");

            // 方式3：使用集合初始化器（注意：初始化顺序与栈的逻辑顺序相反）
            Stack<string> colors = new Stack<string>(new[] { "红色", "绿色", "蓝色" });
            Console.WriteLine($"颜色栈（顶部到栈底）: [{string.Join(", ", colors)}]");

            // 1.2 压栈操作 (Push)
            books.Push("《C#程序设计》"); // 添加到栈顶
            books.Push("《算法导论》");
            books.Push("《设计模式》");
            Console.WriteLine($"压栈后栈: 元素数量 = {books.Count}");

            // 1.3 查看栈顶元素 (Peek)
            string topBook = books.Peek(); // 查看但不移除栈顶元素
            Console.WriteLine($"栈顶书籍: {topBook}");
            Console.WriteLine($"peek后栈大小: {books.Count} (栈大小不变)");

            // 1.4 出栈操作 (Pop)
            string poppedBook = books.Pop(); // 移除并返回栈顶元素
            Console.WriteLine($"出栈书籍: {poppedBook}");
            Console.WriteLine($"出栈后栈大小: {books.Count}");

            // 1.5 安全出栈操作 (TryPop)
            if (books.TryPop(out string nextBook))
            {
                Console.WriteLine($"安全出栈: {nextBook}");
            }
            else
            {
                Console.WriteLine("栈为空，无法出栈");
            }

            // 1.6 安全查看操作 (TryPeek)
            if (books.TryPeek(out string peekBook))
            {
                Console.WriteLine($"安全查看: {peekBook}");
            }
            else
            {
                Console.WriteLine("栈为空，无法查看");
            }

            // 1.7 清空栈
            books.Clear(); // 清空所有元素
            Console.WriteLine($"清空后栈大小: {books.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// LIFO特性演示
        /// </summary>
        static void LIFOCharacteristics()
        {
            Console.WriteLine("--- Stack<T> LIFO特性演示 ---");

            // 2.1 后进先出特性演示
            Console.WriteLine("LIFO (后进先出) 特性演示:");
            Stack<int> orderDemo = new Stack<int>();
            
            // 依次压栈 1, 2, 3, 4, 5
            for (int i = 1; i <= 5; i++)
            {
                orderDemo.Push(i);
                Console.WriteLine($"压栈 {i}，栈状态: [{string.Join(", ", orderDemo)}]");
            }

            Console.WriteLine($"\n依次出栈:");
            while (orderDemo.Count > 0)
            = orderDemo.Pop {
                int item();
                Console.WriteLine($"出栈 {item}，剩余栈: [{string.Join(", ", orderDemo)}]");
            }

            // 2.2 栈状态检查
            Console.WriteLine($"\n栈状态检查:");
            Stack<string> statusDemo = new Stack<string>();
            Console.WriteLine($"空栈 - 是否为空: {statusDemo.Count == 0}");
            
            statusDemo.Push("A");
            Console.WriteLine($"压栈A后 - 是否为空: {statusDemo.Count == 0}");
            Console.WriteLine($"栈顶元素: {statusDemo.Peek()}");

            // 2.3 栈遍历（只读）
            Console.WriteLine($"\n栈遍历（保持栈结构）:");
            Stack<string> stackForIteration = new Stack<string>();
            stackForIteration.Push("任务1");
            stackForIteration.Push("任务2");
            stackForIteration.Push("任务3");

            Console.WriteLine("遍历栈（复制遍历，从栈顶开始）:");
            foreach (string task in stackForIteration)
            {
                Console.WriteLine($"  任务: {task}");
            }
            Console.WriteLine($"遍历后栈大小: {stackForIteration.Count} (栈结构未改变)");

            // 2.4 栈操作演示
            Console.WriteLine($"\n栈操作演示:");
            Stack<string> operationDemo = new Stack<string>();
            
            // 批量压栈
            string[] itemsToPush = { "数据1", "数据2", "数据3" };
            foreach (string item in itemsToPush)
            {
                operationDemo.Push(item);
            }
            Console.WriteLine($"批量压栈后: [{string.Join(", ", operationDemo)}]");

            // 转换为数组（保持栈顺序：栈顶在前）
            string[] arrayFromStack = operationDemo.ToArray();
            Console.WriteLine($"转换为数组: [{string.Join(", ", arrayFromStack)}]");

            // 转换为列表
            var listFromStack = operationDemo.ToList();
            Console.WriteLine($"转换为List: [{string.Join(", ", listFromStack)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 实际应用场景示例
        /// </summary>
        static void RealWorldApplications()
        {
            Console.WriteLine("--- Stack<T>实际应用场景 ---");

            // 3.1 撤销操作模拟
            Console.WriteLine("撤销操作模拟:");
            Stack<IAction> actionStack = new Stack<IAction>();
            
            // 模拟用户操作
            actionStack.Push(new TextEditAction { Operation = "输入文字", Content = "Hello" });
            actionStack.Push(new TextEditAction { Operation = "修改格式", Content = "加粗" });
            actionStack.Push(new TextEditAction { Operation = "插入图片", Content = "图片1" });

            Console.WriteLine("操作历史（栈顶是最新操作）:");
            foreach (var action in actionStack)
            {
                Console.WriteLine($"  {action.Operation}: {action.Content}");
            }

            // 模拟撤销操作
            Console.WriteLine($"\n撤销操作过程:");
            while (actionStack.Count > 0)
            {
                var action = actionStack.Pop();
                Console.WriteLine($"撤销: {action.Operation} - {action.Content}");
            }

            // 3.2 函数调用栈模拟
            Console.WriteLine($"\n函数调用栈模拟:");
            Stack<FunctionCall> callStack = new Stack<FunctionCall>();
            
            // 模拟函数调用
            callStack.Push(new FunctionCall { Name = "Main()", Line = 1 });
            callStack.Push(new FunctionCall { Name = "ProcessData()", Line = 10 });
            callStack.Push(new FunctionCall { Name = "ValidateInput()", Line = 25 });
            callStack.Push(new FunctionCall { Name = "CheckLength()", Line = 30 });

            Console.WriteLine("当前调用栈（栈顶是当前执行函数）:");
            foreach (var call in callStack)
            {
                Console.WriteLine($"  {call.Name} (第{call.Line}行)");
            }

            // 模拟函数返回
            Console.WriteLine($"\n函数返回过程:");
            while (callStack.Count > 0)
            {
                var call = callStack.Pop();
                Console.WriteLine($"返回: {call.Name}");
            }

            // 3.3 括号匹配检查
            Console.WriteLine($"\n括号匹配检查:");
            string[] expressions = {
                "(a + b) * (c - d)",
                "((a + b) * c",
                "[{()}]",
                "({[}])"
            };

            foreach (string expr in expressions)
            {
                bool isValid = CheckBrackets(expr);
                Console.WriteLine($"'{expr}' -> {(isValid ? "✅ 匹配" : "❌ 不匹配")}");
            }

            // 3.4 深度优先搜索
            Console.WriteLine($"\n深度优先搜索演示:");
            var graph = CreateSampleGraph();
            var visited = new HashSet<string>();
            var dfsStack = new Stack<string>();
            
            dfsStack.Push("A"); // 从节点A开始
            visited.Add("A");
            
            Console.WriteLine("DFS遍历顺序:");
            while (dfsStack.Count > 0)
            {
                string current = dfsStack.Pop();
                Console.Write($" {current} ");
                
                foreach (string neighbor in graph[current])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        dfsStack.Push(neighbor);
                    }
                }
            }
            Console.WriteLine();

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和优化示例
        /// </summary>
        static void PerformanceAndOptimization()
        {
            Console.WriteLine("--- Stack<T>性能特点和优化 ---");

            // 4.1 性能特点
            Console.WriteLine("Stack<T>性能.WriteLine("✅特点:");
            Console 优势:");
            Console.WriteLine("  - O(1) 时间的压栈和出栈操作");
            Console.WriteLine("  - 内存使用效率高");
            Console.WriteLine("  - 简单的实现，易于理解和使用");
            Console.WriteLine("  - 非常适合递归和回溯算法");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 不支持随机访问");
            Console.WriteLine("  - 不支持反向遍历");
            Console.WriteLine("  - 中间插入/删除操作效率低");
            Console.WriteLine("  - 只能访问栈顶元素");

            // 4.2 性能测试
            Console.WriteLine($"\n性能测试:");

            const int SIZE = 10000;
            Stack<int> perfStack = new Stack<int>(SIZE);
            Random random = new Random();

            // 测试压栈性能
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < SIZE; i++)
            {
                perfStack.Push(i);
            }
            stopwatch.Stop();
            Console.WriteLine($"压栈{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试出栈性能
            stopwatch.Restart();
            int poppedCount = 0;
            while (perfStack.Count > 0)
            {
                perfStack.Pop();
                poppedCount++;
            }
            stopwatch.Stop();
            Console.WriteLine($"出栈{poppedCount}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 4.3 栈vs队列性能对比
            Console.WriteLine($"\n栈vs队列性能对比:");
            int testSize = 5000;
            
            // 栈测试
            var stack = new Stack<int>(testSize);
            stopwatch.Restart();
            for (int i = 0; i < testSize; i++) stack.Push(i);
            while (stack.Count > 0) stack.Pop();
            stopwatch.Stop();
            Console.WriteLine($"栈操作耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 队列测试
            var queue = new Queue<int>(testSize);
            stopwatch.Restart();
            for (int i = 0; i < testSize; i++) queue.Enqueue(i);
            while (queue.Count > 0) queue.Dequeue();
            stopwatch.Stop();
            Console.WriteLine($"队列操作耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 4.4 优化建议
            Console.WriteLine($"\n优化建议:");
            Console.WriteLine("1. 预估栈大小，指定初始容量以减少内存重新分配");
            Console.WriteLine("2. 对于高并发场景，使用ConcurrentStack<T>");
            Console.WriteLine("3. 避免频繁的Peek操作，如果不需要查看元素");
            Console.WriteLine("4. 定期清空栈以释放内存，特别是处理大量数据后");
            Console.WriteLine("5. 考虑使用数组实现的自定义栈以获得更好的性能");
            Console.WriteLine("6. 对于递归算法，考虑用栈替换递归以避免栈溢出");

            Console.WriteLine();
        }

        /// <summary>
        /// 线程安全注意事项
        /// </summary>
        static void ThreadSafetyConsiderations()
        {
            Console.WriteLine("--- Stack<T>线程安全注意事项 ---");

            Console.WriteLine("Stack<T>不是线程安全的!");
            Console.WriteLine("在多线程环境中使用Stack的风险:");
            Console.WriteLine("✗ 多个线程同时压栈/出栈可能导致数据损坏");
            Console.WriteLine("✗ 遍历时修改可能导致异常");
            Console.WriteLine("✗ 栈顶指针可能被破坏");

            Console.WriteLine($"\n多线程环境解决方案:");
            Console.WriteLine("1. 使用lock关键字进行同步");
            Console.WriteLine("2. 使用ConcurrentStack<T> (推荐)");
            Console.WriteLine("3. 使用ReaderWriterLockSlim优化读写性能");
            Console.WriteLine("4. 为每个线程创建独立的栈实例");

            // 演示ConcurrentStack的使用
            Console.WriteLine($"\nConcurrentStack<T>示例:");
            var concurrentStack = new System.Collections.Concurrent.ConcurrentStack<string>();
            
            // 线程安全的压栈
            concurrentStack.Push("项目1");
            concurrentStack.Push("项目2");
            concurrentStack.Push("项目3");
            
            // 线程安全的出栈
            if (concurrentStack.TryPop(out string project))
            {
                Console.WriteLine($"从ConcurrentStack出栈: {project}");
            }

            Console.WriteLine($"ConcurrentStack剩余元素: {concurrentStack.Count}");

            Console.WriteLine($"\n线程安全最佳实践:");
            Console.WriteLine("✓ 在多线程场景使用ConcurrentStack");
            Console.WriteLine("✓ 使用TryPop和TryPeek进行安全操作");
            Console.WriteLine("✓ 避免在foreach遍历时修改栈");
            Console.WriteLine("✓ 考虑使用生产者-消费者模式");
            Console.WriteLine("✓ 使用Monitor或lock进行手动同步");

            Console.WriteLine();
        }

        /// <summary>
        /// 括号匹配检查
        /// </summary>
        static bool CheckBrackets(string expression)
        {
            var bracketStack = new Stack<char>();
            var bracketPairs = new Dictionary<char, char>
            {
                { '(', ')' },
                { '[', ']' },
                { '{', '}' }
            };

            foreach (char c in expression)
            {
                if (bracketPairs.ContainsKey(c)) // 开括号
                {
                    bracketStack.Push(c);
                }
                else if (bracketPairs.ContainsValue(c)) // 闭括号
                {
                    if (bracketStack.Count == 0) return false;
                    char openBracket = bracketStack.Pop();
                    if (bracketPairs[openBracket] != c) return false;
                }
            }

            return bracketStack.Count == 0;
        }

        /// <summary>
        /// 创建示例图
        /// </summary>
        static Dictionary<string, List<string>> CreateSampleGraph()
        {
            return new Dictionary<string, List<string>>
            {
                { "A", new List<string> { "B", "C" } },
                { "B", new List<string> { "D", "E" } },
                { "C", new List<string> { "F" } },
                { "D", new List<string>() },
                { "E", new List<string> { "F" } },
                { "F", new List<string>() }
            };
        }

        /// <summary>
        /// 操作接口
        /// </summary>
        public interface IAction
        {
            string Operation { get; }
            string Content { get; }
        }

        /// <summary>
        /// 文本编辑操作
        /// </summary>
        public class TextEditAction : IAction
        {
            public string Operation { get; set; }
            public string Content { get; set; }

            public string OperationName => Operation;
            public string OperationContent => Content;
        }

        /// <summary>
        /// 函数调用类
        /// </summary>
        public class FunctionCall
        {
            public string Name { get; set; }
            public int Line { get; set; }
        }
    }
}
