# C# 迭代器概念详解

## 迭代器的基本概念

### 什么是迭代器模式？

迭代器模式是一种行为设计模式，它提供一种方法来顺序访问一个聚合对象中的各个元素，而又不暴露该对象的内部表示。

### C#中的迭代器

在C#中，迭代器主要通过以下核心接口和关键字实现：

- **IEnumerable接口** - 表示集合可以实现枚举
- **IEnumerator接口** - 执行实际的枚举逻辑
- **yield关键字** - 简化迭代器创建的关键字

## 核心接口详解

### IEnumerable接口

```csharp
public interface IEnumerable
{
    IEnumerator GetEnumerator();
}
```

**作用**：告诉编译器这个类可以支持foreach遍历。

**特点**：
- 只有一个方法 `GetEnumerator()`
- 该方法返回一个IEnumerator对象
- 是所有可枚举集合的基础接口

### IEnumerator接口

```csharp
public interface IEnumerator
{
    object Current { get; }     // 获取当前元素
    bool MoveNext();            // 移动到下一个元素
    void Reset();               // 重置枚举器到开始位置
}
```

**作用**：执行实际的元素遍历逻辑。

**方法说明**：
- **Current** - 只读属性，返回当前元素
- **MoveNext()** - 移动到下一个元素，返回是否还有更多元素
- **Reset()** - 重置枚举器到集合的开始位置

## 迭代器的工作原理

### foreach循环的内部机制

当您使用foreach循环时，编译器会将其转换为类似如下的代码：

```csharp
// 原始代码
foreach (var item in collection)
{
    Console.WriteLine(item);
}

// 编译器转换后的代码
using (var enumerator = collection.GetEnumerator())
{
    while (enumerator.MoveNext())
    {
        var item = enumerator.Current;
        Console.WriteLine(item);
    }
}
```

### 迭代器状态机

当您实现一个迭代器方法时，C#编译器会创建一个状态机来管理迭代过程：

1. **初始状态** - 第一次调用MoveNext()时开始
2. **执行状态** - 逐步执行迭代器代码
3. **结束状态** - 没有更多元素时结束

## yield关键字详解

### yield return

用于返回序列中的下一个元素：

```csharp
public IEnumerator GetEnumerator()
{
    yield return "第一个元素";
    yield return "第二个元素";
    yield return "第三个元素";
}
```

**特点**：
- 不会真正返回值，而是暂停当前方法
- 保留方法的状态和局部变量
- 下次调用时从暂停处继续执行

### yield break

用于终止迭代：

```csharp
public IEnumerator GetEnumerator()
{
    yield return "第一个元素";
    if (shouldStop)
    {
        yield break; // 立即终止迭代
    }
    yield return "第二个元素";
}
```

### yield的优势

1. **简化代码** - 无需手动实现IEnumerator接口
2. **状态管理** - 编译器自动管理迭代状态
3. **延迟执行** - 元素只在需要时才生成
4. **内存效率** - 不需要一次性加载所有元素

## 自定义集合的迭代实现

### 手动实现方式

```csharp
public class CustomCollection : IEnumerable
{
    private object[] _items;

    public CustomCollection(object[] items)
    {
        _items = items;
    }

    public IEnumerator GetEnumerator()
    {
        return new CustomEnumerator(_items);
    }

    // 内部枚举器类
    private class CustomEnumerator : IEnumerator
    {
        private object[] _items;
        private int _currentIndex = -1;

        public CustomEnumerator(object[] items)
        {
            _items = items;
        }

        public object Current
        {
            get
            {
                if (_currentIndex < 0 || _currentIndex >= _items.Length)
                    throw new InvalidOperationException("枚举器位置无效");
                return _items[_currentIndex];
            }
        }

        public bool MoveNext()
        {
            _currentIndex++;
            return _currentIndex < _items.Length;
        }

        public void Reset()
        {
            _currentIndex = -1;
        }
    }
}
```

### 使用yield的简化方式

```csharp
public class SimpleCustomCollection : IEnumerable
{
    private object[] _items;

    public SimpleCustomCollection(object[] items)
    {
        _items = items;
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var item in _items)
        {
            yield return item;
        }
    }
}
```

## 泛型迭代器

### 为什么要使用泛型？

- **类型安全** - 编译时检查类型
- **性能优化** - 避免装箱拆箱操作
- **更好的代码可读性** - 明确的类型信息

### 泛型接口

```csharp
public interface IEnumerable<out T> : IEnumerable
{
    new IEnumerator<T> GetEnumerator();
}

public interface IEnumerator<out T> : IEnumerator
{
    new T Current { get; }
}
```

### 泛型迭代器实现

```csharp
public class GenericCollection<T> : IEnumerable<T>
{
    private T[] _items;

    public GenericCollection(T[] items)
    {
        _items = items;
    }

    public IEnumerator<T> GetEnumerator()
    {
        foreach (var item in _items)
        {
            yield return item;
        }
    }

    // 显式实现非泛型接口
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
```

