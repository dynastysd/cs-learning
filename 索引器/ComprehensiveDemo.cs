using System;

/// <summary>
/// C#索引器完整教程综合演示程序
/// 这个程序演示了所有创建的索引器示例类的综合应用
/// 展示索引器在不同场景下的实际用法和最佳实践
/// </summary>
public class ComprehensiveDemo
{
    public static void Main()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                C#索引器完整教程综合演示程序                    ║");
        Console.WriteLine("║                                                              ║");
        Console.WriteLine("║  本程序将演示：                                              ║");
        Console.WriteLine("║  • 基础索引器应用                                            ║");
        Console.WriteLine("║  • 高级索引器技术                                            ║");
        Console.WriteLine("║  • 实际项目场景                                              ║");
        Console.WriteLine("║  • 索引器最佳实践                                            ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        try
        {
            // 1. 基础索引器演示
            DemoBasicIndexers();
            
            // 2. 高级索引器演示
            DemoAdvancedIndexers();
            
            // 3. 实际应用场景演示
            DemoRealWorldScenarios();
            
            // 4. 索引器最佳实践演示
            DemoBestPractices();
            
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    演示程序执行完成                           ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║  总结：                                                      ║");
            Console.WriteLine("║  ✓ 掌握了索引器的基本概念和语法                              ║");
            Console.WriteLine("║  ✓ 学会了各种类型的索引器实现                                ║");
            Console.WriteLine("║  ✓ 了解了索引器在实际项目中的应用                            ║");
            Console.WriteLine("║  ✓ 掌握了索引器设计的最佳实践                                ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ 程序执行出错: {ex.Message}");
        }
    }

    /// <summary>
    /// 演示基础索引器应用
    /// </summary>
    private static void DemoBasicIndexers()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    第一部分：基础索引器应用                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        
        // 演示ArrayWrapper
        Console.WriteLine("\n📊 ArrayWrapper - 简单数组包装器：");
        var arrayWrapper = new ArrayWrapper.ArrayWrapper(5);
        for (int i = 0; i < arrayWrapper.Length; i++)
        {
            arrayWrapper[i] = i * 10;
        }
        Console.WriteLine($"   创建数组: {arrayWrapper}");
        Console.WriteLine($"   访问元素: arrayWrapper[2] = {arrayWrapper[2]}");
        
        // 演示StringCollection
        Console.WriteLine("\n📝 StringCollection - 字符串集合：");
        var stringCollection = new StringCollection.StringCollection();
        stringCollection.Add("基础教程");
        stringCollection.Add("高级应用");
        stringCollection.Add("实战项目");
        
        // 使用整数索引器
        Console.WriteLine("   整数索引访问:");
        for (int i = 0; i < stringCollection.Count; i++)
        {
            Console.WriteLine($"   [{i}] = {stringCollection[i]}");
        }
        
