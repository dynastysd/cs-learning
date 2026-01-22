using System;
using System.Collections;
using System.Collections.Generic;

namespace IteratorTutorial
{
    /// <summary>
    /// 简单迭代器示例 - 演示手动实现IEnumerable和IEnumerator接口
    /// 这个类展示了如何让一个自定义类支持foreach循环遍历
    /// </summary>
    public class SimpleIterator : IEnumerable, IEnumerable<string>
    {
        // 存储要遍历的元素
        private string[] _items;

        /// <summary>
        /// 构造函数 - 初始化迭代器中的元素
        /// </summary>
        /// <param name="items">要存储的元素数组</param>
        public SimpleIterator(string[] items)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// 实现IEnumerable接口的方法
        /// 这是foreach循环能够工作的关键方法
        /// 返回一个IEnumerator对象来执行实际的遍历
        /// </summary>
        /// <returns>枚举器对象</returns>
        public IEnumerator GetEnumerator()
        {
            // 返回非泛型版本的枚举器
            return GetEnumeratorImpl();
        }

        /// <summary>
        /// 实现IEnumerable<string>泛型接口的方法
        /// 提供类型安全的枚举器
        /// </summary>
        /// <returns>泛型枚举器对象</returns>
        IEnumerator<string> IEnumerable<string>.GetEnumerator()
        {
            // 返回泛型版本的枚举器
            return GetEnumeratorImpl();
        }

        /// <summary>
        /// 实际返回枚举器的私有方法
        /// </summary>
        /// <returns>枚举器实例</returns>
        private SimpleEnumerator GetEnumeratorImpl()
        {
            // 创建并返回我们的自定义枚举器
            return new SimpleEnumerator(_items);
        }

        /// <summary>
        /// 内部枚举器类 - 实际执行遍历逻辑
        /// 实现IEnumerator接口来控制遍历过程
        /// </summary>
        private class SimpleEnumerator : IEnumerator, IEnumerator<string>
        {
            // 引用要遍历的元素数组
            private readonly string[] _items;
            
            // 当前索引位置 - 初始化为-1，表示在第一个元素之前
            private int _currentIndex = -1;

            /// <summary>
            /// 构造函数 - 接收要遍历的数组
            /// </summary>
            /// <param name="items">要遍历的元素数组</param>
            public SimpleEnumerator(string[] items)
            {
                _items = items ?? throw new ArgumentNullException(nameof(items));
            }

            /// <summary>
            /// 实现IEnumerator.Current属性（非泛型版本）
            /// 返回当前元素的值
            /// </summary>
            public object Current
            {
                get
                {
                    // 检查枚举器位置是否有效
                    if (_currentIndex < 0 || _currentIndex >= _items.Length)
                    {
                        throw new InvalidOperationException("枚举器位置无效 - 请先调用MoveNext()");
                    }
                    
                    // 返回当前元素
                    return _items[_currentIndex];
                }
            }

            /// <summary>
            /// 实现IEnumerator<string>.Current属性（泛型版本）
            /// 提供类型安全的当前元素访问
            /// </summary>
            string IEnumerator<string>.Current
            {
                get
                {
                    // 检查枚举器位置是否有效
                    if (_currentIndex < 0 || _currentIndex >= _items.Length)
                    {
                        throw new InvalidOperationException("枚举器位置无效 - 请先调用MoveNext()");
                    }
                    
                    // 返回当前元素
                    return _items[_currentIndex];
                }
            }

            /// <summary>
            /// 移动到下一个元素
            /// 这是迭代器的核心方法，控制遍历进程
            /// </summary>
            /// <returns>如果还有更多元素则返回true，否则返回false</returns>
            public bool MoveNext()
            {
                // 增加索引位置
                _currentIndex++;
                
                // 检查是否还有更多元素
                return _currentIndex < _items.Length;
            }

            /// <summary>
            /// 重置枚举器到开始位置
            /// 将索引重置为-1，使其回到第一个元素之前
            /// </summary>
            public void Reset()
            {
                // 重置索引到初始位置
                _currentIndex = -1;
            }

            /// <summary>
            /// 释放资源（如果需要）
            /// 在C#中，这个方法通常用于释放非托管资源
            /// </summary>
            public void Dispose()
            {
                // 在这个简单例子中不需要释放任何资源
                // 但实现IDisposable接口时需要包含这个方法
            }
        }
    }

    /// <summary>
    /// 演示简单迭代器用法的示例类
    /// </summary>
    public class SimpleIteratorDemo
    {
        /// <summary>
        /// 演示如何使用SimpleIterator类
        /// </summary>
        public static void Demonstrate()
        {
            Console.WriteLine("=== 简单迭代器演示 ===");
            
            // 创建包含一些字符串的迭代器
            string[] fruits = { "苹果", "香蕉", "橙子", "葡萄" };
            var iterator = new SimpleIterator(fruits);

            Console.WriteLine("使用foreach循环遍历:");
            foreach (string fruit in iterator)
            {
                Console.WriteLine($"  水果: {fruit}");
            }

            Console.WriteLine("\n手动遍历演示:");
            // 手动使用枚举器遍历
            IEnumerator enumerator = iterator.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Console.WriteLine($"  手动获取: {enumerator.Current}");
            }

            Console.WriteLine("\n演示重置和重新遍历:");
            enumerator.Reset(); // 重置枚举器
            Console.WriteLine("重置后重新遍历:");
            int count = 0;
            while (enumerator.MoveNext())
            {
                Console.WriteLine($"  第{++count}个元素: {enumerator.Current}");
                if (count >= 2) // 只遍历前两个元素作为演示
                {
                    break;
                }
            }

            Console.WriteLine("\n演示错误情况:");
            try
            {
                // 尝试在没有调用MoveNext()的情况下访问Current
                var emptyEnum = new SimpleIterator(new string[0]).GetEnumerator();
                var current = emptyEnum.Current; // 这会抛出异常
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  捕获到预期的异常: {ex.Message}");
            }
        }
    }
}
