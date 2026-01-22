# C# Lambda表达式 API参考

## 委托类型参考

### Func<T> 委托
Func委托用于表示有返回值的函数。

#### 语法
```csharp
public delegate TResult Func<out TResult>();
public delegate TResult Func<in T, out TResult>(T arg);
public delegate TResult Func<in T1, in T2, out TResult>(T1 arg1, T2 arg2);
// ... 最多16个参数
```

#### 示例
```csharp
// 无参数，有返回值
Func<string> getGreeting = () => "Hello";

// 单参数
Func<int, int> square = x => x * x;

// 多参数
Func<int, int, int> add = (a, b) => a + b;

// 多参数，多返回值
Func<string, int, bool> isValidLength = (text, maxLength) => text.Length <= maxLength;
```

### Action<T> 委托
Action委托用于表示没有返回值的操作。

#### 语法
```csharp
public delegate void Action();
public delegate void Action<in T>(T arg);
public delegate void Action<in T1, in T2>(T1 arg1, T2 arg2);
// ... 最多16个参数
```

#### 示例
```csharp
// 无参数，无返回值
Action printHello = () => Console.WriteLine("Hello");

// 单参数
Action<string> print = message => Console.WriteLine(message);

// 多参数
Action<int, int> printSum = (a, b) => Console.WriteLine(a + b);
```

## LINQ方法参考

### 过滤操作

#### Where
```csharp
IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
var evenNumbers = numbers.Where(n => n % 2 == 0);
```

#### OfType
```csharp
IEnumerable<TResult> OfType<TResult>(this IEnumerable source);
```

**示例**
```csharp
var mixed = new object[] { 1, "hello", 3.14, true };
var strings = mixed.OfType<string>();
```

### 投影操作

#### Select
```csharp
IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
var squares = numbers.Select(n => n * n);

// 匿名类型投影
var people = new[] { new { Name = "Alice", Age = 30 } };
var names = people.Select(p => new { FullName = p.Name, Years = p.Age });
```

#### SelectMany
```csharp
IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector);
```

**示例**
```csharp
var sentences = new[] { "Hello World", "C# Lambda" };
var words = sentences.SelectMany(s => s.Split(' '));
```

### 排序操作

#### OrderBy
```csharp
IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector);
```

**示例**
```csharp
var people = new[] { 
    new { Name = "Alice", Age = 30 },
    new { Name = "Bob", Age = 25 }
};
var ordered = people.OrderBy(p => p.Age);
```

#### OrderByDescending
```csharp
IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector);
```

#### ThenBy
```csharp
IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector);
```

**示例**
```csharp
var ordered = people
    .OrderBy(p => p.Age)
    .ThenBy(p => p.Name);
```

### 聚合操作

#### Count
```csharp
int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
int evenCount = numbers.Count(n => n % 2 == 0);
```

#### Sum
```csharp
int Sum(this IEnumerable<int> source);
decimal Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
int sum = numbers.Sum();
decimal totalPrice = orders.Sum(o => o.Price);
```

#### Average
```csharp
double Average(this IEnumerable<int> source);
double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
double avg = numbers.Average();
double avgScore = students.Average(s => s.Score);
```

#### Max
```csharp
T Max<T>(this IEnumerable<T> source);
TResult Max<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
int max = numbers.Max();
var topStudent = students.Max(s => s.Score);
```

#### Min
```csharp
T Min<T>(this IEnumerable<T> source);
TResult Min<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector);
```

### 分组操作

#### GroupBy
```csharp
IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector);
```

**示例**
```csharp
var people = new[] { 
    new { Name = "Alice", City = "New York" },
    new { Name = "Bob", City = "London" },
    new { Name = "Charlie", City = "New York" }
};
var grouped = people.GroupBy(p => p.City);
```

### 集合操作

#### Any
```csharp
bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
bool hasEven = numbers.Any(n => n % 2 == 0);
```

