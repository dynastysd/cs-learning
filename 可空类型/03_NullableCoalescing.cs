using System;

namespace NullableTypesTutorial
{
    /// <summary>
    /// 可空类型合并操作符示例
    /// 本文件演示了??和??=操作符的高级用法和技巧
    /// </summary>
    class NullableCoalescingExamples
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 可空类型合并操作符示例 ===\n");

            // 1. 基本空合并操作符 ?? 
            Console.WriteLine("1. 基本空合并操作符 ?? :");
            int? nullable1 = 42;
            int? nullable2 = null;
            
            int result1 = nullable1 ?? 100;  // 42
            int result2 = nullable2 ?? 100;  // 100
            Console.WriteLine($"nullable1 ?? 100 = {result1}");
            Console.WriteLine($"nullable2 ?? 100 = {result2}");

            // 2. 空合并赋值操作符 ??=
            Console.WriteLine("\n2. 空合并赋值操作符 ??= :");
            int? assignable1 = 50;
            int? assignable2 = null;
            
            assignable1 ??= 200;  // 保持50，不改变
            assignable2 ??= 200;  // 设为200
            Console.WriteLine($"assignable1 ??= 200 = {assignable1}");
            Console.WriteLine($"assignable2 ??= 200 = {assignable2}");

            // 3. 链式空合并操作符
            Console.WriteLine("\n3. 链式空合并操作符:");
            int? chain1 = null;
            int? chain2 = null;
            int? chain3 = 30;
            
            int result3 = chain1 ?? chain2 ?? chain3 ?? 999;
            Console.WriteLine($"链式合并: {result3}");  // 30
            
            // 4. 与三元操作符的对比
            Console.WriteLine("\n4. 与三元操作符的对比:");
            int? ternaryValue = null;
            
            // 使用三元操作符
            int ternaryResult = ternaryValue.HasValue ? ternaryValue.Value : 50;
            Console.WriteLine($"三元操作符结果: {ternaryResult}");
            
            // 使用空合并操作符
            int coalescingResult = ternaryValue ?? 50;
            Console.WriteLine($"空合并操作符结果: {coalescingResult}");

            // 5. 方法参数中的使用
            Console.WriteLine("\n5. 方法参数中的使用:");
            int value1 = 10;
            int value2 = null;
            
            Console.WriteLine($"处理结果1: {ProcessValue(value1)}");
            Console.WriteLine($"处理结果2: {ProcessValue(value2)}");

            // 6. 复杂对象中的使用
            Console.WriteLine("\n6. 复杂对象中的使用:");
            Person person1 = new Person { Name = "张三", Age = 25 };
            Person person2 = null;
            
            string name1 = person1?.Name ?? "未知";
            int age1 = person1?.Age ?? 0;
            string name2 = person2?.Name ?? "未知";
            int age2 = person2?.Age ?? 0;
            
            Console.WriteLine($"person1: 姓名={name1}, 年龄={age1}");
            Console.WriteLine($"person2: 姓名={name2}, 年龄={age2}");

            // 7. 集合和数组中的应用
            Console.WriteLine("\n7. 集合和数组中的应用:");
            int[] numbers = null;
            int[] validNumbers = { 1, 2, 3 };
            
            int firstNumber = numbers?[0] ?? -1;
            int validFirstNumber = validNumbers?[0] ?? -1;
            
            Console.WriteLine($"numbers[0] = {firstNumber}");
            Console.WriteLine($"validNumbers[0] = {validFirstNumber}");

            // 8. 字符串处理中的应用
            Console.WriteLine("\n8. 字符串处理中的应用:");
            string str1 = null;
            string str2 = "";
            string str3 = "Hello";
            
            string processed1 = str1 ?? "默认值";
            string processed2 = str2 ?? "默认值";
            string processed3 = str3 ?? "默认值";
            
            Console.WriteLine($"str1处理结果: '{processed1}'");
            Console.WriteLine($"str2处理结果: '{processed2}'");
            Console.WriteLine($"str3处理结果: '{processed3}'");

            // 9. 配置和默认值处理
            Console.WriteLine("\n9. 配置和默认值处理:");
            int? configTimeout = null;
            int? configRetries = 3;
            int? configPort = null;
            
            // 应用配置，如果没有设置则使用默认值
            int timeout = configTimeout ?? 30;
            int retries = configRetries ?? 5;
            int port = configPort ?? 8080;
            
            Console.WriteLine($"超时时间: {timeout}秒");
            Console.WriteLine($"重试次数: {retries}次");
            Console.WriteLine($"端口号: {port}");

            // 10. 计算中的安全处理
            Console.WriteLine("\n10. 计算中的安全处理:");
            int? operand1 = 10;
            int? operand2 = null;
            