## 迭代器的应用场景

### 1. 懒加载集合

```csharp
public class LazyCollection<T> : IEnumerable<T>
{
    private Func<T> _factory;
    private int _count;

    public LazyCollection(Func<T> factory, int count)
    {
        _factory = factory;
        _count = count;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            yield return _factory(); // 每次访问时才创建对象
        }
    }
}
```

### 2. 无限序列

```csharp
public static class InfiniteSequences
{
    public static IEnumerable<int> Fibonacci()
    {
        int a = 0, b = 1;
        while (true)
        {
            yield return a;
            int temp = a + b;
            a = b;
            b = temp;
        }
    }

    public static IEnumerable<T> Repeat<T>(T value)
    {
        while (true)
        {
            yield return value;
        }
    }
}
```

### 3. 过滤和转换

```csharp
public static class IteratorExtensions
{
    public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (var item in source)
        {
            if (predicate(item))
            {
                yield return item;
            }
        }
    }

    public static IEnumerable<TResult> Select<TSource, TResult>(
        this IEnumerable<TSource> source, 
        Func<TSource, TResult> selector)
    {
        foreach (var item in source)
        {
            yield return selector(item);
        }
    }
}
```

## 最佳实践

### 1. 总是实现泛型接口

```csharp
public class MyCollection<T> : IEnumerable<T>
{
    // 实现泛型接口，同时显式实现非泛型接口
    public IEnumerator<T> GetEnumerator() { /* ... */ }
    IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
}
```

### 2. 使用yield简化实现

```csharp
// 推荐：使用yield
public IEnumerator<T> GetEnumerator()
{
    // 简单的迭代逻辑
    foreach (var item in _items)
    {
        yield return item;
    }
}

// 不推荐：手动实现（除非需要特殊逻辑）
```

### 3. 处理异常情况

```csharp
public IEnumerator<T> GetEnumerator()
{
    try
    {
        foreach (var item in _items)
        {
            yield return item;
        }
    }
    finally
    {
        // 清理资源（如果需要）
    }
}
```

### 4. 避免在迭代器中修改集合

```csharp
public class BadExample : IEnumerable<int>
{
    private List<int> _items = new List<int>();

    public IEnumerator<int> GetEnumerator()
    {
        foreach (var item in _items)
        {
            // 危险：在迭代过程中修改集合
            if (item == 0) _items.Add(999);
            yield return item;
        }
    }
}
```

## 常见错误和解决方案

### 1. 忘记实现非泛型接口

**错误**：
```csharp
public class MyCollection<T> : IEnumerable<T> { /* 只实现了泛型接口 */ }
```

**解决**：
```csharp
public class MyCollection<T> : IEnumerable<T>
{
    public IEnumerator<T> GetEnumerator() { /* ... */ }
    
    // 显式实现非泛型接口
    IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
}
```

### 2. 在yield方法中使用return

**错误**：
```csharp
public IEnumerator GetEnumerator()
{
    yield return "item1";
    return; // 错误：yield方法中不能使用return
}
```

**解决**：
```csharp
public IEnumerator GetEnumerator()
{
    yield return "item1";
    // 方法自然结束或使用yield break
}
```

### 3. 状态管理问题

**问题**：多次遍历同一个迭代器
```csharp
var collection = new MyCollection();
var enumerator = collection.GetEnumerator();

// 第一次遍历
while (enumerator.MoveNext()) { /* ... */ }

// 第二次遍历（错误做法）
while (enumerator.MoveNext()) { /* ... */ } // 不会工作
```

**解决**：为每次遍历创建新的枚举器
```csharp
var collection = new MyCollection();

// 第一次遍历
foreach (var item in collection) { /* ... */ }

// 第二次遍历
foreach (var item in collection) { /* ... */ }
```

## 性能考虑

### 1. 延迟执行的好处

- **内存效率** - 不需要预先创建所有元素
- **计算延迟** - 只在需要时才进行计算
- **支持无限序列** - 可以创建理论上无限的序列

### 2. 状态机开销

- 每次调用都会产生 небольшой状态管理开销
- 但通常这个开销是可以接受的
- 带来的代码简洁性和可维护性收益通常更大

### 3. 避免不必要的迭代

```csharp
// 不好的做法
var list = collection.ToList(); // 强制立即执行

// 好的做法
foreach (var item in collection) // 延迟执行
{
    // 直接使用
}
```

## 总结

迭代器是C#中一个强大而灵活的概念，通过合理使用IEnumerable、IEnumerator接口和yield关键字，可以创建出既优雅又高效的集合类型。掌握这些概念将大大提高您编写C#代码的能力，特别是在处理集合和数据流时。

关键要点：
- 使用IEnumerable接口使集合可枚举
- yield关键字大大简化了迭代器的实现
- 迭代器支持延迟执行，提高性能和内存效率
- 总是实现泛型版本的接口以获得更好的类型安全
- 注意在迭代过程中不要修改集合
