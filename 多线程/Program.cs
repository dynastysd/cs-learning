using System;
using System.Threading.Tasks;

namespace MultithreadingTutorial
{
    /// <summary>
    /// C#多线程编程教程主程序
    /// 提供交互式菜单来运行各种多线程示例
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== C#多线程编程教程 ===");
            Console.WriteLine("作者：AI助手");
            Console.WriteLine("日期：2025年12月19日");
            Console.WriteLine("版本：1.0");
            Console.WriteLine();
            
            Console.WriteLine("本教程包含以下示例：");
            Console.WriteLine("1. 基础Thread示例");
            Console.WriteLine("2. ThreadPool使用示例");
            Console.WriteLine("3. Task Parallel Library (TPL) 示例");
            Console.WriteLine("4. async/await异步编程示例");
            Console.WriteLine("5. 线程同步机制示例");
            Console.WriteLine("6. 并行编程示例 (Parallel.For/ForEach)");
            Console.WriteLine("7. 线程安全集合示例");
            Console.WriteLine("8. 取消令牌示例");
            Console.WriteLine();
            Console.WriteLine("选择要运行的示例（输入数字1-8，或输入'all'运行所有示例）：");
            
            var choice = Console.ReadLine()?.Trim().ToLower();
            
            switch (choice)
            {
                case "1":
                    await RunBasicThreadExample();
                    break;
                case "2":
                    await RunThreadPoolExample();
                    break;
                case "3":
                    await RunTaskExample();
                    break;
                case "4":
                    await RunAsyncAwaitExample();
                    break;
                case "5":
                    await RunThreadSynchronizationExample();
                    break;
                case "6":
                    await RunParallelProgrammingExample();
                    break;
                case "7":
                    await RunThreadSafeCollectionsExample();
                    break;
                case "8":
                    await RunCancellationTokenExample();
                    break;
                case "all":
                    await RunAllExamples();
                    break;
                default:
                    Console.WriteLine("无效选择，运行所有示例...");
                    await RunAllExamples();
                    break;
            }
            
            Console.WriteLine("\n教程演示完成！按任意键退出...");
            Console.ReadKey();
        }
        
        /// <summary>
        /// 运行基础Thread示例
        /// </summary>
        static async Task RunBasicThreadExample()
        {
            Console.WriteLine("\n=== 运行基础Thread示例 ===");
            BasicThreadExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行ThreadPool示例
        /// </summary>
        static async Task RunThreadPoolExample()
        {
            Console.WriteLine("\n=== 运行ThreadPool示例 ===");
            ThreadPoolExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行Task示例
        /// </summary>
        static async Task RunTaskExample()
        {
            Console.WriteLine("\n=== 运行Task示例 ===");
            TaskExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行async/await示例
        /// </summary>
        static async Task RunAsyncAwaitExample()
        {
            Console.WriteLine("\n=== 运行async/await示例 ===");
            AsyncAwaitExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行线程同步示例
        /// </summary>
        static async Task RunThreadSynchronizationExample()
        {
            Console.WriteLine("\n=== 运行线程同步示例 ===");
            ThreadSynchronizationExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行并行编程示例
        /// </summary>
        static async Task RunParallelProgrammingExample()
        {
            Console.WriteLine("\n=== 运行并行编程示例 ===");
            ParallelProgrammingExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行线程安全集合示例
        /// </summary>
        static async Task RunThreadSafeCollectionsExample()
        {
            Console.WriteLine("\n=== 运行线程安全集合示例 ===");
            ThreadSafeCollectionsExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行取消令牌示例
        /// </summary>
        static async Task RunCancellationTokenExample()
        {
            Console.WriteLine("\n=== 运行取消令牌示例 ===");
            CancellationTokenExample.RunAllExamples();
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// 运行所有示例
        /// </summary>
        static async Task RunAllExamples()
        {
            Console.WriteLine("\n=== 开始运行所有示例 ===");
            Console.WriteLine("注意：运行所有示例可能需要较长时间，请耐心等待...\n");
            
            try
            {
                Console.WriteLine("步骤 1/8: 基础Thread示例");
                await RunBasicThreadExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 2/8: ThreadPool示例");
                await RunThreadPoolExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 3/8: Task示例");
                await RunTaskExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 4/8: async/await示例");
                await RunAsyncAwaitExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 5/8: 线程同步示例");
                await RunThreadSynchronizationExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 6/8: 并行编程示例");
                await RunParallelProgrammingExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 7/8: 线程安全集合示例");
                await RunThreadSafeCollectionsExample();
                await Task.Delay(2000);
                
                Console.WriteLine("\n步骤 8/8: 取消令牌示例");
                await RunCancellationTokenExample();
                
                Console.WriteLine("\n🎉 所有示例运行完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ 运行过程中发生错误: {ex.Message}");
                Console.WriteLine("错误详情:");
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