#### All
```csharp
bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

**示例**
```csharp
var numbers = new[] { 2, 4, 6, 8 };
bool allEven = numbers.All(n => n % 2 == 0);
```

#### Contains
```csharp
bool Contains<TSource>(this IEnumerable<TSource> source, TSource value);
```

#### First
```csharp
TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
int firstEven = numbers.First(n => n % 2 == 0);
```

#### FirstOrDefault
```csharp
TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

#### Last
```csharp
TSource Last<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

#### LastOrDefault
```csharp
TSource LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

#### Single
```csharp
TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

#### SingleOrDefault
```csharp
TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
```

#### Skip
```csharp
IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count);
```

#### Take
```csharp
IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count);
```

**示例**
```csharp
var numbers = new[] { 1, 2, 3, 4, 5 };
var firstThree = numbers.Take(3);
var lastTwo = numbers.Skip(3);
```

#### Distinct
```csharp
IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source);
```

#### Union
```csharp
IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second);
```

#### Intersect
```csharp
IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second);
```

#### Except
```csharp
IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second);
```

## 集合方法参考

### List<T> 方法

#### Find
```csharp
T Find<T>(this List<T> list, Func<T, bool> match);
```

**示例**
```csharp
var numbers = new List<int> { 1, 2, 3, 4, 5 };
int firstEven = numbers.Find(n => n % 2 == 0);
```

#### FindAll
```csharp
List<T> FindAll<T>(this List<T> list, Func<T, bool> match);
```

**示例**
```csharp
var evenNumbers = numbers.FindAll(n => n % 2 == 0);
```

#### RemoveAll
```csharp
int RemoveAll<T>(this List<T> list, Func<T, bool> match);
```

**示例**
```csharp
numbers.RemoveAll(n => n > 3);
```

#### TrueForAll
```csharp
bool TrueForAll<T>(this List<T> list, Func<T, bool> match);
```

#### Exists
```csharp
bool Exists<T>(this List<T> list, Func<T, bool> match);
```

#### FindIndex
```csharp
int FindIndex<T>(this List<T> list, Func<T, bool> match);
```

#### FindLast
```csharp
T FindLast<T>(this List<T> list, Func<T, bool> match);
```

#### FindLastIndex
```csharp
int FindLastIndex<T>(this List<T> list, Func<T, bool> match);
```

#### ConvertAll
```csharp
List<TResult> ConvertAll<TInput, TResult>(this List<TInput> list, Converter<TInput, TResult> converter);
```

### Dictionary<TKey, TValue> 方法

#### Where (扩展方法)
```csharp
IEnumerable<KeyValuePair<TKey, TValue>> Where<TKey, TValue>(this Dictionary<TKey, TValue> source, Func<KeyValuePair<TKey, TValue>, bool> predicate);
```

**示例**
```csharp
var dict = new Dictionary<string, int> { { "a", 1 }, { "b", 2 }, { "c", 3 } };
var highValues = dict.Where(kvp => kvp.Value > 1);
```

## 事件处理

### 事件订阅
```csharp
eventHandler += (sender, e) => {
    // 事件处理逻辑
};
```

### 事件取消订阅
```csharp
EventHandler<EventArgs> handler = (sender, e) => {
    // 处理逻辑
};
eventHandler += handler;
// 稍后...
eventHandler -= handler;
```

## 高级特性

### 表达式树 (Expression Trees)
```csharp
Expression<Func<int, int>> squareExpression = x => x * x;
```

### 延迟执行
```csharp
var query = collection.Where(n => ExpensiveCondition(n));
// 查询此时尚未执行
var result = query.ToList(); // 此刻执行查询
```

### 异步Lambda
```csharp
Func<Task<int>> asyncOperation = async () => {
    await Task.Delay(1000);
    return 42;
};
```

## 性能考虑

### 委托缓存
```csharp
// 推荐：缓存委托实例
var isValidPredicate = new Func<string, bool>(s => !string.IsNullOrEmpty(s));
var validItems = collection1.Where(isValidPredicate);
var validItems2 = collection2.Where(isValidPredicate);
```

### 编译时优化
编译器会对简单的lambda表达式进行优化，可能直接编译为IL代码而不是动态创建委托。

### 闭包性能
捕获变量的lambda表达式会创建闭包，在性能敏感代码中要谨慎使用。
