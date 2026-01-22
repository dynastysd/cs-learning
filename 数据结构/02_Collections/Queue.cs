using System;
using System.Collections.Generic;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 队列（Queue<T>）完整教程示例
    /// 先进先出(FIFO)数据结构、任务调度和消息队列应用
    /// </summary>
    public class QueueDemo
    {
        public static void RunQueueExamples()
        {
            Console.WriteLine("=== C# 队列（Queue<T>）教程 ===\n");

            // 1. 基础操作示例
            BasicQueueOperations();

            // 2. FIFO特性演示
            FIFOCharacteristics();

            // 3. 实际应用场景
            RealWorldApplications();

            // 4. 性能特点和优化
            PerformanceAndOptimization();

            // 5. 线程安全注意事项
            ThreadSafetyConsiderations();
        }

        /// <summary>
        /// 队列基础操作示例
        /// </summary>
        static void BasicQueueOperations()
        {
            Console.WriteLine("--- Queue<T>基础操作示例 ---");

            // 1.1 创建和初始化队列
            // 方式1：创建空队列
            Queue<string> tasks = new Queue<string>();
            Console.WriteLine($"初始队列元素数量: {tasks.Count}");

            // 方式2：指定初始容量
            Queue<int> numbers = new Queue<int>(100);
            Console.WriteLine($"指定初始容量的队列容量: {numbers.Count}");

            // 方式3：使用集合初始化器
            Queue<string> colors = new Queue<string>(new[] { "红色", "绿色", "蓝色" });
            Console.WriteLine($"颜色队列: [{string.Join(", ", colors)}]");

            // 1.2 入队操作 (Enqueue)
            tasks.Enqueue("任务1"); // 添加到队列末尾
            tasks.Enqueue("任务2");
            tasks.Enqueue("任务3");
            Console.WriteLine($"入队后队列: 元素数量 = {tasks.Count}");

            // 1.3 查看队首元素 (Peek)
            string firstTask = tasks.Peek(); // 查看但不移除队首元素
            Console.WriteLine($"队首任务: {firstTask}");
            Console.WriteLine($"peek后队列大小: {tasks.Count} (队列大小不变)");

            // 1.4 出队操作 (Dequeue)
            string dequeuedTask = tasks.Dequeue(); // 移除并返回队首元素
            Console.WriteLine($"出队任务: {dequeuedTask}");
            Console.WriteLine($"出队后队列大小: {tasks.Count}");

            // 1.5 安全出队操作 (TryDequeue)
            if (tasks.TryDequeue(out string nextTask))
            {
                Console.WriteLine($"安全出队: {nextTask}");
            }
            else
            {
                Console.WriteLine("队列为空，无法出队");
            }

            // 1.6 安全查看操作 (TryPeek)
            if (tasks.TryPeek(out string peekTask))
            {
                Console.WriteLine($"安全查看: {peekTask}");
            }
            else
            {
                Console.WriteLine("队列为空，无法查看");
            }

            // 1.7 清空队列
            tasks.Clear(); // 清空所有元素
            Console.WriteLine($"清空后队列大小: {tasks.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// FIFO特性演示
        /// </summary>
        static void FIFOCharacteristics()
        {
            Console.WriteLine("--- Queue<T> FIFO特性演示 ---");

            // 2.1 先进先出特性演示
            Console.WriteLine("FIFO (先进先出) 特性演示:");
            Queue<int> orderDemo = new Queue<int>();
            
            // 依次入队 1, 2, 3, 4, 5
            for (int i = 1; i <= 5; i++)
            {
                orderDemo.Enqueue(i);
                Console.WriteLine($"入队 {i}，队列状态: [{string.Join(", ", orderDemo)}]");
            }

            Console.WriteLine($"\n依次出队:");
            while (orderDemo.Count > 0)
            {
                int item = orderDemo.Dequeue();
                Console.WriteLine($"出队 {item}，剩余队列: [{string.Join(", ", orderDemo)}]");
            }

            // 2.2 队列状态检查
            Console.WriteLine($"\n队列状态检查:");
            Queue<string> statusDemo = new Queue<string>();
            Console.WriteLine($"空队列 - 是否为空: {statusDemo.Count == 0}");
            
            statusDemo.Enqueue("A");
            Console.WriteLine($"入队A后 - 是否为空: {statusDemo.Count == 0}");
            Console.WriteLine($"队首元素: {statusDemo.Peek()}");

            // 2.3 队列遍历（只读）
            Console.WriteLine($"\n队列遍历（保持队列结构）:");
            Queue<string> queueForIteration = new Queue<string>();
            queueForIteration.Enqueue("任务1");
            queueForIteration.Enqueue("任务2");
            queueForIteration.Enqueue("任务3");

            Console.WriteLine("遍历队列（复制遍历）:");
            foreach (string task in queueForIteration)
            {
                Console.WriteLine($"  任务: {task}");
            }
            Console.WriteLine($"遍历后队列大小: {queueForIteration.Count} (队列结构未改变)");

            // 2.4 队列操作演示
            Console.WriteLine($"\n队列操作演示:");
            Queue<string> operationDemo = new Queue<string>();
            
            // 批量入队
            string[] itemsToEnqueue = { "数据1", "数据2", "数据3" };
            foreach (string item in itemsToEnqueue)
            {
                operationDemo.Enqueue(item);
            }
            Console.WriteLine($"批量入队后: [{string.Join(", ", operationDemo)}]");

            // 转换为数组（保持队列顺序）
            string[] arrayFromQueue = operationDemo.ToArray();
            Console.WriteLine($"转换为数组: [{string.Join(", ", arrayFromQueue)}]");

            // 转换为列表
            var listFromQueue = operationDemo.ToList();
            Console.WriteLine($"转换为List: [{string.Join(", ", listFromQueue)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 实际应用场景示例
        /// </summary>
        static void RealWorldApplications()
        {
            Console.WriteLine("--- Queue<T>实际应用场景 ---");

            // 3.1 任务调度系统
            Console.WriteLine("任务调度系统示例:");
            Queue<TaskItem> taskQueue = new Queue<TaskItem>();
            
            // 模拟任务提交
            taskQueue.Enqueue(new TaskItem { Id = 1, Name = "数据备份", Priority = "高" });
            taskQueue.Enqueue(new TaskItem { Id = 2, Name = "日志清理", Priority = "中" });
            taskQueue.Enqueue(new TaskItem { Id = 3, Name = "报表生成", Priority = "低" });

            Console.WriteLine("待处理任务队列:");
            foreach (var task in taskQueue)
            {
                Console.WriteLine($"  ID:{task.Id} {task.Name} (优先级:{task.Priority})");
            }

            // 模拟任务执行
            Console.WriteLine($"\n任务执行过程:");
            while (taskQueue.Count > 0)
            {
                var currentTask = taskQueue.Dequeue();
                Console.WriteLine($"执行任务: ID:{currentTask.Id} {currentTask.Name}");
                System.Threading.Thread.Sleep(100); // 模拟执行时间
            }
            Console.WriteLine("所有任务执行完成");

            // 3.2 消息队列模拟
            Console.WriteLine($"\n消息队列系统:");
            Queue<Message> messageQueue = new Queue<Message>();
            
            // 生产者添加消息
            messageQueue.Enqueue(new Message { From = "用户A", Content = "Hello", Timestamp = DateTime.Now });
            messageQueue.Enqueue(new Message { From = "用户B", Content = "Hi there", Timestamp = DateTime.Now });
            messageQueue.Enqueue(new Message { From = "用户C", Content = "How are you?", Timestamp = DateTime.Now });

            // 消费者处理消息
            Console.WriteLine("消息处理:");
            while (messageQueue.Count > 0)
            {
                var message = messageQueue.Dequeue();
                Console.WriteLine($"  {message.Timestamp:HH:mm:ss} {message.From}: {message.Content}");
            }

            // 3.3 打印机任务队列
            Console.WriteLine($"\n打印机任务队列:");
            Queue<PrintJob> printQueue = new Queue<PrintJob>();
            
            printQueue.Enqueue(new PrintJob { DocumentName = "报告.pdf", Pages = 10 });
            printQueue.Enqueue(new PrintJob { DocumentName = "合同.doc", Pages = 5 });
            printQueue.Enqueue(new PrintJob { DocumentName = "照片.jpg", Pages = 3 });

            int totalPages = 0;
            while (printQueue.Count > 0)
            {
                var job = printQueue.Dequeue();
                Console.WriteLine($"打印中: {job.DocumentName} ({job.Pages}页)");
                totalPages += job.Pages;
            }
            Console.WriteLine($"总打印页数: {totalPages}");

            // 3.4 Web请求处理队列
            Console.WriteLine($"\nWeb请求处理队列:");
            Queue<WebRequest> requestQueue = new Queue<WebRequest>();
            
            // 模拟请求到达
            requestQueue.Enqueue(new WebRequest { Url = "/api/users", Method = "GET" });
            requestQueue.Enqueue(new WebRequest { Url = "/api/products", Method = "GET" });
            requestQueue.Enqueue(new WebRequest { Url = "/api/orders", Method = "POST" });

            Console.WriteLine("处理请求:");
            while (requestQueue.Count > 0)
            {
                var request = requestQueue.Dequeue();
                Console.WriteLine($"处理 {request.Method} {request.Url}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和优化示例
        /// </summary>
        static void PerformanceAndOptimization()
        {
            Console.WriteLine("--- Queue<T>性能特点和优化 ---");

            // 4.1 性能特点
            Console.WriteLine("Queue<T>性能特点:");
            Console.WriteLine("✅ 优势:");
            Console.WriteLine("  - O(1) 时间的入队和出队操作");
            Console.WriteLine("  - 内存使用效率高");
            Console.WriteLine("  - 简单的实现，易于理解和使用");
            Console.WriteLine("  - 支持批量操作");

            Console.WriteLine("\n❌ 劣势:");
            Console.WriteLine("  - 不支持随机访问");
            Console.WriteLine("  - 不支持反向遍历");
            Console.WriteLine("  - 中间插入/删除操作效率低");
            Console.WriteLine("  - 需要管理头部和尾部指针");

            // 4.2 性能测试
            Console.WriteLine($"\n性能测试:");

            const int SIZE = 10000;
            Queue<int> perfQueue = new Queue<int>(SIZE);
            Random random = new Random();

            // 测试入队性能
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < SIZE; i++)
            {
                perfQueue.Enqueue(i);
            }
            stopwatch.Stop();
            Console.WriteLine($"入队{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试出队性能
            stopwatch.Restart();
            int dequeuedCount = 0;
            while (perfQueue.Count > 0)
            {
                perfQueue.Dequeue();
                dequeuedCount++;
            }
            stopwatch.Stop();
            Console.WriteLine($"出队{dequeuedCount}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 4.3 循环队列vs普通队列
            Console.WriteLine($"\n循环队列vs普通队列:");
            Console.WriteLine("普通队列:");
            var normalQueue = new Queue<int>();
            for (int i = 0; i < 5; i++)
            {
                normalQueue.Enqueue(i);
                Console.WriteLine($"入队{i}: 头部={normalQueue.Peek()}, 长度={normalQueue.Count}");
            }

            Console.WriteLine($"\n出队操作:");
            while (normalQueue.Count > 0)
            {
                int item = normalQueue.Dequeue();
                Console.WriteLine($"出队{item}: 长度={normalQueue.Count}");
            }

            // 4.4 优化建议
            Console.WriteLine($"\n优化建议:");
            Console.WriteLine("1. 预估队列大小，指定初始容量以减少内存重新分配");
            Console.WriteLine("2. 对于高并发场景，使用ConcurrentQueue<T>");
            Console.WriteLine("3. 避免频繁的Peek操作，如果不需要查看元素");
            Console.WriteLine("4. 定期清空队列以释放内存，特别是处理大量数据后");
            Console.WriteLine("5. 考虑使用循环缓冲区进行固定大小的队列");

            Console.WriteLine();
        }

        /// <summary>
        /// 线程安全注意事项
        /// </summary>
        static void ThreadSafetyConsiderations()
        {
            Console.WriteLine("--- Queue<T>线程安全注意事项 ---");

            Console.WriteLine("Queue<T>不是线程安全的!");
            Console.WriteLine("在多线程环境中使用Queue的风险:");
            Console.WriteLine("✗ 多个线程同时入队/出队可能导致数据损坏");
            Console.WriteLine("✗ 遍历时修改可能导致异常");
            Console.WriteLine("✗ 头部和尾部指针可能被破坏");

            Console.WriteLine($"\n多线程环境解决方案:");
            Console.WriteLine("1. 使用lock关键字进行同步");
            Console.WriteLine("2. 使用ConcurrentQueue<T> (推荐)");
            Console.WriteLine("3. 使用ReaderWriterLockSlim优化读写性能");
            Console.WriteLine("4. 为每个线程创建独立的队列实例");

            // 演示ConcurrentQueue的使用
            Console.WriteLine($"\nConcurrentQueue<T>示例:");
            var concurrentQueue = new System.Collections.Concurrent.ConcurrentQueue<string>();
            
            // 线程安全的入队
            concurrentQueue.Enqueue("消息1");
            concurrentQueue.Enqueue("消息2");
            concurrentQueue.Enqueue("消息3");
            
            // 线程安全的出队
            if (concurrentQueue.TryDequeue(out string message))
            {
                Console.WriteLine($"从ConcurrentQueue出队: {message}");
            }

            Console.WriteLine($"ConcurrentQueue剩余元素: {concurrentQueue.Count}");

            Console.WriteLine($"\n线程安全最佳实践:");
            Console.WriteLine("✓ 在多线程场景使用ConcurrentQueue");
            Console.WriteLine("✓ 使用TryDequeue和TryPeek进行安全操作");
            Console.WriteLine("✓ 避免在foreach遍历时修改队列");
            Console.WriteLine("✓ 考虑使用生产者-消费者模式");
            Console.WriteLine("✓ 使用Monitor或lock进行手动同步");

            Console.WriteLine();
        }

        /// <summary>
        /// 任务项类
        /// </summary>
        public class TaskItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Priority { get; set; }
        }

        /// <summary>
        /// 消息类
        /// </summary>
        public class Message
        {
            public string From { get; set; }
            public string Content { get; set; }
            public DateTime Timestamp { get; set; }
        }

        /// <summary>
        /// 打印任务类
        /// </summary>
        public class PrintJob
        {
            public string DocumentName { get; set; }
            public int Pages { get; set; }
        }

        /// <summary>
        /// Web请求类
        /// </summary>
        public class WebRequest
        {
            public string Url { get; set; }
            public string Method { get; set; }
        }
    }
}
