using System;
using System.Threading;

namespace MultithreadingTutorial
{
    /// <summary>
    /// ThreadPool使用示例类
    /// 演示如何使用ThreadPool.QueueUserWorkItem管理线程池中的工作线程
    /// ThreadPool提供了一个线程池，可以重用现有线程以减少创建和销毁线程的开销
    /// </summary>
    public class ThreadPoolExample
    {
        /// <summary>
        /// 简单的工作线程方法，用于ThreadPool
        /// </summary>
        private static void SimpleWorkerMethod(object state)
        {
            string threadName = Thread.CurrentThread.Name ?? "ThreadPool线程";
            int threadId = Thread.CurrentThread.ManagedThreadId;
            string message = state?.ToString() ?? "无状态信息";
            
            Console.WriteLine($"[ThreadPool] {threadName} (ID: {threadId}) 开始执行，状态: {message}");
            
            // 模拟一些工作
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"[ThreadPool] {threadName} 执行任务 {i}/3");
                Thread.Sleep(800); // 模拟工作耗时
            }
            
            Console.WriteLine($"[ThreadPool] {threadName} 执行完成！");
        }

        /// <summary>
        /// 计算密集型工作线程方法
        /// </summary>
        private static void CPUIntensiveWorker(object state)
        {
            string threadName = Thread.CurrentThread.Name ?? "ThreadPool线程";
            int startNumber = (int)(state ?? 1);
            
            Console.WriteLine($"[CPU密集型] {threadName} 开始计算，起点: {startNumber}");
            
            // 执行CPU密集型计算
            long sum = 0;
            for (int i = startNumber; i < startNumber + 1000000; i++)
            {
                sum += i;
                if (i % 100000 == 0) // 每10万次检查一次
                {
                    Thread.Sleep(10); // 短暂休息，避免过度占用CPU
                }
            }
            
            Console.WriteLine($"[CPU密集型] {threadName} 计算完成，结果: {sum}");
        }

        /// <summary>
        /// I/O密集型工作线程方法
        /// </summary>
        private static void IOIntensiveWorker(object state)
        {
            string threadName = Thread.CurrentThread.Name ?? "ThreadPool线程";
            int taskId = (int)(state ?? 0);
            
            Console.WriteLine($"[I/O密集型] {threadName} 开始任务 {taskId}");
            
            // 模拟I/O操作（文件读写、网络请求等）
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"[I/O密集型] {threadName} 任务 {taskId} 正在执行步骤 {i}/5");
                Thread.Sleep(1000); // 模拟I/O延迟
            }
            
            Console.WriteLine($"[I/O密集型] {threadName} 任务 {taskId} 完成");
        }

        /// <summary>
        /// 基础ThreadPool使用示例
        /// </summary>
        public static void DemonstrateBasicThreadPool()
        {
            Console.WriteLine("=== 基础ThreadPool使用示例 ===");
            
            // 设置线程池最大工作线程数
            ThreadPool.SetMaxThreads(4, 4);
            
            // 将工作项排队到线程池
            for (int i = 1; i <= 4; i++)
            {
                int taskId = i;
                ThreadPool.QueueUserWorkItem(state => 
                {
                    SimpleWorkerMethod($"任务 {taskId}");
                });
            }
            
            Console.WriteLine("主线程已将4个工作项排入线程池");
            Console.WriteLine("主线程继续执行其他工作...");
            
            // 主线程执行一些工作
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"主线程执行工作 {i}/3");
                Thread.Sleep(500);
            }
            
            // 等待所有线程池工作完成
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Console.WriteLine("所有ThreadPool工作项已提交完成");
            });
            
            // 给线程池足够时间完成工作
            Thread.Sleep(5000);
            
            Console.WriteLine("ThreadPool基础示例执行完成！");
        }

        /// <summary>
        /// ThreadPool工作线程管理示例
        /// </summary>
        public static void DemonstrateThreadPoolManagement()
        {
            Console.WriteLine("\n=== ThreadPool管理示例 ===");
            
            // 获取当前线程池状态
            ThreadPool.GetAvailableThreads(out int workerThreads, out int completionPortThreads);
            ThreadPool.GetMaxThreads(out int maxWorkerThreads, out int maxCompletionPortThreads);
            
            Console.WriteLine($"线程池状态 - 可用工作线程: {workerThreads}/{maxWorkerThreads}, " +
                            $"可用完成端口线程: {completionPortThreads}/{maxCompletionPortThreads}");
            
            // 提交多个CPU密集型任务
            Console.WriteLine("\n提交CPU密集型任务...");
            for (int i = 0; i < 3; i++)
            {
                int startNum = i * 1000000 + 1;
                ThreadPool.QueueUserWorkItem(CPUIntensiveWorker, startNum);
            }
            
            // 等待一段时间让CPU密集型任务开始
            Thread.Sleep(2000);
            
            // 检查线程池状态变化
            ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
            Console.WriteLine($"提交CPU任务后 - 可用工作线程: {workerThreads}/{maxWorkerThreads}");
            
            // 提交I/O密集型任务
            Console.WriteLine("\n提交I/O密集型任务...");
            for (int i = 1; i <= 3; i++)
            {
                ThreadPool.QueueUserWorkItem(IOIntensiveWorker, i);
            }
            
            // 等待所有任务完成
            Thread.Sleep(8000);
            
            // 最终线程池状态
            ThreadPool.GetAvailableThreads(out workerThreads, out completionPortThreads);
            Console.WriteLine($"\n任务完成后 - 可用工作线程: {workerThreads}/{maxWorkerThreads}");
            Console.WriteLine("ThreadPool管理示例执行完成！");
        }

        /// <summary>
        /// ThreadPool性能监控示例
        /// </summary>
        public static void DemonstrateThreadPoolMonitoring()
        {
            Console.WriteLine("\n=== ThreadPool性能监控示例 ===");
            
            // 监控线程池状态
            void MonitorThreadPool(string label)
            {
                ThreadPool.GetAvailableThreads(out int availableWorker, out int availableIO);
                ThreadPool.GetMaxThreads(out int maxWorker, out int maxIO);
                
                int usedWorker = maxWorker - availableWorker;
                int usedIO = maxIO - availableIO;
                
                Console.WriteLine($"[{label}] 工作线程: {usedWorker}/{maxWorker}, " +
                                $"I/O线程: {usedIO}/{maxIO}");
            }
            
            Console.WriteLine("开始监控线程池状态...");
            MonitorThreadPool("初始状态");
            
            // 提交一批任务
            int taskCount = 10;
            CountdownEvent countdown = new CountdownEvent(taskCount);
            
            for (int i = 0; i < taskCount; i++)
            {
                int taskId = i;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        string threadName = Thread.CurrentThread.Name ?? "PoolThread";
                        Console.WriteLine($"任务 {taskId} 在线程 {threadName} 上开始");
                        
                        // 模拟随机工作负载
                        Thread.Sleep(new Random().Next(500, 2000));
                        
                        Console.WriteLine($"任务 {taskId} 在线程 {threadName} 上完成");
                    }
                    finally
                    {
                        countdown.Signal(); // 通知任务完成
                    }
                });
            }
            
            // 监控提交过程中的线程池状态
            Thread.Sleep(500);
            MonitorThreadPool("提交后");
            
            // 等待所有任务完成
            Console.WriteLine("等待所有任务完成...");
            countdown.Wait();
            
            MonitorThreadPool("完成后");
            countdown.Dispose();
            
            Console.WriteLine("ThreadPool性能监控示例执行完成！");
        }

        /// <summary>
        /// ThreadPool与Thread对比示例
        /// </summary>
        public static void DemonstrateThreadPoolVsThread()
        {
            Console.WriteLine("\n=== ThreadPool vs Thread 对比示例 ===");
            
            // 使用Thread创建线程
            Console.WriteLine("使用Thread创建4个线程:");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            Thread[] threads = new Thread[4];
            for (int i = 0; i < threads.Length; i++)
            {
                int taskId = i + 1;
                threads[i] = new Thread(() =>
                {
                    SimpleWorkerMethod($"Thread任务 {taskId}");
                })
                {
                    Name = $"Thread-{taskId}"
                };
                threads[i].Start();
            }
            
            foreach (var thread in threads)
            {
                thread.Join();
            }
            
            stopwatch.Stop();
            Console.WriteLine($"Thread方式总耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            // 使用ThreadPool
            Console.WriteLine("\n使用ThreadPool处理4个任务:");
            stopwatch.Restart();
            
            for (int i = 1; i <= 4; i++)
            {
                int taskId = i;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    SimpleWorkerMethod($"Pool任务 {taskId}");
                });
            }
            
            // 等待ThreadPool任务完成
            Thread.Sleep(4000);
            
            stopwatch.Stop();
            Console.WriteLine($"ThreadPool方式总耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            Console.WriteLine("ThreadPool vs Thread对比示例执行完成！");
        }

        /// <summary>
        /// 运行所有ThreadPool示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行ThreadPool示例...\n");
            
            DemonstrateBasicThreadPool();
            Thread.Sleep(2000);
            
            DemonstrateThreadPoolManagement();
            Thread.Sleep(2000);
            
            DemonstrateThreadPoolMonitoring();
            Thread.Sleep(2000);
            
            DemonstrateThreadPoolVsThread();
            
            Console.WriteLine("\n所有ThreadPool示例执行完成！");
        }
    }
}
