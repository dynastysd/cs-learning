using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 简单的内存数据库示例
/// 这个类演示了如何使用索引器创建一个简化版本的内存数据库
/// 支持表、行、列的索引访问，模拟SQL查询的基本操作
/// </summary>
public class MemoryDB
{
    // 数据库存储：表名 -> 表数据
    private Dictionary<string, Table> tables;
    
    // 数据库元数据
    private DatabaseMetadata metadata;

    /// <summary>
    /// 表结构类
    /// </summary>
    public class Table
    {
        // 表名
        public string Name { get; set; }
        
        // 列定义
        public List<string> Columns { get; set; }
        
        // 行数据：每行是一个字典，键为列名，值为该列的值
        public List<Dictionary<string, object>> Rows { get; set; }
        
        // 表索引：用于加速查询
        private Dictionary<string, Dictionary<object, List<int>>> columnIndexes;

        public Table(string name)
        {
            Name = name;
            Columns = new List<string>();
            Rows = new List<Dictionary<string, object>>();
            columnIndexes = new Dictionary<string, Dictionary<object, List<int>>>();
        }

        /// <summary>
        /// 添加列
        /// </summary>
        /// <param name="columnName">列名</param>
        /// <param name="columnType">列类型</param>
        public void AddColumn(string columnName, Type columnType)
        {
            if (Columns.Contains(columnName))
                throw new ArgumentException($"列 '{columnName}' 已存在");
            
            Columns.Add(columnName);
            
            // 为新列创建索引
            columnIndexes[columnName] = new Dictionary<object, List<int>>();
            
            // 为现有行的空值建立索引
            for (int i = 0; i < Rows.Count; i++)
            {
                if (!Rows[i].ContainsKey(columnName))
                    Rows[i][columnName] = null;
                
                object value = Rows[i][columnName];
                if (!columnIndexes[columnName].ContainsKey(value))
                    columnIndexes[columnName][value] = new List<int>();
                columnIndexes[columnName][value].Add(i);
            }
        }

        /// <summary>
        /// 插入新行
        /// </summary>
        /// <param name="rowData">行数据</param>
        /// <returns>新行的索引</returns>
        public int InsertRow(Dictionary<string, object> rowData)
        {
            // 验证列完整性
            foreach (string column in Columns)
            {
                if (!rowData.ContainsKey(column))
                    rowData[column] = null;
            }
            
            int rowIndex = Rows.Count;
            Rows.Add(new Dictionary<string, object>(rowData));
            
            // 更新索引
            foreach (var kvp in rowData)
            {
                if (columnIndexes.ContainsKey(kvp.Key))
                {
                    object value = kvp.Value;
                    if (!columnIndexes[kvp.Key].ContainsKey(value))
                        columnIndexes[kvp.Key][value] = new List<int>();
                    columnIndexes[kvp.Key][value].Add(rowIndex);
                }
            }
            
            return rowIndex;
        }

        /// <summary>
        /// 按列值查找行索引
        /// </summary>
        /// <param name="columnName">列名</param>
        /// <param name="value">要查找的值</param>
        /// <returns>匹配的行索引列表</returns>
        public List<int> FindRowsByColumnValue(string columnName, object value)
        {
            if (!columnIndexes.ContainsKey(columnName))
                return new List<int>();
            
            return columnIndexes[columnName].ContainsKey(value) 
                ? new List<int>(columnIndexes[columnName][value]) 
                : new List<int>();
        }

        /// <summary>
        /// 获取表统计信息
        /// </summary>
        public TableStatistics GetStatistics()
        {
            return new TableStatistics
            {
                Name = Name,
                RowCount = Rows.Count,
                ColumnCount = Columns.Count,
                ColumnNames = new List<string>(Columns)
            };
        }
    }

    /// <summary>
    /// 表统计信息
    /// </summary>
    public class TableStatistics
    {
        public string Name { get; set; }
        public int RowCount { get; set; }
        public int ColumnCount { get; set; }
        public List<string> ColumnNames { get; set; }
    }

