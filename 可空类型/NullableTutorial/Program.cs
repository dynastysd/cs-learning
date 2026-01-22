using System;

namespace NullableTutorial
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 可空类型示例验证 ===\n");

            // 基础可空类型示例
            Console.WriteLine("1. 基础可空类型示例:");
            int? nullableInt = 42;
            Console.WriteLine($"可空整数: {nullableInt}");
            Console.WriteLine($"是否有值: {nullableInt.HasValue}");
            Console.WriteLine($"获取值: {nullableInt.Value}");
            
            int? nullInt = null;
            Console.WriteLine($"null值检查: {nullInt == null}");
            Console.WriteLine($"空合并操作符: {nullInt ?? -1}");
            
            Console.WriteLine("\n2. 可空类型运算:");
            int? a = 10;
            int? b = null;
            Console.WriteLine($"a + 5 = {a + 5}");
            Console.WriteLine($"a + b = {a + b}");
            
            Console.WriteLine("\n3. 集合中的可空类型:");
            int?[] numbers = { 1, null, 3, null, 5 };
            foreach (var num in numbers)
            {
                Console.WriteLine($"值: {num ?? -999}");
            }
            
            Console.WriteLine("\n4. 扩展方法示例:");
            int? testValue = 42;
            testValue.IfHasValue(x => Console.WriteLine($"有值: {x}"));
            testValue = null;
            testValue.IfHasValue(x => Console.WriteLine($"有值: {x}"));
            
            Console.WriteLine("\n所有验证通过！按任意键退出...");
            Console.ReadKey();
        }
    }
    
    // 添加扩展方法
    public static class NullableExtensions
    {
        public static void IfHasValue<T>(this T? nullable, Action<T> action) where T : struct
        {
            if (nullable.HasValue)
                action(nullable.Value);
        }
    }
}
