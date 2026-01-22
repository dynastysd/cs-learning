using System;
using System.Collections.Generic;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 堆(Heap) - 完全二叉树结构
    /// 
    /// 【核心原理】
    /// 堆是一种完全二叉树（除了最后一层，其他层都是满的，最后一层从左到右填充），
    /// 并且满足堆序性质：
    /// - 最大堆：每个节点的值都大于或等于其子节点的值（根节点是最大值）
    /// - 最小堆：每个节点的值都小于或等于其子节点的值（根节点是最小值）
    /// 
    /// 【为什么用数组存储堆？】
    /// 完全二叉树的特性决定了可以用数组完美表示：
    /// - 父节点索引：i
    /// - 左子节点索引：2i + 1
    /// - 右子节点索引：2i + 2
    /// - 子节点父节点索引：(i - 1) / 2
    /// 
    /// 【基本操作】
    /// 1. Insert(item) - 插入元素
    /// 2. ExtractMax/Min() - 移除并返回最大/最小值
    /// 3. Peek() - 返回最大/最小值
    /// 4. Size() - 返回堆大小
    /// 5. IsEmpty() - 判断堆是否为空
    /// 
    /// 【时间复杂度】
    /// - Insert: O(log n)
    /// - ExtractMax/Min: O(log n)
    /// - Peek: O(1)
    /// - Size: O(1)
    /// 
    /// 【解决的问题】
    /// 1. 优先队列 - 按优先级处理任务
    /// 2. Top-K问题 - 找出前K个最大/最小的元素
    /// 3. 堆排序 - 基于堆的排序算法
    /// 4. 合并有序文件 - 合并多个有序数据集
    /// 5. Dijkstra算法 - 最短路径算法中使用堆优化
    /// </summary>
    public class MaxHeap<T> where T : IComparable<T>
    {
        // 使用List作为底层存储
        private readonly List<T> _heap = new List<T>();
        
        /// <summary>
        /// 向堆中插入元素
        /// 
        /// 【算法步骤】
        /// 1. 将元素添加到堆的末尾
        /// 2. 从末尾开始向上调整（上浮），直到满足堆序性质
        /// 
        /// 【时间复杂度】O(log n)
        /// </summary>
        /// <param name="item">要插入的元素</param>
        public void Insert(T item)
        {
            // 1. 添加到堆末尾
            _heap.Add(item);
            
            // 2. 向上调整（上浮）
            SiftUp(_heap.Count - 1);
        }
        
        /// <summary>
        /// 向上调整（上浮）
        /// 
        /// 【原理】
        /// 如果子节点的值大于父节点的值，
        /// 则交换它们的位置，直到满足堆序性质
        /// </summary>
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                // 计算父节点索引
                int parentIndex = (index - 1) / 2;
                
                // 如果当前节点大于父节点，交换
                if (_heap[index].CompareTo(_heap[parentIndex]) > 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }
        
        /// <summary>
        /// 移除并返回堆中的最大值（根节点）
        /// 
        /// 【算法步骤】
        /// 1. 保存根节点的值
        /// 2. 将最后一个元素移到根节点位置
        /// 3. 从根节点开始向下调整（下沉），直到满足堆序性质
        /// 
        /// 【时间复杂度】O(log n)
        /// </summary>
        /// <returns>堆中的最大值</returns>
        public T ExtractMax()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("堆为空，无法提取最大值");
            }
            
            // 1. 保存最大值
            T max = _heap[0];
            
            // 2. 将最后一个元素移到根节点
            T last = _heap[^1];
            _heap[0] = last;
            _heap.RemoveAt(_heap.Count - 1);
            
            // 3. 向下调整
            if (!IsEmpty())
            {
                SiftDown(0);
            }
            
            return max;
        }
        
        /// <summary>
        /// 向下调整（下沉）
        /// 
        /// 【原理】
        /// 如果父节点的值小于子节点的值，
        /// 则与较大的子节点交换位置，直到满足堆序性质
        /// </summary>
        private void SiftDown(int index)
        {
            int leftChild = 2 * index + 1;
            
            while (leftChild < _heap.Count)
            {
                int rightChild = leftChild + 1;
                int largerChild = leftChild;
                
                // 找到较大的子节点
                if (rightChild < _heap.Count && 
                    _heap[rightChild].CompareTo(_heap[leftChild]) > 0)
                {
                    largerChild = rightChild;
                }
                
                // 如果父节点大于等于较大的子节点，完成调整
                if (_heap[index].CompareTo(_heap[largerChild]) >= 0)
                {
                    break;
                }
                
                // 交换父节点和较大的子节点
                Swap(index, largerChild);
                
                // 继续向下调整
                index = largerChild;
                leftChild = 2 * index + 1;
            }
        }
        
        /// <summary>
        /// 返回堆中的最大值但不移除
        /// 【时间复杂度】O(1)
        /// </summary>
        /// <returns>堆中的最大值</returns>
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("堆为空");
            }
            return _heap[0];
        }
        
        /// <summary>
        /// 检查堆是否为空
        /// </summary>
        public bool IsEmpty()
        {
            return _heap.Count == 0;
        }
        
        /// <summary>
        /// 返回堆中元素数量
        /// </summary>
        public int Size()
        {
            return _heap.Count;
        }
        
        /// <summary>
        /// 清空堆
        /// </summary>
        public void Clear()
        {
            _heap.Clear();
        }
        
        /// <summary>
        /// 交换两个元素的位置
        /// </summary>
        private void Swap(int i, int j)
        {
            T temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }
        
        /// <summary>
        /// 将堆转换为字符串
        /// </summary>
        public override string ToString()
        {
            return $"[堆] {string.Join(", ", _heap)}";
        }
        
        /// <summary>
        /// 获取堆的层级结构表示（用于可视化）
        /// </summary>
        public string ToTreeString()
        {
            if (IsEmpty())
            {
                return "空堆";
            }
            
            var result = new System.Text.StringBuilder();
            int level = 0;
            int count = 1;
            int index = 0;
            
            while (index < _heap.Count)
            {
                result.AppendLine($"第 {level} 层: ");
                
                for (int i = 0; i < count && index < _heap.Count; i++)
                {
                    result.Append($"{_heap[index]} ");
                    index++;
                }
                
                result.AppendLine();
                level++;
                count *= 2;
            }
            
            return result.ToString();
        }
    }
    
    /// <summary>
    /// 最小堆（与最大堆类似，只是比较方向相反）
    /// </summary>
    public class MinHeap<T> where T : IComparable<T>
    {
        private readonly List<T> _heap = new List<T>();
        
        public void Insert(T item)
        {
            _heap.Add(item);
            SiftUp(_heap.Count - 1);
        }
        
        public T ExtractMin()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("堆为空，无法提取最小值");
            }
            
            T min = _heap[0];
            T last = _heap[^1];
            _heap[0] = last;
            _heap.RemoveAt(_heap.Count - 1);
            
            if (!IsEmpty())
            {
                SiftDown(0);
            }
            
            return min;
        }
        
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("堆为空");
            }
            return _heap[0];
        }
        
        public bool IsEmpty()
        {
            return _heap.Count == 0;
        }
        
        public int Size()
        {
            return _heap.Count;
        }
        
        public void Clear()
        {
            _heap.Clear();
        }
        
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                
                if (_heap[index].CompareTo(_heap[parentIndex]) < 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }
        
        private void SiftDown(int index)
        {
            int leftChild = 2 * index + 1;
            
            while (leftChild < _heap.Count)
            {
                int rightChild = leftChild + 1;
                int smallerChild = leftChild;
                
                if (rightChild < _heap.Count && 
                    _heap[rightChild].CompareTo(_heap[leftChild]) < 0)
                {
                    smallerChild = rightChild;
                }
                
                if (_heap[index].CompareTo(_heap[smallerChild]) <= 0)
                {
                    break;
                }
                
                Swap(index, smallerChild);
                index = smallerChild;
                leftChild = 2 * index + 1;
            }
        }
        
        private void Swap(int i, int j)
        {
            T temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }
        
        public override string ToString()
        {
            return $"[最小堆] {string.Join(", ", _heap)}";
        }
    }
}
