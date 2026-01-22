/**
 * 文件名: Program.cs
 * 描述: 工厂方法模式演示程序的主入口
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
using FactoryMethodDemo.Examples;
using FactoryMethodDemo.Interfaces;
using FactoryMethodDemo.Models;
using Microsoft.Extensions.Logging;

namespace FactoryMethodDemo
{
    /// <summary>
    /// 工厂方法模式演示程序
    /// </summary>
    /// <remarks>
    /// 这个程序展示了工厂方法模式的各种使用场景和实际应用
    /// 包括基础示例、进阶示例和真实世界场景的演示
    /// </remarks>
    internal class Program
    {
        private static ILogger<Program>? _logger;
        
        /// <summary>
        /// 程序主入口
        /// </summary>
        /// <param name="args">命令行参数</param>
        static void Main(string[] args)
        {
            // 设置控制台输出编码
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // 初始化日志记录器
            InitializeLogging();
            
            try
            {
                Console.WriteLine("========================================");
                Console.WriteLine("         工厂方法模式演示程序");
                Console.WriteLine("========================================");
                Console.WriteLine();
                
                // 显示菜单
                ShowMainMenu();
                
                // 等待用户选择
                Console.Write("\n请选择要演示的场景 (输入数字 1-6，输入 0 退出): ");
                var choice = Console.ReadLine();
                
                while (choice != "0")
                {
                    switch (choice)
                    {
                        case "1":
                            DemonstrateBasicFactoryMethod();
                            break;
                        case "2":
                            DemonstrateAdvancedFeatures();
                            break;
                        case "3":
                            DemonstrateRealWorldScenarios();
                            break;
                        case "4":
                            DemonstrateErrorHandling();
                            break;
                        case "5":
                            DemonstratePerformanceComparison();
                            break;
                        case "6":
                            RunAllDemonstrations();
                            break;
                        default:
                            Console.WriteLine("无效选择，请输入 0-6 之间的数字。");
                            break;
                    }
                    
                    Console.WriteLine("\n" + new string('=', 50));
                    Console.Write("\n请选择要演示的场景 (输入数字 1-6，输入 0 退出): ");
                    choice = Console.ReadLine();
                }
                
                Console.WriteLine("\n感谢使用工厂方法模式演示程序！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"程序执行出错: {ex.Message}");
                _logger?.LogError(ex, "程序执行出错");
            }
        }
        
        /// <summary>
        /// 初始化日志记录器
        /// </summary>
        private static void InitializeLogging()
        {
            using var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Information);
            });
            
            _logger = loggerFactory.CreateLogger<Program>();
        }
        
        /// <summary>
        /// 显示主菜单
        /// </summary>
        private static void ShowMainMenu()
        {
            Console.WriteLine("请选择演示场景:");
            Console.WriteLine("1. 基础工厂方法模式演示");
            Console.WriteLine("2. 进阶特性演示");
            Console.WriteLine("3. 真实世界场景演示");
            Console.WriteLine("4. 错误处理演示");
            Console.WriteLine("5. 性能对比演示");
            Console.WriteLine("6. 运行所有演示");
            Console.WriteLine("0. 退出程序");
        }
        
        /// <summary>
        /// 演示基础工厂方法模式
        /// </summary>
        private static void DemonstrateBasicFactoryMethod()
        {
            Console.WriteLine("\n=== 基础工厂方法模式演示 ===");
            Console.WriteLine("演示工厂方法模式的基本用法和核心概念");
            Console.WriteLine();
            
            try
            {
                // 创建具体创建者
                var creatorA = new ConcreteCreatorA("基础创建者A");
                var creatorB = new ConcreteCreatorB("基础创建者B");
                
                Console.WriteLine("1. 使用创建者A创建产品A:");
                var productA = creatorA.FactoryMethod();
                Console.WriteLine(productA.Operation());
                Console.WriteLine();
                
                Console.WriteLine("2. 使用创建者B创建产品B:");
                var productB = creatorB.FactoryMethod();
                Console.WriteLine(productB.Operation());
                Console.WriteLine();
                
                Console.WriteLine("3. 使用创建者的业务逻辑:");
                Console.WriteLine("创建者A的操作:");
                Console.WriteLine(creatorA.SomeOperation());
                Console.WriteLine();
                
                Console.WriteLine("创建者B的操作:");
                Console.WriteLine(creatorB.SomeOperation());
                Console.WriteLine();
                
                Console.WriteLine("4. 展示解耦效果:");
                // 客户端只依赖于抽象接口
                ICreator creator = creatorA; // 可以动态切换
                var product = creator.FactoryMethod();
                Console.WriteLine($"通过抽象接口创建: {product.GetProductType()} - {product.GetName()}");
                
                Console.WriteLine("\n✅ 基础演示完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 演示出错: {ex.Message}");
                _logger?.LogError(ex, "基础演示出错");
            }
        }
        
        /// <summary>
        /// 演示进阶特性
        /// </summary>
        private static void DemonstrateAdvancedFeatures()
        {
            Console.WriteLine("\n=== 进阶特性演示 ===");
            Console.WriteLine("展示工厂方法模式的高级特性和扩展用法");
            Console.WriteLine();
            
            try
            {
                // 演示批量创建
                Console.WriteLine("1. 批量创建演示:");
                var creatorA = new ConcreteCreatorA("批量创建者");
                var products = creatorA.CreateMultipleProducts(3);
                Console.WriteLine($"成功创建 {products.Count} 个产品");
                Console.WriteLine();
                
                // 演示配置管理
                Console.WriteLine("2. 配置管理演示:");
                creatorA.UpdateDefaultConfig("Environment", "Production");
                creatorA.UpdateDefaultConfig("MaxConnections", 200);
                Console.WriteLine(creatorA.GetCreatorStatistics());
                Console.WriteLine();
                
                // 演示复杂创建者B的特性
                Console.WriteLine("3. 复杂创建者B的特性演示:");
                var creatorB = new ConcreteCreatorB("高级创建者");
                Console.WriteLine(creatorB.GetCreationStatistics());
                Console.WriteLine();
                
                // 演示特殊配置创建
                Console.WriteLine("4. 特殊配置创建演示:");
                var specialConfig = new Dictionary<string, object>
                {
                    { "CustomSetting", "Advanced" },
                    { "DebugMode", true }
                };
                var specialProduct = creatorB.CreateWithSpecialConfig(specialConfig);
                Console.WriteLine("特殊配置产品已创建");
                Console.WriteLine();
                
                Console.WriteLine("✅ 进阶特性演示完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 进阶演示出错: {ex.Message}");
                _logger?.LogError(ex, "进阶演示出错");
            }
        }
        
        /// <summary>
        /// 演示真实世界场景
        /// </summary>
        private static void DemonstrateRealWorldScenarios()
        {
            Console.WriteLine("\n=== 真实世界场景演示 ===");
            Console.WriteLine("展示工厂方法模式在实际项目中的应用");
            Console.WriteLine();
            
            try
            {
                // 场景1: 支付系统
                DemonstratePaymentSystem();
                
                // 场景2: 日志系统
                DemonstrateLoggingSystem();
                
                // 场景3: 数据访问层
                DemonstrateDataAccessLayer();
                
                Console.WriteLine("✅ 真实世界场景演示完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 真实世界场景演示出错: {ex.Message}");
                _logger?.LogError(ex, "真实世界场景演示出错");
            }
        }
        
        /// <summary>
        /// 演示支付系统场景
        /// </summary>
        private static void DemonstratePaymentSystem()
        {
            Console.WriteLine("📋 场景1: 支付系统");
            Console.WriteLine("展示如何根据支付方式动态创建不同的支付处理器");
            Console.WriteLine();
            
            // 模拟支付处理器工厂
            var paymentCreators = new Dictionary<string, ICreator>
            {
                { "CreditCard", new ConcreteCreatorA("信用卡支付") },
                { "Alipay", new ConcreteCreatorB("支付宝支付") },
                { "WeChat", new ConcreteCreatorB("微信支付") }
            };
            
            decimal amount = 299.99m;
            
            foreach (var creator in paymentCreators)
            {
                Console.WriteLine($"处理 {creator.Key} 支付: ¥{amount}");
                try
                {
                    var product = creator.Value.FactoryMethod();
                    Console.WriteLine($"  ✅ {product.GetName()} - {product.GetProductType()}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ 支付处理失败: {ex.Message}");
                }
            }
            Console.WriteLine();
        }
        
        /// <summary>
        /// 演示日志系统场景
        /// </summary>
        private static void DemonstrateLoggingSystem()
        {
            Console.WriteLine("📋 场景2: 日志系统");
            Console.WriteLine("展示如何根据配置创建不同的日志记录器");
            Console.WriteLine();
            
            var logCreators = new Dictionary<string, ICreator>
            {
                { "File", new ConcreteCreatorA("文件日志") },
                { "Database", new ConcreteCreatorB("数据库日志") },
                { "Network", new ConcreteCreatorB("网络日志") }
            };
            
            string logMessage = "系统启动完成";
            
            foreach (var creator in logCreators)
            {
                Console.WriteLine($"记录到 {creator.Key}:");
                try
                {
                    var product = creator.Value.FactoryMethod();
                    Console.WriteLine($"  ✅ {product.GetName()} - {logMessage}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ 日志记录失败: {ex.Message}");
                }
            }
            Console.WriteLine();
        }
        
        /// <summary>
        /// 演示数据访问层场景
        /// </summary>
        private static void DemonstrateDataAccessLayer()
        {
            Console.WriteLine("📋 场景3: 数据访问层");
            Console.WriteLine("展示如何根据数据库类型创建不同的数据访问对象");
            Console.WriteLine();
            
            var dbCreators = new Dictionary<string, ICreator>
            {
                { "SQLServer", new ConcreteCreatorA("SQL Server访问") },
                { "MySQL", new ConcreteCreatorB("MySQL访问") },
                { "PostgreSQL", new ConcreteCreatorB("PostgreSQL访问") }
            };
            
            string query = "SELECT * FROM Users";
            
            foreach (var creator in dbCreators)
            {
                Console.WriteLine($"连接 {creator.Key} 数据库:");
                try
                {
                    var product = creator.Value.FactoryMethod();
                    Console.WriteLine($"  ✅ {product.GetName()} - 执行查询: {query}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ 数据库连接失败: {ex.Message}");
                }
            }
            Console.WriteLine();
        }
        
        /// <summary>
        /// 演示错误处理
        /// </summary>
        private static void DemonstrateErrorHandling()
        {
            Console.WriteLine("\n=== 错误处理演示 ===");
            Console.WriteLine("展示工厂方法模式中的错误处理和异常情况");
            Console.WriteLine();
            
            try
            {
                // 演示参数验证错误
                Console.WriteLine("1. 参数验证错误演示:");
                try
                {
                    var creator = new ConcreteCreatorA(null!);
                }
                catch (ArgumentNullException ex)
                {
                    Console.WriteLine($"  ✅ 捕获到参数验证错误: {ex.Message}");
                }
                
                // 演示创建失败处理
                Console.WriteLine("\n2. 创建失败处理演示:");
                var creatorB = new ConcreteCreatorB("错误测试");
                
                // 模拟达到最大重试次数
                for (int i = 0; i < 5; i++)
                {
                    try
                    {
                        creatorB.FactoryMethod();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"  ✅ 捕获到创建失败: {ex.Message}");
                        break;
                    }
                }
                
                Console.WriteLine("\n✅ 错误处理演示完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 错误处理演示出错: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 演示性能对比
        /// </summary>
        private static void DemonstratePerformanceComparison()
        {
            Console.WriteLine("\n=== 性能对比演示 ===");
            Console.WriteLine("对比工厂方法模式与直接实例化的性能差异");
            Console.WriteLine();
            
            const int iterations = 10000;
            
            // 测试工厂方法模式
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var creator = new ConcreteCreatorA("性能测试");
            
            for (int i = 0; i < iterations; i++)
            {
                var product = creator.FactoryMethod();
            }
            stopwatch.Stop();
            
            Console.WriteLine($"工厂方法模式: {iterations} 次创建耗时 {stopwatch.ElapsedMilliseconds}ms");
            
            // 测试直接实例化
            stopwatch.Restart();
            
            for (int i = 0; i < iterations; i++)
            {
                var product = new ConcreteProductA($"Direct_{i}");
            }
            stopwatch.Stop();
            
            Console.WriteLine($"直接实例化: {iterations} 次创建耗时 {stopwatch.ElapsedMilliseconds}ms");
            
            Console.WriteLine("\n✅ 性能对比演示完成！");
        }
        
        /// <summary>
        /// 运行所有演示
        /// </summary>
        private static void RunAllDemonstrations()
        {
            Console.WriteLine("\n=== 运行所有演示 ===");
            Console.WriteLine();
            
            DemonstrateBasicFactoryMethod();
            Console.WriteLine(new string('-', 50));
            
            DemonstrateAdvancedFeatures();
            Console.WriteLine(new string('-', 50));
            
            DemonstrateRealWorldScenarios();
            Console.WriteLine(new string('-', 50));
            
            DemonstrateErrorHandling();
            Console.WriteLine(new string('-', 50));
            
            DemonstratePerformanceComparison();
            
            Console.WriteLine("\n🎉 所有演示完成！");
        }
    }
}
