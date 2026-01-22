using System;
using System.Collections.Generic;
using System.Linq;

namespace ExtensionMethodDemo
{
    // ============================================================
    // 拓展方法示例教程
    // ============================================================
    // 拓展方法允许你向现有类型"添加"方法，而无需修改原始类型的源代码
    // 也不需要创建新的派生类型。
    // ============================================================

    #region 基础示例：字符串拓展方法

    /// <summary>
    /// 字符串拓展方法类
    /// 【关键点1】拓展方法必须定义在静态类中
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// 统计字符串中单词的数量
        /// 【关键点2】拓展方法本身必须是静态方法
        /// 【关键点3】第一个参数使用 'this' 关键字修饰，表示要拓展的类型
        /// </summary>
        /// <param name="str">要拓展的字符串实例（this修饰符表示这是拓展方法）</param>
        /// <returns>单词数量</returns>
        public static int WordCount(this string str)
        {
            // 如果字符串为空或空白，返回0
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            // 按空格分割并计数
            return str.Split(new[] { ' ', '\t', '\n', '\r' }, 
                           StringSplitOptions.RemoveEmptyEntries).Length;
        }

        /// <summary>
        /// 将字符串反转
        /// </summary>
        /// <param name="str">要反转的字符串</param>
        /// <returns>反转后的字符串</returns>
        public static string Reverse(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            char[] chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <summary>
        /// 检查字符串是否为有效的电子邮件格式（简单验证）
        /// 【关键点4】拓展方法可以有额外的参数
        /// </summary>
        /// <param name="str">要检查的字符串</param>
        /// <param name="allowEmpty">是否允许空字符串（额外参数）</param>
        /// <returns>是否为有效邮箱</returns>
        public static bool IsValidEmail(this string str, bool allowEmpty = false)
        {
            if (string.IsNullOrEmpty(str))
                return allowEmpty;

            // 简单的邮箱验证：包含@符号且@后面有.
            return str.Contains("@") && str.IndexOf('.', str.IndexOf('@')) > 0;
        }
    }

    #endregion

    #region 进阶示例：集合拓展方法

    /// <summary>
    /// 集合拓展方法类
    /// 展示如何为泛型集合添加拓展方法
    /// </summary>
    public static class CollectionExtensions
    {
        /// <summary>
        /// 对集合中的每个元素执行指定的操作
        /// 【关键点5】拓展方法可以使用泛型
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="source">要遍历的集合</param>
        /// <param name="action">要执行的操作</param>
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            // 参数验证
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            foreach (var item in source)
            {
                action(item);
            }
        }

        /// <summary>
        /// 判断集合是否为空或null
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="source">要检查的集合</param>
        /// <returns>如果集合为null或不包含任何元素，返回true</returns>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
        {
            return source == null || !source.Any();
        }

        /// <summary>
        /// 将集合转换为用指定分隔符连接的字符串
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="source">源集合</param>
        /// <param name="separator">分隔符</param>
        /// <returns>连接后的字符串</returns>
        public static string JoinToString<T>(this IEnumerable<T> source, string separator = ", ")
        {
            if (source == null)
                return string.Empty;

            return string.Join(separator, source);
        }