            // 安全除法
            int? divisor = operand2 ?? 1;
            int? divisionResult = operand1 / divisor;
            
            Console.WriteLine($"安全除法: {operand1} / {divisor} = {divisionResult}");
            
            // 链式计算
            int? chainCalculation = operand1 
                ?? 0        // 如果operand1为null，使用0
                + 5         // 加上5
                * 2;        // 乘以2
            
            Console.WriteLine($"链式计算结果: {chainCalculation}");

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 处理可空整数的示例方法
        /// </summary>
        static int ProcessValue(int? value)
        {
            // 使用空合并操作符提供默认值
            int defaultValue = 100;
            int safeValue = value ?? defaultValue;
            
            // 进行计算
            return safeValue * 2;
        }
    }

    /// <summary>
    /// Person类，用于演示复杂对象中的空合并操作符
    /// </summary>
    public class Person
    {
        public string Name { get; set; }
        public int? Age { get; set; }
        
        public override string ToString()
        {
            return $"Person(Name: {Name ?? "未知"}, Age: {Age ?? 0})";
        }
    }

    /// <summary>
    /// 高级空合并操作符技巧和模式
    /// </summary>
    public class AdvancedCoalescingPatterns
    {
        /// <summary>
        /// 使用空合并操作符进行链式依赖处理
        /// </summary>
        public static string ProcessUserInputChain(string input1, string input2, string input3)
        {
            return input1 
                ?? input2    // 如果第一个输入为null，使用第二个
                ?? input3    // 如果前两个都为null，使用第三个
                ?? "默认值";  // 如果所有输入都为null，使用硬编码默认值
        }

        /// <summary>
        /// 配置加载模式：数据库 -> 配置文件 -> 默认值
        /// </summary>
        public static string LoadConfiguration(string dbValue, string configFileValue, string defaultValue)
        {
            return dbValue
                ?? configFileValue
                ?? defaultValue
                ?? "硬编码默认值"; // 最后的保险
        }

        /// <summary>
        /// 条件依赖处理：如果A存在则使用A，否则如果B存在则使用B，否则抛出异常
        /// </summary>
        public static int GetRequiredValue(int? primary, int? secondary)
        {
            return primary
                ?? secondary
                ?? throw new InvalidOperationException("必须提供至少一个值");
        }

        /// <summary>
        /// 逐步降级的资源获取模式
        /// </summary>
        public static object GetResource(object cache, object database, object defaultResource)
        {
            return cache
                ?? database
                ?? defaultResource
                ?? new { Message = "无可用资源" };
        }

        /// <summary>
        /// 集合处理：返回第一个非空集合，否则创建空集合
        /// </summary>
        public static T[] GetFirstNonEmptyCollection<T>(T[] primary, T[] secondary, T[] defaultCollection)
        {
            if (primary != null && primary.Length > 0)
                return primary;
            
            if (secondary != null && secondary.Length > 0)
                return secondary;
            
            return defaultCollection ?? new T[0];
        }
    }

    /// <summary>
    /// 演示高级模式的使用
    /// </summary>
    class AdvancedPatternsDemo
    {
        static void Main()
        {
            Console.WriteLine("=== 高级空合并操作符模式演示 ===\n");

            // 链式依赖处理
            string userInput = null;
            string backupInput = "备用输入";
            string defaultInput = "默认输入";
            
            string processedInput = AdvancedCoalescingPatterns.ProcessUserInputChain(
                userInput, backupInput, defaultInput);
            Console.WriteLine($"用户输入处理结果: '{processedInput}'");

            // 配置加载
            string dbConfig = null;
            string fileConfig = "从文件加载的配置";
            string defaultConfig = "默认配置";
            
            string config = AdvancedCoalescingPatterns.LoadConfiguration(
                dbConfig, fileConfig, defaultConfig);
            Console.WriteLine($"加载的配置: '{config}'");

            // 集合处理
            int[] cache = null;
            int[] database = null;
            int[] defaultArray = { 1, 2, 3 };
            
            int[] result = AdvancedCoalescingPatterns.GetFirstNonEmptyCollection(
                cache, database, defaultArray);
            Console.WriteLine($"选择的数组: [{string.Join(", ", result)}]");

            // 资源获取
            object cachedResource = null;
            object dbResource = new { Name = "数据库资源", Data = "重要数据" };
            object defaultRes = new { Message = "默认资源" };
            
            object resource = AdvancedCoalescingPatterns.GetResource(
                cachedResource, dbResource, defaultRes);
            Console.WriteLine($"获取的资源: {resource}");
        }
    }
}
