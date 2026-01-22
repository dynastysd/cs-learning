# C# 拓展方法 (Extension Methods) 教程

## 📚 概述

拓展方法是 C# 3.0 引入的一个强大特性，它允许你向现有类型"添加"新方法，而无需：
- 修改原始类型的源代码
- 创建新的派生类型
- 重新编译原始类型

这在处理第三方库、.NET 框架类型或密封类时特别有用。

---

## 🎯 核心概念

### 什么是拓展方法？

拓展方法是一种特殊的静态方法，但可以像实例方法一样调用。它通过 `this` 关键字"附加"到现有类型上。

### 语法规则

```csharp
public static class 拓展类名
{
    public static 返回类型 方法名(this 被拓展的类型 参数名, 其他参数...)
    {
        // 方法实现
    }
}
```

---

## ⚡ 七大关键点

| 关键点 | 说明 |
|--------|------|
| **1. 静态类** | 拓展方法必须定义在**静态类**中 |
| **2. 静态方法** | 拓展方法本身必须是**静态方法** |
| **3. this 关键字** | 第一个参数必须使用 `this` 修饰符，表示要拓展的类型 |
| **4. 额外参数** | 可以有多个参数，第一个参数之后的都是普通参数 |
| **5. 泛型支持** | 拓展方法可以是泛型方法，支持类型参数 |
| **6. 默认参数** | 支持默认参数值 |
| **7. 链式调用** | 返回相同类型时可实现链式调用 |

---

## 📖 示例详解

### 1. 基础示例：字符串拓展

```csharp
// 定义拓展方法
public static class StringExtensions
{
    // this string str 表示拓展 string 类型
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;
        return str.Split(' ').Length;
    }
}

// 使用方式
string text = "Hello World";
int count = text.WordCount();  // 像实例方法一样调用
// 结果: 2
```

### 2. 带额外参数的拓展方法

```csharp
public static bool IsValidEmail(this string str, bool allowEmpty = false)
{
    if (string.IsNullOrEmpty(str))
        return allowEmpty;  // 使用额外参数
    return str.Contains("@");
}

// 使用
"test@example.com".IsValidEmail();        // 不传额外参数，使用默认值
"".IsValidEmail(allowEmpty: true);         // 传递额外参数
```

### 3. 泛型拓展方法

```csharp
public static class CollectionExtensions
{
    // 泛型拓展方法，可用于任何 IEnumerable<T>
    public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
    {
        foreach (var item in source)
        {
            action(item);
        }
    }
}

// 使用
var numbers = new List<int> { 1, 2, 3 };
numbers.ForEach(n => Console.WriteLine(n));
```

### 4. 链式调用

```csharp
public static class NumberExtensions
{
    public static int Clamp(this int value, int min, int max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
    
    public static int Double(this int value)
    {
        return value * 2;
    }
}

// 链式调用
int result = 150.Clamp(0, 100).Double();  // 200
```

---

## ⚠️ 重要注意事项

### 1. 优先级规则

```csharp
// 如果类型本身有同名方法，实例方法优先于拓展方法
class MyClass
{
    public void Print() => Console.WriteLine("实例方法");
}

static class MyClassExtensions
{
    public static void Print(this MyClass obj) => Console.WriteLine("拓展方法");
}

var obj = new MyClass();
obj.Print();  // 输出: "实例方法" （实例方法优先）
```

### 2. 命名空间要求

```csharp
// 拓展方法所在的命名空间必须被引用才能使用
using MyExtensions;  // 必须引用包含拓展方法的命名空间

// 否则无法使用该拓展方法
```

### 3. 不能访问私有成员

```csharp
public static class Extensions
{
    public static void DoSomething(this MyClass obj)
    {
        // ❌ 错误：不能访问私有成员
        // var x = obj._privateField;
        
        // ✅ 正确：只能访问公共成员
        var y = obj.PublicProperty;
    }
}
```

### 4. 两种等价的调用方式

```csharp
string text = "hello";

// 方式1：拓展方法语法（推荐）
int count1 = text.WordCount();

// 方式2：静态方法语法（等价）
int count2 = StringExtensions.WordCount(text);

// 两种方式结果完全相同
```

### 5. null 值处理

