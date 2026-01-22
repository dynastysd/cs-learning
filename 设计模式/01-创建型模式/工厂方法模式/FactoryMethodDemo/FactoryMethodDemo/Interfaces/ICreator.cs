/**
 * 文件名: ICreator.cs
 * 描述: 创建者接口，定义了创建产品的方法
 * 作者: 设计模式教材团队
 * 创建日期: 2025年12月23日
 * 修改日期: 2025年12月23日
 * 版本: v1.0
 */
namespace FactoryMethodDemo.Interfaces
{
    /// <summary>
    /// 创建者接口，定义创建产品的抽象方法
    /// </summary>
    /// <remarks>
    /// 这是工厂方法模式中的"创建者"角色，定义了创建产品的方法
    /// 具体创建者将实现此方法来创建具体产品
    /// </remarks>
    public interface ICreator
    {
        /// <summary>
        /// 工厂方法：创建产品
        /// </summary>
        /// <returns>创建的产品实例</returns>
        /// <exception cref="InvalidOperationException">当创建产品失败时抛出</exception>
        IProduct FactoryMethod();

        /// <summary>
        /// 使用工厂方法创建的产品执行一些操作
        /// </summary>
        /// <returns>操作结果的描述</returns>
        string SomeOperation();

        /// <summary>
        /// 获取创建者的名称
        /// </summary>
        /// <returns>创建者名称</returns>
        string GetCreatorName();
    }
}
