using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 队列(Queue) - 先进先出(FIFO, First In First Out)数据结构
    /// 
    /// 【核心原理】
    /// 队列是一种特殊的线性表，只允许在表的一端进行插入操作（队尾），
    /// 在另一端进行删除操作（队头）。最先插入的元素最先被删除。
    /// 就像排队买票，先到的人先买到票。
    /// 
    /// 【基本操作】
    /// 1. Enqueue(item) - 将元素添加到队尾
    /// 2. Dequeue() - 移除并返回队头元素
    /// 3. Peek() - 返回队头元素但不移除
    /// 4. IsEmpty() - 判断队列是否为空
    /// 5. Size() - 返回队列中元素数量
    /// 
    /// 【时间复杂度】
    /// - Enqueue: O(1)
    /// - Dequeue: O(1)
    /// - Peek: O(1)
    /// - IsEmpty: O(1)
    /// 
    /// 【解决的问题】
    /// 1. 任务调度 - 操作系统中的进程调度
    /// 2. 消息队列 - 异步通信中的消息传递
    /// 3. 广度优先搜索 - 图和树的层次遍历
    /// 4. 缓冲区管理 - 处理数据流的速度不匹配问题
    /// 5. 打印机队列 - 管理打印任务的顺序
    /// </summary>
    public class Queue<T>
    {
        // 使用List作为底层存储结构
        private readonly List<T> _items = new List<T>();
        
        // 队头索引
        private int _frontIndex = 0;

        /// <summary>
        /// 将元素添加到队尾
        /// </summary>
        /// <param name="item">要添加的元素</param>
        public void Enqueue(T item)
        {
            _items.Add(item);
        }

        /// <summary>
        /// 移除并返回队头元素
        /// </summary>
        /// <returns>队头元素</returns>
        /// <exception cref="InvalidOperationException">队列为空时抛出</exception>
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("队列为空，无法移除元素");
            }

            // 获取队头元素
            T item = _items[_frontIndex];
            
            // 移动队头索引
            _frontIndex++;
            
            // 当移除元素过多时，清理内存
            if (_frontIndex > 100 && _frontIndex > _items.Count / 2)
            {
                _items.RemoveRange(0, _frontIndex);
                _frontIndex = 0;
            }
            
            return item;
        }

        /// <summary>
        /// 返回队头元素但不移除
        /// </summary>
        /// <returns>队头元素</returns>
        /// <exception cref="InvalidOperationException">队列为空时抛出</exception>
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("队列为空，无法查看队头元素");
            }

            return _items[_frontIndex];
        }

        /// <summary>
        /// 判断队列是否为空
        /// </summary>
        /// <returns>如果队列为空返回true，否则返回false</returns>
        public bool IsEmpty()
        {
            return _frontIndex >= _items.Count;
        }

        /// <summary>
        /// 返回队列中元素数量
        /// </summary>
        /// <returns>元素数量</returns>
        public int Size()
        {
            return _items.Count - _frontIndex;
        }

        /// <summary>
        /// 清空队列中所有元素
        /// </summary>
        public void Clear()
        {
            _items.Clear();
            _frontIndex = 0;
        }

        /// <summary>
        /// 将队列转换为字符串表示
        /// </summary>
        /// <returns>队列的字符串表示，从队头到队尾</returns>
        public override string ToString()
        {
            var result = new StringBuilder();
            for (int i = _frontIndex; i < _items.Count; i++)
            {
                if (i > _frontIndex)
                {
                    result.Append(" <- ");
                }
                result.Append(_items[i]);
            }
            return $"[队头] {result} [队尾]";
        }
    }
}
