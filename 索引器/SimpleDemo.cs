using System;

/// <summary>
/// C#索引器完整教程简化演示程序
/// 演示各种索引器类型的基本用法
/// </summary>
public class SimpleDemo
{
    public static void Main()
    {
        Console.WriteLine("=== C#索引器完整教程简化演示 ===\n");
        
        try
        {
            // 演示基础索引器 - ArrayWrapper
            Console.WriteLine("1. 基础索引器演示 - ArrayWrapper:");
            DemoArrayWrapper();
            
            // 演示高级索引器 - Matrix
            Console.WriteLine("\n2. 高级索引器演示 - Matrix:");
            DemoMatrix();
            
            // 演示实际应用 - ConfigManager
            Console.WriteLine("\n3. 实际应用演示 - ConfigManager:");
            DemoConfigManager();
            
            Console.WriteLine("\n=== 演示完成 ===");
            Console.WriteLine("✅ 所有示例都成功运行！");
            Console.WriteLine("📚 完整的教程请查看 README.md 文件");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ 程序执行出错: {ex.Message}");
        }
    }

    /// <summary>
    /// 演示ArrayWrapper索引器
    /// </summary>
    private static void DemoArrayWrapper()
    {
        // 创建数组包装器
        var wrapper = new ArrayWrapper(5);
        Console.WriteLine($"   创建大小为{wrapper.Length}的数组包装器");
        
        // 使用索引器设置元素
        for (int i = 0; i < wrapper.Length; i++)
        {
            wrapper[i] = i * 10;
        }
        
        // 使用索引器读取元素
        Console.WriteLine("   数组内容: " + wrapper);
        Console.WriteLine($"   索引器访问 wrapper[2] = {wrapper[2]}");
        
        // 演示错误处理
        try
        {
            var value = wrapper[10]; // 超出范围
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"   ✓ 边界检查: {ex.Message.Split('。')[0]}");
        }
    }

    /// <summary>
    /// 演示Matrix多维索引器
    /// </summary>
    private static void DemoMatrix()
    {
        // 创建3x3矩阵
        double[,] matrixData = {
            {1.1, 2.2, 3.3},
            {4.4, 5.5, 6.6},
            {7.7, 8.8, 9.9}
        };
        var matrix = new Matrix(matrixData);
        Console.WriteLine("   创建3x3矩阵");
        
        // 使用多维索引器
        Console.WriteLine($"   多维访问 matrix[1,1] = {matrix[1, 1]}");
        Console.WriteLine($"   多维访问 matrix[0,2] = {matrix[0, 2]}");
        
        // 使用一维索引器
        Console.WriteLine($"   一维访问 matrix[4] = {matrix[4]} (对应matrix[1,1])");
    }

    /// <summary>
    /// 演示ConfigManager索引器
    /// </summary>
    private static void DemoConfigManager()
    {
        // 创建配置管理器
        var configManager = new ConfigManager();
        Console.WriteLine("   创建配置管理器");
        
        // 访问配置
        Console.WriteLine($"   应用名称: {configManager["app.name"]}");
        Console.WriteLine($"   数据库主机: {configManager["database.host"]}");
        Console.WriteLine($"   调试模式: {configManager["app.debug"]}");
        
        // 修改配置
        configManager["app.debug"] = "false";
        Console.WriteLine("   ✓ 配置修改成功");
        
        // 使用泛型索引器
        int maxConnections = configManager.GetValue<int>("app.max_connections");
        Console.WriteLine($"   泛型访问 最大连接数: {maxConnections}");
    }
}

/// <summary>
/// 简化的ArrayWrapper类（移除演示代码）
/// </summary>
public class ArrayWrapper
{
    private int[] data;
    
    public ArrayWrapper(int size)
    {
        if (size <= 0)
            throw new ArgumentException("数组大小必须大于0", nameof(size));
        data = new int[size];
    }
    
    public int this[int index]
    {
        get 
        {
            if (index < 0 || index >= data.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            return data[index];
        }
        set 
        {
            if (index < 0 || index >= data.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            data[index] = value;
        }
    }
    
    public int Length => data.Length;
    
    public override string ToString()
    {
        return $"ArrayWrapper [{string.Join(", ", data)}]";
    }
}

/// <summary>
/// 简化的Matrix类（移除演示代码）
/// </summary>
public class Matrix
{
    private double[,] data;
    private int rows;
    private int columns;
    
    public Matrix(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("矩阵的行列数必须大于0");
        
        this.rows = rows;
        this.columns = columns;
        data = new double[rows, columns];
    }
    
    public Matrix(double[,] sourceArray)
    {
        if (sourceArray == null)
            throw new ArgumentNullException(nameof(sourceArray));
        
        rows = sourceArray.GetLength(0);
        columns = sourceArray.GetLength(1);
        
        if (rows == 0 || columns == 0)
            throw new ArgumentException("源数组不能为空");
        
        data = new double[rows, columns];
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                data[i, j] = sourceArray[i, j];
            }
        }
    }
    
    public double this[int row, int column]
    {
        get 
        {
            if (row < 0 || row >= rows)
                throw new ArgumentOutOfRangeException(nameof(row));
            if (column < 0 || column >= columns)
                throw new ArgumentOutOfRangeException(nameof(column));
            return data[row, column];
        }
        set 
        {
            if (row < 0 || row >= rows)
                throw new ArgumentOutOfRangeException(nameof(row));
            if (column < 0 || column >= columns)
                throw new ArgumentOutOfRangeException(nameof(column));
            data[row, column] = value;
        }
    }
    
    public double this[int index]
    {
        get 
        {
            if (index < 0 || index >= rows * columns)
                throw new ArgumentOutOfRangeException(nameof(index));
            
            int row = index / columns;
            int col = index % columns;
            return data[row, col];
        }
        set 
        {
            if (index < 0 || index >= rows * columns)
                throw new ArgumentOutOfRangeException(nameof(index));
            
            int row = index / columns;
            int col = index % columns;
            data[row, col] = value;
        }
    }
}

/// <summary>
/// 简化的ConfigManager类（移除演示代码）
/// </summary>
public class ConfigManager
{
    private Dictionary<string, string> rawData;
    
    public ConfigManager()
    {
        rawData = new Dictionary<string, string>();
        LoadDefaultConfigs();
    }
    
    private void LoadDefaultConfigs()
    {
        this["app.name"] = "索引器教程";
        this["database.host"] = "localhost";
        this["app.debug"] = "true";
        this["app.max_connections"] = "100";
    }
    
    public string this[string key]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("配置键不能为空或空白", nameof(key));
            
            return rawData.TryGetValue(key, out string value) ? value : null;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("配置键不能为空或空白", nameof(key));
            
            rawData[key] = value ?? string.Empty;
        }
    }
    
    public T GetValue<T>(string key)
    {
        string stringValue = this[key];
        if (stringValue == null)
            return default(T);
        
        try
        {
            Type underlyingType = Nullable.GetUnderlyingType(typeof(T));
            if (underlyingType != null)
                return (T)Convert.ChangeType(stringValue, underlyingType);
            
            return (T)Convert.ChangeType(stringValue, typeof(T));
        }
        catch (Exception ex) when (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
        {
            throw new InvalidOperationException($"无法将配置项 '{key}' 的值 '{stringValue}' 转换为类型 {typeof(T).Name}", ex);
        }
    }
}