```csharp
// 拓展方法可以被 null 对象调用（不会抛出 NullReferenceException）
string? nullString = null;

// 这不会抛出异常，而是进入方法内部
int count = nullString.WordCount();  

// 但方法内部需要处理 null 情况
public static int WordCount(this string str)
{
    if (string.IsNullOrEmpty(str))  // 处理 null
        return 0;
    return str.Split(' ').Length;
}
```

---

## 🌟 最佳实践

### ✅ 推荐做法

1. **命名规范**：拓展方法类通常以 `Extensions` 结尾
   ```csharp
   public static class StringExtensions { }
   public static class CollectionExtensions { }
   ```

2. **组织结构**：将同一类型的拓展方法放在同一个类中

3. **参数验证**：始终验证参数，特别是 null 检查
   ```csharp
   public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
   {
       if (source == null) throw new ArgumentNullException(nameof(source));
       if (action == null) throw new ArgumentNullException(nameof(action));
       // ...
   }
   ```

4. **文档注释**：使用 XML 注释记录方法用途

### ❌ 避免做法

1. 不要滥用拓展方法
2. 不要给 `object` 类型添加大量拓展方法
3. 避免与现有方法名称冲突
4. 不要用拓展方法替代应该是实例方法的功能

---

## 🚀 实际应用场景

### 1. 增强 .NET 内置类型
```csharp
// 为 DateTime 添加业务相关的方法
public static bool IsBusinessDay(this DateTime date)
{
    return date.DayOfWeek != DayOfWeek.Saturday 
        && date.DayOfWeek != DayOfWeek.Sunday;
}
```

### 2. 流式 API / 链式调用
```csharp
// 类似 LINQ 的链式调用风格
var result = collection
    .Where(x => x > 0)
    .Select(x => x * 2)
    .ToList();
```

### 3. 接口拓展
```csharp
// 为接口添加默认实现
public static void SaveToFile<T>(this IEnumerable<T> items, string path)
{
    File.WriteAllLines(path, items.Select(x => x.ToString()));
}
```

### 4. 第三方库增强
```csharp
// 为无法修改的第三方类添加便捷方法
public static string ToJson(this object obj)
{
    return JsonSerializer.Serialize(obj);
}
```

---

## 🔧 运行项目

### 前置要求
- .NET 6.0 SDK 或更高版本

### 运行命令

```bash
# 进入项目目录
cd 拓展方法

# 运行项目
dotnet run
```

### 预期输出

```
========== C# 拓展方法教程演示 ==========

【1. 字符串拓展方法】
原句: "Hello World from CSharp Extension Methods"
单词数量: 6
反转后: "sdohteM noisnetxE prahSC morf dlroW olleH"
"test@example.com" 是有效邮箱: True

【2. 集合拓展方法】
使用ForEach打印: 1 2 3 4 5 
JoinToString: 1 -> 2 -> 3 -> 4 -> 5
numbers为空: False
emptyList为空: True
索引2的元素: 3
索引10的元素(默认值-1): -1

【3. 链式调用演示】
原值: 150, 限制在0-100范围后: 100
50是否在0-100之间: True
数字5重复3次: 5, 5, 5

【4. 日期时间拓展方法】
今天: 2024-01-15 Monday
是否周末: False
本月第一天: 2024-01-01
本月最后一天: 2024-01-31
相对时间: 3天前

【5. 重要注意事项】
• 拓展方法不能访问被拓展类型的私有成员
• 实例方法优先级高于同名拓展方法
• 两种调用方式结果相同: 1 = 1

========== 演示结束 ==========
```

---

## 📁 项目文件结构

```
拓展方法/
├── ExtensionMethodDemo.cs      # 主代码文件（包含所有示例和注释）
├── ExtensionMethodDemo.csproj  # 项目配置文件
└── README.md                   # 本说明文档
```

---

## 📝 总结

拓展方法是 C# 中一个非常实用的特性：

1. **简单易用**：只需 `this` 关键字即可定义
2. **不侵入原始代码**：无需修改原类型
3. **提高代码可读性**：方法调用更自然
4. **广泛应用**：LINQ 就是拓展方法的典型应用

掌握拓展方法，可以让你的 C# 代码更加优雅和高效！
