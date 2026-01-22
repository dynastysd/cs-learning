using System;
using System.Threading.Tasks;

namespace MultithreadingTutorial
{
    /// <summary>
    /// Task Parallel Library (TPL) 示例类
    /// 演示如何使用Task类进行多线程编程
    /// TPL是.NET 4.0引入的更高级别的多线程编程模型
    /// </summary>
    public class TaskExample
    {
        /// <summary>
        /// 简单的工作任务
        /// </summary>
        private static async Task SimpleTaskMethod()
        {
            string threadName = Task.CurrentId.HasValue ? $"Task-{Task.CurrentId}" : "未知任务";
            Console.WriteLine($"[{threadName}] 开始执行工作");
            
            // 模拟异步操作
            await Task.Delay(1000);
            
            Console.WriteLine($"[{threadName}] 第一阶段完成");
            await Task.Delay(1000);
            
            Console.WriteLine($"[{threadName}] 所有工作完成");
        }

        /// <summary>
        /// 带参数的任务方法
        /// </summary>
        private static async Task ParameterizedTaskMethod(int taskId, string description)
        {
            Console.WriteLine($"任务 {taskId} 开始: {description}");
            
            // 模拟一些工作
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"任务 {taskId} 执行步骤 {i}/3");
                await Task.Delay(500);
            }
            
