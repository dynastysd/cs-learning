using System;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 链表的应用示例
    /// 
    /// 【示例1：LRU缓存】
    /// Least Recently Used缓存，使用链表实现
    /// 
    /// 【示例2：多项式运算】
    /// 使用链表表示多项式并实现加法运算
    /// 
    /// 【示例3：约瑟夫环问题】
    /// 经典算法问题，使用循环链表解决
    /// </summary>
    public class LinkedListExamples
    {
        /// <summary>
        /// 示例1：实现LRU缓存（最近最少使用缓存）
        /// 
        /// 【LRU缓存原理】
        /// 1. 当缓存满时，优先淘汰最久未被访问的数据
        /// 2. 新访问的数据放到链表头部
        /// 3. 每次访问数据时，将该数据移到头部
        /// 
        /// 【为什么用链表？】
        /// - O(1)时间在头部插入
        /// - O(1)时间删除任意节点（如果知道节点位置）
        /// </summary>
        public static void LRU_CacheExample()
        {
            Console.WriteLine("=== 示例1：LRU缓存实现 ===");
            
            var cache = new LRUCache<string, int>(3);
            
            // 模拟缓存操作
            cache.Put("A", 1);
            cache.Put("B", 2);
            cache.Put("C", 3);
            
            Console.WriteLine("初始缓存状态:");
            cache.Print();
            
            Console.WriteLine("\n访问A（将A移到头部）:");
            cache.Get("A");
            cache.Print();
            
            Console.WriteLine("\n添加D（缓存满，淘汰B）:");
            cache.Put("D", 4);
            cache.Print();
            
            Console.WriteLine("\n添加E（缓存满，淘汰C）:");
            cache.Put("E", 5);
            cache.Print();
        }

        /// <summary>
        /// 示例2：多项式运算
        /// 
        /// 【多项式表示】
        /// 使用链表存储多项式的各项，每项包含系数和指数
        /// 例如: 3x^2 + 2x + 1 表示为: (3,2) -> (2,1) -> (1,0)
        /// 
        /// 【多项式加法算法】
        /// 1. 同时遍历两个多项式
        /// 2. 比较当前项的指数：
        ///    - 指数相同：系数相加
        ///    - 指数不同：将较大指数的项加入结果
        /// </summary>
        public static void PolynomialExample()
        {
            Console.WriteLine("\n=== 示例2：多项式运算 ===");
            
            // 多项式1: 3x^3 + 2x^2 + x + 5
            var poly1 = new Polynomial();
            poly1.AddTerm(3, 3);
            poly1.AddTerm(2, 2);
            poly1.AddTerm(1, 1);
            poly1.AddTerm(5, 0);
            
            // 多项式2: 4x^2 + 3x + 2
            var poly2 = new Polynomial();
            poly2.AddTerm(4, 2);
            poly2.AddTerm(3, 1);
            poly2.AddTerm(2, 0);
            
            Console.WriteLine("多项式1: " + poly1);
            Console.WriteLine("多项式2: " + poly2);
            
            // 多项式加法
            var result = Polynomial.Add(poly1, poly2);
            Console.WriteLine("相加结果: " + result);
            
            // 多项式乘法
            var product = Polynomial.Multiply(poly1, poly2);
            Console.WriteLine("相乘结果: " + product);
        }

        /// <summary>
        /// 示例3：约瑟夫环问题
        /// 
        /// 【问题描述】
        /// N个人围成一圈，从第K个人开始报数，数到M的人出列，
        /// 然后从下一个人继续报数，直到所有人都出列。
        /// 
        /// 【问题变形】
        /// 著名的约瑟夫问题：N=41，M=3，求最后存活的人是谁？
        /// </summary>
        public static void JosephusProblemExample()
        {
            Console.WriteLine("\n=== 示例3：约瑟夫环问题 ===");
            
            int n = 7;  // 7个人
            int m = 3;  // 数到3出列
            
            Console.WriteLine($"约瑟夫环问题: {n}人围成一圈，每第{m}人出列");
            
            // 使用循环链表解决
            var result = JosephusProblem(n, m);
            
            Console.WriteLine($"\n出列顺序:");
            foreach (int person in result.Ordered)
            {
                Console.Write(person + " ");
            }
            
            Console.WriteLine($"\n最后存活的人: {result.Survivor}");
        }
        
        /// <summary>
        /// 解决约瑟夫问题
        /// </summary>
        private static (System.Collections.Generic.List<int> Ordered, int Survivor) JosephusProblem(int n, int m)
        {
            var ordered = new System.Collections.Generic.List<int>();
            
            // 使用列表模拟循环链表
            var people = new System.Collections.Generic.List<int>();
            for (int i = 1; i <= n; i++)
            {
                people.Add(i);
            }
            
            int index = 0;
            
            Console.WriteLine("淘汰过程:");
            
            while (people.Count > 0)
            {
                // 计算要淘汰的人的位置
                index = (index + m - 1) % people.Count;
                
                // 淘汰当前的人
                int eliminated = people[index];
                Console.WriteLine($"淘汰: {eliminated}");
                ordered.Add(eliminated);
                
                // 从列表中移除
                people.RemoveAt(index);
            }
            
            return (ordered, ordered[^1]);
        }
    }

    /// <summary>
    /// LRU缓存实现
    /// </summary>
    public class LRUCache<TKey, TValue>
    {
        // 使用字典存储键到节点的映射
        private readonly System.Collections.Generic.Dictionary<TKey, DataStructures.LinkedList<TKey>.Node> _cache;
        
        // 使用双向链表存储访问顺序（头部是最近访问的）
        private readonly DataStructures.LinkedList<TKey> _lruList;
        
        private readonly int _capacity;
        
        public LRUCache(int capacity)
        {
            _capacity = capacity;
            _cache = new System.Collections.Generic.Dictionary<TKey, DataStructures.LinkedList<TKey>.Node>();
            _lruList = new DataStructures.LinkedList<TKey>();
        }
        
        /// <summary>
        /// 获取缓存值
        /// </summary>
        public TValue Get(TKey key)
        {
            if (!_cache.ContainsKey(key))
            {
                throw new KeyNotFoundException($"键 {key} 不存在于缓存中");
            }
            
            // 将访问的节点移到链表头部
            var node = _cache[key];
            _lruList.Remove(node.Data);
            _lruList.AddFirst(node.Data);
            
            return default;
        }
        
        /// <summary>
        /// 设置缓存值
        /// </summary>
        public void Put(TKey key, TValue value)
        {
            // 如果键已存在，更新并移到头部
            if (_cache.ContainsKey(key))
            {
                _lruList.Remove(key);
                _lruList.AddFirst(key);
                return;
            }
            
            // 如果缓存已满，淘汰最久未使用的
            if (_cache.Count >= _capacity)
            {
                var lastKey = GetLastKey();
                _lruList.RemoveLast();
                _cache.Remove(lastKey);
            }
            
            // 添加新项到头部
            _lruList.AddFirst(key);
            _cache[key] = _lruList.GetHead();
        }
        
        /// <summary>
        /// 获取最久未使用的键
        /// </summary>
        private TKey GetLastKey()
        {
            var node = _lruList.GetHead();
            while (node.Next != null)
            {
                node = node.Next;
            }
            return node.Data;
        }
        
        /// <summary>
        /// 打印缓存状态
        /// </summary>
        public void Print()
        {
            Console.WriteLine("缓存内容 (最近访问 -> 最久未访问):");
            Console.WriteLine(_lruList.ToString());
        }
    }

    /// <summary>
    /// 多项式类
    /// </summary>
    public class Polynomial
    {
        // 存储多项式项，每项包含系数和指数
        private class Term
        {
            public double Coefficient { get; set; }
            public int Exponent { get; set; }
            public Term Next { get; set; }
            
            public Term(double coefficient, int exponent)
            {
                Coefficient = coefficient;
                Exponent = exponent;
                Next = null;
            }
        }
        
        private Term _head;
        
        /// <summary>
        /// 添加项
        /// </summary>
        public void AddTerm(double coefficient, int exponent)
        {
            if (coefficient == 0) return;
            
            // 按指数降序插入
            Term newTerm = new Term(coefficient, exponent);
            
            if (_head == null || exponent > _head.Exponent)
            {
                newTerm.Next = _head;
                _head = newTerm;
                return;
            }
            
            Term current = _head;
            while (current.Next != null && current.Next.Exponent > exponent)
            {
                current = current.Next;
            }
            
            // 如果已存在相同指数的项，合并
            if (current.Exponent == exponent)
            {
                current.Coefficient += coefficient;
            }
            else
            {
                newTerm.Next = current.Next;
                current.Next = newTerm;
            }
        }
        
        /// <summary>
        /// 多项式加法
        /// </summary>
        public static Polynomial Add(Polynomial p1, Polynomial p2)
        {
            var result = new Polynomial();
            
            Term current = p1._head;
            while (current != null)
            {
                result.AddTerm(current.Coefficient, current.Exponent);
                current = current.Next;
            }
            
            current = p2._head;
            while (current != null)
            {
                result.AddTerm(current.Coefficient, current.Exponent);
                current = current.Next;
            }
            
            return result;
        }
        
        /// <summary>
        /// 多项式乘法
        /// </summary>
        public static Polynomial Multiply(Polynomial p1, Polynomial p2)
        {
            var result = new Polynomial();
            
            Term term1 = p1._head;
            while (term1 != null)
            {
                Term term2 = p2._head;
                while (term2 != null)
                {
                    result.AddTerm(term1.Coefficient * term2.Coefficient, 
                                   term1.Exponent + term2.Exponent);
                    term2 = term2.Next;
                }
                term1 = term1.Next;
            }
            
            return result;
        }
        
        /// <summary>
        /// 多项式求值
        /// </summary>
        public double Evaluate(double x)
        {
            double result = 0;
            double power = 1;
            
            // 计算x^n，累加各项
            for (int i = 0; i <= GetHighestExponent(); i++)
            {
                Term current = FindTerm(i);
                if (current != null)
                {
                    result += current.Coefficient * power;
                }
                power *= x;
            }
            
            return result;
        }
        
        private int GetHighestExponent()
        {
            return _head?.Exponent ?? 0;
        }
        
        private Term FindTerm(int exponent)
        {
            Term current = _head;
            while (current != null)
            {
                if (current.Exponent == exponent)
                    return current;
                current = current.Next;
            }
            return null;
        }
        
        /// <summary>
        /// 转换为字符串
        /// </summary>
        public override string ToString()
        {
            if (_head == null)
                return "0";
            
            var result = new System.Text.StringBuilder();
            Term current = _head;
            bool first = true;
            
            while (current != null)
            {
                if (!first && current.Coefficient > 0)
                {
                    result.Append(" + ");
                }
                else if (!first && current.Coefficient < 0)
                {
                    result.Append(" - ");
                }
                
                double absCoeff = Math.Abs(current.Coefficient);
                if (absCoeff != 1 || current.Exponent == 0)
                {
                    result.Append(absCoeff);
                }
                
                if (current.Exponent > 0)
                {
                    result.Append("x");
                    if (current.Exponent > 1)
                    {
                        result.Append($"^{current.Exponent}");
                    }
                }
                
                first = false;
                current = current.Next;
            }
            
            return result.ToString();
        }
    }
}
