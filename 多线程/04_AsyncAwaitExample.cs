using System;
using System.Threading.Tasks;

namespace MultithreadingTutorial
{
    /// <summary>
    /// async/await异步编程示例类
    /// 演示C#异步编程的核心概念和使用方法
    /// async/await让异步编程变得更加直观和易于理解
    /// </summary>
    public class AsyncAwaitExample
    {
        /// <summary>
        /// 简单的异步方法
        /// </summary>
        private static async Task SimpleAsyncMethod()
        {
            Console.WriteLine("异步方法开始执行");
            
            // 模拟异步操作（I/O密集型）
            await Task.Delay(1000);
            Console.WriteLine("第一个异步操作完成");
            
            await Task.Delay(800);
            Console.WriteLine("第二个异步操作完成");
            
            Console.WriteLine("异步方法执行完成");
        }

        /// <summary>
        /// 带返回值的异步方法
        /// </summary>
        private static async Task<int> CalculateAsync(int number)
        {
            Console.WriteLine($"开始计算 {number} 的平方");
            
            // 模拟计算密集型异步操作
            await Task.Run(() =>
            {
                System.Threading.Thread.Sleep(500);
            });
            
            int result = number * number;
            Console.WriteLine($"计算完成: {number}² = {result}");
            
            return result;
        }

        /// <summary>
        /// 异步方法组合示例
        /// </summary>
        private static async Task<string> ProcessDataAsync(string data)
        {
            Console.WriteLine($"开始处理数据: {data}");
            
            // 模拟多个异步步骤
            await Task.Delay(300);
            string step1 = data.ToUpper();
            Console.WriteLine($"步骤1完成: {step1}");
            
            await Task.Delay(400);
            string step2 = step1.Replace(" ", "_");
            Console.WriteLine($"步骤2完成: {step2}");
            
            await Task.Delay(200);
            string step3 = step2 + "_PROCESSED";
            Console.WriteLine($"步骤3完成: {step3}");
            
            return step3;
        }

        /// <summary>
        /// 并行执行多个异步操作
        /// </summary>
        private static async Task<string[]> ProcessMultipleDataAsync(string[] dataArray)
        {
            Console.WriteLine("开始并行处理多个数据项");
            
            // 创建异步任务数组
            var tasks = new Task<string>[dataArray.Length];
            for (int i = 0; i < dataArray.Length; i++)
            {
                int index = i;
                tasks[i] = ProcessDataAsync(dataArray[index]);
            }
            
            // 等待所有异步操作完成
            string[] results = await Task.WhenAll(tasks);
            
            Console.WriteLine("所有并行处理完成");
            return results;
        }

        /// <summary>
        /// 基础async/await使用示例
        /// </summary>
        public static void DemonstrateBasicAsyncAwait()
        {
            Console.WriteLine("=== 基础async/await使用示例 ===");
            
            // 调用异步方法
            Console.WriteLine("1. 调用简单异步方法:");
            Task simpleTask = SimpleAsyncMethod();
            Console.WriteLine("异步方法已启动，主线程继续执行...");
            
            // 主线程可以执行其他工作
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"主线程执行工作 {i}/3");
                System.Threading.Thread.Sleep(300);
            }
            
            // 等待异步方法完成
            simpleTask.Wait();
            Console.WriteLine("异步方法执行完成！\n");
            
            // 调用带返回值的异步方法
            Console.WriteLine("2. 调用带返回值的异步方法:");
            Task<int> calculationTask = CalculateAsync(15);
            Console.WriteLine("计算任务已启动...");
            
            int result = calculationTask.Result; // 阻塞等待结果
            Console.WriteLine($"获取到计算结果: {result}");
            
