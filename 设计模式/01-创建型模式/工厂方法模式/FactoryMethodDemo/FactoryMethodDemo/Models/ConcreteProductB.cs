/**
 * 文件名: ConcreteProductB.cs
 * 描述: 具体产品B的实现
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
using FactoryMethodDemo.Interfaces;

namespace FactoryMethodDemo.Models
{
    /// <summary>
    /// 具体产品B的实现
    /// </summary>
    /// <remarks>
    /// 这个类实现了IProduct接口，提供产品B的具体实现
    /// 产品B与产品A有不同的特性和行为，展示工厂方法模式支持多种产品类型
    /// </remarks>
    public class ConcreteProductB : IProduct
    {
        // 产品名称
        private readonly string _productName;
        
        // 产品类型标识
        private readonly string _productType;
        
        // 产品特性集合（产品B有更多特性）
        private readonly List<string> _features;
        
        // 产品状态
        private string _status;
        
        // 创建时间
        private readonly DateTime _creationTime;
        
        /// <summary>
        /// 构造函数：初始化产品B
        /// </summary>
        /// <param name="productName">产品名称</param>
        /// <exception cref="ArgumentNullException">当产品名称为空时抛出</exception>
        public ConcreteProductB(string productName)
        {
            // 参数验证
            _productName = productName ?? throw new ArgumentNullException(nameof(productName));
            
            // 设置产品类型
            _productType = "ProductB";
            
            // 初始化特性列表（产品B有更多高级特性）
            _features = new List<string>
            {
                "Advanced",
                "Premium",
                "Scalable",
                "Secure"
            };
            
            // 初始化状态
            _status = "Initialized";
            
            // 记录创建时间
            _creationTime = DateTime.Now;
            
            Console.WriteLine($"[ConcreteProductB] 产品B已创建: {_productName}");
        }
        
        /// <summary>
        /// 执行产品B的核心操作
        /// </summary>
        /// <returns>操作结果的详细描述</returns>
        /// <remarks>
        /// 产品B的操作更加复杂，包含状态检查和特性展示
        /// </remarks>
        public string Operation()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"产品B执行高级操作 - {_productName}");
            result.AppendLine($"产品类型: {_productType}");
            result.AppendLine($"当前状态: {_status}");
            result.AppendLine($"创建时间: {_creationTime:yyyy-MM-dd HH:mm:ss}");
            result.AppendLine($"产品特性: {string.Join(", ", _features)}");
            result.AppendLine($"特性数量: {_features.Count}");
            result.AppendLine("操作状态: 成功");
            
            // 模拟状态更新
            _status = "Processing";
            
            return result.ToString();
        }
        
        /// <summary>
        /// 获取产品的名称
        /// </summary>
        /// <returns>产品名称</returns>
        public string GetName()
        {
            return _productName;
        }
        
        /// <summary>
        /// 获取产品的类型
        /// </summary>
        /// <returns>产品类型</returns>
        public string GetProductType()
        {
            return _productType;
        }
        
        /// <summary>
        /// 获取产品特性
        /// </summary>
        /// <returns>特性列表的副本</returns>
        public IReadOnlyList<string> GetFeatures()
        {
            return _features.AsReadOnly();
        }
        
        /// <summary>
        /// 添加新特性
        /// </summary>
        /// <param name="feature">新特性名称</param>
        /// <exception cref="ArgumentException">当特性已存在或为空时抛出</exception>
        public void AddFeature(string feature)
        {
            if (string.IsNullOrWhiteSpace(feature))
            {
                throw new ArgumentException("特性名称不能为空", nameof(feature));
            }
            
            if (_features.Contains(feature))
            {
                throw new ArgumentException($"特性 {feature} 已存在", nameof(feature));
            }
            
            _features.Add(feature);
            Console.WriteLine($"[ConcreteProductB] 新特性已添加: {feature}");
        }
        
        /// <summary>
        /// 获取产品的运行时间
        /// </summary>
        /// <returns>运行时间（毫秒）</returns>
        public long GetUptimeMilliseconds()
        {
            return (long)(DateTime.Now - _creationTime).TotalMilliseconds;
        }
        
        /// <summary>
        /// 更新产品状态
        /// </summary>
        /// <param name="newStatus">新状态</param>
        /// <exception cref="ArgumentException">当状态为空时抛出</exception>
        public void UpdateStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new ArgumentException("状态不能为空", nameof(newStatus));
            }
            
            var oldStatus = _status;
            _status = newStatus;
            
            Console.WriteLine($"[ConcreteProductB] 状态更新: {oldStatus} -> {newStatus}");
        }
        
        /// <summary>
        /// 更新产品配置（产品B特有功能）
        /// </summary>
        /// <param name="key">配置键</param>
        /// <param name="value">配置值</param>
        /// <exception cref="ArgumentException">当配置键为空或无效时抛出</exception>
        public void UpdateConfiguration(string key, object value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("配置键不能为空", nameof(key));
            }
            
            Console.WriteLine($"[ConcreteProductB] 配置已更新: {key} = {value}");
            
            // 模拟配置更新逻辑
            if (key.Equals("Environment", StringComparison.OrdinalIgnoreCase))
            {
                UpdateStatus($"Environment: {value}");
            }
            else if (key.Equals("DebugMode", StringComparison.OrdinalIgnoreCase))
            {
                if (value is bool debugMode && debugMode)
                {
                    AddFeature("DebugEnabled");
                }
            }
        }
        
        /// <summary>
        /// 重写ToString方法
        /// </summary>
        /// <returns>产品的详细信息</returns>
        public override string ToString()
        {
            return $"ConcreteProductB[Name={_productName}, Type={_productType}, Status={_status}, Features={_features.Count}]";
        }
        
        /// <summary>
        /// 产品B特有的高级操作
        /// </summary>
        /// <returns>高级操作的执行结果</returns>
        public string AdvancedOperation()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine("=== 产品B高级操作 ===");
            result.AppendLine($"产品名称: {_productName}");
            result.AppendLine($"运行时间: {GetUptimeMilliseconds()}ms");
            result.AppendLine($"特性总数: {_features.Count}");
            
            foreach (var feature in _features)
            {
                result.AppendLine($"  - {feature}");
            }
            
            result.AppendLine("高级操作完成");
            
            return result.ToString();
        }
    }
}
