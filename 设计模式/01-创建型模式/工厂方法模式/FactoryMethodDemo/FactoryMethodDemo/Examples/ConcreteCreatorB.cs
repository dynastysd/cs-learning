/**
 * 文件名: ConcreteCreatorB.cs
 * 描述: 具体创建者B，负责创建产品B
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
using FactoryMethodDemo.Interfaces;
using FactoryMethodDemo.Models;

namespace FactoryMethodDemo.Examples
{
    /// <summary>
    /// 具体创建者B - 负责创建产品B
    /// </summary>
    /// <remarks>
    /// 这个类实现了ICreator接口，专门负责创建ConcreteProductB的实例
    /// 产品B具有更复杂的特性和行为，创建者B也需要相应的复杂化逻辑
    /// </remarks>
    public class ConcreteCreatorB : ICreator
    {
        // 创建者的名称
        private readonly string _creatorName;
        
        // 产品B的默认特性
        private readonly List<string> _defaultFeatures;
        
        // 创建者B的专有配置
        private readonly CreatorBConfig _config;
        
        // 创建计数器
        private int _creationCount;
        
        /// <summary>
        /// 创建者B的配置类
        /// </summary>
        public class CreatorBConfig
        {
            public string Environment { get; set; } = "Production";
            public bool EnableAdvancedFeatures { get; set; } = true;
            public int MaxRetries { get; set; } = 3;
            public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
            public List<string> AllowedFeatures { get; set; } = new();
        }
        
        /// <summary>
        /// 构造函数：初始化创建者B
        /// </summary>
        /// <param name="creatorName">创建者名称</param>
        /// <param name="config">创建者配置</param>
        /// <exception cref="ArgumentNullException">当创建者名称为空时抛出</exception>
        public ConcreteCreatorB(string creatorName = "CreatorB", CreatorBConfig? config = null)
        {
            _creatorName = creatorName ?? throw new ArgumentNullException(nameof(creatorName));
            _config = config ?? new CreatorBConfig();
            
            // 设置产品B的默认特性
            _defaultFeatures = new List<string>
            {
                "Advanced",
                "Premium",
                "Scalable",
                "Secure",
                "HighPerformance"
            };
            
            // 初始化计数器
            _creationCount = 0;
            
            Console.WriteLine($"[ConcreteCreatorB] 创建者已初始化: {_creatorName}");
            Console.WriteLine($"[ConcreteCreatorB] 环境配置: {_config.Environment}");
            Console.WriteLine($"[ConcreteCreatorB] 高级特性: {_config.EnableAdvancedFeatures}");
        }
        
        /// <summary>
        /// 工厂方法：创建产品B
        /// </summary>
        /// <returns>产品B的实例</returns>
        /// <exception cref="InvalidOperationException">当创建产品失败时抛出</exception>
        public IProduct FactoryMethod()
        {
            _creationCount++;
            
            try
            {
                // 模拟复杂的产品创建过程
                Console.WriteLine($"[ConcreteCreatorB] 开始创建产品B (第 {_creationCount} 次)...");
                
                // 模拟创建前的验证
                if (_creationCount > _config.MaxRetries)
                {
                    throw new InvalidOperationException($"超过最大重试次数: {_config.MaxRetries}");
                }
                
                // 动态生成产品名称
                string productName = $"ProductB_{_creationCount}_{Guid.NewGuid().ToString("N")[..6]}";
                
                // 创建产品B实例
                var product = new ConcreteProductB(productName);
                
                // 应用默认特性
                foreach (var feature in _defaultFeatures)
                {
                    try
                    {
                        product.AddFeature(feature);
                    }
                    catch (ArgumentException)
                    {
                        // 特性已存在，跳过
                        Console.WriteLine($"[ConcreteCreatorB] 特性 {feature} 已存在，跳过");
                    }
                }
                
                // 如果启用了高级特性，添加额外的特性
                if (_config.EnableAdvancedFeatures)
                {
                    product.AddFeature("AI-Powered");
                    product.AddFeature("Real-time");
                }
                
                // 初始化状态
                product.UpdateStatus("Ready");
                
                Console.WriteLine($"[ConcreteCreatorB] 产品B创建成功: {productName}");
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConcreteCreatorB] 产品创建失败: {ex.Message}");
                throw new InvalidOperationException($"创建产品B失败: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// 使用工厂方法创建的产品执行一些操作
        /// </summary>
        /// <returns>操作结果的详细描述</returns>
        public string SomeOperation()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"[{_creatorName}] 开始执行高级操作");
            
            try
            {
                // 创建产品
                var product = FactoryMethod();
                
                // 执行标准操作
                string operationResult = product.Operation();
                result.AppendLine(operationResult);
                
                // 如果是产品B，执行高级操作
                if (product is ConcreteProductB productB)
                {
                    string advancedResult = productB.AdvancedOperation();
                    result.AppendLine(advancedResult);
                }
                
                // 添加创建者特有信息
                result.AppendLine($"执行者: {_creatorName}");
                result.AppendLine($"创建次数: {_creationCount}");
                result.AppendLine($"执行时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                result.AppendLine($"配置环境: {_config.Environment}");
                
                return result.ToString();
            }
            catch (Exception ex)
            {
                result.AppendLine($"操作执行失败: {ex.Message}");
                result.AppendLine($"失败次数: {_creationCount}");
                return result.ToString();
            }
        }
        
        /// <summary>
        /// 获取创建者的名称
        /// </summary>
        /// <returns>创建者名称</returns>
        public string GetCreatorName()
        {
            return _creatorName;
        }
        
        /// <summary>
        /// 添加允许的特性的配置
        /// </summary>
        /// <param name="feature">新特性</param>
        /// <exception cref="ArgumentException">当特性为空或已存在时抛出</exception>
        public void AddAllowedFeature(string feature)
        {
            if (string.IsNullOrWhiteSpace(feature))
            {
                throw new ArgumentException("特性不能为空", nameof(feature));
            }
            
            if (_config.AllowedFeatures.Contains(feature))
            {
                throw new ArgumentException($"特性 {feature} 已存在", nameof(feature));
            }
            
            _config.AllowedFeatures.Add(feature);
            Console.WriteLine($"[ConcreteCreatorB] 已添加允许特性: {feature}");
        }
        
        /// <summary>
        /// 获取创建统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public string GetCreationStatistics()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("=== 创建者B统计信息 ===");
            result.AppendLine($"创建者名称: {_creatorName}");
            result.AppendLine($"总创建次数: {_creationCount}");
            result.AppendLine($"默认特性数量: {_defaultFeatures.Count}");
            result.AppendLine($"允许特性数量: {_config.AllowedFeatures.Count}");
            result.AppendLine($"环境配置: {_config.Environment}");
            result.AppendLine($"高级特性: {(_config.EnableAdvancedFeatures ? "启用" : "禁用")}");
            result.AppendLine($"最大重试次数: {_config.MaxRetries}");
            result.AppendLine($"超时设置: {_config.Timeout.TotalSeconds}秒");
            
            return result.ToString();
        }
        
        /// <summary>
        /// 重置创建计数器
        /// </summary>
        public void ResetCreationCount()
        {
            _creationCount = 0;
            Console.WriteLine($"[ConcreteCreatorB] 创建计数器已重置");
        }
        
        /// <summary>
        /// 创建带特殊配置的产品
        /// </summary>
        /// <param name="specialConfig">特殊配置</param>
        /// <returns>创建的产品</returns>
        public IProduct CreateWithSpecialConfig(Dictionary<string, object> specialConfig)
        {
            var product = FactoryMethod();
            
            // 应用特殊配置
            if (product is ConcreteProductB productB)
            {
                foreach (var config in specialConfig)
                {
                    try
                    {
                        productB.UpdateConfiguration(config.Key, config.Value);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ConcreteCreatorB] 配置 {config.Key} 应用失败: {ex.Message}");
                    }
                }
            }
            
            return product;
        }
        
        /// <summary>
        /// 重写ToString方法
        /// </summary>
        /// <returns>创建者的详细信息</returns>
        public override string ToString()
        {
            return $"ConcreteCreatorB[Name={_creatorName}, Count={_creationCount}, Environment={_config.Environment}]";
        }
    }
}
