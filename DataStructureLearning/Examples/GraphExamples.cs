using System;
using System.Collections.Generic;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 图的应用示例
    /// 
    /// 【示例1：社交网络】
    /// 使用图表示社交网络中的好友关系
    /// 
    /// 【示例2：地图导航】
    /// 使用加权图表示地图，求最短路径
    /// 
    /// 【示例3：拓扑排序】
    /// 对有向无环图进行拓扑排序
    /// 
    /// 【示例4：检测环】
    /// 检测图中是否有环
    /// </summary>
    public class GraphExamples
    {
        /// <summary>
        /// 示例1：社交网络（无向图）
        /// 
        /// 【应用场景】
        /// 1. 好友推荐：推荐好友的好友
        /// 2. 最短关系链：寻找两个用户之间的最短关系路径
        /// 3. 用户分组：发现社交圈子
        /// </summary>
        public static void SocialNetworkExample()
        {
            Console.WriteLine("=== 示例1：社交网络 ===");
            
            // 创建无向图
            var socialNetwork = new DataStructures.Graph<string>(isDirected: false);
            
            // 添加好友关系
            socialNetwork.AddEdge("张三", "李四");
            socialNetwork.AddEdge("张三", "王五");
            socialNetwork.AddEdge("李四", "王五");
            socialNetwork.AddEdge("李四", "赵六");
            socialNetwork.AddEdge("王五", "赵六");
            socialNetwork.AddEdge("王五", "钱七");
            socialNetwork.AddEdge("赵六", "孙八");
            
            Console.WriteLine("社交网络关系图:");
            Console.WriteLine(socialNetwork.ToString());
            
            // 从张三出发的好友关系
            Console.WriteLine("\n从张三出发的好友网络（BFS）:");
            var bfsResult = socialNetwork.BFS("张三");
            foreach (var person in bfsResult)
            {
                Console.WriteLine($"  {person}");
            }
            
            // 从张三出发的深度优先探索
            Console.WriteLine("\n从张三出发的深度优先探索（DFS）:");
            var dfsResult = socialNetwork.DFS("张三");
            foreach (var person in dfsResult)
            {
                Console.WriteLine($"  {person}");
            }
            
            // 计算两个用户之间的最短关系链
            Console.WriteLine("\n最短关系链:");
            var bfsFromZhangsan = socialNetwork.BFS("张三");
            var bfsFromZhaoqi = socialNetwork.BFS("赵六");
            
            Console.WriteLine("张三到钱七的关系链:");
            FindShortestPath(socialNetwork, "张三", "钱七");
            
            Console.WriteLine("张三到孙八的关系链:");
            FindShortestPath(socialNetwork, "张三", "孙八");
        }
        
        /// <summary>
        /// 使用BFS找最短路径
        /// </summary>
        private static void FindShortestPath(DataStructures.Graph<string> graph, string start, string end)
        {
            var queue = new System.Collections.Generic.Queue<(string Node, List<string> Path)>();
            var visited = new HashSet<string>();
            
            queue.Enqueue((start, new List<string> { start }));
            visited.Add(start);
            
            while (queue.Count > 0)
            {
                var (current, path) = queue.Dequeue();
                
                if (current == end)
                {
                    Console.WriteLine($"  路径: {string.Join(" -> ", path)}");
                    Console.WriteLine($"  长度: {path.Count - 1} 步");
                    return;
                }
                
                foreach (var edge in graph.GetNeighbors(current))
                {
                    if (!visited.Contains(edge.To))
                    {
                        visited.Add(edge.To);
                        var newPath = new List<string>(path) { edge.To };
                        queue.Enqueue((edge.To, newPath));
                    }
                }
            }
            
            Console.WriteLine("  没有找到路径");
        }

        /// <summary>
        /// 示例2：地图导航（加权有向图）
        /// 
        /// 【应用场景】
        /// 1. GPS导航：计算最短行驶路线
        /// 2. 网络路由：数据包传输路径选择
        /// 3. 物流配送：最优配送路线规划
        /// </summary>
        public static void MapNavigationExample()
        {
            Console.WriteLine("\n=== 示例2：地图导航 ===");
            
            // 创建有向加权图
            var map = new DataStructures.Graph<string>(isDirected: true);
            
            // 添加城市和道路（边权表示距离/时间）
            map.AddEdge("北京", "天津", 120);
            map.AddEdge("北京", "济南", 500);
            map.AddEdge("天津", "济南", 400);
            map.AddEdge("济南", "南京", 600);
            map.AddEdge("济南", "郑州", 400);
            map.AddEdge("南京", "上海", 300);
            map.AddEdge("郑州", "武汉", 500);
            map.AddEdge("武汉", "长沙", 400);
            map.AddEdge("武汉", "南京", 500);
            map.AddEdge("长沙", "广州", 700);
            map.AddEdge("广州", "深圳", 100);
            
            Console.WriteLine("地图网络:");
            Console.WriteLine(map.ToString());
            
            // 使用Dijkstra算法找最短路径
            Console.WriteLine("\n从北京到广州的最短路径:");
            var distances = map.Dijkstra("北京");
            
            foreach (var city in map.GetAllVertices())
            {
                double dist = distances[city];
                Console.WriteLine($"  北京 -> {city}: {(dist == double.PositiveInfinity ? "不可达" : dist.ToString() + " 公里")}");
            }
            
            // 打印完整的最短路径
            Console.WriteLine($"\n从北京到广州的最短距离: {distances["广州"]} 公里");
        }

        /// <summary>
        /// 示例3：项目依赖管理（有向无环图）
        /// 
        /// 【应用场景】
        /// 1. 编译系统：确定源文件的编译顺序
        /// 2. 任务调度：确定任务的执行顺序
        /// 3. 课程安排：确定先修课程
        /// </summary>
        public static void TopologicalSortExample()
        {
            Console.WriteLine("\n=== 示例3：项目依赖管理 ===");
            
            // 创建有向无环图
            var project = new DataStructures.Graph<string>(isDirected: true);
            
            // 添加项目依赖关系
            project.AddEdge("需求分析", "系统设计");
            project.AddEdge("需求分析", "数据库设计");
            project.AddEdge("系统设计", "编码实现");
            project.AddEdge("数据库设计", "编码实现");
            project.AddEdge("编码实现", "单元测试");
            project.AddEdge("编码实现", "集成测试");
            project.AddEdge("单元测试", "系统测试");
            project.AddEdge("集成测试", "系统测试");
            project.AddEdge("系统测试", "上线发布");
            
            Console.WriteLine("项目依赖关系:");
            foreach (var edge in project.GetAllEdges())
            {
                Console.WriteLine($"  {edge.From} -> {edge.To}");
            }
            
            // 检测是否有环
            Console.WriteLine($"\n是否有环: {(project.HasCycle() ? "是" : "否")}");
            
            // 拓扑排序（使用依赖计数）
            Console.WriteLine("\n推荐的执行顺序（拓扑排序）:");
            var order = TopologicalSort(project);
            foreach (var (task, index) in order)
            {
                Console.WriteLine($"  {index + 1}. {task}");
            }
        }
        
        /// <summary>
        /// 拓扑排序（Kahn算法）
        /// </summary>
        private static List<(string Task, int Index)> TopologicalSort(DataStructures.Graph<string> graph)
        {
            var result = new List<(string, int)>();
            var inDegree = new Dictionary<string, int>();
            var queue = new System.Collections.Generic.Queue<string>();
            
            // 计算入度
            foreach (var vertex in graph.GetAllVertices())
            {
                inDegree[vertex] = 0;
            }
            
            foreach (var edge in graph.GetAllEdges())
            {
                inDegree[edge.To]++;
            }
            
            // 将入度为0的节点加入队列
            foreach (var vertex in inDegree.Keys)
            {
                if (inDegree[vertex] == 0)
                {
                    queue.Enqueue(vertex);
                }
            }
            
            // 拓扑排序
            int index = 0;
            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                result.Add((current, index++));
                
                foreach (var edge in graph.GetNeighbors(current))
                {
                    inDegree[edge.To]--;
                    if (inDegree[edge.To] == 0)
                    {
                        queue.Enqueue(edge.To);
                    }
                }
            }
            
            return result;
        }

        /// <summary>
        /// 示例4：课程选修（有向图环检测）
        /// 
        /// 【应用场景】
        /// 1. 检测课程依赖是否有循环依赖
        /// 2. 防止进入死循环的依赖
        /// </summary>
        public static void CoursePrerequisiteExample()
        {
            Console.WriteLine("\n=== 示例4：课程依赖环检测 ===");
            
            // 创建有向图
            var validSchedule = new DataStructures.Graph<string>(isDirected: true);
            validSchedule.AddEdge("编程基础", "数据结构");
            validSchedule.AddEdge("数据结构", "算法设计");
            validSchedule.AddEdge("编程基础", "数据库");
            validSchedule.AddEdge("数据库", "Web开发");
            
            var invalidSchedule = new DataStructures.Graph<string>(isDirected: true);
            invalidSchedule.AddEdge("A", "B");
            invalidSchedule.AddEdge("B", "C");
            invalidSchedule.AddEdge("C", "A");  // 循环依赖！
            
            Console.WriteLine("有效的课程安排:");
            Console.WriteLine($"  有环: {(validSchedule.HasCycle() ? "是" : "否")}");
            Console.WriteLine($"  课程数: {validSchedule.VertexCount()}");
            
            Console.WriteLine("\n有问题的课程安排:");
            Console.WriteLine($"  有环: {(invalidSchedule.HasCycle() ? "是" : "否")}");
            Console.WriteLine($"  课程数: {invalidSchedule.VertexCount()}");
            
            if (invalidSchedule.HasCycle())
            {
                Console.WriteLine("  警告：存在循环依赖，无法安排课程！");
            }
        }

        /// <summary>
        /// 示例5：网络路由（图的遍历应用）
        /// 
        /// 【应用场景】
        /// 1. 数据包传输路径选择
        /// 2. 网络故障检测
        /// 3. 负载均衡决策
        /// </summary>
        public static void NetworkRoutingExample()
        {
            Console.WriteLine("\n=== 示例5：网络路由 ===");
            
            // 创建网络拓扑图
            var network = new DataStructures.Graph<string>(isDirected: false);
            
            // 添加网络节点和连接
            network.AddEdge("路由器A", "路由器B", 10);  // 延迟10ms
            network.AddEdge("路由器A", "路由器C", 20);
            network.AddEdge("路由器B", "路由器D", 15);
            network.AddEdge("路由器B", "路由器E", 25);
            network.AddEdge("路由器C", "路由器D", 5);
            network.AddEdge("路由器C", "路由器F", 30);
            network.AddEdge("路由器D", "路由器E", 10);
            network.AddEdge("路由器D", "目标服务器", 50);
            network.AddEdge("路由器E", "目标服务器", 40);
            network.AddEdge("路由器F", "目标服务器", 60);
            
            Console.WriteLine("网络拓扑:");
            foreach (var edge in network.GetAllEdges())
            {
                Console.WriteLine($"  {edge.From} <-> {edge.To} (延迟: {edge.Weight}ms)");
            }
            
            // 计算到目标服务器的最短延迟路径
            Console.WriteLine("\n从路由器A到目标服务器的最优路由:");
            var distances = network.Dijkstra("路由器A");
            Console.WriteLine($"  总延迟: {distances["目标服务器"]}ms");
            
            // 网络可达性检测
            Console.WriteLine("\n网络连通性检测:");
            var allNodes = network.GetAllVertices();
            foreach (var node in allNodes)
            {
                var reachable = network.BFS("路由器A");
                bool canReach = reachable.Contains(node);
                Console.WriteLine($"  路由器A -> {node}: {(canReach ? "可达" : "不可达")}");
            }
        }
    }
}