        /// <summary>
        /// 安全地获取集合中指定索引的元素
        /// 【关键点6】拓展方法可以有默认参数值
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="source">源集合</param>
        /// <param name="index">索引</param>
        /// <param name="defaultValue">如果索引越界，返回的默认值</param>
        /// <returns>指定索引的元素或默认值</returns>
        public static T SafeElementAt<T>(this IList<T> source, int index, T defaultValue = default)
        {
            if (source == null || index < 0 || index >= source.Count)
                return defaultValue;

            return source[index];
        }
    }

    #endregion

    #region 高级示例：链式调用

    /// <summary>
    /// 数字拓展方法类
    /// 展示如何实现链式调用的拓展方法
    /// </summary>
    public static class NumberExtensions
    {
        /// <summary>
        /// 将数字限制在指定范围内
        /// 【关键点7】返回相同类型可以实现链式调用
        /// </summary>
        public static int Clamp(this int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>
        /// 判断数字是否在指定范围内
        /// </summary>
        public static bool IsBetween(this int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        /// <summary>
        /// 将数字重复指定次数生成集合
        /// </summary>
        public static IEnumerable<int> Repeat(this int value, int times)
        {
            for (int i = 0; i < times; i++)
            {
                yield return value;
            }
        }
    }

    #endregion

    #region 实际应用示例：日期时间拓展

    /// <summary>
    /// 日期时间拓展方法类
    /// 展示实际项目中常用的日期拓展方法
    /// </summary>
    public static class DateTimeExtensions
    {
        /// <summary>
        /// 判断日期是否是周末
        /// </summary>
        public static bool IsWeekend(this DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday || 
                   date.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>
        /// 获取日期所在月份的第一天
        /// </summary>
        public static DateTime FirstDayOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        /// <summary>
        /// 获取日期所在月份的最后一天
        /// </summary>
        public static DateTime LastDayOfMonth(this DateTime date)
        {
            return date.FirstDayOfMonth().AddMonths(1).AddDays(-1);
        }

        /// <summary>
        /// 获取相对时间描述（如：3小时前，2天前）
        /// </summary>
        public static string ToRelativeTimeString(this DateTime date)
        {
            TimeSpan span = DateTime.Now - date;

            if (span.TotalDays > 365)
                return $"{(int)(span.TotalDays / 365)}年前";
            if (span.TotalDays > 30)
                return $"{(int)(span.TotalDays / 30)}个月前";
            if (span.TotalDays > 1)
                return $"{(int)span.TotalDays}天前";
            if (span.TotalHours > 1)
                return $"{(int)span.TotalHours}小时前";
            if (span.TotalMinutes > 1)
                return $"{(int)span.TotalMinutes}分钟前";

            return "刚刚";
        }
    }

    #endregion

    #region 主程序：演示如何使用拓展方法

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== C# 拓展方法教程演示 ==========\n");

            // ---- 1. 字符串拓展方法演示 ----
            Console.WriteLine("【1. 字符串拓展方法】");
            
            string sentence = "Hello World from CSharp Extension Methods";
            
            // 【使用方式】像调用实例方法一样调用拓展方法
            int wordCount = sentence.WordCount();
            Console.WriteLine($"原句: \"{sentence}\"");
            Console.WriteLine($"单词数量: {wordCount}");

            // 反转字符串
            string reversed = sentence.Reverse();
            Console.WriteLine($"反转后: \"{reversed}\"");

            // 邮箱验证（带额外参数）
            string email = "test@example.com";
            Console.WriteLine($"\"{email}\" 是有效邮箱: {email.IsValidEmail()}");
            
            Console.WriteLine();

            // ---- 2. 集合拓展方法演示 ----
            Console.WriteLine("【2. 集合拓展方法】");
            
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            
            // ForEach 拓展方法
            Console.Write("使用ForEach打印: ");
            numbers.ForEach(n => Console.Write($"{n} "));
            Console.WriteLine();

            // JoinToString 拓展方法
            Console.WriteLine($"JoinToString: {numbers.JoinToString(" -> ")}");

            // IsNullOrEmpty 检查
            List<int> emptyList = new List<int>();
            Console.WriteLine($"numbers为空: {numbers.IsNullOrEmpty()}");
            Console.WriteLine($"emptyList为空: {emptyList.IsNullOrEmpty()}");

            // SafeElementAt 安全获取元素
            Console.WriteLine($"索引2的元素: {numbers.SafeElementAt(2)}");
            Console.WriteLine($"索引10的元素(默认值-1): {numbers.SafeElementAt(10, -1)}");

            Console.WriteLine();

            // ---- 3. 链式调用演示 ----
            Console.WriteLine("【3. 链式调用演示】");
            
            int value = 150;
            // 【链式调用】多个拓展方法可以连续调用
            int clampedValue = value.Clamp(0, 100);
            Console.WriteLine($"原值: {value}, 限制在0-100范围后: {clampedValue}");

            Console.WriteLine($"50是否在0-100之间: {50.IsBetween(0, 100)}");

            // Repeat 方法与 LINQ 结合
            Console.WriteLine($"数字5重复3次: {5.Repeat(3).JoinToString()}");

            Console.WriteLine();

            // ---- 4. 日期时间拓展演示 ----
            Console.WriteLine("【4. 日期时间拓展方法】");
            
            DateTime today = DateTime.Now;
            Console.WriteLine($"今天: {today:yyyy-MM-dd dddd}");
            Console.WriteLine($"是否周末: {today.IsWeekend()}");
            Console.WriteLine($"本月第一天: {today.FirstDayOfMonth():yyyy-MM-dd}");
            Console.WriteLine($"本月最后一天: {today.LastDayOfMonth():yyyy-MM-dd}");

            DateTime pastDate = DateTime.Now.AddDays(-3).AddHours(-5);
            Console.WriteLine($"相对时间: {pastDate.ToRelativeTimeString()}");

            Console.WriteLine();

            // ---- 5. 重要注意事项演示 ----
            Console.WriteLine("【5. 重要注意事项】");
            
            // 【注意1】拓展方法不能访问私有成员
            Console.WriteLine("• 拓展方法不能访问被拓展类型的私有成员");
            
            // 【注意2】如果实例方法与拓展方法同名，实例方法优先
            Console.WriteLine("• 实例方法优先级高于同名拓展方法");
            
            // 【注意3】拓展方法在编译时被解析为静态方法调用
            // 下面两行代码效果相同：
            string text = "hello";
            int count1 = text.WordCount();                    // 拓展方法语法
            int count2 = StringExtensions.WordCount(text);    // 静态方法语法
            Console.WriteLine($"• 两种调用方式结果相同: {count1} = {count2}");

            Console.WriteLine("\n========== 演示结束 ==========");
        }
    }

    #endregion
}
