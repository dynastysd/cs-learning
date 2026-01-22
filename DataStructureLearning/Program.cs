using System;

namespace DataStructureLearning
{
    /// <summary>
    /// 数据结构学习项目 - 主程序
    /// 
    /// 本项目包含了六种基本数据结构的实现和详细示例：
    /// 1. 栈(Stack) - 后进先出(LIFO)
    /// 2. 队列(Queue) - 先进先出(FIFO)
    /// 3. 链表(LinkedList) - 线性表
    /// 4. 堆(Heap) - 完全二叉树
    /// 5. 树(Tree) - 二叉搜索树
    /// 6. 图(Graph) - 非线性数据结构
    /// 
    /// 每个数据结构都包含：
    /// - 完整的实现代码（带中文注释）
    /// - 实际应用场景示例
    /// - 算法原理解释
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          数据结构学习项目 - C#实现                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            
            // 栈的应用示例
            Console.WriteLine("【栈 Stack】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.StackExamples.BrowserNavigationExample();
            Examples.StackExamples.BracketMatchingExample();
            Examples.StackExamples.PostfixExpressionExample();
            
            // 队列的应用示例
            Console.WriteLine("\n【队列 Queue】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.QueueExamples.PrinterQueueExample();
            Examples.QueueExamples.BreadthFirstSearchExample();
            Examples.QueueExamples.CircularBufferExample();
            
            // 链表的应用示例
            Console.WriteLine("\n【链表 LinkedList】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.LinkedListExamples.LRU_CacheExample();
            Examples.LinkedListExamples.PolynomialExample();
            Examples.LinkedListExamples.JosephusProblemExample();
            
            // 堆的应用示例
            Console.WriteLine("\n【堆 Heap】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.HeapExamples.TopKExample();
            Examples.HeapExamples.TopKWithMaxHeapExample();
            Examples.HeapExamples.HeapSortExample();
            Examples.HeapExamples.MergeSortedArraysExample();
            Examples.HeapExamples.PriorityQueueExample();
            
            // 树的应用示例
            Console.WriteLine("\n【树 Tree - 二叉搜索树】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.BinarySearchTreeExamples.DynamicSetExample();
            Examples.BinarySearchTreeExamples.RangeSearchExample();
            Examples.BinarySearchTreeExamples.KthSmallestExample();
            Examples.BinarySearchTreeExamples.ValidateBSTExample();
            Examples.BinarySearchTreeExamples.LCAAttempt();
            
            // 图的应用示例
            Console.WriteLine("\n【图 Graph】");
            Console.WriteLine("─".PadRight(60, '─'));
            Examples.GraphExamples.SocialNetworkExample();
            Examples.GraphExamples.MapNavigationExample();
            Examples.GraphExamples.TopologicalSortExample();
            Examples.GraphExamples.CoursePrerequisiteExample();
            Examples.GraphExamples.NetworkRoutingExample();
            
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    运行完成!                                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        }
    }
}
