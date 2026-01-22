using System;

/// <summary>
/// 多维矩阵示例
/// 这个类演示了如何创建多维索引器，模拟二维数组的行为
/// 支持矩阵的基本操作：赋值、访问、转置、计算等
/// </summary>
public class Matrix
{
    // 私有字段：存储矩阵数据
    private double[,] data;
    
    // 矩阵的维度
    private int rows;
    private int columns;

    /// <summary>
    /// 构造函数：创建指定大小的矩阵
    /// </summary>
    /// <param name="rows">矩阵的行数</param>
    /// <param name="columns">矩阵的列数</param>
    public Matrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("矩阵的行列数必须大于0");
        
        this.rows = rows;
        this.columns = columns;
        data = new double[rows, columns];
    }

    /// <summary>
    /// 构造函数：从二维数组初始化矩阵
    /// </summary>
    /// <param name="sourceArray">源二维数组</param>
    public Matrix(double[,] sourceArray)
    {
        if (sourceArray == null)
            throw new ArgumentNullException(nameof(sourceArray));
        
        rows = sourceArray.GetLength(0);
        columns = sourceArray.GetLength(1);
        
        if (rows == 0 || columns == 0)
            throw new ArgumentException("源数组不能为空");
        
        data = new double[rows, columns];
        
        // 复制数据
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                data[i, j] = sourceArray[i, j];
            }
        }
    }

    /// <summary>
    /// 多维索引器：通过行和列索引访问矩阵元素
    /// 
    /// 关键特点：
    /// 1. 使用多个索引参数（row, column）
    /// 2. 提供完整的边界检查
    /// 3. 支持get和set操作
    /// 4. 模拟二维数组的访问方式
    /// </summary>
    /// <param name="row">行索引（从0开始）</param>
    /// <param name="column">列索引（从0开始）</param>
    /// <returns>指定位置的矩阵元素值</returns>
    public double this[int row, int column]
    {
        get 
        {
            // 验证行索引
            if (row < 0 || row >= rows)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(row), 
                    $"行索引 {row} 超出范围。有效范围是 0 到 {rows - 1}");
            }
            
            // 验证列索引
            if (column < 0 || column >= columns)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(column), 
                    $"列索引 {column} 超出范围。有效范围是 0 到 {columns - 1}");
            }
            
            return data[row, column];
        }
        
        set 
        {
            // 验证行索引
            if (row < 0 || row >= rows)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(row), 
                    $"行索引 {row} 超出范围。有效范围是 0 到 {rows - 1}");
            }
            
            // 验证列索引
            if (column < 0 || column >= columns)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(column), 
                    $"列索引 {column} 超出范围。有效范围是 0 到 {columns - 1}");
            }
            
            data[row, column] = value;
        }
    }

    /// <summary>
    /// 一维索引器：将二维矩阵映射为一维数组访问
    /// 
    /// 演示索引器重载：
    /// 同一个类可以有多个索引器，只要参数类型或数量不同
    /// </summary>
    /// <param name="index">一维索引（按行优先顺序）</param>
    /// <returns>展开后一维数组中的值</returns>
    public double this[int index]
    {
        get 
        {
            if (index < 0 || index >= rows * columns)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。矩阵包含 {rows * columns} 个元素");
            }
            
            int row = index / columns;
            int col = index % columns;
            return data[row, col];
        }
        
        set 
        {
            if (index < 0 || index >= rows * columns)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), 
                    $"索引 {index} 超出范围。矩阵包含 {rows * columns} 个元素");
            }
            
            int row = index / columns;
            int col = index % columns;
            data[row, col] = value;
        }
    }

    /// <summary>
    /// 获取矩阵的行数（只读属性）
    /// </summary>
    public int Rows => rows;

    /// <summary>
    /// 获取矩阵的列数（只读属性）
    /// </summary>
    public int Columns => columns;

    /// <summary>
    /// 获取矩阵的元素总数（只读属性）
    /// </summary>
    public int Size => rows * columns;

    /// <summary>
    /// 矩阵转置操作
    /// </summary>
    /// <returns>转置后的新矩阵</returns>
    public Matrix Transpose()
    {
        Matrix result = new Matrix(columns, rows);
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                result[j, i] = data[i, j];
            }
        }
        
        return result;
    }

    /// <summary>
    /// 计算矩阵的迹（对角线元素的和）
    /// </summary>
    /// <returns>矩阵的迹</returns>
    public double Trace()
    {
        if (rows != columns)
            throw new InvalidOperationException("只有方阵才能计算迹");
        
        double sum = 0;
        for (int i = 0; i < rows; i++)
        {
            sum += data[i, i];
        }
        return sum;
    }

    /// <summary>
    /// 计算矩阵的 Frobenius 范数（所有元素平方和的平方根）
    /// </summary>
    /// <returns>矩阵的 Frobenius 范数</returns>
    public double FrobeniusNorm()
    {
        double sum = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                sum += data[i, j] * data[i, j];
            }
        }
        return Math.Sqrt(sum);
    }

    /// <summary>
    /// 填充矩阵的所有元素为指定值
    /// </summary>
    /// <param name="value">要填充的值</param>
    public void Fill(double value)
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                data[i, j] = value;
            }
        }
    }

    /// <summary>
    /// 重写ToString方法，便于显示矩阵
    /// </summary>
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"Matrix ({rows}x{columns}):");
        
        for (int i = 0; i < rows; i++)
        {
            sb.Append("[");
            for (int j = 0; j < columns; j++)
            {
                sb.Append(data[i, j].ToString("F2").PadLeft(8));
                if (j < columns - 1)
                    sb.Append(", ");
            }
            sb.AppendLine("]");
        }
        
        return sb.ToString();
    }
}