    /// <summary>
    /// 数据库元数据
    /// </summary>
    public class DatabaseMetadata
    {
        public string Name { get; set; }
        public DateTime Created { get; set; }
        public DateTime LastModified { get; set; }
        public int TableCount => tables?.Count ?? 0;
    }

    /// <summary>
    /// 数据库异常
    /// </summary>
    public class DatabaseException : Exception
    {
        public DatabaseException(string message) : base(message) { }
        public DatabaseException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// 构造函数：初始化内存数据库
    /// </summary>
    public MemoryDB(string databaseName = "MemoryDB")
    {
        tables = new Dictionary<string, Table>();
        metadata = new DatabaseMetadata
        {
            Name = databaseName,
            Created = DateTime.Now,
            LastModified = DateTime.Now
        };
    }

    /// <summary>
    /// 表索引器：通过表名访问表
    /// 
    /// 特点：
    /// 1. 支持动态创建表
    /// 2. 提供表级别的索引访问
    /// 3. 自动管理表生命周期
    /// 4. 支持表的存在性检查
    /// </summary>
    /// <param name="tableName">表名</param>
    /// <returns>指定名称的表对象</returns>
    public Table this[string tableName]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("表名不能为空或空白", nameof(tableName));
            
            if (!tables.ContainsKey(tableName))
            {
                throw new DatabaseException($"表 '{tableName}' 不存在");
            }
            
            return tables[tableName];
        }
        
        set
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("表名不能为空或空白", nameof(tableName));
            
            if (value == null)
                throw new ArgumentNullException(nameof(value));
            
