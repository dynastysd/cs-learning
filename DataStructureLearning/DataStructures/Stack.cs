using System;
using System.Collections.Generic;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 栈(Stack) - 后进先出(LIFO, Last In First Out)数据结构
    /// 
    /// 【核心原理】
    /// 栈是一种特殊的线性表，只允许在表的一端进行插入和删除操作。
    /// 最后插入的元素最先被删除，就像一叠盘子，最后放上去的盘子最先被拿走。
    /// 
    /// 【基本操作】
    /// 1. Push(item) - 将元素压入栈顶
    /// 2. Pop() - 移除并返回栈顶元素
    /// 3. Peek() - 返回栈顶元素但不移除
    /// 4. IsEmpty() - 判断栈是否为空
    /// 5. Size() - 返回栈中元素数量
    /// 
    /// 【时间复杂度】
    /// - Push: O(1)
    /// - Pop: O(1)
    /// - Peek: O(1)
    /// - IsEmpty: O(1)
    /// 
    /// 【解决的问题】
    /// 1. 函数调用栈 - 管理程序执行时的函数调用和返回
    /// 2. 表达式求值 - 计算数学表达式（如计算器）
    /// 3. 括号匹配 - 检查表达式中的括号是否配对
    /// 4. 撤销操作 - 实现编辑器的撤销功能
    /// 5. 深度优先搜索 - 在图和树遍历中使用
    /// </summary>
    public class Stack<T>
    {
        // 使用List作为底层存储结构
        private readonly List<T> _items = new List<T>();

        /// <summary>
        /// 将元素压入栈顶
        /// </summary>
        /// <param name="item">要压入栈的元素</param>
        public void Push(T item)
        {
            _items.Add(item);
        }

        /// <summary>
        /// 移除并返回栈顶元素
        /// </summary>
        /// <returns>栈顶元素</returns>
        /// <exception cref="InvalidOperationException">栈为空时抛出</exception>
        public T Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("栈为空，无法弹出元素");
            }

            // 获取最后一个元素（栈顶）并从列表中移除
            T item = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);
            return item;
        }

        /// <summary>
        /// 返回栈顶元素但不移除
        /// </summary>
        /// <returns>栈顶元素</returns>
        /// <exception cref="InvalidOperationException">栈为空时抛出</exception>
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("栈为空，无法查看栈顶元素");
            }

            return _items[_items.Count - 1];
        }

        /// <summary>
        /// 判断栈是否为空
        /// </summary>
        /// <returns>如果栈为空返回true，否则返回false</returns>
        public bool IsEmpty()
        {
            return _items.Count == 0;
        }

        /// <summary>
        /// 返回栈中元素数量
        /// </summary>
        /// <returns>元素数量</returns>
        public int Size()
        {
            return _items.Count;
        }

        /// <summary>
        /// 清空栈中所有元素
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>
        /// 将栈转换为字符串表示
        /// </summary>
        /// <returns>栈的字符串表示，从栈底到栈顶</returns>
        public override string ToString()
        {
            return $"[栈底] {string.Join(" <- ", _items)} [栈顶]";
        }
    }
}
