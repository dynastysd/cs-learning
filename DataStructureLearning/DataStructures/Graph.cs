using System;
using System.Collections;
using System.Collections.Generic;

namespace DataStructureLearning.DataStructures
{
    /// <summary>
    /// 图(Graph) - 非线性数据结构
    /// 
    /// 【核心原理】
    /// 图由顶点(Vertex)和边(Edge)组成，用于表示多对多的关系。
    /// 
    /// 【图的基本概念】
    /// 1. 顶点(Vertex)：图中的节点
    /// 2. 边(Edge)：连接两个顶点的线
    /// 3. 度(Degree)：与顶点相连的边的数量
    /// 4. 路径(Path)：从顶点A到顶点B的边序列
    /// 5. 环(Cycle)：起点和终点相同的路径
    /// 
    /// 【图的类型】
    /// 1. 有向图(Directed Graph)：边有方向
    /// 2. 无向图(Undirected Graph)：边没有方向
    /// 3. 加权图(Weighted Graph)：边有权重
    /// 4. 有环图(Cyclic Graph)：包含环
    /// 5. 无环图(Acyclic Graph)：不包含环
    /// 
    /// 【图的表示方法】
    /// 1. 邻接矩阵(Adjacency Matrix)
    ///    - 优点：快速判断两个顶点是否相连
    ///    - 缺点：空间复杂度O(n²)，不适合稀疏图
    /// 2. 邻接表(Adjacency List)
    ///    - 优点：空间效率高，适合稀疏图
    ///    - 缺点：判断两个顶点是否相连较慢
    /// 
    /// 【基本操作】
    /// 1. AddVertex(vertex) - 添加顶点
    /// 2. AddEdge(from, to, weight) - 添加边
    /// 3. GetNeighbors(vertex) - 获取邻接点
    /// 4. BFS - 广度优先搜索
    /// 5. DFS - 深度优先搜索
    /// 6. Dijkstra - 最短路径
    /// 
    /// 【解决的问题】
    /// 1. 社交网络 - 朋友关系网络
    /// 2. 地图导航 - 最短路径计算
    /// 3. 任务调度 - 有向无环图(DAG)
    /// 4. 推荐系统 - 用户-物品关系图
    /// 5. 网络拓扑 - 计算机网络结构
    /// </summary>
    public class Graph<T>
    {
        /// <summary>
        /// 边的定义
        /// </summary>
        public class Edge
        {
            public T To { get; set; }
            public double Weight { get; set; }
            
            public Edge(T to, double weight = 1)
            {
                To = to;
                Weight = weight;
            }
        }
        
        // 使用邻接表表示图
        private readonly Dictionary<T, List<Edge>> _adjacencyList;
        
        // 是否为有向图
        private readonly bool _isDirected;
        
        public Graph(bool isDirected = false)
        {
            _adjacencyList = new Dictionary<T, List<Edge>>();
            _isDirected = isDirected;
        }
        
        /// <summary>
        /// 添加顶点
        /// </summary>
        /// <param name="vertex">要添加的顶点</param>
        public void AddVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
            {
                _adjacencyList[vertex] = new List<Edge>();
            }
        }
        
        /// <summary>
        /// 添加边
        /// 
        /// 【有向图 vs 无向图】
        /// - 有向图：只添加 from -> to
        /// - 无向图：需要同时添加 to -> from
        /// </summary>
        /// <param name="from">起点</param>
        /// <param name="to">终点</param>
        /// <param name="weight">权重（默认为1）</param>
        public void AddEdge(T from, T to, double weight = 1)
        {
            // 确保顶点存在
            AddVertex(from);
            AddVertex(to);
            
            // 添加边
            _adjacencyList[from].Add(new Edge(to, weight));
            
            // 如果是无向图，添加反向边
            if (!_isDirected)
            {
                _adjacencyList[to].Add(new Edge(from, weight));
            }
        }
        
