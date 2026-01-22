using System;
using System.Collections.Generic;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 队列的应用示例
    /// 
    /// 【示例1：任务调度器】
    /// 模拟操作系统的任务调度，使用优先级队列
    /// 
    /// 【示例2：生产者-消费者问题】
    /// 模拟生产者和消费者通过队列进行通信
    /// 
    /// 【示例3：图的广度优先搜索】
    /// 使用队列实现BFS算法
    /// </summary>
    public class QueueExamples
    {
        /// <summary>
        /// 示例1：使用队列模拟打印机任务队列
        /// 
        /// 【应用场景】
        /// 当多个用户同时发送打印任务时，打印机需要按顺序处理任务
        /// </summary>
        public static void PrinterQueueExample()
        {
            Console.WriteLine("=== 示例1：打印机任务队列 ===");
            
            // 创建任务队列
            var printQueue = new DataStructures.Queue<PrintTask>();
            
            // 添加打印任务
            printQueue.Enqueue(new PrintTask("文档1.docx", 5));  // 5页
            printQueue.Enqueue(new PrintTask("报告.pdf", 12));   // 12页
            printQueue.Enqueue(new PrintTask("图片.png", 3));    // 3页
            printQueue.Enqueue(new PrintTask("表格.xlsx", 8));   // 8页
            
            Console.WriteLine("初始队列状态:");
            Console.WriteLine($"队列长度: {printQueue.Size()}");
            
            // 模拟打印机处理任务
            Console.WriteLine("\n开始打印任务:");
            while (!printQueue.IsEmpty())
            {
                PrintTask task = printQueue.Dequeue();
                Console.WriteLine($"正在打印: {task.FileName} ({task.Pages}页)");
                Console.WriteLine($"剩余任务数: {printQueue.Size()}");
            }
            
            Console.WriteLine("\n所有任务打印完成!");
        }

        /// <summary>
        /// 示例2：使用队列实现广度优先搜索(BFS)
        /// 
        /// 【算法原理】
        /// BFS从起点开始，先访问所有相邻节点，然后依次访问这些节点的相邻节点
        /// 队列保证了我们按层次顺序访问节点
        /// </summary>
        public static void BreadthFirstSearchExample()
        {
            Console.WriteLine("\n=== 示例2：图的广度优先搜索 ===");
            
            // 创建图
            var graph = new Dictionary<string, List<string>>
            {
                // A是起点，与B、C、D相连
                { "A", new List<string> { "B", "C", "D" } },
                { "B", new List<string> { "E", "F" } },
                { "C", new List<string> { "F" } },
                { "D", new List<string> { "G" } },
                { "E", new List<string> { } },
                { "F", new List<string> { "H" } },
                { "G", new List<string> { } },
                { "H", new List<string> { } }
            };
            
            string startNode = "A";
            string targetNode = "H";
            
            Console.WriteLine($"从节点 {startNode} 开始搜索到节点 {targetNode}");
            
            // BFS算法
            var visited = new HashSet<string>();
            var queue = new DataStructures.Queue<string>();
            
            queue.Enqueue(startNode);
            visited.Add(startNode);
            
            bool found = false;
            int step = 0;
            
            while (!queue.IsEmpty() && !found)
            {
                int levelSize = queue.Size();
                Console.WriteLine($"\n第 {step} 层:");
                
                for (int i = 0; i < levelSize; i++)
                {
                    string node = queue.Dequeue();
                    Console.Write($"访问节点: {node}");
                    
                    // 找到目标节点
                    if (node == targetNode)
                    {
                        Console.WriteLine(" <- 找到目标!");
                        found = true;
                        break;
                    }
                    Console.WriteLine();
                    
                    // 将未访问的邻居加入队列
                    if (graph.ContainsKey(node))
                    {
                        foreach (var neighbor in graph[node])
                        {
                            if (!visited.Contains(neighbor))
                            {
                                visited.Add(neighbor);
                                queue.Enqueue(neighbor);
                            }
                        }
                    }
                }
                step++;
            }
            
            if (!found)
            {
                Console.WriteLine($"\n未找到节点 {targetNode}");
            }
            else
            {
                Console.WriteLine($"\n搜索完成! 在第 {step} 层找到节点 {targetNode}");
                Console.WriteLine($"共访问了 {visited.Count} 个节点");
            }
        }

        /// <summary>
        /// 示例3：使用队列实现循环队列（股票交易模拟）
        /// 
        /// 【应用场景】
        /// 模拟股票交易中最近k个交易价格的最大值
        /// </summary>
        public static void CircularBufferExample()
        {
            Console.WriteLine("\n=== 示例3：滑动窗口最大值 ===");
            
            // 模拟股票价格序列
            int[] prices = { 100, 90, 85, 95, 105, 110, 100, 90 };
            int windowSize = 3;
            
            Console.WriteLine($"股票价格: [{string.Join(", ", prices)}]");
            Console.WriteLine($"窗口大小: {windowSize}");
            
            // 使用双端队列实现滑动窗口最大值
            var result = CalculateSlidingWindowMax(prices, windowSize);
            
            Console.WriteLine($"\n滑动窗口最大值:");
            for (int i = 0; i < result.Count; i++)
            {
                Console.WriteLine($"窗口 [{i} - {i + windowSize - 1}]: 最大值 = {result[i]}");
            }
        }
        
        /// <summary>
        /// 计算滑动窗口最大值
        /// 使用双端队列优化，时间复杂度O(n)
        /// </summary>
        private static List<int> CalculateSlidingWindowMax(int[] nums, int k)
        {
            var result = new List<int>();
            var deque = new LinkedList<int>();  // 存储索引
            
            for (int i = 0; i < nums.Length; i++)
            {
                // 移除不在当前窗口内的元素
                while (deque.Count > 0 && deque.First.Value < i - k + 1)
                {
                    deque.RemoveFirst();
                }
                
                // 移除比当前元素小的元素（它们永远不会成为最大值）
                while (deque.Count > 0 && nums[deque.Last.Value] < nums[i])
                {
                    deque.RemoveLast();
                }
                
                // 添加当前元素索引
                deque.AddLast(i);
                
                // 当窗口大小达到k时，添加最大值到结果
                if (i >= k - 1)
                {
                    result.Add(nums[deque.First.Value]);
                }
            }
            
            return result;
        }
    }

    /// <summary>
    /// 打印任务类
    /// </summary>
    public class PrintTask
    {
        public string FileName { get; }
        public int Pages { get; }
        
        public PrintTask(string fileName, int pages)
        {
            FileName = fileName;
            Pages = pages;
        }
    }
}