            value.Name = tableName;
            tables[tableName] = value;
            metadata.LastModified = DateTime.Now;
        }
    }

    /// <summary>
    /// 双索引器：支持表名和条件查询
    /// </summary>
    /// <param name="tableName">表名</param>
    /// <param name="condition">查询条件</param>
    /// <returns>符合条件的行集合</returns>
    public List<Dictionary<string, object>> this[string tableName, string condition]
    {
        get
        {
            if (!tables.ContainsKey(tableName))
                throw new DatabaseException($"表 '{tableName}' 不存在");
            
            var table = tables[tableName];
            
            // 简单的条件解析：column=value 格式
            if (string.IsNullOrWhiteSpace(condition))
                return new List<Dictionary<string, object>>(table.Rows);
            
            var result = ParseCondition(table, condition);
            return result;
        }
    }

    /// <summary>
    /// 泛型索引器：支持类型安全的数据访问
    /// </summary>
    /// <typeparam name="T">要返回的数据类型</typeparam>
    /// <param name="query">查询表达式</param>
    /// <returns>查询结果</returns>
    public List<T> Query<T>(string query)
    {
        // 简化的查询解析器
        // 格式：tableName.columnName=value
        var parts = query.Split('.');
        if (parts.Length != 2)
            throw new ArgumentException("查询格式不正确，应为 'tableName.columnName=value'");
        
        string[] keyValue = parts[1].Split('=');
        if (keyValue.Length != 2)
            throw new ArgumentException("查询条件格式不正确");
        
        string tableName = parts[0];
        string columnName = keyValue[0];
        string valueString = keyValue[1];
        
        if (!tables.ContainsKey(tableName))
            throw new DatabaseException($"表 '{tableName}' 不存在");
        
        var table = tables[tableName];
        if (!table.Columns.Contains(columnName))
            throw new DatabaseException($"列 '{columnName}' 不存在");
        
        // 查找匹配的行
        var matchingRows = new List<Dictionary<string, object>>();
        foreach (var row in table.Rows)
        {
            if (row.ContainsKey(columnName) && 
                row[columnName]?.ToString() == valueString)
            {
                matchingRows.Add(row);
            }
        }
        
        // 尝试转换结果为指定类型
        try
        {
            if (typeof(T) == typeof(Dictionary<string, object>))
                return matchingRows as List<T>;
            else if (typeof(T) == typeof(string))
                return matchingRows.Select(r => (T)(object)r.ToString()) as List<T>;
            else
                return new List<T>(); // 不支持的类型
        }
        catch
        {
            return new List<T>();
        }
    }

    /// <summary>
    /// 创建新表
    /// </summary>
    /// <param name="tableName">表名</param>
    /// <param name="columns">列定义</param>
    /// <returns>创建的表对象</returns>
    public Table CreateTable(string tableName, params (string name, Type type)[] columns)
    {
        if (string.IsNullOrWhiteSpace(tableName))
            throw new ArgumentException("表名不能为空或空白", nameof(tableName));
        
        if (tables.ContainsKey(tableName))
            throw new DatabaseException($"表 '{tableName}' 已存在");
        
        var table = new Table(tableName);
        
        foreach (var (name, type) in columns)
        {
            table.AddColumn(name, type);
        }
        
        tables[tableName] = table;
        metadata.LastModified = DateTime.Now;
        
        return table;
    }

    /// <summary>
    /// 删除表
    /// </summary>
    /// <param name="tableName">表名</param>
    public void DropTable(string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName))
            throw new ArgumentException("表名不能为空或空白", nameof(tableName));
        
        if (!tables.ContainsKey(tableName))
            throw new DatabaseException($"表 '{tableName}' 不存在");
        
        tables.Remove(tableName);
        metadata.LastModified = DateTime.Now;
    }

    /// <summary>
    /// 解析查询条件
    /// </summary>
    /// <param name="table">要查询的表</param>
    /// <param name="condition">查询条件</param>
    /// <returns>符合条件的行</returns>
    private List<Dictionary<string, object>> ParseCondition(Table table, string condition)
    {
        var result = new List<Dictionary<string, object>>();
        
        // 支持简单条件：column=value 或 column>value 或 column<value
        string[] operators = { "=", ">", "<", ">=", "<=", "!=" };
        
        foreach (string op in operators)
        {
            int opIndex = condition.IndexOf(op);
            if (opIndex > 0)
            {
                string columnName = condition.Substring(0, opIndex).Trim();
                string valueString = condition.Substring(opIndex + op.Length).Trim();
                
                if (!table.Columns.Contains(columnName))
                    return result;
                
                foreach (var row in table.Rows)
                {
                    if (row.ContainsKey(columnName))
                    {
                        object cellValue = row[columnName];
                        
                        if (CompareValues(cellValue, valueString, op))
                        {
                            result.Add(row);
                        }
                    }
                }
                
                return result;
            }
        }
        
        // 如果没有找到操作符，视为简单相等查询
        string[] equalParts = condition.Split('=');
        if (equalParts.Length == 2)
        {
            string columnName = equalParts[0].Trim();
            string valueString = equalParts[1].Trim();
            
            if (table.Columns.Contains(columnName))
            {
                var rowIndices = table.FindRowsByColumnValue(columnName, valueString);
                result.AddRange(rowIndices.Select(i => table.Rows[i]));
            }
        }
        
        return result;
    }

    /// <summary>
    /// 比较值
    /// </summary>
    private bool CompareValues(object cellValue, string valueString, string op)
    {
        try
        {
            // 尝试数值比较
            if (double.TryParse(valueString, out double numericValue))
            {
                if (cellValue is IComparable comparable)
                {
                    int compareResult = comparable.CompareTo(numericValue);
                    
                    return op switch
                    {
                        "=" => compareResult == 0,
                        ">" => compareResult > 0,
                        "<" => compareResult < 0,
                        ">=" => compareResult >= 0,
                        "<=" => compareResult <= 0,
                        "!=" => compareResult != 0,
                        _ => false
                    };
                }
            }
            
            // 字符串比较
            string stringValue = cellValue?.ToString() ?? "";
            return op switch
            {
                "=" => stringValue == valueString,
                "!=" => stringValue != valueString,
                _ => false // 对于其他操作符，不支持字符串比较
            };
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 检查表是否存在
    /// </summary>
    /// <param name="tableName">表名</param>
    /// <returns>如果存在返回true，否则返回false</returns>
    public bool TableExists(string tableName)
    {
        return tables.ContainsKey(tableName);
    }

    /// <summary>
    /// 获取所有表名
    /// </summary>
    public IReadOnlyCollection<string> GetTableNames()
    {
        return tables.Keys.ToList().AsReadOnly();
    }

    /// <summary>
    /// 获取数据库统计信息
    /// </summary>
    public string GetStatistics()
    {
        int totalRows = tables.Values.Sum(t => t.Rows.Count);
        int totalColumns = tables.Values.Sum(t => t.Columns.Count);
        
        return $"数据库统计:\n" +
               $"  数据库名称: {metadata.Name}\n" +
               $"  创建时间: {metadata.Created:yyyy-MM-dd HH:mm:ss}\n" +
               $"  最后修改: {metadata.LastModified:yyyy-MM-dd HH:mm:ss}\n" +
               $"  表数量: {tables.Count}\n" +
               $"  总行数: {totalRows}\n" +
               $"  总列数: {totalColumns}";
    }

    /// <summary>
    /// 获取所有表的统计信息
    /// </summary>
    public List<TableStatistics> GetTableStatistics()
    {
        return tables.Values.Select(t => t.GetStatistics()).ToList();
    }

    /// <summary>
    /// 重写ToString方法
    /// </summary>
    public override string ToString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"数据库: {metadata.Name}");
        sb.AppendLine($"表数量: {tables.Count}");
        
        foreach (var kvp in tables)
        {
            var table = kvp.Value;
            sb.AppendLine($"\n表 '{table.Name}' ({table.Rows.Count} 行, {table.Columns.Count} 列):");
            sb.AppendLine($"  列: {string.Join(", ", table.Columns)}");
            
            // 显示前几行数据
            for (int i = 0; i < Math.Min(3, table.Rows.Count); i++)
            {
                var row = table.Rows[i];
                sb.AppendLine($"  行{i}: {string.Join(", ", row.Select(kvp => $"{kvp.Key}={kvp.Value}"))}");
            }
            
            if (table.Rows.Count > 3)
            {
                sb.AppendLine($"  ... 还有 {table.Rows.Count - 3} 行");
            }
        }
        
        return sb.ToString();
    }
}