        /// <summary>
        /// 获取顶点的所有邻接点
        /// </summary>
        /// <param name="vertex">顶点</param>
        /// <returns>邻接点列表</returns>
        public List<Edge> GetNeighbors(T vertex)
        {
            if (_adjacencyList.ContainsKey(vertex))
            {
                return _adjacencyList[vertex];
            }
            return new List<Edge>();
        }
        
        /// <summary>
        /// 检查顶点是否存在
        /// </summary>
        public bool HasVertex(T vertex)
        {
            return _adjacencyList.ContainsKey(vertex);
        }
        
        /// <summary>
        /// 获取所有顶点
        /// </summary>
        public List<T> GetAllVertices()
        {
            return new List<T>(_adjacencyList.Keys);
        }
        
        /// <summary>
        /// 获取所有边
        /// </summary>
        public List<(T From, T To, double Weight)> GetAllEdges()
        {
            var edges = new List<(T From, T To, double Weight)>();
            
            foreach (var vertex in _adjacencyList.Keys)
            {
                foreach (var edge in _adjacencyList[vertex])
                {
                    edges.Add((vertex, edge.To, edge.Weight));
                }
            }
            
            // 如果是无向图，每条边会被存储两次，需要去重
            if (!_isDirected)
            {
                var uniqueEdges = new HashSet<string>();
                var result = new List<(T From, T To, double Weight)>();
                
                foreach (var edge in edges)
                {
                    string pairKey = $"{edge.From}-{edge.To}";
                    string reverseKey = $"{edge.To}-{edge.From}";
                    if (!uniqueEdges.Contains(pairKey) && !uniqueEdges.Contains(reverseKey))
                    {
                        uniqueEdges.Add(pairKey);
                        result.Add(edge);
                    }
                }
                
                return result;
            }
            
            return edges;
        }
        
