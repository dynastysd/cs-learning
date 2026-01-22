/**
 * 文件名: ConcreteCreatorA.cs
 * 描述: 具体创建者A，负责创建产品A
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
    /// 具体创建者A - 负责创建产品A
    /// </summary>
    /// <remarks>
    /// 这个类实现了ICreator接口，专门负责创建ConcreteProductA的实例
    /// 它展示了工厂方法模式的核心思想：将产品创建的逻辑封装到专门的类中
    /// </remarks>
    public class ConcreteCreatorA : ICreator
    {
        // 创建者的名称
        private readonly string _creatorName;
        
        // 产品A的默认配置参数
        private readonly Dictionary<string, object> _defaultConfig;
        
        /// <summary>
        /// 构造函数：初始化创建者A
        /// </summary>
        /// <param name="creatorName">创建者名称</param>
        /// <exception cref="ArgumentNullException">当创建者名称为空时抛出</exception>
        public ConcreteCreatorA(string creatorName = "CreatorA")
        {
            _creatorName = creatorName ?? throw new ArgumentNullException(nameof(creatorName));
            
            // 设置产品A的默认配置
            _defaultConfig = new Dictionary<string, object>
            {
                { "Environment", "Development" },
                { "LoggingLevel", "Info" },
                { "CacheEnabled", true },
                { "MaxConnections", 100 }
            };
            
            Console.WriteLine($"[ConcreteCreatorA] 创建者已初始化: {_creatorName}");
        }
        
        /// <summary>
        /// 工厂方法：创建产品A
        /// </summary>
        /// <returns>产品A的实例</returns>
        /// <exception cref="InvalidOperationException">当创建产品失败时抛出</exception>
        public IProduct FactoryMethod()
        {
            try
            {
                // 模拟产品创建过程
                Console.WriteLine($"[ConcreteCreatorA] 开始创建产品A...");
                
                // 可以根据配置动态生成产品名称
                string productName = $"ProductA_{Guid.NewGuid().ToString("N")[..8]}";
                
                // 创建产品A实例
                var product = new ConcreteProductA(productName);
                
                // 应用默认配置
                foreach (var config in _defaultConfig)
                {
                    product.UpdateConfiguration(config.Key, config.Value);
                }
                
                Console.WriteLine($"[ConcreteCreatorA] 产品A创建成功: {productName}");
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ConcreteCreatorA] 产品创建失败: {ex.Message}");
                throw new InvalidOperationException($"创建产品A失败: {ex.Message}", ex);
            }
        }
        
        /// <summary>
        /// 使用工厂方法创建的产品执行一些操作
        /// </summary>
        /// <returns>操作结果的描述</returns>
        public string SomeOperation()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"[{_creatorName}] 开始执行操作");
            
            try
            {
                // 使用工厂方法创建产品
                var product = FactoryMethod();
                
                // 执行产品操作
                string operationResult = product.Operation();
                result.AppendLine(operationResult);
                
                // 添加创建者特有的信息
                result.AppendLine($"执行者: {_creatorName}");
                result.AppendLine($"创建时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                
                return result.ToString();
            }
            catch (Exception ex)
            {
                result.AppendLine($"操作执行失败: {ex.Message}");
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
        /// 更新创建者的默认配置
        /// </summary>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        /// <exception cref="ArgumentException">当配置键为空时抛出</exception>
        public void UpdateDefaultConfig(string key, object value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("配置键不能为空", nameof(key));
            }
            
            _defaultConfig[key] = value;
            Console.WriteLine($"[ConcreteCreatorA] 默认配置已更新: {key} = {value}");
        }
        
        /// <summary>
        /// 批量创建多个产品
        /// </summary>
        /// <param name="count">要创建的产品数量</param>
        /// <returns>创建的产品列表</returns>
        /// <exception cref="ArgumentException">当数量小于1时抛出</exception>
        public List<IProduct> CreateMultipleProducts(int count)
        {
            if (count < 1)
            {
                throw new ArgumentException("产品数量必须大于0", nameof(count));
            }
            
            var products = new List<IProduct>();
            
            Console.WriteLine($"[ConcreteCreatorA] 开始批量创建 {count} 个产品...");
            
            for (int i = 0; i < count; i++)
            {
                try
                {
                    var product = FactoryMethod();
                    products.Add(product);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ConcreteCreatorA] 第 {i + 1} 个产品创建失败: {ex.Message}");
                }
            }
            
            Console.WriteLine($"[ConcreteCreatorA] 批量创建完成，成功创建 {products.Count} 个产品");
            return products;
        }
        
        /// <summary>
        /// 获取创建者的统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public string GetCreatorStatistics()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"创建者统计信息:");
            result.AppendLine($"  名称: {_creatorName}");
            result.AppendLine($"  默认配置数量: {_defaultConfig.Count}");
            result.AppendLine($"  配置项: {string.Join(", ", _defaultConfig.Keys)}");
            
            return result.ToString();
        }
        
        /// <summary>
        /// 重写ToString方法
        /// </summary>
        /// <returns>创建者的字符串表示</returns>
        public override string ToString()
        {
            return $"ConcreteCreatorA[Name={_creatorName}, ConfigCount={_defaultConfig.Count}]";
        }
    }
}
