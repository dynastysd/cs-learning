/**
 * 文件名: IProduct.cs
 * 描述: 产品接口，定义了所有产品的公共行为
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
namespace FactoryMethodDemo.Interfaces
{
    /// <summary>
    /// 产品接口，定义产品的基本操作
    /// </summary>
    /// <remarks>
    /// 这是工厂方法模式中的"产品"角色，定义了所有具体产品必须实现的行为
    /// </remarks>
    public interface IProduct
    {
        /// <summary>
        /// 执行产品的基本操作
        /// </summary>
        /// <returns>操作结果的描述</returns>
        string Operation();

        /// <summary>
        /// 获取产品的名称
        /// </summary>
        /// <returns>产品名称</returns>
        string GetName();

        /// <summary>
        /// 获取产品的类型
        /// </summary>
        /// <returns>产品类型</returns>
        string GetProductType();
    }
}
