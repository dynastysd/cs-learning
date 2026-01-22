using System;
using System.Linq;

namespace DataStructuresTutorial
{
    /// <summary>
    /// C# 数组（Arrays）完整教程示例
    /// 包含一维数组、多维数组、交错数组的创建、初始化、操作和性能特点
    /// </summary>
    public class Arrays
    {
        public static void RunArrayExamples()
        {
            Console.WriteLine("=== C# 数组（Arrays）教程 ===\n");

            // 1. 一维数组基础示例
            OneDimensionalArrayExample();

            // 2. 多维数组示例
            MultiDimensionalArrayExample();

            // 3. 交错数组示例
            JaggedArrayExample();

            // 4. 数组的常用方法
            ArrayMethodsExample();

            // 5. 性能特点和注意事项
            PerformanceConsiderations();
        }

        /// <summary>
        /// 一维数组示例 - 基础和高级用法
        /// </summary>
        static void OneDimensionalArrayExample()
        {
            Console.WriteLine("--- 一维数组示例 ---");

            // 1.1 数组声明和初始化
            // 方式1：声明时指定大小并初始化
            int[] numbers1 = new int[5]; // 默认值为0
            Console.WriteLine($"初始化的int数组: [{string.Join(", ", numbers1)}]");

            // 方式2：声明时直接赋值
            string[] fruits = new string[] { "苹果", "香蕉", "橙子", "葡萄" };
            Console.WriteLine($"水果数组: [{string.Join(", ", fruits)}]");

            // 方式3：简化的数组初始化语法（推荐）
            double[] prices = { 10.5, 25.8, 15.0, 30.2 };
            Console.WriteLine($"价格数组: [{string.Join(", ", prices)}]");

            // 1.2 访问和修改数组元素
            Console.WriteLine($"\n访问第一个水果: {fruits[0]}");
            fruits[0] = "草莓"; // 修改第一个元素
            Console.WriteLine($"修改后的水果数组: [{string.Join(", ", fruits)}]");

            // 1.3 数组长度和遍历
            Console.WriteLine($"\n数组长度: {fruits.Length}");
            Console.WriteLine("遍历数组元素:");
            for (int i = 0; i < fruits.Length; i++)
            {
                Console.WriteLine($"  [{i}] = {fruits[i]}");
            }

            // 1.4 使用foreach遍历（只读遍历）
            Console.WriteLine("使用foreach遍历:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"  {fruit}");
            }

            // 1.5 数组的索引范围（C# 8.0+）
            Console.WriteLine("\n使用索引范围（Range）:");
            string[] firstTwo = fruits[..2]; // 前两个元素
            string[] lastTwo = fruits[^2..]; // 最后两个元素
            string[] middle = fruits[1..^1]; // 中间的元素（去掉第一个和最后一个）
            Console.WriteLine($"前两个: [{string.Join(", ", firstTwo)}]");
            Console.WriteLine($"最后两个: [{string.Join(", ", lastTwo)}]");
            Console.WriteLine($"中间元素: [{string.Join(", ", middle)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 多维数组示例 - 二维、三维数组
        /// </summary>
        static void MultiDimensionalArrayExample()
        {
            Console.WriteLine("--- 多维数组示例 ---");

            // 2.1 二维数组
            // 创建3x4的二维数组（矩阵）
            int[,] matrix = new int[3, 4]
            {
                {1, 2, 3, 4},    // 第0行
                {5, 6, 7, 8},    // 第1行
                {9, 10, 11, 12}  // 第2行
            };

            Console.WriteLine("3x4矩阵:");
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    Console.Write($"{matrix[row, col],3} "); // 格式化输出，宽度为3
                }
                Console.WriteLine();
            }

            // 2.2 访问和修改二维数组元素
            Console.WriteLine($"\nmatrix[1,2] = {matrix[1, 2]}");
            matrix[1, 2] = 99;
            Console.WriteLine($"修改后matrix[1,2] = {matrix[1, 2]}");

            // 2.3 使用foreach遍历二维数组（按行优先顺序）
            Console.WriteLine("\n使用foreach遍历二维数组:");
            foreach (int value in matrix)
            {
                Console.Write($"{value,3} ");
            }
            Console.WriteLine();

            // 2.4 三维数组示例
            int[,,] cube3D = new int[2, 3, 4]; // 2个3x4的矩阵
            Console.WriteLine($"\n三维数组维度: {cube3D.GetLength(0)}x{cube3D.GetLength(1)}x{cube3D.GetLength(2)}");
            Console.WriteLine($"三维数组总长度: {cube3D.Length}");

            // 2.5 使用Array类的静态方法处理多维数组
            int[,] copiedMatrix = (int[,])matrix.Clone();
            Console.WriteLine($"\n克隆后的数组是否相等: {copiedMatrix == matrix}");
            Console.WriteLine($"克隆后的数组内容是否相等: {copiedMatrix.Cast<int>().SequenceEqual(matrix.Cast<int>())}");

            Console.WriteLine();
        }