/// <summary>
/// 演示MemoryDB类使用的主程序
/// </summary>
public class MemoryDBDemo
{
    public static void Main()
    {
        Console.WriteLine("=== 内存数据库示例 ===\n");

        try
        {
            // 创建数据库
            MemoryDB db = new MemoryDB("TutorialDB");
            Console.WriteLine("创建数据库成功");

            // 创建用户表
            Console.WriteLine("\n创建用户表：");
            var usersTable = db.CreateTable("users", 
                ("id", typeof(int)),
                ("name", typeof(string)),
                ("age", typeof(int)),
                ("email", typeof(string)));
            
            Console.WriteLine("用户表创建成功，包含列: id, name, age, email");

            // 插入用户数据
            Console.WriteLine("\n插入用户数据：");
            usersTable.InsertRow(new Dictionary<string, object>
            {
                ["id"] = 1,
                ["name"] = "张三",
                ["age"] = 25,
                ["email"] = "zhangsan@example.com"
            });
            
            usersTable.InsertRow(new Dictionary<string, object>
            {
                ["id"] = 2,
                ["name"] = "李四",
                ["age"] = 30,
                ["email"] = "lisi@example.com"
            });
            
            usersTable.InsertRow(new Dictionary<string, object>
            {
                ["id"] = 3,
                ["name"] = "王五",
                ["age"] = 25,
                ["email"] = "wangwu@example.com"
            });

            // 使用表索引器访问数据
            Console.WriteLine("\n使用表索引器：");
            Console.WriteLine($"  表名: {db["users"].Name}");
            Console.WriteLine($"  行数: {db["users"].Rows.Count}");
            Console.WriteLine($"  列数: {db["users"].Columns.Count}");

            // 使用双索引器进行查询
            Console.WriteLine("\n使用双索引器查询：");
            var youngUsers = db["users", "age=25"];
            Console.WriteLine($"  年龄为25的用户数量: {youngUsers.Count}");
            foreach (var user in youngUsers)
            {
                Console.WriteLine($"    {user["name"]} - {user["email"]}");
            }

            // 创建订单表
            Console.WriteLine("\n创建订单表：");
            var ordersTable = db.CreateTable("orders",
                ("id", typeof(int)),
                ("user_id", typeof(int)),
                ("product", typeof(string)),
                ("amount", typeof(double)));
            
            ordersTable.InsertRow(new Dictionary<string, object>
            {
                ["id"] = 101,
                ["user_id"] = 1,
                ["product"] = "笔记本电脑",
                ["amount"] = 5999.99
            });
            
            ordersTable.InsertRow(new Dictionary<string, object>
            {
                ["id"] = 102,
                ["user_id"] = 2,
                ["product"] = "手机",
                ["amount"] = 3999.99
            });

            // 使用泛型索引器查询
            Console.WriteLine("\n使用泛型索引器查询：");
            var userOrders = db.Query<Dictionary<string, object>>("orders.user_id=1");
            Console.WriteLine($"  用户1的订单数量: {userOrders.Count}");
            foreach (var order in userOrders)
            {
                Console.WriteLine($"    订单{order["id"]}: {order["product"]} - ¥{order["amount"]}");
            }

            // 演示表操作
            Console.WriteLine("\n表操作：");
            Console.WriteLine($"  所有表: {string.Join(", ", db.GetTableNames())}");
            Console.WriteLine($"  表 'users' 存在: {db.TableExists("users")}");
            Console.WriteLine($"  表 'products' 存在: {db.TableExists("products")}");

            // 获取统计信息
            Console.WriteLine("\n数据库统计：");
            Console.WriteLine(db.GetStatistics());
            
            Console.WriteLine("\n表统计：");
            foreach (var stat in db.GetTableStatistics())
            {
                Console.WriteLine($"  {stat.Name}: {stat.RowCount} 行, {stat.ColumnCount} 列");
            }

            // 显示完整数据库内容
            Console.WriteLine($"\n{db}");

            // 演示错误处理
            Console.WriteLine("\n演示错误处理：");
            try
            {
                var table = db["nonexistent_table"];
            }
            catch (MemoryDB.DatabaseException ex)
            {
                Console.WriteLine($"  捕获异常: {ex.Message}");
            }

            try
            {
                db.CreateTable("users", ("new_col", typeof(string)));
            }
            catch (MemoryDB.DatabaseException ex)
            {
                Console.WriteLine($"  捕获异常: {ex.Message}");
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
这个示例演示了使用索引器构建内存数据库的完整方案：

1. 索引器设计模式：
   - 表索引器：db["tableName"] 直接访问表
   - 双索引器：db["tableName", "condition"] 支持条件查询
   - 泛型索引器：db.Query<T>("query") 类型安全查询

2. 核心功能：
   - 动态表创建和删除
   - 行级数据插入和查询
   - 简单的条件查询支持
   - 表索引和统计信息

3. 应用场景：
   - 临时数据存储
   - 单元测试数据模拟
   - 缓存系统
   - 简单的关系型数据操作

4. 设计特点：
   - 模拟SQL的基本操作
   - 支持表、行、列的多级索引
   - 提供查询条件和类型转换
   - 包含完整的错误处理机制

5. 扩展可能：
   - 添加更复杂的查询语法支持
   - 实现表之间的关联查询
   - 添加事务支持
   - 支持数据持久化

6. 性能考虑：
   - 内存中存储，适合小规模数据
   - 提供列索引加速查询
   - 可以添加查询优化器
   - 支持分页查询

7. 最佳实践：
   - 使用索引器提供直观的访问语法
   - 封装复杂的查询逻辑
   - 提供类型安全的查询接口
   - 包含完整的错误处理和验证

8. 实际应用：
   - 内存缓存系统
   - 配置文件存储
   - 临时数据处理
   - 原型开发和测试
*/
