using System;
using System.Linq;

namespace IteratorTutorial
{
    /// <summary>
    /// 用户数据类
    /// </summary>
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        public User(string name, int age, string city)
        {
            Name = name;
            Age = age;
            City = city;
        }
    }

    /// <summary>
    /// C# 迭代器教程的完整演示程序
    /// 本程序展示了迭代器的所有重要概念和用法
    /// </summary>
    class Program
    {
        /// <summary>
        /// 程序入口点
        /// </summary>
        /// <param name="args">命令行参数</param>
        static void Main(string[] args)
        {
            // 显示欢迎信息
            ShowWelcomeMessage();
            
            // 主循环 - 允许用户选择不同的演示
            bool continueProgram = true;
            while (continueProgram)
            {
                try
                {
                    // 显示菜单
                    ShowMainMenu();
                    
                    // 获取用户选择
                    int choice = GetUserChoice();
                    
                    // 根据用户选择执行相应演示
                    continueProgram = ExecuteChoice(choice);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n❌ 程序执行出错: {ex.Message}");
                    Console.WriteLine("请重试或选择其他选项。\n");
                }
            }
            
            // 显示退出信息
            ShowExitMessage();
        }

        /// <summary>
        /// 显示欢迎消息
        /// </summary>
        static void ShowWelcomeMessage()
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   C# 迭代器完整教程演示                       ║");
            Console.WriteLine("║                     Iterator Tutorial Demo                   ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 本教程将帮助您学习：                                         ║");
            Console.WriteLine("║ • 迭代器的基本概念和原理                                     ║");
            Console.WriteLine("║ • IEnumerable和IEnumerator接口的使用                         ║");
            Console.WriteLine("║ • yield关键字的强大功能                                      ║");
            Console.WriteLine("║ • 如何让自定义类支持foreach循环                              ║");
            Console.WriteLine("║ • 延迟执行和性能优化                                         ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        /// <summary>
        /// 显示主菜单
        /// </summary>
        static void ShowMainMenu()
        {
            Console.WriteLine("📚 选择要学习的迭代器概念：");
            Console.WriteLine();
            Console.WriteLine("1. 📖 迭代器基本概念演示");
            Console.WriteLine("2. 🏗️  简单迭代器实现");
            Console.WriteLine("3. 📚 自定义集合类（图书管理器）");
            Console.WriteLine("4. 🌡️  温度监控系统");
            Console.WriteLine("5. 🔄 yield关键字完整演示");
            Console.WriteLine("6. ⚡ 延迟执行性能对比");
            Console.WriteLine("7. 🎯 实际应用场景");
            Console.WriteLine("8. 📋 运行所有演示");
            Console.WriteLine("9. ❓ 交互式练习");
            Console.WriteLine("0. 🚪 退出程序");
            Console.WriteLine();
        }

        /// <summary>
        /// 获取用户选择
        /// </summary>
        /// <returns>用户选择的菜单项编号</returns>
        static int GetUserChoice()
        {
            Console.Write("请输入选项编号 (0-9): ");
            string? input = Console.ReadLine();
            
            if (int.TryParse(input, out int choice) && choice >= 0 && choice <= 9)
            {
                return choice;
            }
            
            throw new ArgumentException("无效的选项编号，请输入0-9之间的数字。");
        }

        /// <summary>
        /// 根据用户选择执行相应的演示
        /// </summary>
        /// <param name="choice">用户选择的菜单项</param>
        /// <returns>是否继续程序</returns>
        static bool ExecuteChoice(int choice)
        {
            Console.Clear();
            
            switch (choice)
            {
                case 1:
                    ShowIteratorConcepts();
                    break;
                case 2:
                    SimpleIteratorDemo.Demonstrate();
                    break;
                case 3:
                    CustomCollectionDemo.DemonstrateBookCollection();
                    break;
                case 4:
                    CustomCollectionDemo.DemonstrateTemperatureMonitor();
                    break;
                case 5:
                    YieldIterator.YieldIteratorDemo.RunAllDemos();
                    break;
                case 6:
                    DemonstrateLazyExecution();
                    break;
                case 7:
                    DemonstrateRealWorldScenarios();
                    break;
                case 8:
                    RunAllDemos();
                    break;
                case 9:
                    InteractiveExercise();
                    break;
                case 0:
                    return false; // 退出程序
                default:
                    Console.WriteLine("未知的选项。");
                    break;
            }
            
            if (choice != 0)
            {
                PressAnyKeyToContinue();
            }
            
            return choice != 0;
        }

        /// <summary>
        /// 显示迭代器基本概念
        /// </summary>
        static void ShowIteratorConcepts()
        {
            Console.WriteLine("📖 迭代器基本概念演示");
            Console.WriteLine("=====================");
            Console.WriteLine();
            
            Console.WriteLine("什么是迭代器？");
            Console.WriteLine("• 迭代器是一种模式，提供顺序访问集合元素的方法");
            Console.WriteLine("• 在C#中，通过IEnumerable和IEnumerator接口实现");
            Console.WriteLine("• 让您可以使用foreach循环遍历任何实现这些接口的类");
            Console.WriteLine();
            
            Console.WriteLine("核心接口：");
            Console.WriteLine("• IEnumerable - 表示集合可以被枚举");
            Console.WriteLine("• IEnumerator - 执行实际的枚举逻辑");
            Console.WriteLine();
            
            Console.WriteLine("yield关键字：");
            Console.WriteLine("• yield return - 返回序列中的下一个元素");
            Console.WriteLine("• yield break - 终止迭代");
            Console.WriteLine("• 提供延迟执行，节省内存");
            Console.WriteLine();
            
            Console.WriteLine("立即演示：");
            DemonstrateBasicEnumeration();
        }

        /// <summary>
        /// 演示基本的枚举概念
        /// </summary>
        static void DemonstrateBasicEnumeration()
        {
            Console.WriteLine("=== 基本枚举演示 ===");
            
            // 1. 使用内置集合（天然支持foreach）
            Console.WriteLine("1. 内置集合（List<string>）:");
            var stringList = new System.Collections.Generic.List<string> { "苹果", "香蕉", "橙子" };
            foreach (var fruit in stringList)
            {
                Console.WriteLine($"   {fruit}");
            }
            
            Console.WriteLine();
            
            // 2. 使用数组（天然支持foreach）
            Console.WriteLine("2. 数组（string[]）:");
            string[] fruits = { "葡萄", "西瓜", "哈密瓜" };
            foreach (var fruit in fruits)
            {
                Console.WriteLine($"   {fruit}");
            }
            
            Console.WriteLine();
            
            // 3. 使用我们的自定义迭代器
            Console.WriteLine("3. 自定义迭代器:");
            var customIterator = new SimpleIterator(new[] { "自定义1", "自定义2", "自定义3" });
            foreach (var item in customIterator)
            {
                Console.WriteLine($"   {item}");
            }
        }

        /// <summary>
        /// 演示延迟执行的性能对比
        /// </summary>
        static void DemonstrateLazyExecution()
        {
            Console.WriteLine("⚡ 延迟执行性能对比");
            Console.WriteLine("==================");
            Console.WriteLine();
            
            Console.WriteLine("这个演示将展示迭代器延迟执行的特性...");
            Console.WriteLine();
            
            // 1. 立即执行的例子
            Console.WriteLine("1. 立即执行（转换为列表）:");
            var immediateExecution = System.Diagnostics.Stopwatch.StartNew();
            
            var largeDataSet = Enumerable.Range(1, 1000);
            var processedImmediate = largeDataSet
                .Where(x => x % 2 == 0)
                .Select(x => x * x)
                .Take(5)
                .ToList(); // 立即执行
            
            Console.WriteLine($"   处理了 {processedImmediate.Count} 个元素");
            Console.WriteLine($"   立即执行时间: {immediateExecution.ElapsedMilliseconds}ms");
            
            Console.WriteLine();
            
            // 2. 延迟执行的例子
            Console.WriteLine("2. 延迟执行（保持为IEnumerable）:");
            var lazyExecution = System.Diagnostics.Stopwatch.StartNew();
            
            var processedLazy = largeDataSet
                .Where(x => x % 2 == 0)
                .Select(x => x * x)
                .Take(5); // 延迟执行
            
            Console.WriteLine($"   查询创建完成（此时还未执行任何操作）");
            Console.WriteLine($"   延迟执行时间: {lazyExecution.ElapsedMilliseconds}ms");
            
            Console.WriteLine();
            Console.WriteLine("3. 实际遍历时:");
            var actualExecution = System.Diagnostics.Stopwatch.StartNew();
            
            foreach (var item in processedLazy)
            {
                Console.WriteLine($"   结果: {item}");
            }
            
            Console.WriteLine($"   实际执行时间: {actualExecution.ElapsedMilliseconds}ms");
            
            Console.WriteLine();
            Console.WriteLine("结论：");
            Console.WriteLine("• 延迟执行只在真正需要数据时才计算");
            Console.WriteLine("• 可以节省内存，特别是处理大量数据时");
            Console.WriteLine("• 支持无限序列的创建");
        }

        /// <summary>
        /// 演示实际应用场景
        /// </summary>
        static void DemonstrateRealWorldScenarios()
        {
            Console.WriteLine("🎯 实际应用场景演示");
            Console.WriteLine("===================");
            Console.WriteLine();
            
            // 场景1: 数据过滤
            Console.WriteLine("场景1: 数据过滤和转换");
            DemonstrateDataFiltering();
            
            Console.WriteLine();
            
            // 场景2: 流式处理
            Console.WriteLine("场景2: 流式数据处理");
            DemonstrateStreamProcessing();
            
            Console.WriteLine();
            
            // 场景3: 递归数据结构
            Console.WriteLine("场景3: 递归数据结构遍历");
            DemonstrateRecursiveTraversal();
        }

        /// <summary>
        /// 演示数据过滤场景
        /// </summary>
        static void DemonstrateDataFiltering()
        {
            var users = new User[]
            {
                new User("张三", 25, "北京"),
                new User("李四", 17, "上海"),
                new User("王五", 30, "北京"),
                new User("赵六", 22, "广州"),
                new User("钱七", 16, "深圳")
            };
            
            Console.WriteLine("   原始用户数据:");
            foreach (var user in users)
            {
                Console.WriteLine($"     {user.Name}, {user.Age}岁, {user.City}");
            }
            
            Console.WriteLine();
            Console.WriteLine("   过滤条件：18岁以上且在北京的用户");
            
            var filteredUsers = users
                .Where(user => user.Age >= 18)
                .Where(user => user.City == "北京");
            
            foreach (var user in filteredUsers)
            {
                Console.WriteLine($"     ✓ {user.Name}, {user.Age}岁, {user.City}");
            }
        }

        /// <summary>
        /// 演示流式处理场景
        /// </summary>
        static void DemonstrateStreamProcessing()
        {
            Console.WriteLine("   模拟流式处理大型日志文件:");
            
            var logLines = GenerateLogLines(100);
            
            // 只处理前10条错误日志
            var errorLogs = logLines
                .Where(line => line.Contains("ERROR"))
                .Take(10);
            
            Console.WriteLine("   查询创建完成，开始处理...");
            
            int count = 0;
            foreach (var errorLog in errorLogs)
            {
                Console.WriteLine($"     错误 #{++count}: {errorLog}");
            }
            
            Console.WriteLine($"   处理了 {count} 条错误日志（总共生成 {logLines.Count()} 条日志）");
        }

        /// <summary>
        /// 生成模拟日志行
        /// </summary>
        static IEnumerable<string> GenerateLogLines(int totalLines)
        {
            var levels = new[] { "INFO", "WARN", "ERROR", "DEBUG" };
            var messages = new[]
            {
                "用户登录成功",
                "数据库连接建立",
                "文件上传完成",
                "网络连接超时",
                "内存使用过高",
                "API调用失败",
                "缓存更新成功",
                "定时任务执行"
            };
            
            var random = new Random();
            
            for (int i = 1; i <= totalLines; i++)
            {
                var level = levels[random.Next(levels.Length)];
                var message = messages[random.Next(messages.Length)];
                yield return $"[{i:D4}] {level}: {message}";
                
                // 模拟处理时间
                System.Threading.Thread.Sleep(1);
            }
        }

        /// <summary>
        /// 演示递归数据结构遍历
        /// </summary>
        static void DemonstrateRecursiveTraversal()
        {
            Console.WriteLine("   遍历简单的递归结构:");
            var simpleTree = GenerateSimpleTree();
            
            foreach (var node in simpleTree)
            {
                Console.WriteLine($"   节点: {node}");
            }
        }

        /// <summary>
        /// 生成简单的树形结构
        /// </summary>
        static IEnumerable<string> GenerateSimpleTree()
        {
            yield return "根节点";
            yield return "  - 子节点1";
            yield return "    - 孙子节点1.1";
            yield return "    - 孙子节点1.2";
            yield return "  - 子节点2";
            yield return "  - 子节点3";
        }

        /// <summary>
        /// 运行所有演示
        /// </summary>
        static void RunAllDemos()
        {
            Console.WriteLine("📋 运行所有演示");
            Console.WriteLine("===============");
            Console.WriteLine();
            
            // 运行所有演示
            SimpleIteratorDemo.Demonstrate();
            Console.WriteLine();
            
            CustomCollectionDemo.DemonstrateBookCollection();
            Console.WriteLine();
            
            CustomCollectionDemo.DemonstrateTemperatureMonitor();
            Console.WriteLine();
            
            YieldIterator.YieldIteratorDemo.RunAllDemos();
            Console.WriteLine();
            
            Console.WriteLine("✅ 所有演示完成！");
        }

        /// <summary>
        /// 交互式练习
        /// </summary>
        static void InteractiveExercise()
        {
            Console.WriteLine("❓ 交互式练习");
            Console.WriteLine("=============");
            Console.WriteLine();
            
            Console.WriteLine("让我们来创建一个简单的迭代器！");
            Console.WriteLine();
            
            // 练习1: 创建数字序列迭代器
            Console.WriteLine("练习1: 创建一个生成数字序列的迭代器");
            Console.Write("请输入要生成的数字个数 (默认5): ");
            string? input = Console.ReadLine();
            
            int count = 5;
            if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int userCount) && userCount > 0)
            {
                count = userCount;
            }
            
            Console.WriteLine($"\n生成前 {count} 个数字:");
            foreach (var number in YieldIterator.GenerateNumbers(count))
            {
                Console.Write($"   {number}");
                if (number % 5 == 0) Console.WriteLine();
            }
            
            Console.WriteLine();
            
            // 练习2: 斐波那契数列
            Console.WriteLine("练习2: 生成斐波那契数列");
            Console.Write("请输入要生成的斐波那契数个数 (默认8): ");
            input = Console.ReadLine();
            
            int fibCount = 8;
            if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int userFibCount) && userFibCount > 0)
            {
                fibCount = userFibCount;
            }
            
            Console.WriteLine($"\n前 {fibCount} 个斐波那契数:");
            foreach (var number in YieldIterator.GenerateFibonacci(fibCount))
            {
                Console.Write($"   {number}");
                if (number % 3 == 0) Console.WriteLine();
            }
            
            Console.WriteLine();
            
            // 练习3: 自定义过滤
            Console.WriteLine("练习3: 创建自定义过滤迭代器");
            var customNumbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("原始数字序列: " + string.Join(", ", customNumbers));
            
            var evenSquares = customNumbers
                .Where(x => x % 2 == 0)
                .Select(x => x * x);
            
            Console.WriteLine("偶数的平方: " + string.Join(", ", evenSquares));
            
            Console.WriteLine();
            Console.WriteLine("🎉 练习完成！您已经学会了如何创建和使用迭代器。");
        }

        /// <summary>
        /// 暂停等待用户按键
        /// </summary>
        static void PressAnyKeyToContinue()
        {
            Console.WriteLine();
            Console.Write("按任意键继续...");
            Console.ReadKey();
            Console.WriteLine();
            Console.Clear();
        }

        /// <summary>
        /// 显示退出消息
        /// </summary>
        static void ShowExitMessage()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                     感谢使用教程演示                         ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 您现在已经学会了：                                           ║");
            Console.WriteLine("║ ✅ 迭代器的基本概念和原理                                     ║");
            Console.WriteLine("║ ✅ IEnumerable和IEnumerator接口的使用                         ║");
            Console.WriteLine("║ ✅ yield关键字的强大功能                                      ║");
            Console.WriteLine("║ ✅ 如何让自定义类支持foreach循环                              ║");
            Console.WriteLine("║ ✅ 延迟执行的性能优势                                         ║");
            Console.WriteLine("║ ✅ 实际应用场景和最佳实践                                     ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ 继续学习建议：                                               ║");
            Console.WriteLine("║ • 深入研究 LINQ 和查询表达式                                 ║");
            Console.WriteLine("║ • 学习更多的设计模式                                         ║");
            Console.WriteLine("║ • 实践在项目中应用迭代器                                     ║");
            Console.WriteLine("║ • 探索并行编程中的迭代器使用                                 ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("🚀 祝您在C#编程道路上越走越远！");
            Console.WriteLine();
        }
    }
}
