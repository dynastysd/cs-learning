using System;
using System.Threading;

namespace MultithreadingTutorial
{
    /// <summary>
    /// 线程同步机制示例类
    /// 演示各种线程同步方法，包括lock、Monitor、Semaphore、Mutex等
    /// 线程同步用于协调多个线程的执行，防止竞态条件和数据不一致
    /// </summary>
    public class ThreadSynchronizationExample
    {
        // 共享资源 - 用于演示竞态条件
        private static int sharedCounter = 0;
        private static object lockObject = new object(); // 用于lock语句
        private static readonly object readonlyLockObject = new object(); // 只读锁对象
        
        // 信号量示例
        private static Semaphore semaphore;
        private static SemaphoreSlim semaphoreSlim;
        
        /// <summary>
        /// 演示竞态条件（不使用同步）
        /// </summary>
        private static void RaceConditionWithoutSync()
        {
            sharedCounter = 0;
            Console.WriteLine("=== 竞态条件示例（无同步） ===");
            
            Thread[] threads = new Thread[5];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        // 模拟计数器递增操作（读-修改-写）
                        int temp = sharedCounter;
                        temp++;
                        sharedCounter = temp;
                        
                        if (j % 100 == 0) // 偶尔输出状态
                        {
                            Console.WriteLine($"线程 {threadId} 当前计数: {sharedCounter}");
                        }
                    }
                });
                threads[i].Start();
            }
            
            // 等待所有线程完成
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine($"最终计数器值（期望5000）: {sharedCounter}");
            Console.WriteLine("由于竞态条件，计数可能不正确！\n");
        }

        /// <summary>
        /// 使用lock语句同步
        /// </summary>
        private static void SynchronizedWithLock()
        {
            sharedCounter = 0;
            Console.WriteLine("=== 使用lock语句同步 ===");
            
            Thread[] threads = new Thread[5];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        // 使用lock语句确保原子操作
                        lock (lockObject)
                        {
                            sharedCounter++;
                            
                            if (j % 100 == 0 && j > 0)
                            {
                                Console.WriteLine($"线程 {threadId} 执行了 {j} 次操作");
                            }
                        }
                    }
                });
                threads[i].Start();
            }
            
            // 等待所有线程完成
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine($"最终计数器值（期望5000）: {sharedCounter}");
            Console.WriteLine("使用lock语句后，计数正确！\n");
        }

        /// <summary>
        /// 使用Monitor类同步
        /// </summary>
        private static void SynchronizedWithMonitor()
        {
            sharedCounter = 0;
            Console.WriteLine("=== 使用Monitor类同步 ===");
            
            Thread[] threads = new Thread[3];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 500; j++)
                    {
                        bool lockAcquired = false;
                        try
                        {
                            // 尝试获取锁，超时时间为100ms
                            Monitor.TryEnter(lockObject, TimeSpan.FromMilliseconds(100), ref lockAcquired);
                            
                            if (lockAcquired)
                            {
                                sharedCounter++;
                                
                                if (j % 50 == 0 && j > 0)
                                {
                                    Console.WriteLine($"线程 {threadId} 执行了 {j} 次操作");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"线程 {threadId} 等待锁超时");
                            }
                        }
                        finally
                        {
                            // 确保释放锁
                            if (lockAcquired)
                            {
                                Monitor.Exit(lockObject);
                            }
                        }
                    }
                });
                threads[i].Start();
            }
            
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine($"最终计数器值（期望1500）: {sharedCounter}");
            Console.WriteLine("使用Monitor类后，计数正确！\n");
        }

        /// <summary>
        /// 使用Interlocked类进行原子操作
        /// </summary>
        private static void SynchronizedWithInterlocked()
        {
            sharedCounter = 0;
            Console.WriteLine("=== 使用Interlocked类同步 ===");
            
            Thread[] threads = new Thread[5];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        // 使用Interlocked.Increment进行原子递增
                        Interlocked.Increment(ref sharedCounter);
                        
                        if (j % 100 == 0 && j > 0)
                        {
                            Console.WriteLine($"线程 {threadId} 执行了 {j} 次原子操作");
                        }
                    }
                });
                threads[i].Start();
            }
            
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            Console.WriteLine($"最终计数器值（期望5000）: {sharedCounter}");
            Console.WriteLine("使用Interlocked后，计数完全正确！\n");
        }

        /// <summary>
        /// 使用信号量（Semaphore）同步
        /// </summary>
        public static void DemonstrateSemaphore()
        {
            Console.WriteLine("=== 使用信号量（Semaphore）同步 ===");
            
            // 创建允许2个线程同时访问的信号量
            semaphore = new Semaphore(2, 2, "GlobalSemaphoreExample");
            
            Thread[] threads = new Thread[4];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(() =>
                {
                    Console.WriteLine($"线程 {threadId} 尝试获取信号量");
                    
                    // 等待信号量
                    semaphore.WaitOne();
                    
                    try
                    {
                        Console.WriteLine($"线程 {threadId} 获取到信号量，开始执行临界区代码");
                        
                        // 模拟临界区工作
                        Thread.Sleep(2000);
                        
                        Console.WriteLine($"线程 {threadId} 完成工作，释放信号量");
                    }
                    finally
                    {
                        // 释放信号量
                        semaphore.Release();
                    }
                });
                threads[i].Start();
            }
            
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            semaphore.Dispose();
            Console.WriteLine("Semaphore示例完成！\n");
        }

        /// <summary>
        /// 使用SemaphoreSlim异步信号量
        /// </summary>
        public static void DemonstrateSemaphoreSlim()
        {
            Console.WriteLine("=== 使用SemaphoreSlim异步信号量 ===");
            
            semaphoreSlim = new SemaphoreSlim(2, 2);
            
            Thread[] threads = new Thread[4];
            
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i;
                threads[i] = new Thread(async () =>
                {
                    Console.WriteLine($"线程 {threadId} 尝试获取SemaphoreSlim");
                    
                    await semaphoreSlim.WaitAsync();
                    
                    try
                    {
                        Console.WriteLine($"线程 {threadId} 获取到SemaphoreSlim，开始执行");
                        
                        // 模拟异步工作
                        await Task.Delay(1500);
                        
                        Console.WriteLine($"线程 {threadId} 完成工作");
                    }
                    finally
                    {
                        semaphoreSlim.Release();
                    }
                });
                threads[i].Start();
            }
            
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            semaphoreSlim.Dispose();
            Console.WriteLine("SemaphoreSlim示例完成！\n");
        }

        /// <summary>
        /// 使用Mutex互斥体同步
        /// </summary>
        public static void DemonstrateMutex()
        {
            Console.WriteLine("=== 使用Mutex互斥体同步 ===");
            
            // 创建命名互斥体，跨进程同步
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "GlobalMutexExample", out createdNew))
            {
                Thread[] threads = new Thread[3];
                
                for (int i = 0; i < threads.Length; i++)
                {
                    int threadId = i;
                    threads[i] = new Thread(() =>
                    {
                        Console.WriteLine($"线程 {threadId} 尝试获取互斥体");
                        
                        // 等待互斥体
                        mutex.WaitOne();
                        
                        try
                        {
                            Console.WriteLine($"线程 {threadId} 获取到互斥体，开始执行");
                            
                            // 模拟临界区工作
                            Thread.Sleep(1000);
                            
                            Console.WriteLine($"线程 {threadId} 完成工作");
                        }
                        finally
                        {
                            mutex.ReleaseMutex();
                            Console.WriteLine($"线程 {threadId} 释放互斥体");
                        }
                    });
                    threads[i].Start();
                }
                
                foreach (Thread thread in threads)
                {
                    thread.Join();
                }
            }
            
            Console.WriteLine("Mutex示例完成！\n");
        }

        /// <summary>
        /// 使用AutoResetEvent自动重置事件
        /// </summary>
        public static void DemonstrateAutoResetEvent()
        {
            Console.WriteLine("=== 使用AutoResetEvent自动重置事件 ===");
            
            AutoResetEvent autoEvent = new AutoResetEvent(false);
            
            Thread workerThread = new Thread(() =>
            {
                Console.WriteLine("工作线程等待信号...");
                
                // 等待事件信号
                autoEvent.WaitOne();
                
                Console.WriteLine("工作线程收到信号，开始执行");
                
                // 模拟工作
                Thread.Sleep(1000);
                
                Console.WriteLine("工作线程完成");
                
                // 发送完成信号
                autoEvent.Set();
            });
            
            workerThread.Start();
            
            Console.WriteLine("主线程发送第一个信号");
            autoEvent.Set(); // 发送信号，唤醒等待的线程
            
            Thread.Sleep(500);
            
            Console.WriteLine("主线程发送第二个信号");
            autoEvent.Set(); // 发送信号
            
            workerThread.Join();
            autoEvent.Dispose();
            Console.WriteLine("AutoResetEvent示例完成！\n");
        }

        /// <summary>
        /// 使用ManualResetEventSlim手动重置事件
        /// </summary>
        public static void DemonstrateManualResetEventSlim()
        {
            Console.WriteLine("=== 使用ManualResetEventSlim手动重置事件 ===");
            
            ManualResetEventSlim manualEvent = new ManualResetEventSlim(false);
            
            // 启动多个等待线程
            Thread[] waitingThreads = new Thread[3];
            
            for (int i = 0; i < waitingThreads.Length; i++)
            {
                int threadId = i;
                waitingThreads[i] = new Thread(() =>
                {
                    Console.WriteLine($"等待线程 {threadId} 等待信号");
                    
                    manualEvent.Wait(); // 等待信号
                    
                    Console.WriteLine($"等待线程 {threadId} 收到信号，开始执行");
                    Thread.Sleep(500);
                    Console.WriteLine($"等待线程 {threadId} 执行完成");
                });
                waitingThreads[i].Start();
            }
            
            Thread.Sleep(500); // 给等待线程时间进入等待状态
            
            Console.WriteLine("主线程设置事件（唤醒所有等待线程）");
            manualEvent.Set(); // 设置事件，唤醒所有等待的线程
            
            foreach (Thread thread in waitingThreads)
            {
                thread.Join();
            }
            
            Console.WriteLine("主线程重置事件");
            manualEvent.Reset(); // 重置事件
            
            Console.WriteLine("ManualResetEventSlim示例完成！\n");
        }

        /// <summary>
        /// 使用CountdownEvent倒计时事件
        /// </summary>
        public static void DemonstrateCountdownEvent()
        {
            Console.WriteLine("=== 使用CountdownEvent倒计时事件 ===");
            
            int threadCount = 4;
            CountdownEvent countdown = new CountdownEvent(threadCount);
            
            // 启动多个工作线程
            for (int i = 0; i < threadCount; i++)
            {
                int workerId = i;
                Thread workerThread = new Thread(() =>
                {
                    Console.WriteLine($"工作线程 {workerId} 开始执行");
                    
                    // 模拟工作
                    Thread.Sleep(1000 + workerId * 200);
                    
                    Console.WriteLine($"工作线程 {workerId} 完成，信号计数递减");
                    
                    // 递减计数
                    countdown.Signal();
                });
                workerThread.Start();
            }
            
            Console.WriteLine("主线程等待所有工作线程完成...");
            
            // 等待所有工作线程完成
            countdown.Wait();
            
            Console.WriteLine("所有工作线程完成！");
            countdown.Dispose();
            Console.WriteLine("CountdownEvent示例完成！\n");
        }

        /// <summary>
        /// 使用Barrier屏障同步
        /// </summary>
        public static void DemonstrateBarrier()
        {
            Console.WriteLine("=== 使用Barrier屏障同步 ===");
            
            int participantCount = 3;
            Barrier barrier = new Barrier(participantCount, b =>
            {
                Console.WriteLine($"阶段 {b.CurrentPhaseNumber} 完成，所有参与者到达屏障");
            });
            
            Thread[] threads = new Thread[participantCount];
            
            for (int i = 0; i < participantCount; i++)
            {
                int participantId = i;
                threads[i] = new Thread(() =>
                {
                    for (int phase = 0; phase < 3; phase++)
                    {
                        Console.WriteLine($"参与者 {participantId} 开始阶段 {phase}");
                        
                        // 模拟阶段工作
                        Thread.Sleep(500 + participantId * 200);
                        
                        Console.WriteLine($"参与者 {participantId} 到达阶段 {phase} 的屏障");
                        
                        // 等待所有参与者到达屏障
                        barrier.SignalAndWait();
                    }
                    
                    Console.WriteLine($"参与者 {participantId} 完成所有阶段");
                });
                threads[i].Start();
            }
            
            foreach (Thread thread in threads)
            {
                thread.Join();
            }
            
            barrier.Dispose();
            Console.WriteLine("Barrier示例完成！\n");
        }

        /// <summary>
        /// 运行所有线程同步示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行线程同步示例...\n");
            
            // 首先演示竞态条件
            RaceConditionWithoutSync();
            Thread.Sleep(1000);
            
            // 演示各种同步机制
            SynchronizedWithLock();
            Thread.Sleep(500);
            
            SynchronizedWithMonitor();
            Thread.Sleep(500);
            
            SynchronizedWithInterlocked();
            Thread.Sleep(1000);
            
            DemonstrateSemaphore();
            Thread.Sleep(500);
            
            DemonstrateSemaphoreSlim();
            Thread.Sleep(500);
            
            DemonstrateMutex();
            Thread.Sleep(500);
            
            DemonstrateAutoResetEvent();
            Thread.Sleep(500);
            
            DemonstrateManualResetEventSlim();
            Thread.Sleep(500);
            
            DemonstrateCountdownEvent();
            Thread.Sleep(500);
            
            DemonstrateBarrier();
            
            Console.WriteLine("所有线程同步示例执行完成！");
        }
    }
}
