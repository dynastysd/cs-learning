using System;
using System.Collections.Generic;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 二叉搜索树的应用示例
    /// 
    /// 【示例1：动态集合操作】
    /// 使用BST实现集合的插入、删除、查找
    /// 
    /// 【示例2：范围搜索】
    /// 找出指定范围内的所有值
    /// 
    /// 【示例3：第K小元素】
    /// 找出树中第K小的元素
    /// 
    /// 【示例4：验证二叉搜索树】
    /// 检查给定的树是否是有效的BST
    /// </summary>
    public class BinarySearchTreeExamples
    {
        /// <summary>
        /// 示例1：动态集合操作
        /// 
        /// 【BST作为集合的优点】
        /// 1. 动态大小：不像数组需要预先分配空间
        /// 2. 高效查找：O(log n)时间复杂度
        /// 3. 自动排序：中序遍历得到有序序列
        /// </summary>
        public static void DynamicSetExample()
        {
            Console.WriteLine("=== 示例1：动态集合操作 ===");
            
            var bst = new DataStructures.BinarySearchTree<int>();
            
            // 插入元素
            int[] values = { 50, 30, 70, 20, 40, 60, 80 };
            Console.WriteLine("插入元素:");
            foreach (int v in values)
            {
                bst.Insert(v);
                Console.WriteLine($"插入 {v}");
            }
            
            Console.WriteLine($"\n树结构:");
            Console.WriteLine(bst.ToTreeString());
            
            Console.WriteLine("\n遍历方式:");
            Console.WriteLine($"前序遍历: [{string.Join(", ", bst.PreOrder())}]");
            Console.WriteLine($"中序遍历: [{string.Join(", ", bst.InOrder())}] (有序)");
            Console.WriteLine($"后序遍历: [{string.Join(", ", bst.PostOrder())}]");
            Console.WriteLine($"层次遍历: [{string.Join(", ", bst.LevelOrder())}]");
            
            // 查找元素
            Console.WriteLine("\n查找测试:");
            Console.WriteLine($"查找 40: {bst.Search(40)}");
            Console.WriteLine($"查找 45: {bst.Search(45)}");
            
            // 找最小最大值
            Console.WriteLine($"\n最小值: {bst.Min()}");
            Console.WriteLine($"最大值: {bst.Max()}");
            
            // 删除元素
            Console.WriteLine("\n删除节点 30 (有两个子节点):");
            bst.Delete(30);
            Console.WriteLine($"中序遍历: [{string.Join(", ", bst.InOrder())}]");
        }

        /// <summary>
        /// 示例2：范围搜索
        /// 
        /// 【应用场景】
        /// 数据库查询中的范围查询，如查找价格在100-500之间的商品
        /// 
        /// 【算法原理】
        /// 利用BST的有序性，可以高效地进行范围搜索
        /// </summary>
        public static void RangeSearchExample()
        {
            Console.WriteLine("\n=== 示例2：范围搜索 ===");
            
            var bst = new DataStructures.BinarySearchTree<int>();
            int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45, 65, 75, 90 };
            foreach (int v in values)
            {
                bst.Insert(v);
            }
            
            Console.WriteLine($"树中所有元素: [{string.Join(", ", bst.InOrder())}]");
            
            int low = 25;
            int high = 65;
            var result = RangeSearch(bst, low, high);
            
            Console.WriteLine($"\n范围搜索 [{low}, {high}]: [{string.Join(", ", result)}]");
        }
        
        /// <summary>
        /// 范围搜索算法
        /// </summary>
        private static List<int> RangeSearch(DataStructures.BinarySearchTree<int> bst, int low, int high)
        {
            var result = new List<int>();
            RangeSearch(bst.GetRoot(), low, high, result);
            return result;
        }
        
        /// <summary>
        /// 递归进行范围搜索
        /// </summary>
        private static void RangeSearch(DataStructures.BinarySearchTree<int>.Node node, 
                                        int low, int high, List<int> result)
        {
            if (node == null)
            {
                return;
            }
            
            // 如果当前节点值大于等于low，搜索左子树
            if (node.Value.CompareTo(low) >= 0)
            {
                RangeSearch(node.Left, low, high, result);
            }
            
            // 如果当前节点值在范围内，添加到结果
            if (node.Value.CompareTo(low) >= 0 && node.Value.CompareTo(high) <= 0)
            {
                result.Add(node.Value);
            }
            
            // 如果当前节点值小于等于high，搜索右子树
            if (node.Value.CompareTo(high) <= 0)
            {
                RangeSearch(node.Right, low, high, result);
            }
        }

        /// <summary>
        /// 示例3：找出第K小的元素
        /// 
        /// 【算法原理】
        /// 1. 计算左子树的节点数
        /// 2. 如果k等于左子树节点数+1，返回当前节点
        /// 3. 如果k大于左子树节点数+1，在右子树中找
        /// 4. 如果k小于左子树节点数+1，在左子树中找
        /// </summary>
        public static void KthSmallestExample()
        {
            Console.WriteLine("\n=== 示例3：第K小元素 ===");
            
            var bst = new DataStructures.BinarySearchTree<int>();
            int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45, 65, 75, 90 };
            foreach (int v in values)
            {
                bst.Insert(v);
            }
            
            Console.WriteLine($"树中元素: [{string.Join(", ", bst.InOrder())}]");
            Console.WriteLine($"节点总数: {bst.Count()}");
            
            // 找第K小的元素
            for (int k = 1; k <= 7; k++)
            {
                int kth = FindKthSmallest(bst, k);
                Console.WriteLine($"第 {k} 小的元素: {kth}");
            }
        }
        
        /// <summary>
        /// 找第K小的元素
        /// </summary>
        private static int FindKthSmallest(DataStructures.BinarySearchTree<int> bst, int k)
        {
            return FindKthSmallest(bst.GetRoot(), ref k);
        }
        
        /// <summary>
        /// 递归找第K小的元素
        /// </summary>
        private static int FindKthSmallest(DataStructures.BinarySearchTree<int>.Node node, ref int k)
        {
            if (node == null)
            {
                return -1;
            }
            
            // 先在左子树中找
            int leftResult = FindKthSmallest(node.Left, ref k);
            if (k == 0)
            {
                return leftResult;
            }
            
            // 当前节点是第k小的
            k--;
            if (k == 0)
            {
                return node.Value;
            }
            
            // 在右子树中找
            return FindKthSmallest(node.Right, ref k);
        }

        /// <summary>
        /// 示例4：验证二叉搜索树
        /// 
        /// 【验证条件】
        /// 1. 左子树的所有节点值都小于当前节点
        /// 2. 右子树的所有节点值都大于当前节点
        /// 3. 左右子树也必须是二叉搜索树
        /// </summary>
        public static void ValidateBSTExample()
        {
            Console.WriteLine("\n=== 示例4：验证二叉搜索树 ===");
            
            // 示例1：有效的BST
            var validBST = new DataStructures.BinarySearchTree<int>();
            validBST.Insert(50);
            validBST.Insert(30);
            validBST.Insert(70);
            validBST.Insert(20);
            validBST.Insert(40);
            validBST.Insert(60);
            validBST.Insert(80);
            
            Console.WriteLine("有效的BST:");
            Console.WriteLine(validBST.ToTreeString());
            Console.WriteLine($"验证结果: {IsValidBST(validBST.GetRoot())}");
            
            // 示例2：无效的BST
            var invalidBST = new DataStructures.BinarySearchTree<int>.Node(50);
            invalidBST.Left = new DataStructures.BinarySearchTree<int>.Node(30);
            invalidBST.Right = new DataStructures.BinarySearchTree<int>.Node(70);
            invalidBST.Left.Right = new DataStructures.BinarySearchTree<int>.Node(60); // 错误！60 > 30
            
            Console.WriteLine("\n无效的BST (30的右子节点是60):");
            Console.WriteLine($"验证结果: {IsValidBST(invalidBST)}");
        }
        
        /// <summary>
        /// 验证是否为有效的BST
        /// </summary>
        private static bool IsValidBST(DataStructures.BinarySearchTree<int>.Node node)
        {
            return IsValidBST(node, null, null);
        }
        
        /// <summary>
        /// 验证BST（使用上下界）
        /// </summary>
        private static bool IsValidBST(DataStructures.BinarySearchTree<int>.Node node, 
                                       int? min, int? max)
        {
            if (node == null)
            {
                return true;
            }
            
            // 检查当前节点值是否在范围内
            if ((min.HasValue && node.Value.CompareTo(min.Value) <= 0) ||
                (max.HasValue && node.Value.CompareTo(max.Value) >= 0))
            {
                return false;
            }
            
            // 递归验证左子树（当前节点是上界）
            if (!IsValidBST(node.Left, min, node.Value))
            {
                return false;
            }
            
            // 递归验证右子树（当前节点是下界）
            if (!IsValidBST(node.Right, node.Value, max))
            {
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// 示例5：最近公共祖先(LCA)
        /// 
        /// 【问题】
        /// 在二叉搜索树中找两个节点的最近公共祖先
        /// 
        /// 【算法原理】
        /// 从根节点开始，根据节点值与根节点的大小关系决定搜索方向
        /// </summary>
        public static void LCAAttempt()
        {
            Console.WriteLine("\n=== 示例5：最近公共祖先 ===");
            
            var bst = new DataStructures.BinarySearchTree<int>();
            int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45, 65, 75, 90 };
            foreach (int v in values)
            {
                bst.Insert(v);
            }
            
            // 找节点10和45的最近公共祖先
            int node1 = 10;
            int node2 = 45;
            var lca = FindLCA(bst, node1, node2);
            
            Console.WriteLine($"节点 {node1} 和 {node2} 的最近公共祖先: {lca?.Value ?? -1}");
        }
        
        /// <summary>
        /// 找最近公共祖先
        /// </summary>
        private static DataStructures.BinarySearchTree<int>.Node FindLCA(
            DataStructures.BinarySearchTree<int> bst, int node1, int node2)
        {
            return FindLCA(bst.GetRoot(), node1, node2);
        }
        
        /// <summary>
        /// 递归找最近公共祖先
        /// </summary>
        private static DataStructures.BinarySearchTree<int>.Node FindLCA(
            DataStructures.BinarySearchTree<int>.Node node, int node1, int node2)
        {
            if (node == null)
            {
                return null;
            }
            
            // 如果当前节点就是其中一个，返回当前节点
            if (node.Value.Equals(node1) || node.Value.Equals(node2))
            {
                return node;
            }
            
            // 如果两个节点都在左子树
            if (node1 < node.Value && node2 < node.Value)
            {
                return FindLCA(node.Left, node1, node2);
            }
            
            // 如果两个节点都在右子树
            if (node1 > node.Value && node2 > node.Value)
            {
                return FindLCA(node.Right, node1, node2);
            }
            
            // 一个在左子树，一个在右子树，当前节点就是LCA
            return node;
        }
    }
}