        /// <summary>
        /// 交错数组示例 - 数组的数组
        /// </summary>
        static void JaggedArrayExample()
        {
            Console.WriteLine("--- 交错数组示例 ---");

            // 3.1 创建交错数组（数组的数组）
            // 第一维固定，第二维长度可以不同
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 1, 2, 3, 4 };
            jaggedArray[1] = new int[] { 5, 6 };
            jaggedArray[2] = new int[] { 7, 8, 9 };

            Console.WriteLine("交错数组:");
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                Console.Write($"第{i}行: ");
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write($"{jaggedArray[i][j]} ");
                }
                Console.WriteLine();
            }

            // 3.2 初始化交错数组的简化方式
            string[][] jaggedStrings = new string[][]
            {
                new string[] { "a", "b", "c" },
                new string[] { "d", "e" },
                new string[] { "f", "g", "h", "i" }
            };

            Console.WriteLine("\n字符串交错数组:");
            foreach (string[] innerArray in jaggedStrings)
            {
                foreach (string str in innerArray)
                {
                    Console.Write($"{str} ");
                }
                Console.WriteLine();
            }

            // 3.3 交错数组 vs 多维数组
            // 交错数组: jaggedArray[row][col]
            // 多维数组: multiArray[row, col]
            Console.WriteLine($"\n交错数组第2行第3列: {jaggedArray[2][2]}");
            Console.WriteLine($"交错数组第2行长度: {jaggedArray[2].Length}");

            // 交错数组的优势：灵活性更高，内存使用可能更高效
            // 多维数组的优势：语法更简单，访问速度更快

            Console.WriteLine();
        }

        /// <summary>
        /// Array类的常用方法示例
        /// </summary>
        static void ArrayMethodsExample()
        {
            Console.WriteLine("--- Array类常用方法示例 ---");

            int[] numbers = { 64, 34, 25, 12, 22, 11, 90 };
            Console.WriteLine($"原始数组: [{string.Join(", ", numbers)}]");

            // 4.1 排序
            Array.Sort(numbers);
            Console.WriteLine($"排序后: [{string.Join(", ", numbers)}]");

            // 4.2 反转
            Array.Reverse(numbers);
            Console.WriteLine($"反转后: [{string.Join(", ", numbers)}]");

            // 4.3 搜索
            int searchValue = 22;
            int index = Array.IndexOf(numbers, searchValue);
            Console.WriteLine($"值 {searchValue} 的索引: {index}");

            // 4.4 复制
            int[] copy = new int[3];
            Array.Copy(numbers, 3, copy, 0, 3);
            Console.WriteLine($"复制的3个元素: [{string.Join(", ", copy)}]");

            // 4.5 重新调整大小（创建新数组）
            int[] resized = new int[10];
            Array.Resize(ref numbers, 10);
            Console.WriteLine($"调整大小后: [{string.Join(", ", numbers)}]");

            // 4.6 清空数组
            Array.Clear(copy);
            Console.WriteLine($"清空后: [{string.Join(", ", copy)}]");

            // 4.7 查找符合条件的元素
            int[] evenNumbers = Array.FindAll(numbers, n => n % 2 == 0);
            Console.WriteLine($"所有偶数: [{string.Join(", ", evenNumbers)}]");

            // 4.8 检查是否所有元素都满足条件
            bool allPositive = Array.TrueForAll(numbers, n => n > 0);
            Console.WriteLine($"所有元素都大于0: {allPositive}");

            // 4.9 使用Lambda表达式进行操作
            var squaredNumbers = Array.ConvertAll(numbers, x => x * x);
            Console.WriteLine($"平方后的数组: [{string.Join(", ", squaredNumbers)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 性能特点和注意事项
        /// </summary>
        static void PerformanceConsiderations()
        {
            Console.WriteLine("--- 数组性能特点和注意事项 ---");

            // 5.1 数组的优势
            Console.WriteLine("数组的优势:");
            Console.WriteLine("- O(1) 时间复杂度的随机访问");
            Console.WriteLine("- 内存连续，缓存友好");
            Console.WriteLine("- 轻量级，无额外开销");
            Console.WriteLine("- 编译时类型检查");

            // 5.2 数组的劣势
            Console.WriteLine("\n数组的劣势:");
            Console.WriteLine("- 固定大小，创建后无法改变");
            Console.WriteLine("- 插入/删除操作需要移动元素");
            Console.WriteLine("- 初始化时需要指定大小");

            // 5.3 何时使用数组
            Console.WriteLine("\n使用数组的场景:");
            Console.WriteLine("- 元素数量固定且已知");
            Console.WriteLine("- 需要频繁随机访问");
            Console.WriteLine("- 对性能要求极高");
            Console.WriteLine("- 元素类型一致");

            // 5.4 性能测试示例
            const int SIZE = 100000;
            int[] testArray = Enumerable.Range(1, SIZE).ToArray();
            
            // 测试随机访问性能
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            int sum = 0;
            for (int i = 0; i < 1000; i++)
            {
                int index = i % SIZE;
                sum += testArray[index]; // O(1) 随机访问
            }
            stopwatch.Stop();
            Console.WriteLine($"\n随机访问1000次耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 测试线性遍历性能
            stopwatch.Restart();
            long linearSum = 0;
            for (int i = 0; i < SIZE; i++)
            {
                linearSum += testArray[i]; // O(n) 线性访问
            }
            stopwatch.Stop();
            Console.WriteLine($"线性遍历{SIZE}个元素耗时: {stopwatch.ElapsedMilliseconds}ms");

            // 5.5 内存使用注意事项
            Console.WriteLine($"\n数组内存信息:");
            Console.WriteLine($"数组长度: {testArray.Length}");
            Console.WriteLine($"每个元素大小: {sizeof(int)} 字节");
            Console.WriteLine($"总内存使用: {testArray.Length * sizeof(int)} 字节");

            // 5.6 常见陷阱和注意事项
            Console.WriteLine("\n常见注意事项:");
            Console.WriteLine("- 数组索引从0开始");
            Console.WriteLine("- 访问越界会抛出IndexOutOfRangeException");
            Console.WriteLine("- 多维数组在内存中是按行优先顺序存储的");
            Console.WriteLine("- 交错数组的每个子数组可以有不同的长度");

            Console.WriteLine();
        }

        /// <summary>
        /// 实用工具方法
        /// </summary>
        public static int[] CreateRandomArray(int size, int minValue = 0, int maxValue = 100)
        {
            Random random = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(minValue, maxValue + 1);
            }
            return array;
        }

        public static void PrintArray<T>(T[] array, string title = "数组")
        {
            Console.WriteLine($"{title}: [{string.Join(", ", array)}]");
        }

        public static int[] FindPrimesInArray(int[] numbers)
        {
            return numbers.Where(IsPrime).ToArray();
        }

        private static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
