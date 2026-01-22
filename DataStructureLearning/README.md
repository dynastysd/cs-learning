# 数据结构学习项目 (DataStructureLearning)

## 项目概述

本项目是一个用于学习和理解常见数据结构的C#实现项目。每个数据结构都包含了完整的源码实现、详细的中文注释以及实际应用场景示例。

## 包含的数据结构

### 1. 栈 (Stack)
- **核心特性**: 后进先出 (LIFO - Last In First Out)
- **时间复杂度**:
  - Push/Pop: O(1)
  - Peek: O(1)
- **应用场景**:
  - 函数调用栈
  - 表达式求值
  - 括号匹配
  - 撤销操作
  - 深度优先搜索

### 2. 队列 (Queue)
- **核心特性**: 先进先出 (FIFO - First In First Out)
- **时间复杂度**:
  - Enqueue/Dequeue: O(1)
  - Peek: O(1)
- **应用场景**:
  - 任务调度
  - 广度优先搜索
  - 消息队列
  - 缓冲区管理

### 3. 链表 (LinkedList)
- **核心特性**: 线性表，通过指针连接节点
- **时间复杂度**:
  - 头部操作: O(1)
  - 尾部操作: O(1)
  - 查找: O(n)
- **应用场景**:
  - 动态数组
  - LRU缓存
  - 多项式运算
  - 约瑟夫环问题

### 4. 堆 (Heap)
- **核心特性**: 完全二叉树，分为最大堆和最小堆
- **时间复杂度**:
  - Insert: O(log n)
  - ExtractMax/Min: O(log n)
  - Peek: O(1)
- **应用场景**:
  - Top-K问题
  - 堆排序
  - 优先队列
  - 合并有序数组

### 5. 二叉搜索树 (Binary Search Tree)
- **核心特性**: 左子树 < 根 < 右子树
- **时间复杂度 (平均)**:
  - Search/Insert/Delete: O(log n)
- **应用场景**:
  - 动态查找
  - 范围搜索
  - 第K小/大元素
  - 数据库索引

### 6. 图 (Graph)
- **核心特性**: 顶点和边的集合
- **时间复杂度**:
  - BFS/DFS: O(V + E)
  - Dijkstra: O(E log V)
- **应用场景**:
  - 社交网络
  - 最短路径
  - 拓扑排序
  - 网络路由

## 项目结构

```
DataStructureLearning/
├── DataStructures/          # 数据结构实现
│   ├── Stack.cs            # 栈的实现
│   ├── Queue.cs            # 队列的实现
│   ├── LinkedList.cs       # 链表的实现
│   ├── Heap.cs             # 堆的实现
│   ├── BinarySearchTree.cs # 二叉搜索树的实现
│   └── Graph.cs            # 图的实现
├── Examples/                # 应用示例
│   ├── StackExamples.cs    # 栈的示例
│   ├── QueueExamples.cs    # 队列的示例
│   ├── LinkedListExamples.cs
│   ├── HeapExamples.cs
│   ├── BinarySearchTreeExamples.cs
│   └── GraphExamples.cs
├── Program.cs               # 主程序入口
└── README.md               # 项目说明文档
```

## 运行项目

### 环境要求
- .NET 6.0 或更高版本
- C# 编译器

### 编译和运行

```bash
# 进入项目目录
cd DataStructureLearning

# 运行项目
dotnet run
```

## 学习建议

1. **从简单到复杂**: 建议按照栈、队列、链表、堆、树、图的顺序学习
2. **理论结合实践**: 每个数据结构都有实际应用场景示例
3. **关注时间复杂度**: 理解何时使用哪种数据结构
4. **动手实现**: 尝试自己实现这些数据结构

## 关键特性

- ✅ 完整的C#实现
- ✅ 详细的中文注释
- ✅ 实际应用场景示例
- ✅ 算法原理解释
- ✅ 时间复杂度分析
- ✅ 可运行的示例代码

## 参考资源

- 《算法导论》(Introduction to Algorithms)
- 《数据结构与算法分析》
- LeetCode 算法题库

## 许可证

MIT License

---

**Happy Learning! 数据结构是编程的基础，掌握它们将使你成为更优秀的程序员！**