/// <summary>
/// 演示Matrix类使用的主程序
/// </summary>
public class MatrixDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 多维索引器示例 ===\n");

        try
        {
            // 创建一个3x4的矩阵
            Matrix matrix = new Matrix(3, 4);
            Console.WriteLine($"创建了一个 {matrix.Rows}x{matrix.Columns} 的矩阵");

            // 使用多维索引器设置元素
            Console.WriteLine("\n使用多维索引器设置矩阵元素：");
            for (int i = 0; i < matrix.Rows; i++)
            {
                for (int j = 0; j < matrix.Columns; j++)
                {
                    matrix[i, j] = i * matrix.Columns + j + 1;  // 二维索引器
                    Console.Write($"matrix[{i},{j}] = {matrix[i, j]}  ");
                }
                Console.WriteLine();
            }

            // 显示完整矩阵
            Console.WriteLine($"\n当前矩阵：\n{matrix}");

            // 使用一维索引器访问元素（按行优先顺序）
            Console.WriteLine("使用一维索引器访问元素（按行优先顺序）：");
            for (int k = 0; k < matrix.Size; k++)
            {
                Console.Write($"matrix[{k}] = {matrix[k]}  ");
                if ((k + 1) % matrix.Columns == 0)
                    Console.WriteLine();
            }

            // 演示矩阵转置
            Console.WriteLine("\n矩阵转置：");
            Matrix transposed = matrix.Transpose();
            Console.WriteLine($"转置后矩阵大小：{transposed.Rows}x{transposed.Columns}");
            Console.WriteLine(transposed);

            // 演示计算矩阵的迹（创建一个方阵）
            Console.WriteLine("创建方阵并计算迹：");
            double[,] squareData = {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };
            Matrix squareMatrix = new Matrix(squareData);
            Console.WriteLine(squareMatrix);
            Console.WriteLine($"矩阵的迹: {squareMatrix.Trace():F2}");
            Console.WriteLine($"Frobenius范数: {squareMatrix.FrobeniusNorm():F2}");

            // 演示错误处理
            Console.WriteLine("\n演示错误处理：");
            try
            {
                double value = matrix[10, 0]; // 超出范围
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
            }

            try
            {
                double value = matrix[0, 10]; // 超出范围
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
            }

            try
            {
                squareMatrix.Trace(); // 非方阵尝试计算迹
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"捕获异常：{ex.Message}");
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
这个示例演示了多维索引器的高级用法：

1. 多维索引器特点：
   - 支持多个索引参数：matrix[row, column]
   - 提供完整的边界检查
   - 可以重载索引器：同一类可以有多个不同签名的索引器

2. 索引器重载：
   - 二维索引器：matrix[i, j] - 用于访问矩阵元素
   - 一维索引器：matrix[k] - 用于将矩阵展开为一维数组

3. 应用场景：
   - 科学计算和数值分析
   - 图像处理（像素访问）
   - 游戏开发（网格系统）
   - 数据分析（表格数据）

4. 设计优势：
   - 直观的矩阵访问语法
   - 封装了内部存储细节
   - 支持多种访问方式
   - 提供了矩阵运算功能

5. 性能考虑：
   - 边界检查增加了安全性但有性能开销
   - 对于频繁访问的场景，可以考虑优化
   - 可以添加缓存机制提高性能

6. 扩展可能：
   - 支持稀疏矩阵
   - 添加矩阵运算（加法、乘法）
   - 支持不同的数据类型
   - 添加并行计算支持
*/
