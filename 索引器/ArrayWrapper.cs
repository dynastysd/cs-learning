using System;

/// <summary>
/// 简单数组包装器示例
/// 这个类演示了如何创建基本的索引器，用于包装一个整数数组
/// </summary>
public class ArrayWrapper
{
    // 私有字段：存储实际的数组数据
    private int[] data;

    /// <summary>
    /// 构造函数：初始化数组包装器并指定数组大小
    /// </summary>
    /// <param name="size">数组的大小</param>
    public ArrayWrapper(int size)
    {
        // 验证数组大小是否为正数
        if (size <= 0)
            throw new ArgumentException("数组大小必须大于0", nameof(size));
        
        // 创建指定大小的数组
        data = new int[size];
    }

    /// <summary>
    /// 索引器：允许使用数组语法访问元素
    /// 
    /// 关键点：
    /// 1. 使用 this 关键字定义索引器
    /// 2. 索引参数可以是任何类型（这里使用 int）
    /// 3. get 访问器返回值
    /// 4. set 访问器设置值（包含 value 关键字）
    /// </summary>
    /// <param name="index">要访问的数组索引</param>
    /// <returns>指定索引处的整数值</returns>
    public int this[int index]
    {
        // get 访问器：当读取元素时执行
        get 
        {
            // 验证索引是否在有效范围内
            if (index < 0 || index >= data.Length)
            {
                // 抛出异常，提供有意义的错误信息
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。有效范围是 0 到 {data.Length - 1}");
            }
            
            // 返回指定索引处的值
            return data[index];
        }
        
        // set 访问器：当设置元素时执行
        set 
        {
            // 验证索引是否在有效范围内
            if (index < 0 || index >= data.Length)
            {
                // 抛出异常，提供有意义的错误信息
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。有效范围是 0 到 {data.Length - 1}");
            }
            
            // 设置指定索引处的值
            // value 关键字表示set访问器接收到的值
            data[index] = value;
        }
    }

    /// <summary>
    /// 获取数组的长度（只读属性）
    /// </summary>
    public int Length => data.Length;

    /// <summary>
    /// 重写ToString方法，便于显示数组内容
    /// </summary>
    public override string ToString()
    {
        return $"ArrayWrapper [{string.Join(", ", data)}]";
    }
}

/// <summary>
/// 演示ArrayWrapper类使用的主程序
/// </summary>
public class ArrayWrapperDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 简单数组包装器示例 ===\n");

        try
        {
            // 创建一个大小为5的数组包装器
            ArrayWrapper wrapper = new ArrayWrapper(5);
            Console.WriteLine($"创建了一个大小为{wrapper.Length}的数组包装器");

            // 使用索引器设置元素
            Console.WriteLine("\n设置元素值：");
            for (int i = 0; i < wrapper.Length; i++)
            {
                wrapper[i] = i * 10;  // 设置索引器
                Console.WriteLine($"wrapper[{i}] = {wrapper[i]}");
            }

            // 显示当前数组内容
            Console.WriteLine($"\n当前数组内容：{wrapper}");

            // 演示错误处理：访问超出范围的索引
            Console.WriteLine("\n尝试访问超出范围的索引：");
            try
            {
                Console.WriteLine($"尝试访问 wrapper[10] = {wrapper[10]}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
            }

            // 演示索引器的便利性：可以直接像数组一样使用
            Console.WriteLine("\n使用索引器读取元素：");
            for (int i = 0; i < wrapper.Length; i++)
            {
                int value = wrapper[i];  // 读取索引器
                Console.WriteLine($"第{i}个元素的值是：{value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"程序执行出错：{ex.Message}");
        }

        Console.WriteLine("\n=== 示例结束 ===");
    }
}

/* 
使用说明：
这个示例演示了索引器的基本用法：

1. 索引器定义：
   public int this[int index] { get { ... } set { ... } }

2. 使用方式：
   ArrayWrapper wrapper = new ArrayWrapper(5);
   wrapper[0] = 10;    // 设置元素
   int value = wrapper[0];  // 读取元素

3. 优势：
   - 提供数组式的访问语法
   - 可以在get/set中添加验证逻辑
   - 封装了内部数组的实现细节
   - 提供了更好的错误处理

4. 关键点：
   - 使用this关键字定义索引器
   - 可以有get和set访问器
   - 可以添加参数验证
   - 可以抛出异常处理错误情况
*/
