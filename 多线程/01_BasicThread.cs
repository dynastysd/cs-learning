using System;
using System.Threading;

namespace MultithreadingTutorial
{
    /// <summary>
    /// 基础Thread示例类
    /// 演示如何使用System.Threading.Thread类创建和管理线程
    /// </summary>
    public class BasicThreadExample
    {
        /// <summary>
        /// 简单的工作线程方法
        /// </summary>
        private static void WorkerThreadMethod()
        {
            // 获取当前线程的ID和名称
            int threadId = Thread.CurrentThread.ManagedThreadId;
            string threadName = Thread.CurrentThread.Name ?? "未命名线程";
            
            Console.WriteLine($"工作线程开始执行 - 线程ID: {threadId}, 线程名称: {threadName}");
            
            // 模拟一些工作（循环计算）
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"工作线程 {threadName} 正在执行任务 {i}/5");
                Thread.Sleep(500); // 暂停500毫秒，模拟工作耗时
            }
            
            Console.WriteLine($"工作线程 {threadName} 执行完成！");
        }

        /// <summary>
        /// 带参数的工作线程方法
        /// </summary>
        private static void ParameterizedWorkerThread(object data)
        {
            string threadName = Thread.CurrentThread.Name ?? "未命名线程";
            string message = data?.ToString() ?? "无数据";
            
            Console.WriteLine($"参数化工作线程 {threadName} 开始执行，接收数据: {message}");
            
            // 执行一些计算密集型工作
            long sum = 0;
            for (int i = 1; i <= 1000000; i++)
            {
                sum += i;
            }
            
            Console.WriteLine($"参数化工作线程 {threadName} 完成，计算结果: {sum}");
        }

        /// <summary>
        /// 前台线程示例
        /// 前台线程会阻止应用程序退出，直到所有前台线程完成
        /// </summary>
        public static void DemonstrateForegroundThread()
        {
            Console.WriteLine("=== 前台线程示例 ===");
            
            // 创建前台线程（默认）
            Thread foregroundThread = new Thread(WorkerThreadMethod)
            {
                Name = "前台线程",
                IsBackground = false // 显式设置为前台线程
            };
            
            foregroundThread.Start();
            
            Console.WriteLine("主线程继续执行...");
            Console.WriteLine("前台线程启动后，主线程短暂等待...");
            Thread.Sleep(1000); // 主线程等待1秒
            
            Console.WriteLine("主线程执行完成，但应用程序会等待前台线程完成");
            Console.WriteLine("前台线程完成前，应用程序不会退出");
        }

        /// <summary>
        /// 后台线程示例
        /// 后台线程不会阻止应用程序退出
        /// </summary>
        public static void DemonstrateBackgroundThread()
        {
            Console.WriteLine("\n=== 后台线程示例 ===");
            
            // 创建后台线程
            Thread backgroundThread = new Thread(WorkerThreadMethod)
            {
                Name = "后台线程",
                IsBackground = true // 设置为后台线程
            };
            
            backgroundThread.Start();
            
            Console.WriteLine("主线程继续执行...");
            Console.WriteLine("后台线程启动后，主线程短暂等待...");
            Thread.Sleep(1000);
            
            Console.WriteLine("主线程执行完成，应用程序会立即退出，不会等待后台线程");
        }

        /// <summary>
        /// 线程参数传递示例
        /// </summary>
        public static void DemonstrateParameterizedThread()
        {
            Console.WriteLine("\n=== 参数化线程示例 ===");
            
            // 使用ParameterizedThreadStart委托
            Thread parameterThread = new Thread(ParameterizedWorkerThread)
            {
                Name = "参数化线程"
            };
            
            // 启动线程并传递参数
            parameterThread.Start("Hello from parameterized thread!");
            
            // 等待线程完成
            parameterThread.Join();
            Console.WriteLine("参数化线程执行完成！");
        }

        /// <summary>
        /// 多个线程并发执行示例
        /// </summary>
        public static void DemonstrateMultipleThreads()
        {
            Console.WriteLine("\n=== 多线程并发执行示例 ===");
            
            // 创建多个线程
            Thread[] threads = new Thread[3];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadNumber = i + 1;
                threads[i] = new Thread(() =>
                {
                    string threadName = Thread.CurrentThread.Name;
                    Console.WriteLine($"线程 {threadName} 开始执行");
                    
                    // 每个线程执行不同的工作量
                    int iterations = threadNumber * 2;
                    for (int j = 1; j <= iterations; j++)
                    {
                        Console.WriteLine($"线程 {threadName} 执行任务 {j}/{iterations}");
                        Thread.Sleep(300);
                    }
                    
                    Console.WriteLine($"线程 {threadName} 执行完成");
                })
                {
                    Name = $"线程-{threadNumber}"
                };
            }
            
            // 启动所有线程
            foreach (Thread thread in threads)
            {
                thread.Start();
            }
            
            // 等待所有线程完成
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine("所有线程执行完成！");
        }

        /// <summary>
        /// 线程优先级示例
        /// </summary>
        public static void DemonstrateThreadPriority()
        {
            Console.WriteLine("\n=== 线程优先级示例 ===");
            
            // 创建高优先级和低优先级线程
            Thread highPriorityThread = new Thread(() =>
            {
                string threadName = Thread.CurrentThread.Name;
                Console.WriteLine($"{threadName} 开始执行");
                
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"{threadName} 执行任务 {i}/3");
                    Thread.Sleep(200);
                }
                
                Console.WriteLine($"{threadName} 完成");
            })
            {
                Name = "高优先级线程",
                Priority = ThreadPriority.Highest
            };
            
            Thread lowPriorityThread = new Thread(() =>
            {
                string threadName = Thread.CurrentThread.Name;
                Console.WriteLine($"{threadName} 开始执行");
                
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"{threadName} 执行任务 {i}/3");
                    Thread.Sleep(200);
                }
                
                Console.WriteLine($"{threadName} 完成");
            })
            {
                Name = "低优先级线程",
                Priority = ThreadPriority.Lowest
            };
            
            // 启动线程
            highPriorityThread.Start();
            lowPriorityThread.Start();
            
            // 等待完成
            highPriorityThread.Join();
            lowPriorityThread.Join();
            
            Console.WriteLine("所有优先级线程执行完成！");
        }

        /// <summary>
        /// 运行所有基础Thread示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行基础Thread示例...\n");
            
            DemonstrateForegroundThread();
            Thread.Sleep(2000); // 给用户时间观察结果
            
            DemonstrateBackgroundThread();
            Thread.Sleep(2000);
            
            DemonstrateParameterizedThread();
            Thread.Sleep(1000);
            
            DemonstrateMultipleThreads();
            Thread.Sleep(1000);
            
            DemonstrateThreadPriority();
            
            Console.WriteLine("\n所有基础Thread示例执行完成！");
        }
    }
}
