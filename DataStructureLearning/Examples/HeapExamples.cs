using System;
using System.Collections.Generic;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 堆的应用示例
    /// 
    /// 【示例1：Top-K问题】
    /// 找出数组中最小的K个数
    /// 
    /// 【示例2：堆排序】
    /// 使用堆实现排序算法
    /// 
    /// 【示例3：哈夫曼编码】
    /// 使用最小堆构建哈夫曼树
    /// 
    /// 【示例4：合并有序数组】
    /// 使用最小堆合并多个有序数组
    /// </summary>
    public class HeapExamples
    {
        /// <summary>
        /// 示例1：使用最小堆找最小的K个数
        /// 
        /// 【算法原理】
        /// 维护一个大小为K的最小堆，遍历数组：
        /// 1. 如果堆未满，直接插入
        /// 2. 如果堆已满，检查当前元素是否比堆顶小：
        ///    - 如果是，替换堆顶并调整
        ///    - 如果不是，忽略
        /// </summary>
        public static void TopKExample()
        {
            Console.WriteLine("=== 示例1：Top-K问题 ===");
            
            int[] nums = { 10, 5, 8, 3, 7, 2, 9, 1, 4, 6 };
            int k = 3;
            
            Console.WriteLine($"数组: [{string.Join(", ", nums)}]");
            Console.WriteLine($"找出最小的 {k} 个数");
            
            var result = FindTopK(nums, k);
            
            Console.WriteLine($"\n最小的 {k} 个数: [{string.Join(", ", result)}]");
        }
        
        /// <summary>
        /// 使用最小堆找最小的K个数
        /// </summary>
        private static List<int> FindTopK(int[] nums, int k)
        {
            var minHeap = new DataStructures.MinHeap<int>();
            
            foreach (int num in nums)
            {
                if (minHeap.Size() < k)
                {
                    // 堆未满，直接插入
                    minHeap.Insert(num);
                }
                else if (num < minHeap.Peek())
                {
                    // 当前元素比堆顶小，替换堆顶
                    minHeap.ExtractMin();
                    minHeap.Insert(num);
                }
            }
            
            // 提取所有元素（无序）
            var result = new List<int>();
            while (!minHeap.IsEmpty())
            {
                result.Add(minHeap.ExtractMin());
            }
            
            return result;
        }

        /// <summary>
        /// 示例2：使用最大堆找最大的K个数
        /// 
        /// 【算法原理】
        /// 使用最大堆，可以在O(n log K)时间内完成
        /// </summary>
        public static void TopKWithMaxHeapExample()
        {
            Console.WriteLine("\n=== 示例2：使用最大堆找最大的K个数 ===");
            
            int[] nums = { 10, 5, 8, 3, 7, 2, 9, 1, 4, 6 };
            int k = 4;
            
            Console.WriteLine($"数组: [{string.Join(", ", nums)}]");
            Console.WriteLine($"找出最大的 {k} 个数");
            
            var result = FindTopKWithMaxHeap(nums, k);
            
            Console.WriteLine($"\n最大的 {k} 个数: [{string.Join(", ", result)}]");
        }
        
        /// <summary>
        /// 使用最大堆找最大的K个数
        /// </summary>
        private static List<int> FindTopKWithMaxHeap(int[] nums, int k)
        {
            var maxHeap = new DataStructures.MaxHeap<int>();
            
            foreach (int num in nums)
            {
                if (maxHeap.Size() < k)
                {
                    maxHeap.Insert(num);
                }
                else if (num > maxHeap.Peek())
                {
                    maxHeap.ExtractMax();
                    maxHeap.Insert(num);
                }
            }
            
            var result = new List<int>();
            while (!maxHeap.IsEmpty())
            {
                result.Add(maxHeap.ExtractMax());
            }
            
            return result;
        }

        /// <summary>
        /// 示例3：堆排序
        /// 
        /// 【算法原理】
        /// 1. 构建最大堆
        /// 2. 重复执行：交换堆顶和最后一个元素，然后对堆顶进行下沉操作
        /// 
        /// 【时间复杂度】
        /// - 构建堆：O(n)
        /// - 排序：O(n log n)
        /// - 总体：O(n log n)
        /// 
        /// 【稳定性】
        /// 堆排序是不稳定的排序算法
        /// </summary>
        public static void HeapSortExample()
        {
            Console.WriteLine("\n=== 示例3：堆排序 ===");
            
            int[] nums = { 10, 5, 8, 3, 7, 2, 9, 1, 4, 6 };
            
            Console.WriteLine($"原始数组: [{string.Join(", ", nums)}]");
            
            HeapSort(nums);
            
            Console.WriteLine($"排序后: [{string.Join(", ", nums)}]");
        }
        
        /// <summary>
        /// 堆排序算法
        /// </summary>
        private static void HeapSort(int[] nums)
        {
            int n = nums.Length;
            
            // 1. 构建最大堆
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Heapify(nums, n, i);
            }
            
            // 2. 排序：重复提取最大值
            for (int i = n - 1; i > 0; i--)
            {
                // 交换堆顶和最后一个元素
                Swap(nums, 0, i);
                
                // 对堆顶进行下沉操作
                Heapify(nums, i, 0);
            }
        }
        
        /// <summary>
        /// 对指定节点进行下沉操作
        /// </summary>
        private static void Heapify(int[] nums, int n, int i)
        {
            int largest = i;        // 假设当前节点最大
            int left = 2 * i + 1;   // 左子节点
            int right = 2 * i + 2;  // 右子节点
            
            // 如果左子节点比父节点大
            if (left < n && nums[left] > nums[largest])
            {
                largest = left;
            }
            
            // 如果右子节点比当前最大值大
            if (right < n && nums[right] > nums[largest])
            {
                largest = right;
            }
            
            // 如果最大值不是当前节点，交换并继续下沉
            if (largest != i)
            {
                Swap(nums, i, largest);
                Heapify(nums, n, largest);
            }
        }
        
        /// <summary>
        /// 交换数组中的两个元素
        /// </summary>
        private static void Swap(int[] nums, int i, int j)
        {
            int temp = nums[i];
            nums[i] = nums[j];
            nums[j] = temp;
        }

        /// <summary>
        /// 示例4：使用最小堆合并K个有序数组
        /// 
        /// 【算法原理】
        /// 1. 将每个数组的第一个元素放入最小堆
        /// 2. 重复提取堆中最小值，添加到结果
        /// 3. 将该元素所在数组的下一个元素放入堆中
        /// 
        /// 【时间复杂度】
        /// O(n log k)，其中n是总元素数，k是数组个数
        /// </summary>
        public static void MergeSortedArraysExample()
        {
            Console.WriteLine("\n=== 示例4：合并有序数组 ===");
            
            int[][] sortedArrays = new int[][]
            {
                new int[] { 1, 4, 7 },
                new int[] { 2, 5, 8 },
                new int[] { 3, 6, 9 }
            };
            
            Console.WriteLine("待合并的有序数组:");
            for (int i = 0; i < sortedArrays.Length; i++)
            {
                Console.WriteLine($"数组{i + 1}: [{string.Join(", ", sortedArrays[i])}]");
            }
            
            var result = MergeSortedArrays(sortedArrays);
            
            Console.WriteLine($"\n合并结果: [{string.Join(", ", result)}]");
        }
        
        /// <summary>
        /// 使用最小堆合并多个有序数组
        /// </summary>
        private static List<int> MergeSortedArrays(int[][] arrays)
        {
            var result = new List<int>();
            
            // 最小堆存储(元素值, 数组索引, 元素索引)
            var minHeap = new DataStructures.MinHeap<(int Value, int ArrayIndex, int ElementIndex)>();
            
            // 初始化：添加每个数组的第一个元素
            for (int i = 0; i < arrays.Length; i++)
            {
                if (arrays[i].Length > 0)
                {
                    minHeap.Insert((arrays[i][0], i, 0));
                }
            }
            
            // 提取最小值，直到堆为空
            while (!minHeap.IsEmpty())
            {
                var (value, arrayIndex, elementIndex) = minHeap.ExtractMin();
                result.Add(value);
                
                // 将该数组的下一个元素加入堆
                if (elementIndex + 1 < arrays[arrayIndex].Length)
                {
                    minHeap.Insert((arrays[arrayIndex][elementIndex + 1], 
                                   arrayIndex, 
                                   elementIndex + 1));
                }
            }
            
            return result;
        }

        /// <summary>
        /// 示例5：优先队列模拟
        /// 
        /// 【应用场景】
        /// 操作系统任务调度、打印机任务队列等
        /// </summary>
        public static void PriorityQueueExample()
        {
            Console.WriteLine("\n=== 示例5：优先队列模拟 ===");
            
            // 使用最大堆模拟优先队列
            var priorityQueue = new DataStructures.MaxHeap<int>();
            
            // 添加任务（数值越大优先级越高）
            priorityQueue.Insert(3);   // 任务3
            priorityQueue.Insert(1);   // 任务1
            priorityQueue.Insert(5);   // 任务5（最高优先级）
            priorityQueue.Insert(2);   // 任务2
            priorityQueue.Insert(4);   // 任务4
            
            Console.WriteLine("任务优先级队列（数值越大优先级越高）:");
            Console.WriteLine($"队列大小: {priorityQueue.Size()}");
            
            Console.WriteLine("\n按优先级处理任务:");
            while (!priorityQueue.IsEmpty())
            {
                int task = priorityQueue.ExtractMax();
                Console.WriteLine($"处理任务 {task}");
            }
        }
    }
}
