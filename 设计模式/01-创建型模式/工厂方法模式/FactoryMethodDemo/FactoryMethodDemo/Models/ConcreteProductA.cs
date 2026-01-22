/**
 * 文件名: ConcreteProductA.cs
 * 描述: 具体产品A的实现
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
using FactoryMethodDemo.Interfaces;

namespace FactoryMethodDemo.Models
{
    /// <summary>
    /// 具体产品A的实现
    /// </summary>
    /// <remarks>
    /// 这个类实现了IProduct接口，提供产品A的具体实现
    /// 在工厂方法模式中，产品A的具体创建逻辑将由对应的创建者类来处理
    /// </remarks>
    public class ConcreteProductA : IProduct
    {
        // 产品名称 - 私有字段，使用下划线前缀
        private readonly string _productName;
        
        // 产品类型标识
        private readonly string _productType;
        
        // 产品配置参数（模拟复杂的产品初始化）
        private readonly Dictionary<string, object> _configuration;
        
        /// <summary>
        /// 构造函数：初始化产品A
        /// </summary>
        /// <param name="productName">产品名称</param>
        /// <exception cref="ArgumentNullException">当产品名称为空时抛出</exception>
        public ConcreteProductA(string productName)
        {
            // 参数验证 - 确保产品名称不为空
            _productName = productName ?? throw new ArgumentNullException(nameof(productName));
            
            // 设置产品类型
            _productType = "ProductA";
            
            // 模拟复杂的产品配置初始化
            _configuration = new Dictionary<string, object>
            {
                { "Version", "1.0.0" },
                { "Feature", "Basic" },
                { "Quality", "Standard" }
            };
            
            Console.WriteLine($"[ConcreteProductA] 产品A已创建: {_productName}");
        }
        
        /// <summary>
        /// 执行产品A的核心操作
        /// </summary>
        /// <returns>操作结果的描述</returns>
        /// <remarks>
        /// 这个方法展示了产品A特有的操作
        /// 在实际应用中，这里可以包含产品A的具体业务逻辑
        /// </remarks>
        public string Operation()
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"产品A执行操作 - {_productName}");
            result.AppendLine($"产品类型: {_productType}");
            result.AppendLine($"当前配置: {string.Join(", ", _configuration.Select(kvp => $"{kvp.Key}={kvp.Value}"))}");
            result.AppendLine("操作状态: 成功");
            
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
        /// 获取产品的配置信息
        /// </summary>
        /// <returns>配置信息的字符串表示</returns>
        public string GetConfiguration()
        {
            return string.Join(", ", _configuration.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
        }
        
        /// <summary>
        /// 更新产品配置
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
            
            _configuration[key] = value;
            Console.WriteLine($"[ConcreteProductA] 配置已更新: {key} = {value}");
        }
        
        /// <summary>
        /// 重写ToString方法，便于调试和显示
        /// </summary>
        /// <returns>产品的字符串表示</returns>
        public override string ToString()
        {
            return $"ConcreteProductA[Name={_productName}, Type={_productType}, ConfigCount={_configuration.Count}]";
        }
    }
}
