# C# Lambda表达式完整教程

## 目录
- [简介](#简介)
- [目录](#目录)
- [快速开始](#快速开始)
- [基础概念](#基础概念)
- [语法详解](#语法详解)
- [实际应用](#实际应用)
- [性能优化](#性能优化)
- [常见问题](#常见问题)
- [扩展阅读](#扩展阅读)

## 简介

Lambda表达式是C# 3.0引入的重要特性，它提供了一种简洁的方式来表示匿名函数。Lambda表达式在LINQ、事件处理、集合操作等场景中发挥着重要作用，是现代C#编程不可或缺的一部分。

### 学习目标
- 理解lambda表达式的概念和语法
- 掌握各种lambda表达式形式
- 学会在实际项目中应用lambda表达式
- 了解lambda表达式的性能特点
- 避免常见的使用陷阱

### 前置知识
- C#基础语法
- 委托(Delegate)的概念
- 泛型的基本用法

## 快速开始

### 运行示例
```bash
cd LambdaTutorial
dotnet run
```

### 第一个Lambda表达式
```csharp
// 最简单的lambda表达式
Func<int, int> square = x => x * x;
Console.WriteLine(square(5)); // 输出: 25

// 等价于传统方法
int Square(int x) { return x * x; }
```

## 基础概念

### 什么是Lambda表达式

Lambda表达式是匿名函数的简洁表示法，具有以下特点：
- **匿名性**：不需要显式命名
- **内联性**：直接在需要的地方定义
- **函数性**：可以作为值传递和返回
- **简洁性**：语法比传统方法更简洁

### 基本语法

Lambda表达式的通用语法：
```csharp
(参数列表) => 表达式或语句块
```

### Lambda表达式的组成

1. **参数列表**：输入参数，可以有0个或多个
2. **Lambda操作符**：=> (读作"goes to")
3. **表达式或语句块**：执行逻辑

## 语法详解

### 1. 基础语法形式

#### 无参数Lambda
```csharp
Func<string> greet = () => "Hello, World!";
```

#### 单参数Lambda（可省略括号）
```csharp
Func<int, int> square = x => x * x;
```

#### 多参数Lambda
```csharp
Func<int, int, int> add = (a, b) => a + b;
```

#### 显式类型参数
```csharp
Func<int, int> square = (int x) => x * x;
```

### 2. 语句块形式

当lambda表达式需要多条语句时，使用大括号：
```csharp
Func<int, int, string> calculate = (a, b) => {
    int sum = a + b;
    int product = a * b;
    return $"和: {sum}, 积: {product}";
};
```

### 3. Func和Action委托

#### Func委托（有返回值）
```csharp
Func<int> getRandomNumber = () => new Random().Next(1, 100);
Func<int, int, int> add = (a, b) => a + b;
```

#### Action委托（无返回值）
```csharp
Action<string> print = message => Console.WriteLine(message);
Action<int, int> printSum = (a, b) => Console.WriteLine(a + b);
```

### 4. 捕获外部变量（闭包）

Lambda表达式可以捕获外部变量：
```csharp
int multiplier = 10;
Func<int, int> multiply = x => x * multiplier;
Console.WriteLine(multiply(5)); // 输出: 50
```

## 实际应用

### 1. LINQ查询

Lambda表达式与LINQ结合使用是常见场景：

```csharp
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// 过滤
var evenNumbers = numbers.Where(n => n % 2 == 0);

// 转换
var squares = numbers.Select(n => n * n);

// 排序
var sortedDesc = numbers.OrderByDescending(n => n);

// 聚合
var sum = numbers.Sum(n => n);
var max = numbers.Max();
```

### 2. 集合操作

```csharp
var students = new List<Student>();

// 查找
var topStudent = students.Find(s => s.Score > 90);

// 过滤
var goodStudents = students.Where(s => s.Score >= 85).ToList();

// 分组
var groupedByAge = students.GroupBy(s => s.Age);
```

### 3. 事件处理

```csharp
button.Click += (sender, e) => {
    Console.WriteLine("按钮被点击了！");
};

// 条件事件处理
eventPublisher.OnMessage += (sender, e) => {
    if (e.Message.Contains("紧急")) {
        HandleUrgentMessage(e.Message);
    }
};
```

### 4. 业务逻辑配置

```csharp
// 验证规则
var validationRules = new Dictionary<string, Func<string, bool>> {
    { "email", email => email.Contains("@") },
    { "phone", phone => phone.Length == 11 }
};

// 业务折扣规则
var discountRules = new List<Func<double, double>> {
    price => price >= 1000 ? price * 0.9 : price,
    price => price <= 100 ? price * 0.95 : price
};
```

## 性能优化

### 1. 避免闭包陷阱

```csharp
// 错误的做法 - 在循环中创建闭包
var actions = new List<Action>();
for (int i = 0; i < 10; i++) {
    actions.Add(() => Console.WriteLine(i)); // 闭包问题
}

// 正确的做法 - 明确捕获变量
var actions = new List<Action>();
for (int i = 0; i < 10; i++) {
    int captured = i;
    actions.Add(() => Console.WriteLine(captured));
}
```

### 2. 缓存委托实例

```csharp
// 重复使用相同的lambda委托
var isEven = new Func<int, bool>(n => n % 2 == 0);
var evenNumbers1 = numbers.Where(isEven);
var evenNumbers2 = anotherNumbers.Where(isEven);
```

### 3. 延迟执行优化

```csharp
// 避免不必要的计算
var query = largeCollection.Where(n => ExpensiveCondition(n));
var result = query.Take(5).ToList(); // 只计算前5个
```

## 常见问题

### 1. Lambda表达式 vs 匿名方法

```csharp
// 匿名方法
Func<int, int> square = delegate(int x) { return x * x; };

// Lambda表达式
Func<int, int> square = x => x * x;
```

Lambda表达式是匿名方法的更简洁版本。

### 2. 变量捕获问题

```csharp
int value = 10;
var action = () => Console.WriteLine(value);
value = 20; // 修改外部变量
action(); // 输出: 20
```

### 3. 委托类型推断

```csharp
// 可以省略类型，编译器自动推断
var add = (int a, int b) => a + b;
var add2 = (a, b) => a + b; // 同样有效
```

### 4. Lambda表达式的性能

Lambda表达式在大多数情况下性能很好，但需要注意：
- 避免在热路径中创建大量临时委托
- 考虑缓存频繁使用的lambda表达式
- 了解延迟执行的特性

## 最佳实践

### 1. 保持简洁
```csharp
// 推荐
var adults = people.Where(p => p.Age >= 18);

// 不推荐（过于复杂）
var adults = people.Where(p => {
    return p.Age >= 18;
});
```

### 2. 适当使用类型推断
```csharp
// 推荐 - 简化语法
var process = (int x, int y) => x + y;

// 在复杂场景下明确类型
var complex = (Person person, DateTime date) => {
    // 复杂逻辑
};
```

### 3. 避免过长的lambda表达式
如果逻辑复杂，考虑提取为独立方法：
```csharp
// 推荐
var validUsers = users.Where(IsValidUser);

// 而不是
var validUsers = users.Where(u => u.IsActive && u.Age >= 18 && !u.IsBanned);
```

### 4. 注意闭包和性能
```csharp
// 在循环中谨慎使用
for (int i = 0; i < items.Count; i++) {
    // 明确捕获变量
    int index = i;
    actions.Add(() => ProcessItem(items[index]));
}
```

## 扩展阅读

### 相关概念
- [委托(Delegates)](https://docs.microsoft.com/zh-cn/dotnet/csharp/programming-guide/delegates/)
- [LINQ](https://docs.microsoft.com/zh-cn/dotnet/csharp/programming-guide/concepts/linq/)
- [Func和Action委托](https://docs.microsoft.com/zh-cn/dotnet/csharp/programming-guide/statements-expressions-operators/lambda-expressions)
- [表达式树(Expression Trees)](https://docs.microsoft.com/zh-cn/dotnet/csharp/programming-guide/concepts/expression-trees/)

### 推荐资源
- Microsoft官方文档
- C#语言规范
- "C# in Depth" - Jon Skeet
- "Effective C#" - Bill Wagner

### 相关项目
- [LINQPad](https://www.linqpad.net/) - 优秀的LINQ和lambda学习工具
- [dotnet-fiddle](https://dotnetfiddle.net/) - 在线C#代码实验平台

---

## 许可证

本教程仅供学习和教育目的使用。

## 贡献

欢迎提交问题报告和改进建议！

## 更新日志

- v1.0.0 (2025-12-19) - 初始版本，完整的lambda表达式教程
