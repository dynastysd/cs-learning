using System;

namespace NullableTypesTutorial
{
    /// <summary>
    /// 基础可空类型示例
    /// 本文件演示了C#可空类型的基本概念和声明方式
    /// </summary>
    class BasicNullableExamples
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 可空类型基础示例 ===\n");

            // 1. 基础可空类型的声明
            // 方式一：使用泛型语法 Nullable<T>
            Nullable<int> nullableInt1 = 42;
            Nullable<int> nullableInt2 = null;
            
            // 方式二：使用简写语法 T?（推荐）
            int? nullableInt3 = 100;
            int? nullableInt4 = null;
            
            // 其他可空类型示例
            double? nullableDouble = 3.14;
            double? nullableDoubleNull = null;
            
            bool? nullableBool = true;
            bool? nullableBoolNull = null;
            
            DateTime? nullableDateTime = DateTime.Now;
            DateTime? nullableDateTimeNull = null;
            
            Console.WriteLine($"int? 类型示例:");
            Console.WriteLine($"nullableInt1: {nullableInt1}");
            Console.WriteLine($"nullableInt2: {nullableInt2}");
            Console.WriteLine($"nullableInt3: {nullableInt3}");
            Console.WriteLine($"nullableInt4: {nullableInt4}");
            
            Console.WriteLine($"\ndouble? 类型示例:");
            Console.WriteLine($"nullableDouble: {nullableDouble}");
            Console.WriteLine($"nullableDoubleNull: {nullableDoubleNull}");
            
            Console.WriteLine($"\nbool? 类型示例:");
            Console.WriteLine($"nullableBool: {nullableBool}");
            Console.WriteLine($"nullableBoolNull: {nullableBoolNull}");
            
            Console.WriteLine($"\nDateTime? 类型示例:");
            Console.WriteLine($"nullableDateTime: {nullableDateTime}");
            Console.WriteLine($"nullableDateTimeNull: {nullableDateTimeNull}");

            // 2. 引用类型本身就是可空的（但仍需要理解概念）
            string referenceType1 = "Hello";
            string referenceType2 = null; // 引用类型可以天然为null
            
            Console.WriteLine($"\n引用类型天然可空:");
            Console.WriteLine($"string referenceType1: {referenceType1}");
            Console.WriteLine($"string referenceType2: {referenceType2}");

            // 3. 值类型的非可空声明（避免混淆）
            int normalInt = 10;           // 不能为null
            string normalString = "text"; // 可以为null
            // int normalIntNull = null;   // 编译错误！值类型不能直接为null

            Console.WriteLine($"\n非可空类型:");
            Console.WriteLine($"normalInt: {normalInt} (不能为null)");
            Console.WriteLine($"normalString: {normalString} (可以为null)");

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// 可空类型的结构体定义（System.Nullable<T>）
    /// 这展示了可空类型的内部实现
    /// </summary>
    public struct Nullable<T> where T : struct
    {
        // 存储实际值的字段
        private readonly T _value;
        
        // 标识是否有值的字段
        private readonly bool _hasValue;
        
        /// <summary>
        /// 构造函数，创建一个可空类型实例
        /// </summary>
        /// <param name="value">要存储的值</param>
        public Nullable(T value)
        {
            _value = value;
            _hasValue = true;
        }
        
        /// <summary>
        /// 获取或设置值是否存在
        /// </summary>
        public bool HasValue => _hasValue;
        
        /// <summary>
        /// 获取实际值（如果不存在值会抛出异常）
        /// </summary>
        public T Value
        {
            get
            {
                if (!_hasValue)
                    throw new InvalidOperationException("可空类型没有值");
                return _value;
            }
        }
        
        /// <summary>
        /// 获取值或默认值（如果值为null则返回类型的默认值）
        /// </summary>
        public T GetValueOrDefault() => _hasValue ? _value : default(T);
        
        /// <summary>
        /// 获取值或指定默认值
        /// </summary>
        public T GetValueOrDefault(T defaultValue) => _hasValue ? _value : defaultValue;
        
        /// <summary>
        /// 重写ToString方法
        /// </summary>
        public override string ToString()
        {
            return _hasValue ? _value.ToString() : "";
        }
        
        /// <summary>
        /// 隐式转换：从T到Nullable<T>
        /// </summary>
        public static implicit operator Nullable<T>(T value)
        {
            return new Nullable<T>(value);
        }
        
        /// <summary>
        /// 显式转换：从Nullable<T>到T
        /// </summary>
        public static explicit operator T(Nullable<T> value)
        {
            return value.Value;
        }
        
        /// <summary>
        /// 重载相等操作符
        /// </summary>
        public static bool operator ==(Nullable<T> left, Nullable<T> right)
        {
            if (!left.HasValue && !right.HasValue) return true;
            if (!left.HasValue || !right.HasValue) return false;
            return left.Value.Equals(right.Value);
        }
        
        /// <summary>
        /// 重载不等操作符
        /// </summary>
        public static bool operator !=(Nullable<T> left, Nullable<T> right)
        {
            return !(left == right);
        }
        
        /// <summary>
        /// 重写Equals方法
        /// </summary>
        public override bool Equals(object other)
        {
            if (other == null || !(other is Nullable<T>))
                return false;
            return this == (Nullable<T>)other;
        }
        
        /// <summary>
        /// 重写GetHashCode方法
        /// </summary>
        public override int GetHashCode()
        {
            return _hasValue ? _value.GetHashCode() : 0;
        }
    }
}