        // 使用字符串索引器
        stringCollection["主题"] = "C#索引器教程";
        stringCollection["难度"] = "中级";
        Console.WriteLine("   字符串索引访问:");
        Console.WriteLine($"   主题: {stringCollection["主题"]}");
        Console.WriteLine($"   难度: {stringCollection["难度"]}");
    }

    /// <summary>
    /// 演示高级索引器技术
    /// </summary>
    private static void DemoAdvancedIndexers()
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    第二部分：高级索引器技术                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        
        // 演示Matrix - 多维索引器
        Console.WriteLine("\n🔢 Matrix - 多维矩阵索引器：");
        double[,] matrixData = {
            {1.1, 2.2, 3.3},
            {4.4, 5.5, 6.6},
            {7.7, 8.8, 9.9}
        };
        var matrix = new Matrix.Matrix(matrixData);
        Console.WriteLine("   创建3x3矩阵:");
        Console.Write(matrix);
        
        Console.WriteLine("   使用多维索引访问:");
        Console.WriteLine($"   matrix[1,1] = {matrix[1, 1]}");
        Console.WriteLine($"   matrix[0,2] = {matrix[0, 2]}");
        
        Console.WriteLine("   使用一维索引访问:");
        Console.WriteLine($"   matrix[4] = {matrix[4]} (对应matrix[1,1])");
        
        // 演示ReadOnlyData - 只读索引器
        Console.WriteLine("\n🔒 ReadOnlyData - 只读数据访问：");
        var configData = new System.Collections.Generic.Dictionary<string, string>
        {
            ["app_name"] = "索引器教程",
            ["version"] = "1.0.0",
            ["author"] = "C#教学团队"
        };
        string[] categories = { "应用", "版本", "作者" };
        int[] priorities = { 1, 2, 3 };
        
        var readOnlyData = new ReadOnlyData.ReadOnlyData(configData, categories, priorities);
        Console.WriteLine("   只读配置数据:");
        Console.WriteLine($"   应用名称: {readOnlyData["app_name"]}");
        Console.WriteLine($"   版本信息: {readOnlyData["version"]}");
        Console.WriteLine($"   作者信息: {readOnlyData["author"]}");
        
        Console.WriteLine("   类别数组访问:");
        for (int i = 0; i < readOnlyData.CategoryCount; i++)
        {
            Console.WriteLine($"   类别[{i}] = {readOnlyData[i]}");
        }
        
        // 演示DynamicData - 动态索引器
        Console.WriteLine("\n⚡ DynamicData - 动态数据索引器：");
        var dynamicData = new DynamicData.DynamicData();
        
        // 泛型索引器使用
        dynamicData.SetValue("用户姓名", "张三");
        dynamicData.SetValue("用户年龄", 28);
        dynamicData.SetValue("是否激活", true);
        
        Console.WriteLine("   泛型索引器访问:");
        string userName = dynamicData.GetValue<string>("用户姓名");
        int userAge = dynamicData.GetValue<int>("用户年龄");
        bool isActive = dynamicData.GetValue<bool>("是否激活");
        
        Console.WriteLine($"   用户姓名: {userName}");
        Console.WriteLine($"   用户年龄: {userAge}");
        Console.WriteLine($"   是否激活: {isActive}");
        
        // 字符串索引器使用
        dynamicData["最后登录"] = DateTime.Now.AddDays(-1);
        dynamicData["登录IP"] = "192.168.1.100";
        
        Console.WriteLine("   字符串索引器访问:");
        Console.WriteLine($"   最后登录: {dynamicData["最后登录"]}");
        Console.WriteLine($"   登录IP: {dynamicData["登录IP"]}");
    }

    /// <summary>
    /// 演示实际应用场景
    /// </summary>
    private static void DemoRealWorldScenarios()
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    第三部分：实际应用场景                     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        
        // 演示ConfigManager - 配置文件管理
        Console.WriteLine("\n⚙️  ConfigManager - 配置文件管理器：");
        var configManager = new ConfigManager.ConfigManager();
        
        // 订阅配置变更事件
        configManager.ConfigChanged += (sender, e) =>
        {
            Console.WriteLine($"   🔄 配置变更: {e.Key} = '{e.NewValue}'");
        };
        
        Console.WriteLine("   系统配置:");
        Console.WriteLine($"   应用名称: {configManager["app.name"]}");
        Console.WriteLine($"   数据库主机: {configManager["database.host"]}");
        Console.WriteLine($"   调试模式: {configManager["app.debug"]}");
        
        // 修改配置
        Console.WriteLine("\n   修改配置（触发事件）:");
        configManager["app.debug"] = "false";
        configManager.SetValue("app.max_connections", 200);
        
        // 环境特定配置
        Console.WriteLine("\n   环境特定配置:");
        configManager["development", "api.timeout"] = "10000";
        configManager["production", "api.timeout"] = "30000";
        
        Console.WriteLine($"   开发环境API超时: {configManager["development", "api.timeout"]}");
        Console.WriteLine($"   生产环境API超时: {configManager["production", "api.timeout"]}");
        
        // 演示MemoryDB - 内存数据库
        Console.WriteLine("\n🗄️  MemoryDB - 内存数据库：");
        var db = new MemoryDB.MemoryDB("TutorialDB");
        
        // 创建用户表
        Console.WriteLine("   创建用户表:");
        var usersTable = db.CreateTable("users",
            ("id", typeof(int)),
            ("name", typeof(string)),
            ("role", typeof(string)),
            ("score", typeof(double)));
        
        // 插入测试数据
        Console.WriteLine("   插入用户数据:");
        usersTable.InsertRow(new System.Collections.Generic.Dictionary<string, object>
        {
            ["id"] = 1, ["name"] = "张三", ["role"] = "管理员", ["score"] = 95.5
        });
        usersTable.InsertRow(new System.Collections.Generic.Dictionary<string, object>
        {
            ["id"] = 2, ["name"] = "李四", ["role"] = "用户", ["score"] = 87.3
        });
        usersTable.InsertRow(new System.Collections.Generic.Dictionary<string, object>
        {
            ["id"] = 3, ["name"] = "王五", ["role"] = "用户", ["score"] = 92.1
        });
        
        // 使用索引器查询数据
        Console.WriteLine("   使用索引器查询:");
        Console.WriteLine($"   表信息: {db["users"].Rows.Count} 行, {db["users"].Columns.Count} 列");
        
        var admins = db["users", "role=管理员"];
        Console.WriteLine($"   管理员用户: {admins.Count} 人");
        if (admins.Count > 0)
        {
            Console.WriteLine($"     {admins[0]["name"]} - 得分: {admins[0]["score"]}");
        }
        
        var highScoreUsers = db["users", "score>90"];
        Console.WriteLine($"   高分用户(>90分): {highScoreUsers.Count} 人");
        foreach (var user in highScoreUsers)
        {
            Console.WriteLine($"     {user["name"]} - 得分: {user["score"]}");
        }
    }

    /// <summary>
    /// 演示索引器最佳实践
    /// </summary>
    private static void DemoBestPractices()
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    第四部分：索引器最佳实践                   ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        
        Console.WriteLine("\n✅ 索引器设计最佳实践:");
        
        // 1. 参数验证
        Console.WriteLine("\n1️⃣  参数验证和边界检查:");
        try
        {
            var arrayWrapper = new ArrayWrapper.ArrayWrapper(3);
            // 这里会抛出异常，演示边界检查
            var value = arrayWrapper[10]; 
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"   ✓ 正确的边界检查: {ex.Message.Split('。')[0]}");
        }
        
        // 2. 异常处理
        Console.WriteLine("\n2️⃣  完善的异常处理:");
        try
        {
            var configManager = new ConfigManager.ConfigManager();
            // 类型不匹配演示
            var invalidValue = configManager.GetValue<int>("app.name");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"   ✓ 类型转换异常处理: {ex.Message.Split('，')[0]}");
        }
        
        // 3. 性能考虑
        Console.WriteLine("\n3️⃣  性能优化考虑:");
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        // 大量数据操作演示
        var matrix = new Matrix.Matrix(100, 100);
        for (int i = 0; i < 100; i++)
        {
            for (int j = 0; j < 100; j++)
            {
                matrix[i, j] = i * 100 + j;
            }
        }
        
        stopwatch.Stop();
        Console.WriteLine($"   ✓ 高效的矩阵操作: 100x100矩阵填充用时 {stopwatch.ElapsedMilliseconds}ms");
        
        // 4. 线程安全
        Console.WriteLine("\n4️⃣  线程安全考虑:");
        Console.WriteLine("   ✓ 只读索引器天然线程安全");
        Console.WriteLine("   ✓ 使用readonly字段保护内部数据");
        Console.WriteLine("   ✓ 考虑在set访问器中添加线程同步");
        
        // 5. 文档和注释
        Console.WriteLine("\n5️⃣  完整的文档和注释:");
        Console.WriteLine("   ✓ XML文档注释说明每个参数的用途");
        Console.WriteLine("   ✓ 代码内注释解释关键逻辑");
        Console.WriteLine("   ✓ 使用说明指导正确使用方式");
        
        // 6. 设计原则
        Console.WriteLine("\n6️⃣  良好的设计原则:");
        Console.WriteLine("   ✓ 单一职责：每个索引器专注特定功能");
        Console.WriteLine("   ✓ 开闭原则：对扩展开放，对修改封闭");
        Console.WriteLine("   ✓ 接口隔离：提供清晰的访问接口");
        Console.WriteLine("   ✓ 依赖倒置：依赖抽象而非具体实现");
    }
}

/* 
综合演示程序说明：

这个综合演示程序整合了所有之前创建的索引器示例，展示了：

1. 基础应用：
   - ArrayWrapper: 数组包装器的简单应用
   - StringCollection: 多重索引器的实际使用

2. 高级技术：
   - Matrix: 多维索引器的矩阵运算应用
   - ReadOnlyData: 只读索引器的安全访问
   - DynamicData: 动态索引器的灵活数据处理

3. 实际场景：
   - ConfigManager: 生产级别的配置管理系统
   - MemoryDB: 实用级别的内存数据库实现

4. 最佳实践：
   - 参数验证和边界检查
   - 异常处理和错误恢复
   - 性能优化和线程安全
   - 文档注释和设计原则

通过这个综合演示，开发者可以：
- 理解索引器的各种应用场景
- 掌握索引器设计的最佳实践
- 学会在实际项目中正确使用索引器
- 了解索引器的性能和安全考虑

这是一个完整的索引器学习路径，从基础概念到实际应用，
从简单示例到复杂系统，全面展示了C#索引器的强大功能。
*/
