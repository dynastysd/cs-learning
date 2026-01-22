using System;
using System.Collections;
using System.Collections.Generic;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 二叉搜索树(Binary Search Tree, BST) - 二叉树数据结构
    /// 
    /// 【核心原理】
    /// 二叉搜索树是一种特殊的二叉树，具有以下性质：
    /// 1. 左子树中所有节点的值都小于根节点的值
    /// 2. 右子树中所有节点的值都大于根节点的值
    /// 3. 左、右子树也分别是二叉搜索树
    /// 
    /// 【为什么叫搜索树？】
    /// 这种结构使得搜索、插入、删除操作都非常高效。
    /// 每次比较都可以排除一半的节点。
    /// 
    /// 【基本操作】
    /// 1. Insert(value) - 插入值
    /// 2. Delete(value) - 删除值
    /// 3. Search(value) - 搜索值
    /// 4. Min() - 找最小值
    /// 5. Max() - 找最大值
    /// 6. PreOrder/InOrder/PostOrder - 遍历
    /// 
    /// 【时间复杂度（平均情况）】
    /// - Search: O(log n)
    /// - Insert: O(log n)
    /// - Delete: O(log n)
    /// - Traversal: O(n)
    /// 
    /// 【时间复杂度（最坏情况）】
    /// 如果树退化成链表，所有操作都是O(n)
    /// 解决方案：平衡树（AVL树、红黑树）
    /// 
    /// 【解决的问题】
    /// 1. 动态数据的快速查找
    /// 2. 维护有序数据集合
    /// 3. 数据库索引
    /// 4. 优先队列
    /// 5. 排序（中序遍历得到有序序列）
    /// </summary>
    public class BinarySearchTree<T> where T : IComparable<T>
    {
        /// <summary>
        /// 二叉树节点类
        /// </summary>
        public class Node
        {
            public T Value { get; set; }
            public Node Left { get; set; }
            public Node Right { get; set; }
            public int Height { get; set; }  // 用于平衡树
            
            public Node(T value)
            {
                Value = value;
                Left = null;
                Right = null;
                Height = 1;
            }
        }
        
        private Node _root;
        
        public BinarySearchTree()
        {
            _root = null;
        }
        
        /// <summary>
        /// 插入值
        /// 
        /// 【算法步骤】
        /// 1. 如果树为空，创建根节点
        /// 2. 如果值小于当前节点，插入左子树
        /// 3. 如果值大于当前节点，插入右子树
        /// 4. 如果值等于当前节点，可选择忽略或更新
        /// </summary>
        /// <param name="value">要插入的值</param>
        public void Insert(T value)
        {
            _root = Insert(_root, value);
        }
        
        private Node Insert(Node node, T value)
        {
            // 1. 找到插入位置，创建新节点
            if (node == null)
            {
                return new Node(value);
            }
            
            // 2. 比较值，决定插入方向
            int comparison = value.CompareTo(node.Value);
            
            if (comparison < 0)
            {
                // 值更小，插入左子树
                node.Left = Insert(node.Left, value);
            }
            else if (comparison > 0)
            {
                // 值更大，插入右子树
                node.Right = Insert(node.Right, value);
            }
            // 如果相等，可以选择忽略或更新（这里选择忽略）
            
            return node;
        }
        
        /// <summary>
        /// 搜索值
        /// 
        /// 【算法步骤】
        /// 1. 从根节点开始
        /// 2. 如果值等于当前节点，返回true
        /// 3. 如果值小于当前节点，在左子树继续搜索
        /// 4. 如果值大于当前节点，在右子树继续搜索
        /// </summary>
        /// <param name="value">要搜索的值</param>
        /// <returns>如果找到返回true，否则返回false</returns>
        public bool Search(T value)
        {
            return Search(_root, value);
        }
        
        private bool Search(Node node, T value)
        {
            if (node == null)
            {
                return false;
            }
            
            int comparison = value.CompareTo(node.Value);
            
            if (comparison == 0)
            {
                return true;
            }
            else if (comparison < 0)
            {
                return Search(node.Left, value);
            }
            else
            {
                return Search(node.Right, value);
            }
        }
        
        /// <summary>
        /// 删除值
        /// 
        /// 【删除的三种情况】
        /// 1. 叶子节点：直接删除
        /// 2. 只有一个子节点：用子节点替换
        /// 3. 有两个子节点：用后继节点（右子树的最小值）替换
        /// </summary>
        /// <param name="value">要删除的值</param>
        public void Delete(T value)
        {
            _root = Delete(_root, value);
        }
        
        private Node Delete(Node node, T value)
        {
            if (node == null)
            {
                return null;
            }
            
            int comparison = value.CompareTo(node.Value);
            
            if (comparison < 0)
            {
                // 在左子树中删除
                node.Left = Delete(node.Left, value);
            }
            else if (comparison > 0)
            {
                // 在右子树中删除
                node.Right = Delete(node.Right, value);
            }
            else
            {
                // 找到要删除的节点
                
                // 情况1：节点没有左子节点
                if (node.Left == null)
                {
                    return node.Right;
                }
                
                // 情况2：节点没有右子节点
                if (node.Right == null)
                {
                    return node.Left;
                }
                
                // 情况3：有两个子节点
                // 用右子树的最小值替换当前节点
                T minValue = MinValue(node.Right);
                node.Value = minValue;
                // 删除右子树中的最小值节点
                node.Right = Delete(node.Right, minValue);
            }
            
            return node;
        }
        
        /// <summary>
        /// 获取子树中的最小值
        /// </summary>
        private T MinValue(Node node)
        {
            T minValue = node.Value;
            while (node.Left != null)
            {
                minValue = node.Left.Value;
                node = node.Left;
            }
            return minValue;
        }
        
        /// <summary>
        /// 找最小值
        /// </summary>
        public T Min()
        {
            if (_root == null)
            {
                throw new InvalidOperationException("树为空");
            }
            
            Node current = _root;
            while (current.Left != null)
            {
                current = current.Left;
            }
            return current.Value;
        }
        
        /// <summary>
        /// 找最大值
        /// </summary>
        public T Max()
        {
            if (_root == null)
            {
                throw new InvalidOperationException("树为空");
            }
            
            Node current = _root;
            while (current.Right != null)
            {
                current = current.Right;
            }
            return current.Value;
        }
        
        /// <summary>
        /// 前序遍历（根 -> 左 -> 右）
        /// </summary>
        public List<T> PreOrder()
        {
            var result = new List<T>();
            PreOrder(_root, result);
            return result;
        }
        
        private void PreOrder(Node node, List<T> result)
        {
            if (node != null)
            {
                result.Add(node.Value);           // 访问根节点
                PreOrder(node.Left, result);      // 遍历左子树
                PreOrder(node.Right, result);     // 遍历右子树
            }
        }
        
        /// <summary>
        /// 中序遍历（左 -> 根 -> 右）
        /// 【特点】中序遍历得到有序序列
        /// </summary>
        public List<T> InOrder()
        {
            var result = new List<T>();
            InOrder(_root, result);
            return result;
        }
        
        private void InOrder(Node node, List<T> result)
        {
            if (node != null)
            {
                InOrder(node.Left, result);       // 遍历左子树
                result.Add(node.Value);           // 访问根节点
                InOrder(node.Right, result);      // 遍历右子树
            }
        }
        
        /// <summary>
        /// 后序遍历（左 -> 右 -> 根）
        /// </summary>
        public List<T> PostOrder()
        {
            var result = new List<T>();
            PostOrder(_root, result);
            return result;
        }
        
        private void PostOrder(Node node, List<T> result)
        {
            if (node != null)
            {
                PostOrder(node.Left, result);     // 遍历左子树
                PostOrder(node.Right, result);    // 遍历右子树
                result.Add(node.Value);           // 访问根节点
            }
        }
        
        /// <summary>
        /// 层次遍历（广度优先）
        /// </summary>
        public List<T> LevelOrder()
        {
            var result = new List<T>();
            var queue = new System.Collections.Generic.Queue<Node>();
            
            if (_root != null)
            {
                queue.Enqueue(_root);
            }
            
            while (queue.Count > 0)
            {
                Node node = queue.Dequeue();
                result.Add(node.Value);
                
                if (node.Left != null)
                {
                    queue.Enqueue(node.Left);
                }
                if (node.Right != null)
                {
                    queue.Enqueue(node.Right);
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// 获取树的高度
        /// </summary>
        public int Height()
        {
            return Height(_root);
        }
        
        private int Height(Node node)
        {
            if (node == null)
            {
                return 0;
            }
            return 1 + Math.Max(Height(node.Left), Height(node.Right));
        }
        
        /// <summary>
        /// 获取节点数量
        /// </summary>
        public int Count()
        {
            return Count(_root);
        }
        
        private int Count(Node node)
        {
            if (node == null)
            {
                return 0;
            }
            return 1 + Count(node.Left) + Count(node.Right);
        }
        
        /// <summary>
        /// 检查树是否为空
        /// </summary>
        public bool IsEmpty()
        {
            return _root == null;
        }
        
        /// <summary>
        /// 获取根节点
        /// </summary>
        public Node GetRoot()
        {
            return _root;
        }
        
        /// <summary>
        /// 将树转换为字符串（层次结构）
        /// </summary>
        public string ToTreeString()
        {
            if (_root == null)
            {
                return "空树";
            }
            
            var result = new System.Text.StringBuilder();
            PrintTree(_root, 0, result);
            return result.ToString();
        }
        
        private void PrintTree(Node node, int level, System.Text.StringBuilder result)
        {
            if (node != null)
            {
                PrintTree(node.Right, level + 1, result);
                
                for (int i = 0; i < level; i++)
                {
                    result.Append("    ");
                }
                result.AppendLine(node.Value.ToString());
                
                PrintTree(node.Left, level + 1, result);
            }
        }
    }
}
