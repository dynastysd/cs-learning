using System;
using System.Threading;

namespace MultithreadingTutorial
{
    /// <summary>
    /// 取消令牌示例类
    /// 演示如何使用CancellationToken控制多线程操作的取消
    /// 取消令牌提供了一种优雅的方式来停止正在执行的任务
    /// </summary>
    public class CancellationTokenExample
    {
        /// <summary>
        /// 基础取消令牌使用示例
        /// </summary>
        public static void DemonstrateBasicCancellation()
        {
            Console.WriteLine("=== 基础取消令牌使用示例 ===");
            
            // 创建取消令牌源
            var cts = new CancellationTokenSource();
            
            // 启动一个可取消的任务
            var task = Task.Run(() =>
            {
                try
                {
                    CancellableWork(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("任务被取消");
                }
            }, cts.Token);
            
            // 2秒后请求取消
            Thread.Sleep(2000);
            Console.WriteLine("请求取消任务");
            cts.Cancel();
            
            // 等待任务完成或取消
            try
            {
                task.Wait();
            }
            catch (AggregateException ae)
            {
                foreach (var ex in ae.InnerExceptions)
                {
                    if (ex is OperationCanceledException)
                    {
                        Console.WriteLine("捕获到取消异常");
                    }
                }
            }
            
            Console.WriteLine("基础取消令牌示例完成！\n");
        }

        /// <summary>
        /// 可取消的工作方法
        /// </summary>
        private static void CancellableWork(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                // 检查是否已请求取消
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"执行步骤 {i}/10");
                Thread.Sleep(500);
            }
            
            Console.WriteLine("工作完成");
        }