            Console.WriteLine($"任务 {taskId} 完成: {description}");
        }

        /// <summary>
        /// 返回值的工作任务
        /// </summary>
        private static async Task<int> CalculationTask(int start, int end)
        {
            string taskName = Task.CurrentId.HasValue ? $"Task-{Task.CurrentId}" : "计算任务";
            Console.WriteLine($"[{taskName}] 开始计算 {start} 到 {end} 的总和");
            
            long sum = 0;
            for (int i = start; i <= end; i++)
            {
                sum += i;
                if (i % 100000 == 0)
                {
                    await Task.Yield(); // 让出控制权，提高响应性
                }
            }
            
            Console.WriteLine($"[{taskName}] 计算完成，结果: {sum}");
            return (int)sum;
        }

        /// <summary>
        /// 基础Task创建和执行示例
        /// </summary>
        public static void DemonstrateBasicTaskCreation()
        {
            Console.WriteLine("=== 基础Task创建和执行示例 ===");
            
            // 方式1: 使用Task.Run创建并启动任务
            Console.WriteLine("1. 使用Task.Run创建任务:");
            Task task1 = Task.Run(async () =>
            {
                await SimpleTaskMethod();
            });
            
            // 方式2: 使用Task.Factory创建任务
            Console.WriteLine("2. 使用Task.Factory创建任务:");
            Task task2 = Task.Factory.StartNew(async () =>
            {
                await SimpleTaskMethod();
            }).Unwrap(); // 需要Unwrap来处理返回的Task<Task>
            
            // 方式3: 使用new Task创建任务（需要手动启动）
            Console.WriteLine("3. 使用new Task创建任务:");
            Task task3 = new Task(async () =>
            {
                await SimpleTaskMethod();
            });
            task3.Start();
            
            // 方式4: 直接使用async方法
            Console.WriteLine("4. 直接调用async方法:");
            Task task4 = SimpleTaskMethod();
            
            // 等待所有任务完成
            Task.WaitAll(task1, task2, task3, task4);
            
            Console.WriteLine("基础Task创建示例执行完成！");
        }

        /// <summary>
        /// Task任务组合示例
        /// </summary>
        public static void DemonstrateTaskComposition()
        {
            Console.WriteLine("\n=== Task任务组合示例 ===");
            
            // 顺序执行任务
            Console.WriteLine("1. 顺序执行任务:");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            Task.Run(async () =>
            {
                await ParameterizedTaskMethod(1, "第一个任务");
                await ParameterizedTaskMethod(2, "第二个任务");
                await ParameterizedTaskMethod(3, "第三个任务");
            }).Wait();
            
            stopwatch.Stop();
            Console.WriteLine($"顺序执行总耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            // 并行执行任务
            Console.WriteLine("\n2. 并行执行任务:");
            stopwatch.Restart();
            
            Task task1 = ParameterizedTaskMethod(1, "并行任务A");
            Task task2 = ParameterizedTaskMethod(2, "并行任务B");
            Task task3 = ParameterizedTaskMethod(3, "并行任务C");
            
            Task.WaitAll(task1, task2, task3);
            
            stopwatch.Stop();
            Console.WriteLine($"并行执行总耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            // 使用ContinueWith创建任务链
            Console.WriteLine("\n3. 使用ContinueWith创建任务链:");
            
            Task<string> initialTask = Task.Run(() =>
            {
                ThreadingHelper.SimulateWork("初始任务", 1000);
                return "初始结果";
            });
            
            Task<string> continuationTask = initialTask.ContinueWith(antecedent =>
            {
                string result = antecedent.Result + " -> 后续处理";
                ThreadingHelper.SimulateWork("后续任务", 800);
                return result;
            });
            
            Task finalTask = continuationTask.ContinueWith(final =>
            {
                Console.WriteLine($"最终结果: {final.Result}");
            });
            
            finalTask.Wait();
            
            Console.WriteLine("Task任务组合示例执行完成！");
        }

        /// <summary>
        /// Task异常处理示例
        /// </summary>
        public static void DemonstrateTaskExceptionHandling()
        {
            Console.WriteLine("\n=== Task异常处理示例 ===");
            
            // 任务内部异常
            Task taskWithException = Task.Run(async () =>
            {
                Console.WriteLine("开始可能抛出异常的任务");
                await Task.Delay(500);
                throw new InvalidOperationException("这是一个演示异常");
            });
            
            try
            {
                taskWithException.Wait();
            }
            catch (AggregateException ae)
            {
                Console.WriteLine("捕获到AggregateException:");
                foreach (Exception ex in ae.InnerExceptions)
                {
                    Console.WriteLine($"  - {ex.GetType().Name}: {ex.Message}");
                }
            }
            
            // 使用try-catch处理async/await异常
            Task asyncTaskWithException = Task.Run(async () =>
            {
                try
                {
                    await ThrowExceptionAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"异步任务中捕获异常: {ex.Message}");
                    throw; // 重新抛出
                }
            });
            
            try
            {
                asyncTaskWithException.Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"主线程捕获异常: {ex.InnerException?.Message}");
            }
            
            // 使用Task的Exception属性
            Task task = Task.Run(() =>
            {
                throw new Exception("任务异常");
            });
            
            Thread.Sleep(100); // 给任务时间执行并存储异常
            
            if (task.IsFaulted && task.Exception != null)
            {
                Console.WriteLine($"任务异常详情: {task.Exception.InnerException?.Message}");
            }
            
            Console.WriteLine("Task异常处理示例执行完成！");
        }

        /// <summary>
        /// 抛出异常的异步方法
        /// </summary>
        private static async Task ThrowExceptionAsync()
        {
            await Task.Delay(100);
            throw new ArgumentException("异步方法中的异常");
        }

        /// <summary>
        /// Task状态管理示例
        /// </summary>
        public static void DemonstrateTaskStateManagement()
        {
            Console.WriteLine("\n=== Task状态管理示例 ===");
            
            // 创建但未启动的任务
            Task createdTask = new Task(() =>
            {
                ThreadingHelper.SimulateWork("创建但未启动的任务", 500);
            });
            
            Console.WriteLine($"创建任务状态: {createdTask.Status}");
            
            // 启动任务
            createdTask.Start();
            Console.WriteLine($"启动任务状态: {createdTask.Status}");
            
            // 等待任务完成
            createdTask.Wait();
            Console.WriteLine($"完成任务状态: {createdTask.Status}");
            
            // 演示任务的各种状态
            Task completedTask = Task.Run(() =>
            {
                ThreadingHelper.SimulateWork("短暂任务", 200);
            });
            
            Thread.Sleep(100); // 检查任务状态
            
            Console.WriteLine($"短暂任务当前状态: {completedTask.Status}");
            Console.WriteLine($"任务是否完成: {completedTask.IsCompleted}");
            Console.WriteLine($"任务是否成功: {completedTask.IsCompletedSuccessfully}");
            Console.WriteLine($"任务是否取消: {completedTask.IsCanceled}");
            Console.WriteLine($"任务是否异常: {completedTask.IsFaulted}");
            
            completedTask.Wait(); // 确保任务完成
            
            Console.WriteLine("Task状态管理示例执行完成！");
        }

        /// <summary>
        /// Task返回值和结果获取示例
        /// </summary>
        public static void DemonstrateTaskReturnValues()
        {
            Console.WriteLine("\n=== Task返回值示例 ===");
            
            // 单个返回值任务
            Task<int> calculationTask = Task.Run(async () =>
            {
                await Task.Delay(500);
                return await CalculationTask(1, 100);
            });
            
            int result = calculationTask.Result; // 阻塞等待结果
            Console.WriteLine($"计算结果: {result}");
            
            // 多个返回值任务
            Task<int> task1 = CalculationTask(1, 50);
            Task<int> task2 = CalculationTask(51, 100);
            Task<int> task3 = CalculationTask(101, 150);
            
            int[] results = Task.WhenAll(task1, task2, task3).Result;
            Console.WriteLine($"多个任务结果: [{string.Join(", ", results)}]");
            
            // 使用async/await获取结果
            Task.Run(async () =>
            {
                int asyncResult = await CalculationTask(1, 200);
                Console.WriteLine($"异步获取结果: {asyncResult}");
            }).Wait();
            
            Console.WriteLine("Task返回值示例执行完成！");
        }

        /// <summary>
        /// 并行任务执行示例
        /// </summary>
        public static async Task DemonstrateParallelTasks()
        {
            Console.WriteLine("\n=== 并行任务执行示例 ===");
            
            // 创建多个并行任务
            var tasks = new Task[5];
            for (int i = 0; i < tasks.Length; i++)
            {
                int taskId = i + 1;
                tasks[i] = Task.Run(async () =>
                {
                    Console.WriteLine($"并行任务 {taskId} 开始");
                    await Task.Delay(taskId * 200); // 不同任务不同延迟
                    Console.WriteLine($"并行任务 {taskId} 完成");
                });
            }
            
            // 等待所有任务完成
            Task.WaitAll(tasks);
            Console.WriteLine("所有并行任务完成");
            
            // 使用Task.WhenAny等待第一个完成的任务
            Task<string> slowTask = Task.Run(async () =>
            {
                await Task.Delay(2000);
                return "慢任务";
            });
            
            Task<string> fastTask = Task.Run(async () =>
            {
                await Task.Delay(500);
                return "快任务";
            });
            
            Task<string> firstCompleted = await Task.WhenAny(slowTask, fastTask);
            Console.WriteLine($"第一个完成的任务: {firstCompleted.Result}");
            
            // 等待其他任务完成
            await Task.WhenAll(slowTask, fastTask);
            Console.WriteLine("所有任务完成");
            
            Console.WriteLine("并行任务执行示例执行完成！");
        }

        /// <summary>
        /// 运行所有Task示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行Task示例...\n");
            
            DemonstrateBasicTaskCreation();
            ThreadingHelper.SafeDelay(2000);
            
            DemonstrateTaskComposition();
            ThreadingHelper.SafeDelay(2000);
            
            DemonstrateTaskExceptionHandling();
            ThreadingHelper.SafeDelay(2000);
            
            DemonstrateTaskStateManagement();
            ThreadingHelper.SafeDelay(1000);
            
            DemonstrateTaskReturnValues();
            ThreadingHelper.SafeDelay(2000);
            
            // 注意：DemonstrateParallelTasks现在是异步的
            DemonstrateParallelTasks().Wait();
            
            Console.WriteLine("\n所有Task示例执行完成！");
        }
    }
    
    /// <summary>
    /// 线程辅助方法类
    /// </summary>
    public static class ThreadingHelper
    {
        /// <summary>
        /// 模拟工作执行
        /// </summary>
        public static void SimulateWork(string description, int milliseconds)
        {
            Console.WriteLine($"[{description}] 开始工作...");
            System.Threading.Thread.Sleep(milliseconds);
            Console.WriteLine($"[{description}] 工作完成");
        }
        
        /// <summary>
        /// 安全延迟方法
        /// </summary>
        public static void SafeDelay(int milliseconds)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }
    }
}
