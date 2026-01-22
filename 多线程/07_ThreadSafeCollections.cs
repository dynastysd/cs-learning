using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MultithreadingTutorial
{
    /// <summary>
    /// 线程安全集合示例类
    /// 演示各种线程安全集合的使用方法
    /// 包括ConcurrentDictionary、ConcurrentBag、ConcurrentQueue、ConcurrentStack等
    /// </summary>
    public class ThreadSafeCollectionsExample
    {
        /// <summary>
        /// 演示ConcurrentDictionary线程安全字典
        /// </summary>
        public static void DemonstrateConcurrentDictionary()
        {
            Console.WriteLine("=== ConcurrentDictionary线程安全字典 ===");
            
            var concurrentDict = new ConcurrentDictionary<string, int>();
            
            // 多个线程同时添加和更新数据
            Parallel.For(0, 10, i =>
            {
                string key = $"Item{i}";
                int value = i * 10;
                
                // 添加或更新
                concurrentDict.AddOrUpdate(key, value, (k, oldValue) => oldValue + value);
                
                Console.WriteLine($"线程 {Task.CurrentId ?? 0} 添加/更新: {key} = {value}");
            });
            
            Console.WriteLine("\nConcurrentDictionary内容:");
            foreach (var kvp in concurrentDict.OrderBy(x => x.Key))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
            
            // 线程安全的读取操作
            Console.WriteLine("\n线程安全的读取操作:");
            
            if (concurrentDict.TryGetValue("Item5", out int item5Value))
            {
                Console.WriteLine("Item5的值: " + item5Value);
            }
            
            // 使用GetOrAdd方法
            string keyToAdd = "Item10";
            int addedValue = concurrentDict.GetOrAdd(keyToAdd, 100);
            Console.WriteLine($"GetOrAdd {keyToAdd}: {addedValue}");
            
            // 使用AddOrUpdate方法
            string keyToUpdate = "Item3";
            concurrentDict.AddOrUpdate(keyToUpdate, 0, (k, oldValue) => oldValue + 50);
            Console.WriteLine($"更新后 {keyToUpdate}: {concurrentDict[keyToUpdate]}");
            
            Console.WriteLine("ConcurrentDictionary示例完成！\n");
        }

        /// <summary>
        /// 演示ConcurrentBag无序集合
        /// </summary>
        public static void DemonstrateConcurrentBag()
        {
            Console.WriteLine("=== ConcurrentBag无序集合 ===");
            
            var concurrentBag = new ConcurrentBag<int>();
            
            // 多个线程同时添加数据
            Parallel.For(0, 15, i =>
            {
                int value = i * 3;
                concurrentBag.Add(value);
                
                Console.WriteLine($"线程 {Task.CurrentId ?? 0} 添加: {value}");
            });
            
            Console.WriteLine($"\nConcurrentBag包含 {concurrentBag.Count} 个元素:");
            
            // 尝试从包中取出数据
            List<int> extractedValues = new List<int>();
            while (concurrentBag.TryTake(out int value))
            {
                extractedValues.Add(value);
                Console.WriteLine($"取出: {value}");
            }
            
            Console.WriteLine($"总共取出了 {extractedValues.Count} 个元素");
            Console.WriteLine($"原始元素数量: {concurrentBag.Count} (应该为0)");
            
            // 演示Contains方法
            var bagWithData = new ConcurrentBag<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"\n新Bag包含3: {bagWithData.Contains(3)}");
            Console.WriteLine($"新Bag包含10: {bagWithData.Contains(10)}");
            
            Console.WriteLine("ConcurrentBag示例完成！\n");
        }

        /// <summary>
        /// 演示ConcurrentQueue队列
        /// </summary>
        public static void DemonstrateConcurrentQueue()
        {
            Console.WriteLine("=== ConcurrentQueue线程安全队列 ===");
            
            var concurrentQueue = new ConcurrentQueue<string>();
            
            // 生产者线程：添加数据
            var producerTask = Task.Run(() =>
            {
                string[] messages = { "消息1", "消息2", "消息3", "消息4", "消息5" };
                
                foreach (string message in messages)
                {
                    concurrentQueue.Enqueue(message);
                    Console.WriteLine($"生产者添加: {message}");
                    Task.Delay(200).Wait();
                }
            });
            
            // 消费者线程：处理数据
            var consumerTask = Task.Run(() =>
            {
                int processedCount = 0;
                while (processedCount < 5)
                {
                    if (concurrentQueue.TryDequeue(out string message))
                    {
                        Console.WriteLine($"消费者处理: {message}");
                        processedCount++;
                        Task.Delay(300).Wait();
                    }
                    else
                    {
                        Console.WriteLine("队列为空，等待...");
                        Task.Delay(100).Wait();
                    }
                }
            });
            
            // 等待生产者和消费者完成
            Task.WaitAll(producerTask, consumerTask);
            
            Console.WriteLine($"最终队列长度: {concurrentQueue.Count}");
            
            // 使用Peek查看但不移除
            var peekQueue = new ConcurrentQueue<int>(Enumerable.Range(1, 5));
            if (peekQueue.TryPeek(out int peekValue))
            {
                Console.WriteLine($"Peek查看队首元素: {peekValue} (队列长度: {peekQueue.Count})");
            }
            
            Console.WriteLine("ConcurrentQueue示例完成！\n");
        }

        /// <summary>
        /// 演示ConcurrentStack栈
        /// </summary>
        public static void DemonstrateConcurrentStack()
        {
            Console.WriteLine("=== ConcurrentStack线程安全栈 ===");
            
            var concurrentStack = new ConcurrentStack<int>();
            
            // 多个线程同时压栈
            Parallel.For(0, 8, i =>
            {
                int value = i * 2;
                concurrentStack.Push(value);
                Console.WriteLine($"线程 {Task.CurrentId ?? 0} 压栈: {value}");
            });
            
            Console.WriteLine($"\n栈中元素数量: {concurrentStack.Count}");
            
            // 显示栈内容（从栈顶开始）
            Console.WriteLine("栈内容（从栈顶开始）:");
            while (concurrentStack.TryPop(out int value))
            {
                Console.WriteLine($"弹栈: {value}");
            }
            
            Console.WriteLine($"弹栈后栈长度: {concurrentStack.Count}");
            
            // 演示TryPeek查看栈顶元素
            var stackWithData = new ConcurrentStack<int>();
            stackWithData.PushRange(new int[] { 10, 20, 30, 40, 50 });
            
            if (stackWithData.TryPeek(out int topValue))
            {
                Console.WriteLine($"栈顶元素: {topValue} (栈长度: {stackWithData.Count})");
            }
            
            // 批量压栈和弹栈
            int[] batchPush = { 100, 200, 300 };
            stackWithData.PushRange(batchPush);
            Console.WriteLine($"批量压栈后长度: {stackWithData.Count}");
            
            int[] poppedItems = new int[3];
            int poppedCount = stackWithData.TryPopRange(poppedItems);
            Console.WriteLine($"批量弹栈数量: {poppedCount}");
            Console.WriteLine($"批量弹栈内容: [{string.Join(", ", poppedItems.Take(poppedCount))}]");
            
            Console.WriteLine("ConcurrentStack示例完成！\n");
        }

        /// <summary>
        /// 演示BlockingCollection阻塞集合
        /// </summary>
        public static void DemonstrateBlockingCollection()
        {
            Console.WriteLine("=== BlockingCollection阻塞集合 ===");
            
            // 创建有界阻塞集合
            var boundedCollection = new BlockingCollection<int>(3);
            
            // 生产者任务
            var producer = Task.Run(() =>
            {
                for (int i = 1; i <= 6; i++)
                {
                    boundedCollection.Add(i);
                    Console.WriteLine($"生产者添加: {i} (集合当前长度: {boundedCollection.Count})");
                    Task.Delay(300).Wait();
                }
                
                // 标记完成添加
                boundedCollection.CompleteAdding();
            });
            
            // 消费者任务
            var consumer = Task.Run(() =>
            {
                foreach (int item in boundedCollection.GetConsumingEnumerable())
                {
                    Console.WriteLine($"消费者处理: {item}");
                    Task.Delay(500).Wait();
                }
            });
            
            // 等待完成
            Task.WaitAll(producer, consumer);
            
            Console.WriteLine("BlockingCollection消费者-生产者模式完成！\n");
            
            // 演示多个生产者和消费者
            Console.WriteLine("多个生产者和消费者示例:");
            var multiProducerConsumer = new BlockingCollection<string>(5);
            
            // 创建多个生产者
            var producers = new Task[2];
            for (int p = 0; p < 2; p++)
            {
                int producerId = p;
                producers[p] = Task.Run(() =>
                {
                    for (int i = 1; i <= 4; i++)
                    {
                        string item = $"生产者{producerId}-项目{i}";
                        multiProducerConsumer.Add(item);
                        Console.WriteLine($"[生产者{producerId}] 添加: {item}");
                        Task.Delay(200).Wait();
                    }
                });
            }
            
            // 创建多个消费者
            var consumers = new Task[2];
            for (int c = 0; c < 2; c++)
            {
                int consumerId = c;
                consumers[c] = Task.Run(() =>
                {
                    foreach (string item in multiProducerConsumer.GetConsumingEnumerable())
                    {
                        Console.WriteLine($"[消费者{consumerId}] 处理: {item}");
                        Task.Delay(400).Wait();
                    }
                });
            }
            
            // 等待所有生产者和消费者完成
            Task.WaitAll(producers);
            multiProducerConsumer.CompleteAdding();
            Task.WaitAll(consumers);
            
            Console.WriteLine("多个生产者-消费者示例完成！\n");
        }

        /// <summary>
        /// 演示线程安全集合与普通集合的性能对比
        /// </summary>
        public static void DemonstratePerformanceComparison()
        {
            Console.WriteLine("=== 线程安全集合性能对比 ===");
            
            int itemCount = 1000;
            int threadCount = 10;
            
            // 普通Dictionary性能测试
            var normalDict = new Dictionary<string, int>();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            Parallel.For(0, itemCount, i =>
            {
                string key = $"key{i}";
                lock (normalDict)
                {
                    normalDict[key] = i;
                }
            });
            
            stopwatch.Stop();
            Console.WriteLine($"普通Dictionary + lock: {stopwatch.ElapsedMilliseconds}ms");
            
            // ConcurrentDictionary性能测试
            var concurrentDict = new ConcurrentDictionary<string, int>();
            stopwatch.Restart();
            
            Parallel.For(0, itemCount, i =>
            {
                string key = $"key{i}";
                concurrentDict[key] = i;
            });
            
            stopwatch.Stop();
            Console.WriteLine($"ConcurrentDictionary: {stopwatch.ElapsedMilliseconds}ms");
            
            // 普通List性能测试
            var normalList = new List<int>();
            stopwatch.Restart();
            
            Parallel.For(0, itemCount, i =>
            {
                lock (normalList)
                {
                    normalList.Add(i);
                }
            });
            
            stopwatch.Stop();
            Console.WriteLine($"普通List + lock: {stopwatch.ElapsedMilliseconds}ms");
            
            // ConcurrentBag性能测试
            var concurrentBag = new ConcurrentBag<int>();
            stopwatch.Restart();
            
            Parallel.For(0, itemCount, i =>
            {
                concurrentBag.Add(i);
            });
            
            stopwatch.Stop();
            Console.WriteLine($"ConcurrentBag: {stopwatch.ElapsedMilliseconds}ms");
            
            Console.WriteLine("性能对比完成！\n");
        }

        /// <summary>
        /// 演示生产者-消费者模式的实际应用
        /// </summary>
        public static void DemonstrateProducerConsumerPattern()
        {
            Console.WriteLine("=== 生产者-消费者模式实际应用 ===");
            
            // 模拟日志处理系统
            var logQueue = new BlockingCollection<LogEntry>();
            var processedLogs = new List<LogEntry>();
            
            // 日志生产者
            var logProducers = new Task[3];
            for (int i = 0; i < 3; i++)
            {
                int producerId = i;
                logProducers[i] = Task.Run(() =>
                {
                    var random = new Random(producerId);
                    
                    for (int j = 0; j < 5; j++)
                    {
                        var logEntry = new LogEntry
                        {
                            Timestamp = DateTime.Now,
                            Level = (LogLevel)random.Next(0, 4),
                            Message = $"日志消息 {producerId}-{j}",
                            Source = $"Source{producerId}"
                        };
                        
                        logQueue.Add(logEntry);
                        Console.WriteLine($"[生产者{producerId}] 生成日志: {logEntry.Message}");
                        Task.Delay(random.Next(100, 300)).Wait();
                    }
                });
            }
            
            // 日志消费者（处理器）
            var logProcessors = new Task[2];
            for (int i = 0; i < 2; i++)
            {
                int processorId = i;
                logProcessors[i] = Task.Run(() =>
                {
                    foreach (var logEntry in logQueue.GetConsumingEnumerable())
                    {
                        // 模拟日志处理（格式化、存储等）
                        var processedLog = ProcessLogEntry(logEntry);
                        
                        lock (processedLogs)
                        {
                            processedLogs.Add(processedLog);
                        }
                        
                        Console.WriteLine($"[处理器{processorId}] 处理日志: {logEntry.Message}");
                        Task.Delay(200).Wait();
                    }
                });
            }
            
            // 等待所有生产者完成
            Task.WaitAll(logProducers);
            logQueue.CompleteAdding();
            
            // 等待所有消费者完成
            Task.WaitAll(logProcessors);
            
            // 显示处理结果
            Console.WriteLine($"\n处理了 {processedLogs.Count} 条日志:");
            var logStats = processedLogs
                .GroupBy(log => log.Level)
                .Select(g => new { Level = g.Key, Count = g.Count() });
            
            foreach (var stat in logStats)
            {
                Console.WriteLine($"{stat.Level}: {stat.Count} 条");
            }
            
            Console.WriteLine("生产者-消费者模式示例完成！\n");
        }

        /// <summary>
        /// 处理日志条目
        /// </summary>
        private static LogEntry ProcessLogEntry(LogEntry logEntry)
        {
            // 模拟日志处理（添加额外信息）
            return new LogEntry
            {
                Timestamp = logEntry.Timestamp,
                Level = logEntry.Level,
                Message = logEntry.Message + " [已处理]",
                Source = logEntry.Source,
                ProcessedAt = DateTime.Now
            };
        }

        /// <summary>
        /// 运行所有线程安全集合示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行线程安全集合示例...\n");
            
            DemonstrateConcurrentDictionary();
            Task.Delay(1000).Wait();
            
            DemonstrateConcurrentBag();
            Task.Delay(1000).Wait();
            
            DemonstrateConcurrentQueue();
            Task.Delay(1000).Wait();
            
            DemonstrateConcurrentStack();
            Task.Delay(1000).Wait();
            
            DemonstrateBlockingCollection();
            Task.Delay(1000).Wait();
            
            DemonstratePerformanceComparison();
            Task.Delay(1000).Wait();
            
            DemonstrateProducerConsumerPattern();
            
            Console.WriteLine("所有线程安全集合示例执行完成！");
        }
    }

    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error
    }

    /// <summary>
    /// 日志条目类
    /// </summary>
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