        /// <summary>
        /// 演示取消令牌的延迟取消
        /// </summary>
        public static void DemonstrateTimedCancellation()
        {
            Console.WriteLine("=== 延迟取消示例 ===");
            
            // 创建3秒后自动取消的令牌源
            var cts = new CancellationTokenSource(3000);
            
            var task = Task.Run(() =>
            {
                try
                {
                    TimedWork(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("任务因超时被取消");
                }
            }, cts.Token);
            
            task.Wait();
            
            Console.WriteLine("延迟取消示例完成！\n");
        }

        /// <summary>
        /// 带超时的工作方法
        /// </summary>
        private static void TimedWork(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"工作进度: {i}/10");
                Thread.Sleep(1000);
            }
        }

        /// <summary>
        /// 演示多个任务的取消
        /// </summary>
        public static void DemonstrateMultipleTaskCancellation()
        {
            Console.WriteLine("=== 多个任务取消示例 ===");
            
            var cts = new CancellationTokenSource();
            
            // 启动多个可取消的任务
            var task1 = Task.Run(() => LongRunningTask("任务1", cts.Token), cts.Token);
            var task2 = Task.Run(() => LongRunningTask("任务2", cts.Token), cts.Token);
            var task3 = Task.Run(() => LongRunningTask("任务3", cts.Token), cts.Token);
            
            Console.WriteLine("启动了3个长时间运行的任务");
            
            // 3秒后取消所有任务
            Thread.Sleep(3000);
            Console.WriteLine("请求取消所有任务");
            cts.Cancel();
            
            try
            {
                Task.WaitAll(task1, task2, task3);
            }
            catch (AggregateException ae)
            {
                Console.WriteLine($"捕获到 {ae.InnerExceptions.Count} 个取消异常");
            }
            
            Console.WriteLine("多个任务取消示例完成！\n");
        }

        /// <summary>
        /// 长时间运行的任务
        /// </summary>
        private static void LongRunningTask(string taskName, CancellationToken token)
        {
            Console.WriteLine($"{taskName} 开始执行");
            
            for (int i = 1; i <= 10; i++)
            {
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"{taskName} 执行进度: {i}/10");
                Thread.Sleep(1000);
            }
            
            Console.WriteLine($"{taskName} 完成");
        }

        /// <summary>
        /// 演示注册取消回调
        /// </summary>
        public static void DemonstrateCancellationCallbacks()
        {
            Console.WriteLine("=== 取消回调示例 ===");
            
            var cts = new CancellationTokenSource();
            
            // 注册取消时的回调
            cts.Token.Register(() =>
            {
                Console.WriteLine("任务被取消，清理资源...");
            });
            
            var task = Task.Run(() =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"执行步骤 {i}");
                    Thread.Sleep(1000);
                }
            });
            
            // 3秒后取消
            Thread.Sleep(3000);
            cts.Cancel();
            
            task.Wait();
            
            Console.WriteLine("取消回调示例完成！\n");
        }

        /// <summary>
        /// 演示取消令牌的传播
        /// </summary>
        public static void DemonstrateCancellationPropagation()
        {
            Console.WriteLine("=== 取消令牌传播示例 ===");
            
            var parentCts = new CancellationTokenSource();
            var childCts = CancellationTokenSource.CreateLinkedTokenSource(parentCts.Token);
            
            var parentTask = Task.Run(() =>
            {
                try
                {
                    Console.WriteLine("父任务开始");
                    ChildTask(childCts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("父任务被取消");
                }
            }, parentCts.Token);
            
            // 2秒后取消父任务
            Thread.Sleep(2000);
            Console.WriteLine("取消父任务");
            parentCts.Cancel();
            
            parentTask.Wait();
            
            Console.WriteLine("取消令牌传播示例完成！\n");
        }

        /// <summary>
        /// 子任务
        /// </summary>
        private static void ChildTask(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"子任务执行: {i}/10");
                Thread.Sleep(500);
            }
        }

        /// <summary>
        /// 演示取消令牌的轮询检查
        /// </summary>
        public static void DemonstrateCancellationPolling()
        {
            Console.WriteLine("=== 取消令牌轮询检查示例 ===");
            
            var cts = new CancellationTokenSource();
            
            var task = Task.Run(() =>
            {
                int counter = 0;
                
                // 轮询检查取消状态
                while (!cts.Token.IsCancellationRequested && counter < 100)
                {
                    counter++;
                    
                    // 模拟工作
                    if (counter % 10 == 0)
                    {
                        Console.WriteLine($"完成 {counter} 次操作");
                    }
                    
                    Thread.Sleep(100);
                }
                
                if (cts.Token.IsCancellationRequested)
                {
                    Console.WriteLine($"在第 {counter} 次操作后被取消");
                }
                else
                {
                    Console.WriteLine("任务正常完成");
                }
            }, cts.Token);
            
            // 1.5秒后取消
            Thread.Sleep(1500);
            cts.Cancel();
            
            task.Wait();
            
            Console.WriteLine("取消令牌轮询检查示例完成！\n");
        }

        /// <summary>
        /// 演示等待句柄的取消
        /// </summary>
        public static void DemonstrateWaitHandleCancellation()
        {
            Console.WriteLine("=== 等待句柄取消示例 ===");
            
            var cts = new CancellationTokenSource();
            
            var task = Task.Run(() =>
            {
                try
                {
                    // 等待2秒或直到取消
                    bool completed = cts.Token.WaitHandle.WaitOne(2000);
                    
                    if (completed)
                    {
                        Console.WriteLine("等待完成");
                    }
                    else
                    {
                        Console.WriteLine("等待超时");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"等待异常: {ex.Message}");
                }
            }, cts.Token);
            
            // 1秒后取消
            Thread.Sleep(1000);
            cts.Cancel();
            
            task.Wait();
            
            Console.WriteLine("等待句柄取消示例完成！\n");
        }

        /// <summary>
        /// 演示取消令牌与async/await的结合使用
        /// </summary>
        public static void DemonstrateAsyncCancellation()
        {
            Console.WriteLine("=== 异步取消示例 ===");
            
            var cts = new CancellationTokenSource();
            
            var asyncTask = AsyncCancellableOperation(cts.Token);
            
            // 启动一个任务来取消异步操作
            Task.Run(() =>
            {
                Thread.Sleep(2000);
                Console.WriteLine("请求取消异步操作");
                cts.Cancel();
            });
            
            try
            {
                asyncTask.Wait();
            }
            catch (AggregateException ae)
            {
                foreach (var ex in ae.InnerExceptions)
                {
                    if (ex is OperationCanceledException)
                    {
                        Console.WriteLine("异步操作被取消");
                    }
                }
            }
            
            Console.WriteLine("异步取消示例完成！\n");
        }

        /// <summary>
        /// 异步可取消操作
        /// </summary>
        private static async Task AsyncCancellableOperation(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                // 检查取消状态
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"异步步骤 {i}/10");
                await Task.Delay(500, token);
            }
            
            Console.WriteLine("异步操作完成");
        }

        /// <summary>
        /// 演示部分取消（只取消某些操作）
        /// </summary>
        public static void DemonstratePartialCancellation()
        {
            Console.WriteLine("=== 部分取消示例 ===");
            
            var cts = new CancellationTokenSource();
            
            var task = Task.Run(() =>
            {
                try
                {
                    // 第一个操作：不可取消
                    Console.WriteLine("执行不可取消的操作...");
                    Thread.Sleep(1000);
                    Console.WriteLine("不可取消的操作完成");
                    
                    // 第二个操作：可取消
                    Console.WriteLine("执行可取消的操作...");
                    CancellableWork(cts.Token);
                    
                    // 第三个操作：可取消
                    Console.WriteLine("执行另一个可取消的操作...");
                    CancellableWork(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("部分操作被取消");
                }
            }, cts.Token);
            
            // 1.5秒后取消
            Thread.Sleep(1500);
            Console.WriteLine("请求取消后续操作");
            cts.Cancel();
            
            task.Wait();
            
            Console.WriteLine("部分取消示例完成！\n");
        }

        /// <summary>
        /// 演示取消令牌的异常处理
        /// </summary>
        public static void DemonstrateCancellationExceptionHandling()
        {
            Console.WriteLine("=== 取消异常处理示例 ===");
            
            var cts = new CancellationTokenSource();
            
            var task = Task.Run(() =>
            {
                try
                {
                    // 方法1：使用ThrowIfCancellationRequested
                    for (int i = 1; i <= 5; i++)
                    {
                        cts.Token.ThrowIfCancellationRequested();
                        Console.WriteLine($"步骤 {i}");
                        Thread.Sleep(500);
                    }
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("使用ThrowIfCancellationRequested被取消");
                }
                
                try
                {
                    // 方法2：手动检查IsCancellationRequested
                    for (int i = 6; i <= 10; i++)
                    {
                        if (cts.Token.IsCancellationRequested)
                        {
                            Console.WriteLine($"在步骤 {i} 手动检查取消");
                            return;
                        }
                        
                        Console.WriteLine($"步骤 {i}");
                        Thread.Sleep(500);
                    }
                }
                finally
                {
                    Console.WriteLine("清理资源");
                }
            }, cts.Token);
            
            // 3秒后取消
            Thread.Sleep(3000);
            cts.Cancel();
            
            task.Wait();
            
            Console.WriteLine("取消异常处理示例完成！\n");
        }

        /// <summary>
        /// 运行所有取消令牌示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行取消令牌示例...\n");
            
            DemonstrateBasicCancellation();
            Thread.Sleep(1000);
            
            DemonstrateTimedCancellation();
            Thread.Sleep(1000);
            
            DemonstrateMultipleTaskCancellation();
            Thread.Sleep(1000);
            
            DemonstrateCancellationCallbacks();
            Thread.Sleep(1000);
            
            DemonstrateCancellationPropagation();
            Thread.Sleep(1000);
            
            DemonstrateCancellationPolling();
            Thread.Sleep(1000);
            
            DemonstrateWaitHandleCancellation();
            Thread.Sleep(1000);
            
            DemonstrateAsyncCancellation();
            Thread.Sleep(1000);
            
            DemonstratePartialCancellation();
            Thread.Sleep(1000);
            
            DemonstrateCancellationExceptionHandling();
            
            Console.WriteLine("所有取消令牌示例执行完成！");
        }
    }
}