        /// <summary>
        /// 广度优先搜索(BFS)
        /// 
        /// 【算法原理】
        /// 1. 从起点开始，先访问所有相邻节点
        /// 2. 然后依次访问这些节点的相邻节点
        /// 3. 使用队列保证按层次顺序访问
        /// 
        /// 【应用】
        /// - 最短路径（无权图）
        /// - 层次遍历
        /// - 连通分量
        /// </summary>
        /// <param name="start">起点</param>
        /// <returns>访问顺序</returns>
        public List<T> BFS(T start)
        {
            var result = new List<T>();
            var visited = new HashSet<T>();
            var queue = new System.Collections.Generic.Queue<T>();
            
            // 从起点开始
            if (!HasVertex(start))
            {
                return result;
            }
            
            queue.Enqueue(start);
            visited.Add(start);
            
            while (queue.Count > 0)
            {
                T current = queue.Dequeue();
                result.Add(current);
                
                // 访问所有邻接点
                foreach (var edge in GetNeighbors(current))
                {
                    if (!visited.Contains(edge.To))
                    {
                        visited.Add(edge.To);
                        queue.Enqueue(edge.To);
                    }
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// 深度优先搜索(DFS)
        /// 
        /// 【算法原理】
        /// 1. 从起点开始，尽可能深地探索
        /// 2. 遇到未访问的节点就深入探索
        /// 3. 使用栈（或递归）实现
        /// 
        /// 【应用】
        /// - 拓扑排序
        /// - 检测环
        /// - 路径查找
        /// </summary>
        /// <param name="start">起点</param>
        /// <returns>访问顺序</returns>
        public List<T> DFS(T start)
        {
            var result = new List<T>();
            var visited = new HashSet<T>();
            
            DFS(start, visited, result);
            
            return result;
        }
        
        /// <summary>
        /// 递归实现DFS
        /// </summary>
        private void DFS(T current, HashSet<T> visited, List<T> result)
        {
            visited.Add(current);
            result.Add(current);
            
            foreach (var edge in GetNeighbors(current))
            {
                if (!visited.Contains(edge.To))
                {
                    DFS(edge.To, visited, result);
                }
            }
        }
        
        /// <summary>
        /// 迭代实现DFS（使用栈）
        /// </summary>
        public List<T> DFSIterative(T start)
        {
            var result = new List<T>();
            var visited = new HashSet<T>();
            var stack = new System.Collections.Generic.Stack<T>();
            
            if (!HasVertex(start))
            {
                return result;
            }
            
            stack.Push(start);
            visited.Add(start);
            
            while (stack.Count > 0)
            {
                T current = stack.Pop();
                result.Add(current);
                
                foreach (var edge in GetNeighbors(current))
                {
                    if (!visited.Contains(edge.To))
                    {
                        visited.Add(edge.To);
                        stack.Push(edge.To);
                    }
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Dijkstra算法 - 求单源最短路径
        /// 
        /// 【算法原理】
        /// 1. 维护一个距离表，记录从起点到各点的最短距离
        /// 2. 使用最小堆（优先队列）选择距离最小的未确定点
        /// 3. 不断更新邻接点的距离
        /// 
        /// 【特点】
        /// - 不能处理负权边
        /// - 时间复杂度：O(E log V)
        /// </summary>
        /// <param name="start">起点</param>
        /// <returns>到各点的最短距离</returns>
        public Dictionary<T, double> Dijkstra(T start)
        {
            var distances = new Dictionary<T, double>();
            var visited = new HashSet<T>();
            var priorityQueue = new MinHeap<(T Vertex, double Distance)>();
            
            // 初始化距离
            foreach (var vertex in GetAllVertices())
            {
                distances[vertex] = double.PositiveInfinity;
            }
            distances[start] = 0;
            
            // 从起点开始
            priorityQueue.Insert((start, 0));
            
            while (!priorityQueue.IsEmpty())
            {
                // 取出距离最小的顶点
                var (current, currentDist) = priorityQueue.ExtractMin();
                
                // 如果已经确定最短距离，跳过
                if (visited.Contains(current))
                {
                    continue;
                }
                
                visited.Add(current);
                
                // 更新邻接点的距离
                foreach (var edge in GetNeighbors(current))
                {
                    if (!visited.Contains(edge.To))
                    {
                        double newDist = currentDist + edge.Weight;
                        if (newDist < distances[edge.To])
                        {
                            distances[edge.To] = newDist;
                            priorityQueue.Insert((edge.To, newDist));
                        }
                    }
                }
            }
            
            return distances;
        }
        
        /// <summary>
        /// 检测是否有环
        /// </summary>
        public bool HasCycle()
        {
            var visited = new HashSet<T>();
            
            foreach (var vertex in GetAllVertices())
            {
                if (!visited.Contains(vertex))
                {
                    if (HasCycle(vertex, visited, default))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// 递归检测环
        /// </summary>
        private bool HasCycle(T current, HashSet<T> visited, T? parent)
        {
            visited.Add(current);
            
            foreach (var edge in GetNeighbors(current))
            {
                // 如果邻接点不是父节点
                if (!edge.To.Equals(parent))
                {
                    // 如果已经访问过，说明有环
                    if (visited.Contains(edge.To))
                    {
                        return true;
                    }
                    // 递归检查
                    if (HasCycle(edge.To, visited, current))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// 获取顶点数量
        /// </summary>
        public int VertexCount()
        {
            return _adjacencyList.Count;
        }
        
        /// <summary>
        /// 获取边数量
        /// </summary>
        public int EdgeCount()
        {
            int count = 0;
            foreach (var edges in _adjacencyList.Values)
            {
                count += edges.Count;
            }
            return _isDirected ? count : count / 2;
        }
        
        /// <summary>
        /// 将图转换为字符串
        /// </summary>
        public override string ToString()
        {
            var result = new System.Text.StringBuilder();
            
            foreach (var vertex in _adjacencyList.Keys)
            {
                result.AppendLine($"{vertex}: [{string.Join(", ", GetNeighbors(vertex))}]");
            }
            
            return result.ToString();
        }
    }
}
