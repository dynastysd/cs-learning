using System;
using System.Collections.Generic;
using System.Linq;

namespace LambdaTutorial
{
    // 委托定义 - 用于演示委托与lambda的关系
    public delegate int MathOperation(int a, int b);
    public delegate string StringProcessor(string input);
    public delegate bool NumberPredicate(int number);

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Lambda表达式完整教程 ===\n");

            // 1. 基础概念示例
            BasicLambdaExamples();

            // 2. 委托与lambda对比
            DelegateVsLambdaExamples();

            // 3. 参数和返回值示例
            ParameterAndReturnExamples();

            // 4. LINQ与lambda结合
            LinqWithLambdaExamples();

            // 5. 集合操作示例
            CollectionOperationExamples();

            // 6. 事件处理示例
            EventHandlingExamples();

            // 7. 实际应用场景
            RealWorldApplicationExamples();

            // 8. 性能优化示例
            PerformanceOptimizationExamples();

            Console.WriteLine("\n=== 教程完成 ===");
            Console.ReadKey();
        }

        #region 1. 基础概念示例
        /// <summary>
        /// 演示lambda表达式的基础概念
        /// lambda表达式是匿名函数的简洁表示法，格式为：(参数列表) => 表达式或语句块
        /// </summary>
        static void BasicLambdaExamples()
        {
            Console.WriteLine("=== 1. 基础概念示例 ===");

            // 最简单的lambda表达式 - 无参数，返回固定值
            // 格式: () => 返回值
            Func<string> greet = () => "Hello, Lambda!";
            Console.WriteLine($"无参数lambda: {greet()}");

            // 单个参数的lambda表达式 - 可以省略括号
            // 格式: 参数名 => 表达式
            Func<int, int> square = x => x * x;
            Console.WriteLine($"单参数lambda - 平方: square(5) = {square(5)}");

            // 多个参数的lambda表达式
            // 格式: (参数1, 参数2, ...) => 表达式
            Func<int, int, int> add = (a, b) => a + b;
            Console.WriteLine($"多参数lambda - 加法: add(3, 7) = {add(3, 7)}");

            // 带有语句块的lambda表达式
            // 当逻辑复杂时使用大括号包围多条语句
            Func<int, int, string> calculate = (a, b) => {
                int sum = a + b;
                int product = a * b;
                return $"和: {sum}, 积: {product}";
            };
            Console.WriteLine($"语句块lambda: {calculate(4, 6)}");

            // 类型推断 - C#编译器自动推断参数类型
            var multiply = (int x, int y) => x * y;
            Console.WriteLine($"类型推断: multiply(3, 8) = {multiply(3, 8)}");

            Console.WriteLine();
        }
        #endregion

        #region 2. 委托与lambda对比
        /// <summary>
        /// 演示传统委托方法与lambda表达式的对比
        /// 展示lambda如何简化代码和提高可读性
        /// </summary>
        static void DelegateVsLambdaExamples()
        {
            Console.WriteLine("=== 2. 委托与lambda对比 ===");

            // 传统委托方法 - 需要单独定义方法
            MathOperation traditionalDelegate = TraditionalAddMethod;
            Console.WriteLine($"传统委托方法: {traditionalDelegate(5, 3)}");

            // lambda表达式 - 直接内联定义
            MathOperation lambdaDelegate = (a, b) => a + b;
            Console.WriteLine($"Lambda表达式: {lambdaDelegate(5, 3)}");

            // 对比：字符串处理
            Console.WriteLine("\n字符串处理对比:");

            // 传统方法
            StringProcessor traditionalString = TraditionalStringProcess;
            Console.WriteLine($"传统方法: {traditionalString("hello")}");

            // Lambda方法
            StringProcessor lambdaString = s => s.ToUpper();
            Console.WriteLine($"Lambda方法: {lambdaString("hello")}");

            // 复杂逻辑对比
            Console.WriteLine("\n复杂逻辑对比:");

            // 传统方法需要单独的方法定义
            NumberPredicate traditionalPredicate = IsEvenNumber;
            Console.WriteLine($"传统方法判断(4是否为偶数): {traditionalPredicate(4)}");

            // Lambda表达式直接内联
            NumberPredicate lambdaPredicate = n => n % 2 == 0;
            Console.WriteLine($"Lambda判断(4是否为偶数): {lambdaPredicate(4)}");

            Console.WriteLine();
        }

        // 传统方法定义 - 用于对比
        static int TraditionalAddMethod(int a, int b)
        {
            return a + b;
        }

        static string TraditionalStringProcess(string input)
        {
            return input.ToUpper();
        }

        static bool IsEvenNumber(int number)
        {
            return number % 2 == 0;
        }
        #endregion

        #region 3. 参数和返回值示例
        /// <summary>
        /// 演示lambda表达式中的各种参数形式和返回值处理
        /// </summary>
        static void ParameterAndReturnExamples()
        {
            Console.WriteLine("=== 3. 参数和返回值示例 ===");

            // 无参数lambda
            Func<DateTime> getCurrentTime = () => DateTime.Now;
            Console.WriteLine($"当前时间: {getCurrentTime():yyyy-MM-dd HH:mm:ss}");

            // 单参数lambda
            Func<double, double> celsiusToFahrenheit = c => c * 9/5 + 32;
            Console.WriteLine($"温度转换: 25°C = {celsiusToFahrenheit(25):F1}°F");

            // 多参数lambda
            Func<double, double, double, double, double> calculateDistance = (x1, y1, x2, y2) => 
            {
                double dx = x2 - x1;
                double dy = y2 - y1;
                return Math.Sqrt(dx * dx + dy * dy);
            };
            Console.WriteLine($"距离计算: {calculateDistance(0, 0, 3, 4):F2}");

            // 引用参数和输出参数
            int outerValue = 10;
            Func<int, int> modifyWithRef = x => {
                x += outerValue;
                return x;
            };
            Console.WriteLine($"引用参数: modifyWithRef(5) = {modifyWithRef(5)}");

            // lambda表达式作为参数传递
            ProcessNumbers(new int[] { 1, 2, 3, 4, 5 }, n => n * n);
            ProcessNumbers(new int[] { 1, 2, 3, 4, 5 }, n => n % 2 == 0);

            Console.WriteLine();
        }

        /// <summary>
        /// 演示如何将lambda表达式作为方法参数
        /// </summary>
        static void ProcessNumbers(int[] numbers, Func<int, int> transform)
        {
            Console.Write("处理结果: ");
            foreach (var num in numbers)
            {
                Console.Write($"{transform(num)} ");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 演示使用lambda表达式进行条件处理
        /// </summary>
        static void ProcessNumbers(int[] numbers, Func<int, bool> predicate)
        {
            Console.Write("满足条件的数字: ");
            foreach (var num in numbers)
            {
                if (predicate(num))
                {
                    Console.Write($"{num} ");
                }
            }
            Console.WriteLine();
        }
        #endregion

        #region 4. LINQ与lambda结合
        /// <summary>
        /// 演示lambda表达式与LINQ的完美结合
        /// LINQ查询语法和lambda表达式方法语法的对比
        /// </summary>
        static void LinqWithLambdaExamples()
        {
            Console.WriteLine("=== 4. LINQ与lambda结合示例 ===");

            // 创建示例数据
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "张三", Age = 20, Score = 85 },
                new Student { Id = 2, Name = "李四", Age = 22, Score = 92 },
                new Student { Id = 3, Name = "王五", Age = 21, Score = 78 },
                new Student { Id = 4, Name = "赵六", Age = 23, Score = 95 },
                new Student { Id = 5, Name = "孙七", Age = 20, Score = 88 }
            };

            // Where操作 - 过滤
            Console.WriteLine("年龄大于21的学生:");
            var filteredStudents = students.Where(s => s.Age > 21);
            foreach (var student in filteredStudents)
            {
                Console.WriteLine($"  {student.Name}, {student.Age}岁, 分数: {student.Score}");
            }

            // Select操作 - 投影
            Console.WriteLine("\n学生姓名列表:");
            var studentNames = students.Select(s => s.Name);
            foreach (var name in studentNames)
            {
                Console.WriteLine($"  {name}");
            }

            // OrderBy操作 - 排序
            Console.WriteLine("\n按分数排序:");
            var sortedByScore = students.OrderByDescending(s => s.Score);
            foreach (var student in sortedByScore)
            {
                Console.WriteLine($"  {student.Name}: {student.Score}分");
            }

            // 链式操作
            Console.WriteLine("\n链式操作 - 年龄<=21且分数>=85的学生:");
            var result = students
                .Where(s => s.Age <= 21)
                .Where(s => s.Score >= 85)
                .OrderByDescending(s => s.Score)
                .Select(s => new { s.Name, s.Age, s.Score });

            foreach (var student in result)
            {
                Console.WriteLine($"  {student.Name}, {student.Age}岁, {student.Score}分");
            }

            // 聚合操作
            Console.WriteLine("\n聚合操作:");
            var averageScore = students.Average(s => s.Score);
            var maxScore = students.Max(s => s.Score);
            var topStudent = students.OrderByDescending(s => s.Score).First();

            Console.WriteLine($"平均分: {averageScore:F1}");
            Console.WriteLine($"最高分: {maxScore}");
            Console.WriteLine($"最高分学生: {topStudent.Name}");

            Console.WriteLine();
        }
        #endregion

        #region 5. 集合操作示例
        /// <summary>
        /// 演示lambda表达式在各种集合操作中的应用
        /// </summary>
        static void CollectionOperationExamples()
        {
            Console.WriteLine("=== 5. 集合操作示例 ===");

            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var words = new List<string> { "apple", "banana", "cherry", "date", "elderberry" };

            // List<T>的Find方法
            Console.WriteLine("查找第一个偶数:");
            var firstEven = numbers.Find(n => n % 2 == 0);
            Console.WriteLine($"第一个偶数: {firstEven}");

            // List<T>的FindAll方法
            Console.WriteLine("\n查找所有大于5的数字:");
            var greaterThanFive = numbers.FindAll(n => n > 5);
            Console.WriteLine($"大于5的数字: [{string.Join(", ", greaterThanFive)}]");

            // List<T>的Exists方法
            Console.WriteLine("\n检查是否存在质数:");
            var hasPrime = numbers.Exists(n => IsPrime(n));
            Console.WriteLine($"是否存在质数: {hasPrime}");

            // List<T>的RemoveAll方法
            var mutableNumbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"\n移除前: [{string.Join(", ", mutableNumbers)}]");
            mutableNumbers.RemoveAll(n => n % 2 == 0);
            Console.WriteLine($"移除偶数后: [{string.Join(", ", mutableNumbers)}]");

            // Dictionary操作
            var studentScores = new Dictionary<string, int>
            {
                { "张三", 85 },
                { "李四", 92 },
                { "王五", 78 },
                { "赵六", 95 }
            };

            Console.WriteLine("\nDictionary操作:");
            var highScorers = studentScores.Where(kvp => kvp.Value >= 90);
            foreach (var student in highScorers)
            {
                Console.WriteLine($"  {student.Key}: {student.Value}分");
            }

            // 字符串集合操作
            Console.WriteLine("\n字符串操作:");
            var longWords = words.FindAll(w => w.Length > 5);
            Console.WriteLine($"长度大于5的单词: [{string.Join(", ", longWords)}]");

            var wordsWithA = words.Where(w => w.Contains('a'));
            Console.WriteLine($"包含字母'a'的单词: [{string.Join(", ", wordsWithA)}]");

            Console.WriteLine();
        }

        /// <summary>
        /// 判断是否为质数
        /// </summary>
        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
        #endregion

        #region 6. 事件处理示例
        /// <summary>
        /// 演示lambda表达式在事件处理中的应用
        /// </summary>
        static void EventHandlingExamples()
        {
            Console.WriteLine("=== 6. 事件处理示例 ===");

            // 创建事件发布器
            var eventPublisher = new EventPublisher();

            // 使用lambda表达式订阅事件
            eventPublisher.OnMessage += (sender, e) => 
            {
                Console.WriteLine($"事件处理器1收到消息: {e.Message}");
            };

            // 多个事件处理器
            eventPublisher.OnMessage += (sender, e) => 
            {
                Console.WriteLine($"事件处理器2收到消息: {e.Message} (时间: {DateTime.Now:HH:mm:ss})");
            };

            // 带条件的事件处理
            eventPublisher.OnMessage += (sender, e) => 
            {
                if (e.Message.Contains("紧急"))
                {
                    Console.WriteLine("*** 紧急消息处理 ***");
                }
            };

            // 触发事件
            Console.WriteLine("触发普通消息事件:");
            eventPublisher.SendMessage("Hello, Lambda!");

            Console.WriteLine("\n触发紧急消息事件:");
            eventPublisher.SendMessage("紧急: 系统需要维护");

            Console.WriteLine();
        }
        #endregion

        #region 7. 实际应用场景
        /// <summary>
        /// 演示lambda表达式在实际项目中的应用场景
        /// </summary>
        static void RealWorldApplicationExamples()
        {
            Console.WriteLine("=== 7. 实际应用场景 ===");

            // 配置过滤器
            Console.WriteLine("1. 配置过滤器示例:");
            var configFilters = new Dictionary<string, Func<string, bool>>
            {
                { "email", email => email.Contains("@") },
                { "phone", phone => phone.Length == 11 && phone.All(char.IsDigit) },
                { "name", name => name.Length >= 2 && name.Length <= 10 }
            };

            // 验证用户输入
            bool isValidEmail = configFilters["email"]("user@example.com");
            bool isValidPhone = configFilters["phone"]("13812345678");
            bool isValidName = configFilters["name"]("张三");

            Console.WriteLine($"邮箱验证: {isValidEmail}");
            Console.WriteLine($"手机验证: {isValidPhone}");
            Console.WriteLine($"姓名验证: {isValidName}");

            // 业务规则引擎
            Console.WriteLine("\n2. 业务规则引擎示例:");
            var discountRules = new List<Func<double, double>>
            {
                price => price >= 1000 ? price * 0.9 : price,  // 满1000打9折
                price => price <= 100 ? price * 0.95 : price,  // 不足100打95折
                price => price  // 无优惠
            };

            double calculateDiscount(double originalPrice)
            {
                double finalPrice = originalPrice;
                foreach (var rule in discountRules)
                {
                    finalPrice = rule(finalPrice);
                }
                return finalPrice;
            }

            Console.WriteLine($"原价1000, 折后价: {calculateDiscount(1000):F2}");
            Console.WriteLine($"原价50, 折后价: {calculateDiscount(50):F2}");
            Console.WriteLine($"原价500, 折后价: {calculateDiscount(500):F2}");

            // 数据转换管道
            Console.WriteLine("\n3. 数据转换管道示例:");
            var transformations = new List<Func<string, string>>
            {
                s => s.ToLower(),
                s => s.Replace(" ", "_"),
                s => s.Length > 10 ? s.Substring(0, 10) + "..." : s
            };

            string applyTransformations(string input)
            {
                string result = input;
                foreach (var transform in transformations)
                {
                    result = transform(result);
                }
                return result;
            }

            Console.WriteLine($"原始: 'Hello World Example'");
            Console.WriteLine($"转换后: '{applyTransformations("Hello World Example")}'");

            Console.WriteLine();
        }
        #endregion

        #region 8. 性能优化示例
        /// <summary>
        /// 演示lambda表达式的性能考虑和优化技巧
        /// </summary>
        static void PerformanceOptimizationExamples()
        {
            Console.WriteLine("=== 8. 性能优化示例 ===");

            // 避免在循环中创建lambda闭包
            Console.WriteLine("1. 避免闭包陷阱:");

            // 错误的做法 - 在循环中创建闭包
            var stopwatch1 = System.Diagnostics.Stopwatch.StartNew();
            var actions = new List<Action>();
            for (int i = 0; i < 1000; i++)
            {
                actions.Add(() => Console.Write(i + " "));  // 闭包问题
            }
            stopwatch1.Stop();

            // 正确的做法 - 捕获循环变量
            var stopwatch2 = System.Diagnostics.Stopwatch.StartNew();
            var actions2 = new List<Action>();
            for (int i = 0; i < 1000; i++)
            {
                int captured = i;  // 明确捕获变量
                actions2.Add(() => Console.Write(captured + " "));
            }
            stopwatch2.Stop();

            Console.WriteLine($"\n闭包创建耗时: {stopwatch1.ElapsedMilliseconds}ms");
            Console.WriteLine($"正确闭包创建耗时: {stopwatch2.ElapsedMilliseconds}ms");

            // 缓存委托实例
            Console.WriteLine("\n2. 缓存委托实例:");
            var largeDataset = Enumerable.Range(1, 10000).ToList();

            // 每次都创建新的lambda
            var stopwatch3 = System.Diagnostics.Stopwatch.StartNew();
            var filtered1 = largeDataset.Where(n => n % 2 == 0).ToList();
            stopwatch3.Stop();

            // 缓存lambda委托
            var evenPredicate = new Func<int, bool>(n => n % 2 == 0);
            var stopwatch4 = System.Diagnostics.Stopwatch.StartNew();
            var filtered2 = largeDataset.Where(evenPredicate).ToList();
            stopwatch4.Stop();

            Console.WriteLine($"重新创建lambda耗时: {stopwatch3.ElapsedMilliseconds}ms");
            Console.WriteLine($"缓存委托耗时: {stopwatch4.ElapsedMilliseconds}ms");

            // 延迟执行 vs 立即执行
            Console.WriteLine("\n3. 延迟执行优化:");
            var query = largeDataset.Where(n => {
                Console.WriteLine($"过滤数字: {n}");
                return n % 2 == 0;
            });

            Console.WriteLine("查询创建完成，开始执行...");
            var result = query.Take(5).ToList();  // 只取前5个，避免全量计算
            Console.WriteLine($"结果: [{string.Join(", ", result)}]");

            Console.WriteLine();
        }
        #endregion
    }

    #region 辅助类和结构
    /// <summary>
    /// 学生类 - 用于演示LINQ查询
    /// </summary>
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Score { get; set; }
    }

    /// <summary>
    /// 事件参数类
    /// </summary>
    public class MessageEventArgs : EventArgs
    {
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// 事件发布器 - 演示lambda事件处理
    /// </summary>
    public class EventPublisher
    {
        public event EventHandler<MessageEventArgs>? OnMessage;

        public void SendMessage(string message)
        {
            OnMessage?.Invoke(this, new MessageEventArgs { Message = message });
        }
    }
    #endregion
}
