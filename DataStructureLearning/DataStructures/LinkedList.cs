using System;
using System.Text;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 链表(LinkedList) - 线性数据结构
    /// 
    /// 【核心原理】
    /// 链表由一系列节点组成，每个节点包含数据域和指针域。
    /// 指针域指向链表中的下一个节点（单链表）或前后节点（双链表）。
    /// 节点在内存中可以分散存储，不需要连续的内存空间。
    /// 
    /// 【链表类型】
    /// 1. 单链表(Singly Linked List) - 每个节点只有指向下一个节点的指针
    /// 2. 双链表(Doubly Linked List) - 每个节点有指向前后两个节点的指针
    /// 3. 循环链表(Circular Linked List) - 尾节点指向头节点，形成环
    /// 
    /// 【基本操作】
    /// 1. AddFirst(item) - 在链表头部添加元素
    /// 2. AddLast(item) - 在链表尾部添加元素
    /// 3. AddAfter(node, item) - 在指定节点后添加元素
    /// 4. Remove(item) - 移除指定元素
    /// 5. RemoveFirst() - 移除头部元素
    /// 6. RemoveLast() - 移除尾部元素
    /// 7. Contains(item) - 检查是否包含元素
    /// 8. GetLength() - 获取链表长度
    /// 
    /// 【时间复杂度】
    /// - AddFirst: O(1)
    /// - AddLast: O(n) 或 O(1)（如果维护尾指针）
    /// - AddAfter: O(1)（给定节点）
    /// - Remove: O(n) 或 O(1)（给定节点）
    /// - GetLength: O(1)
    /// 
    /// 【解决的问题】
    /// 1. 动态数组 - 大小不确定的数据集合
    /// 2. 频繁插入删除 - 相比数组，链表插入删除更高效
    /// 3. 实现其他数据结构 - 栈、队列等的基础
    /// 4. LRU缓存 - Least Recently Used缓存实现
    /// 5. 多项式运算 - 多项式相加、相乘
    /// </summary>
    public class LinkedList<T>
    {
        /// <summary>
        /// 链表节点类
        /// </summary>
        public class Node
        {
            public T Data { get; set; }
            public Node Next { get; set; }
            
            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }
        
        // 头节点
        private Node _head;
        
        // 尾节点（用于优化尾部操作）
        private Node _tail;
        
        // 链表长度
        private int _count;
        
        public LinkedList()
        {
            _head = null;
            _tail = null;
            _count = 0;
        }
        
        /// <summary>
        /// 在链表头部添加元素
        /// 时间复杂度: O(1)
        /// </summary>
        /// <param name="item">要添加的元素</param>
        public void AddFirst(T item)
        {
            Node newNode = new Node(item);
            
            if (IsEmpty())
            {
                // 空链表，新节点既是头也是尾
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                // 新节点指向原头节点
                newNode.Next = _head;
                _head = newNode;
            }
            
            _count++;
        }
        
        /// <summary>
        /// 在链表尾部添加元素
        /// 时间复杂度: O(1)（维护了尾指针）
        /// </summary>
        /// <param name="item">要添加的元素</param>
        public void AddLast(T item)
        {
            Node newNode = new Node(item);
            
            if (IsEmpty())
            {
                // 空链表，新节点既是头也是尾
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                // 尾节点指向新节点
                _tail.Next = newNode;
                _tail = newNode;
            }
            
            _count++;
        }
        
        /// <summary>
        /// 在指定节点后添加元素
        /// 时间复杂度: O(1)
        /// </summary>
        /// <param name="node">指定节点</param>
        /// <param name="item">要添加的元素</param>
        public void AddAfter(Node node, T item)
        {
            if (node == null)
            {
                throw new ArgumentNullException("节点不能为空");
            }
            
            Node newNode = new Node(item);
            newNode.Next = node.Next;
            node.Next = newNode;
            
            // 如果指定节点是尾节点，需要更新尾指针
            if (node == _tail)
            {
                _tail = newNode;
            }
            
            _count++;
        }
        
        /// <summary>
        /// 移除指定元素（移除第一个匹配的元素）
        /// 时间复杂度: O(n)
        /// </summary>
        /// <param name="item">要移除的元素</param>
        /// <returns>如果找到并移除返回true，否则返回false</returns>
        public bool Remove(T item)
        {
            if (IsEmpty())
            {
                return false;
            }
            
            // 如果要移除的是头节点
            if (_head.Data.Equals(item))
            {
                RemoveFirst();
                return true;
            }
            
            // 查找要移除的节点的前一个节点
            Node prev = _head;
            while (prev.Next != null && !prev.Next.Data.Equals(item))
            {
                prev = prev.Next;
            }
            
            // 没有找到
            if (prev.Next == null)
            {
                return false;
            }
            
            // 移除节点
            Node toRemove = prev.Next;
            prev.Next = toRemove.Next;
            
            // 如果移除的是尾节点，更新尾指针
            if (toRemove == _tail)
            {
                _tail = prev;
            }
            
            _count--;
            return true;
        }
        
        /// <summary>
        /// 移除头部元素
        /// 时间复杂度: O(1)
        /// </summary>
        public void RemoveFirst()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("链表为空，无法移除元素");
            }
            
            _head = _head.Next;
            _count--;
            
            // 如果链表变空了，也要清空尾指针
            if (IsEmpty())
            {
                _tail = null;
            }
        }
        
        /// <summary>
        /// 移除尾部元素
        /// 时间复杂度: O(n)（需要找到倒数第二个节点）
        /// </summary>
        public void RemoveLast()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("链表为空，无法移除元素");
            }
            
            // 如果只有一个元素
            if (_head == _tail)
            {
                _head = null;
                _tail = null;
            }
            else
            {
                // 找到倒数第二个节点
                Node prev = _head;
                while (prev.Next != _tail)
                {
                    prev = prev.Next;
                }
                
                prev.Next = null;
                _tail = prev;
            }
            
            _count--;
        }
        
        /// <summary>
        /// 检查链表是否包含指定元素
        /// 时间复杂度: O(n)
        /// </summary>
        /// <param name="item">要检查的元素</param>
        /// <returns>如果包含返回true，否则返回false</returns>
        public bool Contains(T item)
        {
            Node current = _head;
            while (current != null)
            {
                if (current.Data.Equals(item))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
        
        /// <summary>
        /// 获取链表长度
        /// 时间复杂度: O(1)
        /// </summary>
        /// <returns>链表长度</returns>
        public int GetLength()
        {
            return _count;
        }
        
        /// <summary>
        /// 检查链表是否为空
        /// 时间复杂度: O(1)
        /// </summary>
        /// <returns>如果链表为空返回true，否则返回false</returns>
        public bool IsEmpty()
        {
            return _count == 0;
        }
        
        /// <summary>
        /// 清空链表
        /// </summary>
        public void Clear()
        {
            _head = null;
            _tail = null;
            _count = 0;
        }
        
        /// <summary>
        /// 获取头节点
        /// </summary>
        /// <returns>头节点</returns>
        public Node GetHead()
        {
            return _head;
        }
        
        /// <summary>
        /// 将链表转换为字符串
        /// </summary>
        /// <returns>链表的字符串表示</returns>
        public override string ToString()
        {
            var result = new StringBuilder();
            Node current = _head;
            
            while (current != null)
            {
                if (result.Length > 0)
                {
                    result.Append(" -> ");
                }
                result.Append(current.Data);
                current = current.Next;
            }
            
            result.Append(" (NULL)");
            return result.ToString();
        }
        
        /// <summary>
        /// 迭代器，支持foreach遍历
        /// </summary>
        public System.Collections.Generic.IEnumerator<T> GetEnumerator()
        {
            Node current = _head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
    }
}
