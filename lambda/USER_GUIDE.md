# C# Lambda表达式使用指南

## 目录
- [学习路径](#学习路径)
- [快速上手](#快速上手)
- [实践练习](#实践练习)
- [进阶技巧](#进阶技巧)
- [调试技巧](#调试技巧)
- [代码审查清单](#代码审查清单)
- [常见陷阱](#常见陷阱)
- [性能测试](#性能测试)

## 学习路径

### 初学者路径 (1-2天)
1. **阅读README.md基础部分**
   - 理解lambda表达式概念
   - 学习基本语法
   - 运行示例代码

2. **动手练习**
   - 运行 `BasicLambdaExamples()`
   - 练习简单的lambda表达式
   - 对比传统方法

3. **深入理解**
   - 学习委托与lambda的关系
   - 理解Func和Action委托

### 进阶路径 (3-5天)
1. **LINQ应用**
   - 运行 `LinqWithLambdaExamples()`
   - 练习各种LINQ操作
   - 理解延迟执行

2. **集合操作**
   - 运行 `CollectionOperationExamples()`
   - 掌握List、Dictionary操作
   - 学习性能优化技巧

3. **实际应用**
   - 运行 `RealWorldApplicationExamples()`
   - 理解业务场景应用
   - 设计自己的应用

### 高级路径 (1-2周)
1. **性能优化**
   - 运行 `PerformanceOptimizationExamples()`
   - 学习闭包陷阱避免
   - 理解编译优化

2. **事件处理**
   - 运行 `EventHandlingExamples()`
   - 掌握事件驱动编程
   - 学习异步lambda

3. **项目集成**
   - 在现有项目中应用lambda
   - 重构传统代码为lambda
   - 性能基准测试

## 快速上手

### 环境准备
```bash
# 确保安装.NET 8.0或更高版本
dotnet --version

# 克隆或下载项目
cd LambdaTutorial

# 运行教程
dotnet run
```

### 第一个练习
尝试修改 `BasicLambdaExamples()` 方法中的代码：

```csharp
// 练习1：创建自己的lambda表达式
Func<int, int, int> subtract = (a, b) => a - b;
Console.WriteLine($"减法: subtract(10, 3) = {subtract(10, 3)}");

// 练习2：创建一个返回字符串长度的lambda
Func<string, int> getLength = s => s.Length;
Console.WriteLine($"字符串长度: getLength(\"Lambda\") = {getLength("Lambda")}");

// 练习3：创建一个检查数字是否在范围内的lambda
Func<int, int, int, bool> isInRange = (num, min, max) => num >= min && num <= max;
Console.WriteLine($"是否在范围内: isInRange(5, 1, 10) = {isInRange(5, 1, 10)}");
```

## 实践练习

### 练习1：学生成绩系统
基于提供的Student类，创建以下lambda表达式：

```csharp
var students = new List<Student>
{
    new Student { Id = 1, Name = "张三", Age = 20, Score = 85 },
    new Student { Id = 2, Name = "李四", Age = 22, Score = 92 },
    new Student { Id = 3, Name = "王五", Age = 21, Score = 78 }
};

// 练习：创建以下查询
// 1. 找出分数大于80的学生
// 2. 按年龄分组
// 3. 计算平均分
// 4. 找出最高分的学生
```

**参考答案：**
```csharp
// 1. 分数大于80的学生
var highScorers = students.Where(s => s.Score > 80);

// 2. 按年龄分组
var groupedByAge = students.GroupBy(s => s.Age);

// 3. 平均分
var averageScore = students.Average(s => s.Score);

// 4. 最高分学生
var topStudent = students.OrderByDescending(s => s.Score).First();
```

### 练习2：数据验证器
创建一个通用的数据验证系统：

```csharp
public class Validator
{
    private Dictionary<string, Func<string, bool>> rules = new();

    public void AddRule(string name, Func<string, bool> rule)
    {
        rules[name] = rule;
    }

    public bool Validate(string input)
    {
        return rules.Values.All(rule => rule(input));
    }
}

// 使用示例
var validator = new Validator();
validator.AddRule("notEmpty", s => !string.IsNullOrEmpty(s));
validator.AddRule("email", s => s.Contains("@"));
validator.AddRule("minLength", s => s.Length >= 5);
```

### 练习3：计算器链
创建一个可配置的计算机链：

```csharp
public class Calculator
{
    private List<Func<double, double>> operations = new();

    public Calculator AddOperation(Func<double, double> operation)
    {
        operations.Add(operation);
        return this;
    }

    public double Calculate(double input)
    {
        return operations.Aggregate(input, (current, operation) => operation(current));
    }
}

// 使用示例
var calculator = new Calculator()
    .AddOperation(x => x + 10)
    .AddOperation(x => x * 2)
    .AddOperation(x => x / 3);

double result = calculator.Calculate(5);
```

## 进阶技巧

### 1. 组合Lambda表达式
```csharp
// 组合多个条件
Func<int, bool> isPositive = x => x > 0;
Func<int, bool> isEven = x => x % 2 == 0;
Func<int, bool> isSmall = x => x < 100;

// 组合条件
Func<int, bool> isValidNumber = x => isPositive(x) && isEven(x) && isSmall(x);

// 使用Or条件
Func<int, bool> isSpecial = x => isPositive(x) || x == 0;
```

### 2. 递归Lambda表达式
```csharp
// 使用递归计算阶乘
Func<int, int> factorial = null;
factorial = n => n <= 1 ? 1 : n * factorial(n - 1);

// 计算斐波那契数列
Func<int, int> fibonacci = null;
fibonacci = n => n <= 1 ? n : fibonacci(n - 1) + fibonacci(n - 2);
```

### 3. 部分应用
```csharp
// 创建一个乘法函数，然后部分应用参数
Func<int, int, int> multiply = (a, b) => a * b;

// 创建乘以10的函数
Func<int, int> multiplyBy10 = x => multiply(x, 10);

// 创建加法函数，然后部分应用
Func<int, int, int> add = (a, b) => a + b;
Func<int, int> add5 = x => add(x, 5);
```

### 4. 管道模式
```csharp
public static class PipelineExtensions
{
    public static T Pipe<T>(this T input, Func<T, T> operation) => operation(input);
    
    public static TOut Pipe<TIn, TOut>(this TIn input, Func<TIn, TOut> operation) => operation(input);
}

// 使用管道
var result = 5
    .Pipe(x => x + 10)
    .Pipe(x => x * 2)
    .Pipe(x => x / 3);
```

## 调试技巧

### 1. 添加日志到Lambda
```csharp
var numbers = Enumerable.Range(1, 10);

// 添加调试信息
var result = numbers
    .Where(n => {
        Console.WriteLine($"检查数字: {n}");
        return n % 2 == 0;
    })
    .Select(n => {
        Console.WriteLine($"转换数字: {n}");
        return n * n;
    });

Console.WriteLine("开始执行...");
foreach (var num in result)
{
    Console.WriteLine($"结果: {num}");
}
```

### 2. 使用Visual Studio调试器
在lambda表达式中设置断点：
- 在lambda表达式行设置断点
- 使用"运行到光标处"
- 在调试器中查看闭包变量

### 3. 性能分析
```csharp
// 使用Stopwatch分析性能
var sw = System.Diagnostics.Stopwatch.StartNew();
var result = largeCollection.Where(n => ExpensiveOperation(n)).ToList();
sw.Stop();
Console.WriteLine($"查询耗时: {sw.ElapsedMilliseconds}ms");

// 比较不同实现
var sw1 = Stopwatch.StartNew();
var result1 = collection.Where(IsEven).ToList();
sw1.Stop();

var sw2 = Stopwatch.StartNew();
var result2 = collection.Where(n => n % 2 == 0).ToList();
sw2.Stop();
```

## 代码审查清单

### 可读性
- [ ] Lambda表达式逻辑清晰易懂
- [ ] 复杂逻辑已提取为独立方法
- [ ] 适当的变量命名
- [ ] 注释说明复杂lambda的目的

### 性能
- [ ] 避免在循环中创建闭包
- [ ] 缓存重复使用的委托
- [ ] 考虑延迟执行的影响
- [ ] 避免不必要的对象分配

### 正确性
- [ ] Lambda表达式正确处理边界条件
- [ ] 错误处理逻辑完整
- [ ] 类型推断正确
- [ ] 委托兼容性验证

### 最佳实践
- [ ] 优先使用简洁的lambda语法
- [ ] 适当使用类型推断
- [ ] 避免过长的lambda表达式
- [ ] 考虑可维护性

## 常见陷阱

### 1. 闭包陷阱
```csharp
// ❌ 错误做法
var actions = new List<Action>();
for (int i = 0; i < 5; i++)
{
    actions.Add(() => Console.WriteLine(i)); // 所有action都会打印5
}

// ✅ 正确做法
var actions = new List<Action>();
for (int i = 0; i < 5; i++)
{
    int captured = i;
    actions.Add(() => Console.WriteLine(captured));
}
```

### 2. 延迟执行陷阱
```csharp
// ❌ 意外行为
var numbers = new List<int> { 1, 2, 3, 4, 5 };
var query = numbers.Where(n => n > 2);
numbers.Add(6); // 修改原集合
var result = query.ToList(); // 包含6

// ✅ 明确预期
var numbers = new List<int> { 1, 2, 3, 4, 5 };
var snapshot = numbers.ToList(); // 创建快照
var query = snapshot.Where(n => n > 2);
numbers.Add(6); // 不影响查询
var result = query.ToList(); // 不包含6
```

### 3. 异常处理陷阱
```csharp
// ❌ Lambda内部异常难以调试
var result = collection.Select(n => ExpensiveOperation(n)); // 异常信息不明确

// ✅ 提供更好的错误处理
var result = collection.Select(n => {
    try {
        return ExpensiveOperation(n);
    }
    catch (Exception ex) {
        throw new InvalidOperationException($"处理元素 {n} 时出错", ex);
    }
});
```

### 4. 内存泄漏陷阱
```csharp
// ❌ 长时间持有事件订阅
public class MyClass
{
    public event EventHandler SomethingHappened;
    
    public void SubscribeToExternalEvent(IExternalService service)
    {
        service.ExternalEvent += (sender, e) => {
            SomethingHappened?.Invoke(this, e); // 可能导致内存泄漏
        };
    }
}

// ✅ 正确管理生命周期
public class MyClass : IDisposable
{
    private event EventHandler<EventArgs> internalEvent;
    
    public void Dispose()
    {
        // 清理事件订阅
    }
}
```

## 性能测试

### 基准测试示例
```csharp
public class LambdaPerformanceTests
{
    [Benchmark]
    public int TraditionalLoop()
    {
        int sum = 0;
        for (int i = 0; i < 1000000; i++)
        {
            if (IsEven(i))
                sum += i;
        }
        return sum;
    }

    [Benchmark]
    public int LambdaWithLinq()
    {
        return Enumerable.Range(0, 1000000)
            .Where(IsEven)
            .Sum();
    }

    [Benchmark]
    public int LambdaCached()
    {
        var isEven = new Func<int, bool>(IsEven);
        return Enumerable.Range(0, 1000000)
            .Where(isEven)
            .Sum();
    }

    private bool IsEven(int n) => n % 2 == 0;
}
```

### 性能分析工具
- **BenchmarkDotNet**: 精确的性能基准测试
- **Visual Studio Profiler**: 内存和CPU使用分析
- **dotnet trace**: 命令行性能分析
- **PerfView**: 高级性能分析工具

---

## 总结

这个使用指南提供了从初学者到高级开发者的完整学习路径。通过系统性的学习和实践，你将能够：

1. **掌握lambda表达式的基础语法和概念**
2. **在实际项目中有效应用lambda表达式**
3. **避免常见的使用陷阱和性能问题**
4. **编写清晰、可维护的lambda代码**
5. **进行性能优化和调试**

记住：lambda表达式是强大的工具，但应该根据具体场景合理使用。保持代码的可读性和可维护性始终是第一优先级。

## 进一步学习

- 探索表达式树(Expression Trees)
- 学习函数式编程概念
- 研究异步编程中的lambda使用
- 深入了解LINQ providers的实现

祝你学习愉快！