            Console.WriteLine("基础async/await示例执行完成！");
        }

        /// <summary>
        /// 异步方法组合示例
        /// </summary>
        public static void DemonstrateAsyncComposition()
        {
            Console.WriteLine("\n=== 异步方法组合示例 ===");
            
            // 顺序执行异步操作
            Console.WriteLine("1. 顺序执行异步操作:");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            Task.Run(async () =>
            {
                string result1 = await ProcessDataAsync("hello world");
                string result2 = await ProcessDataAsync(result1);
                string finalResult = await ProcessDataAsync(result2);
                Console.WriteLine($"最终结果: {finalResult}");
            }).Wait();
            
            stopwatch.Stop();
            Console.WriteLine($"顺序执行耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            // 并行执行异步操作
            Console.WriteLine("\n2. 并行执行异步操作:");
            stopwatch.Restart();
            
            string[] inputData = { "apple", "banana", "cherry", "date" };
            Task<string[]> parallelTask = ProcessMultipleDataAsync(inputData);
            
            string[] results = parallelTask.Result;
            Console.WriteLine($"并行处理结果: [{string.Join(", ", results)}]");
            
            stopwatch.Stop();
            Console.WriteLine($"并行执行耗时: {stopwatch.ElapsedMilliseconds}ms");
            
            Console.WriteLine("异步方法组合示例执行完成！");
        }

        /// <summary>
        /// 异步异常处理示例
        /// </summary>
        public static void DemonstrateAsyncExceptionHandling()
        {
            Console.WriteLine("\n=== 异步异常处理示例 ===");
            
            // 方法内异常处理
            Console.WriteLine("1. 方法内异常处理:");
            Task taskWithException = Task.Run(async () =>
            {
                try
                {
                    await RiskyAsyncOperation();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"捕获异常: {ex.Message}");
                }
            });
            taskWithException.Wait();
            
            // 方法外异常处理
            Console.WriteLine("\n2. 方法外异常处理:");
            Task task = AsyncOperationThatThrows();
            
            try
            {
                task.Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"外部捕获异常: {ex.InnerException?.Message}");
            }
            
            // 使用async/await进行异常处理
            Console.WriteLine("\n3. 使用async/await异常处理:");
            Task.Run(async () =>
            {
                try
                {
                    await AnotherRiskyOperation();
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"ArgumentException: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"InvalidOperationException: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"通用异常: {ex.Message}");
                }
            }).Wait();
            
            Console.WriteLine("异步异常处理示例执行完成！");
        }

        /// <summary>
        /// 有风险的异步操作
        /// </summary>
        private static async Task RiskyAsyncOperation()
        {
            await Task.Delay(200);
            throw new InvalidOperationException("这是一个异步操作中的异常");
        }

        /// <summary>
        /// 抛出异常的异步操作
        /// </summary>
        private static async Task AsyncOperationThatThrows()
        {
            await Task.Delay(100);
            throw new ArgumentException("参数错误异常");
        }

        /// <summary>
        /// 另一个有风险的异步操作
        /// </summary>
        private static async Task AnotherRiskyOperation()
        {
            await Task.Delay(150);
            int randomValue = new Random().Next(0, 3);
            
            if (randomValue == 0)
            {
                throw new ArgumentException("随机参数异常");
            }
            else if (randomValue == 1)
            {
                throw new InvalidOperationException("随机操作异常");
            }
            else
            {
                Console.WriteLine("操作成功完成");
            }
        }

        /// <summary>
        /// 异步取消示例
        /// </summary>
        public static void DemonstrateAsyncCancellation()
        {
            Console.WriteLine("\n=== 异步取消示例 ===");
            
            // 创建取消令牌源
            var cts = new System.Threading.CancellationTokenSource();
            
            // 启动一个长时间运行的异步操作
            Task longRunningTask = LongRunningAsyncOperation(cts.Token);
            
            // 2秒后取消操作
            System.Threading.Tasks.Task.Run(() =>
            {
                System.Threading.Thread.Sleep(2000);
                Console.WriteLine("请求取消长时间运行的异步操作");
                cts.Cancel();
            });
            
            try
            {
                longRunningTask.Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"异步操作被取消或出错: {ex.Message}");
            }
            
            // 手动取消示例
            Console.WriteLine("\n手动取消示例:");
            var manualCts = new System.Threading.CancellationTokenSource();
            
            Task manualTask = CancellableAsyncOperation(manualCts.Token);
            
            // 1秒后手动取消
            System.Threading.Tasks.Task.Run(() =>
            {
                System.Threading.Thread.Sleep(1000);
                manualCts.Cancel();
            });
            
            try
            {
                manualTask.Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"手动取消操作: {ex.Message}");
            }
            
            Console.WriteLine("异步取消示例执行完成！");
        }

        /// <summary>
        /// 长时间运行的异步操作
        /// </summary>
        private static async Task LongRunningAsyncOperation(System.Threading.CancellationToken token)
        {
            Console.WriteLine("长时间运行的异步操作开始");
            
            for (int i = 1; i <= 10; i++)
            {
                // 检查是否已取消
                token.ThrowIfCancellationRequested();
                
                Console.WriteLine($"执行步骤 {i}/10");
                await Task.Delay(500, token);
            }
            
            Console.WriteLine("长时间运行的异步操作完成");
        }

        /// <summary>
        /// 可取消的异步操作
        /// </summary>
        private static async Task CancellableAsyncOperation(System.Threading.CancellationToken token)
        {
            Console.WriteLine("可取消的异步操作开始");
            
            try
            {
                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"执行 {i}/5");
                    await Task.Delay(300, token);
                }
                
                Console.WriteLine("可取消的异步操作正常完成");
            }
            catch (System.Threading.Tasks.TaskCanceledException)
            {
                Console.WriteLine("异步操作被取消");
                throw;
            }
        }

        /// <summary>
        /// 异步流示例
        /// </summary>
        public static void DemonstrateAsyncStreams()
        {
            Console.WriteLine("\n=== 异步流示例 ===");
            
            // 使用异步枚举
            Task.Run(async () =>
            {
                Console.WriteLine("开始异步流操作");
                
                await foreach (string item in GenerateAsyncSequence())
                {
                    Console.WriteLine($"收到异步数据: {item}");
                    await Task.Delay(200);
                }
                
                Console.WriteLine("异步流操作完成");
            }).Wait();
            
            // 并行异步流处理
            Console.WriteLine("\n并行异步流处理:");
            Task.Run(async () =>
            {
                var tasks = new List<Task<string>>();
                
                await foreach (string item in GenerateAsyncSequence())
                {
                    tasks.Add(ProcessItemAsync(item));
                }
                
                string[] results = await Task.WhenAll(tasks);
                Console.WriteLine($"并行处理结果: [{string.Join(", ", results)}]");
            }).Wait();
            
            Console.WriteLine("异步流示例执行完成！");
        }

        /// <summary>
        /// 生成异步序列
        /// </summary>
        private static async IAsyncEnumerable<string> GenerateAsyncSequence()
        {
            string[] items = { "数据1", "数据2", "数据3", "数据4", "数据5" };
            
            foreach (string item in items)
            {
                await Task.Delay(300); // 模拟异步数据生成
                yield return item;
            }
        }

        /// <summary>
        /// 异步处理数据项
        /// </summary>
        private static async Task<string> ProcessItemAsync(string item)
        {
            await Task.Delay(100); // 模拟处理时间
            return $"{item}_处理完成";
        }

        /// <summary>
        /// 运行所有async/await示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("开始运行async/await示例...\n");
            
            DemonstrateBasicAsyncAwait();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateAsyncComposition();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateAsyncExceptionHandling();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateAsyncCancellation();
            System.Threading.Thread.Sleep(1000);
            
            DemonstrateAsyncStreams();
            
            Console.WriteLine("\n所有async/await示例执行完成！");
        }
    }
}
