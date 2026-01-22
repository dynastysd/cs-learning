using System;

namespace NullableTypesTutorial
{
    /// <summary>
    /// 可空类型操作和判断示例
    /// 本文件演示了可空类型的关键操作方法和使用技巧
    /// </summary>
    class NullableOperationsExamples
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 可空类型操作和判断示例 ===\n");

            // 1. HasValue 属性判断
            Console.WriteLine("1. HasValue 属性使用:");
            int? nullableInt1 = 42;
            int? nullableInt2 = null;
            
            Console.WriteLine($"nullableInt1.HasValue: {nullableInt1.HasValue}");  // true
            Console.WriteLine($"nullableInt2.HasValue: {nullableInt2.HasValue}");  // false

            // 2. Value 属性获取值
            Console.WriteLine("\n2. Value 属性使用:");
            Console.WriteLine($"nullableInt1.Value: {nullableInt1.Value}");  // 42
            
            // 注意：访问null值的Value属性会抛出异常
            try
            {
                Console.WriteLine($"nullableInt2.Value: {nullableInt2.Value}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"访问null值的Value属性抛出异常: {ex.Message}");
            }

            // 3. GetValueOrDefault() 方法
            Console.WriteLine("\n3. GetValueOrDefault() 方法:");
            int defaultValue = 999;
            Console.WriteLine($"nullableInt1.GetValueOrDefault(): {nullableInt1.GetValueOrDefault()}");  // 42
            Console.WriteLine($"nullableInt2.GetValueOrDefault(): {nullableInt2.GetValueOrDefault()}");  // 0 (int的默认值)
            Console.WriteLine($"nullableInt2.GetValueOrDefault({defaultValue}): {nullableInt2.GetValueOrDefault(defaultValue)}");  // 999

            // 4. 空合并操作符 ?? 
            Console.WriteLine("\n4. 空合并操作符 ?? :");
            int result1 = nullableInt1 ?? 100;  // 42
            int result2 = nullableInt2 ?? 100;  // 100
            Console.WriteLine($"nullableInt1 ?? 100: {result1}");
            Console.WriteLine($"nullableInt2 ?? 100: {result2}");

            // 5. 条件判断的最佳实践
            Console.WriteLine("\n5. 条件判断最佳实践:");
            PrintValueWithCheck(nullableInt1);
            PrintValueWithCheck(nullableInt2);
            
            PrintValueWithNullCoalescing(nullableInt1);
            PrintValueWithNullCoalescing(nullableInt2);

            // 6. 算术运算
            Console.WriteLine("\n6. 算术运算:");
            int? num1 = 10;
            int? num2 = 20;
            int? nullNum = null;
            
            Console.WriteLine($"num1 + num2 = {num1 + num2}");  // 30
            Console.WriteLine($"num1 + nullNum = {num1 + nullNum}");  // null
            Console.WriteLine($"num1 * 5 = {num1 * 5}");  // 50
            Console.WriteLine($"nullNum * 5 = {nullNum * 5}");  // null

            // 7. 比较操作
            Console.WriteLine("\n7. 比较操作:");
            int? value1 = 10;
            int? value2 = null;
            int? value3 = 10;
            
            Console.WriteLine($"value1 == value3: {value1 == value3}");  // true
            Console.WriteLine($"value1 == value2: {value1 == value2}");  // false
            Console.WriteLine($"value2 == null: {value2 == null}");  // true
            Console.WriteLine($"value2 != null: {value2 != null}");  // false

            // 8. 类型转换
            Console.WriteLine("\n8. 类型转换:");
            double? doubleValue = 3.14;
            int? intValue = 42;
            
            Console.WriteLine($"doubleValue转换为int: {Convert.ToInt32(doubleValue)}");  // 3
            Console.WriteLine($"intValue转换为double: {Convert.ToDouble(intValue)}");  // 42.0
            
            // 安全转换
            double? safeDouble = null;
            if (safeDouble.HasValue)
            {
                Console.WriteLine($"safeDouble有值: {safeDouble.Value}");
            }
            else
            {
                Console.WriteLine("safeDouble为null，安全处理");
            }

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 使用HasValue进行安全检查
        /// </summary>
        static void PrintValueWithCheck(int? value)
        {
            if (value.HasValue)
            {
                Console.WriteLine($"值存在: {value.Value}");
            }
            else
            {
                Console.WriteLine("值为null");
            }
        }

        /// <summary>
        /// 使用空合并操作符进行安全处理
        /// </summary>
        static void PrintValueWithNullCoalescing(int? value)
        {
            int result = value ?? -1;
            Console.WriteLine($"使用空合并操作符，结果: {result}");
        }
    }

    /// <summary>
    /// 可空类型的实用扩展方法示例
    /// </summary>
    public static class NullableExtensions
    {
        /// <summary>
        /// 安全转换为整数，如果失败返回默认值
        /// </summary>
        public static int SafeToInt32(this string input, int defaultValue = 0)
        {
            if (int.TryParse(input, out int result))
                return result;
            return defaultValue;
        }

        /// <summary>
        /// 检查可空类型是否有有效值并满足条件
        /// </summary>
        public static bool HasValueAnd<T>(this T? nullable, Func<T, bool> predicate) where T : struct
        {
            return nullable.HasValue && predicate(nullable.Value);
        }

        /// <summary>
        /// 如果可空类型有值则执行操作
        /// </summary>
        public static void IfHasValue<T>(this T? nullable, Action<T> action) where T : struct
        {
            if (nullable.HasValue)
            {
                action(nullable.Value);
            }
        }

        /// <summary>
        /// 如果可空类型有值则返回指定值，否则返回默认值
        /// </summary>
        public static TReturn IfHasValue<T, TReturn>(this T? nullable, Func<T, TReturn> func, TReturn defaultValue = default(TReturn)) where T : struct
        {
            return nullable.HasValue ? func(nullable.Value) : defaultValue;
        }

        /// <summary>
        /// 可空类型的链式操作
        /// </summary>
        public static TReturn Pipe<T, TReturn>(this T? nullable, Func<T, TReturn> func) where T : struct
        {
            return nullable.HasValue ? func(nullable.Value) : default(TReturn);
        }
    }

    /// <summary>
    /// 演示扩展方法的使用
    /// </summary>
    class ExtensionMethodsDemo
    {
        static void Main()
        {
            Console.WriteLine("=== 可空类型扩展方法演示 ===\n");

            // 使用SafeToInt32扩展方法
            string input1 = "123";
            string input2 = "abc";
            
            Console.WriteLine($"输入 '{input1}' 转换为整数: {input1.SafeToInt32()}");
            Console.WriteLine($"输入 '{input2}' 转换为整数: {input2.SafeToInt32(-1)}");

            // 使用HasValueAnd扩展方法
            int? number = 10;
            Console.WriteLine($"数字 {number} 大于5吗？ {number.HasValueAnd(x => x > 5)}");
            
            number = 3;
            Console.WriteLine($"数字 {number} 大于5吗？ {number.HasValueAnd(x => x > 5)}");

            // 使用IfHasValue扩展方法
            int? nullableValue = 42;
            Console.Write("使用IfHasValue输出: ");
            nullableValue.IfHasValue(x => Console.WriteLine($"值为: {x}"));
            
            nullableValue = null;
            Console.Write("使用IfHasValue输出: ");
            nullableValue.IfHasValue(x => Console.WriteLine($"值为: {x}"));

            // 使用链式操作
            int? result = "100".SafeToInt32().IfHasValue(x => x * 2);
            Console.WriteLine($"链式操作结果: {result}");
        }
    }
}
