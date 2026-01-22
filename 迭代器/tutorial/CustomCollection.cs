using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace IteratorTutorial
{
    /// <summary>
    /// 书籍类 - 表示一本书的基本信息
    /// </summary>
    public class Book
    {
        /// <summary>
        /// 书籍标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 作者姓名
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// 出版年份
        /// </summary>
        public int PublicationYear { get; set; }

        /// <summary>
        /// 书籍ISBN号码
        /// </summary>
        public string ISBN { get; set; }

        /// <summary>
        /// 书籍页数
        /// </summary>
        public int PageCount { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="title">书名</param>
        /// <param name="author">作者</param>
        /// <param name="publicationYear">出版年份</param>
        /// <param name="isbn">ISBN</param>
        /// <param name="pageCount">页数</param>
        public Book(string title, string author, int publicationYear, string isbn, int pageCount)
        {
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Author = author ?? throw new ArgumentNullException(nameof(author));
            PublicationYear = publicationYear;
            ISBN = isbn ?? throw new ArgumentNullException(nameof(isbn));
            PageCount = pageCount;
        }

        /// <summary>
        /// 获取书籍的字符串表示
        /// </summary>
        /// <returns>书籍信息字符串</returns>
        public override string ToString()
        {
            return $"《{Title}》- {Author} ({PublicationYear}) [ISBN: {ISBN}] - {PageCount}页";
        }

        /// <summary>
        /// 判断两本书是否相同
        /// </summary>
        /// <param name="obj">要比较的对象</param>
        /// <returns>如果相同则返回true，否则返回false</returns>
        public override bool Equals(object? obj)
        {
            return obj is Book other && 
                   Title == other.Title && 
                   Author == other.Author &&
                   ISBN == other.ISBN;
        }

        /// <summary>
        /// 获取书籍的哈希码
        /// </summary>
        /// <returns>哈希码值</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Title, Author, ISBN);
        }
    }

    /// <summary>
    /// 温度记录类
    /// </summary>
    public class TemperatureRecord
    {
        /// <summary>
        /// 温度值（摄氏度）
        /// </summary>
        public double Temperature { get; set; }

        /// <summary>
        /// 记录时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 传感器位置
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 传感器ID
        /// </summary>
        public string SensorId { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="temperature">温度值</param>
        /// <param name="timestamp">时间戳</param>
        /// <param name="location">位置</param>
        /// <param name="sensorId">传感器ID</param>
        public TemperatureRecord(double temperature, DateTime timestamp, string location, string sensorId)
        {
            Temperature = temperature;
            Timestamp = timestamp;
            Location = location ?? "未知位置";
            SensorId = sensorId ?? "未知传感器";
        }

        /// <summary>
        /// 获取记录的字符串表示
        /// </summary>
        /// <returns>温度记录信息</returns>
        public override string ToString()
        {
            return $"{Timestamp:yyyy-MM-dd HH:mm:ss} - {Temperature:F1}°C - {Location} (传感器: {SensorId})";
        }
    }

    /// <summary>
    /// 自定义集合类示例 - 演示如何让任意自定义类支持foreach循环
    /// 这个类模拟了一个简单的图书管理器
    /// </summary>
    public class BookCollection : IEnumerable<Book>, IEnumerable
    {
        // 内部存储书籍的列表
        private readonly List<Book> _books = new List<Book>();

        /// <summary>
        /// 添加书籍到集合中
        /// </summary>
        /// <param name="book">要添加的书籍</param>
        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            
            _books.Add(book);
        }

        /// <summary>
        /// 根据书名查找书籍
        /// </summary>
        /// <param name="title">书名</param>
        /// <returns>找到的书籍，如果没找到则返回null</returns>
        public Book? FindBook(string title)
        {
            return _books.FirstOrDefault(book => book.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 获取指定作者的所有书籍
        /// </summary>
        /// <param name="author">作者名</param>
        /// <returns>该作者的所有书籍</returns>
        public IEnumerable<Book> GetBooksByAuthor(string author)
        {
            return _books.Where(book => book.Author.Equals(author, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 实现IEnumerable接口的GetEnumerator方法
        /// 这是让这个类支持foreach循环的关键
        /// </summary>
        /// <returns>枚举器对象</returns>
        public IEnumerator GetEnumerator()
        {
            foreach (var book in _books)
            {
                yield return book;
            }
        }

        /// <summary>
        /// 实现IEnumerable<Book>泛型接口的GetEnumerator方法
        /// 提供类型安全的枚举器
        /// </summary>
        /// <returns>泛型枚举器对象</returns>
        IEnumerator<Book> IEnumerable<Book>.GetEnumerator()
        {
            foreach (var book in _books)
            {
                yield return book;
            }
        }
    }

    /// <summary>
    /// 更高级的自定义集合示例 - 展示复杂迭代逻辑
    /// 这个类模拟了一个温度监控系统，支持多种迭代方式
    /// </summary>
    public class TemperatureMonitor : IEnumerable<TemperatureRecord>, IEnumerable
    {
        // 存储温度记录的列表
        private readonly List<TemperatureRecord> _temperatureRecords = new List<TemperatureRecord>();

        /// <summary>
        /// 添加温度记录
        /// </summary>
        /// <param name="record">温度记录</param>
        public void AddRecord(TemperatureRecord record)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));
            
            _temperatureRecords.Add(record);
            // 按时间排序
            _temperatureRecords.Sort((a, b) => a.Timestamp.CompareTo(b.Timestamp));
        }

        /// <summary>
        /// 获取指定时间范围内的温度记录
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>指定时间范围内的温度记录</returns>
        public IEnumerable<TemperatureRecord> GetRecordsInRange(DateTime startTime, DateTime endTime)
        {
            return _temperatureRecords.Where(record => 
                record.Timestamp >= startTime && record.Timestamp <= endTime);
        }

        /// <summary>
        /// 获取异常温度记录（过高或过低）
        /// </summary>
        /// <param name="minTemp">最小正常温度</param>
        /// <param name="maxTemp">最大正常温度</param>
        /// <returns>异常温度记录</returns>
        public IEnumerable<TemperatureRecord> GetAbnormalTemperatures(double minTemp = -10, double maxTemp = 50)
        {
            return _temperatureRecords.Where(record => 
                record.Temperature < minTemp || record.Temperature > maxTemp);
        }

        /// <summary>
        /// 获取平均温度
        /// </summary>
        /// <returns>平均温度值</returns>
        public double GetAverageTemperature()
        {
            if (_temperatureRecords.Count == 0)
                return 0;
            
            return _temperatureRecords.Average(record => record.Temperature);
        }

        /// <summary>
        /// 实现IEnumerable接口
        /// </summary>
        /// <returns>枚举器对象</returns>
        public IEnumerator GetEnumerator()
        {
            return GetTemperatureRecords();
        }

        /// <summary>
        /// 实现泛型IEnumerable接口
        /// </summary>
        /// <returns>泛型枚举器对象</returns>
        IEnumerator<TemperatureRecord> IEnumerable<TemperatureRecord>.GetEnumerator()
        {
            return GetTemperatureRecords();
        }

        /// <summary>
        /// 温度记录迭代器 - 使用yield关键字实现复杂逻辑
        /// 每次只返回一个记录，支持延迟执行
        /// </summary>
        /// <returns>温度记录迭代器</returns>
        private IEnumerator<TemperatureRecord> GetTemperatureRecords()
        {
            // 遍历所有温度记录
            foreach (var record in _temperatureRecords)
            {
                // 可以在这里添加复杂的过滤或转换逻辑
                // 例如：检查数据有效性、应用校正等
                
                // 验证记录有效性
                if (IsValidRecord(record))
                {
                    yield return record;
                }
            }
        }

        /// <summary>
        /// 验证温度记录是否有效
        /// </summary>
        /// <param name="record">要验证的记录</param>
        /// <returns>如果记录有效则返回true，否则返回false</returns>
        private bool IsValidRecord(TemperatureRecord record)
        {
            // 检查温度值是否在合理范围内（绝对零度到1000度）
            return record.Temperature > -273.15 && record.Temperature < 1000;
        }
    }

    /// <summary>
    /// 自定义集合类的演示类
    /// </summary>
    public class CustomCollectionDemo
    {
        /// <summary>
        /// 演示BookCollection类的使用
        /// </summary>
        public static void DemonstrateBookCollection()
        {
            Console.WriteLine("=== 自定义书籍集合演示 ===");
            
            // 创建书籍集合
            var bookCollection = new BookCollection();

            // 添加一些书籍
            bookCollection.AddBook(new Book(
                "C#编程权威指南", "张伟", 2023, "978-7-111-12345-6", 800));

            bookCollection.AddBook(new Book(
                "深入理解.NET框架", "李明", 2022, "978-7-111-12345-7", 650));

            bookCollection.AddBook(new Book(
                "设计模式在C#中的应用", "王芳", 2023, "978-7-111-12345-8", 720));

            bookCollection.AddBook(new Book(
                "C#编程权威指南（第二版）", "张伟", 2024, "978-7-111-12345-9", 900));

            Console.WriteLine("所有书籍:");
            foreach (var book in bookCollection)
            {
                Console.WriteLine($"  {book}");
            }

            Console.WriteLine("\n查找张伟的书籍:");
            foreach (var book in bookCollection.GetBooksByAuthor("张伟"))
            {
                Console.WriteLine($"  {book}");
            }

            Console.WriteLine("\n查找包含'权威指南'的书籍:");
            var foundBook = bookCollection.FindBook("权威指南");
            if (foundBook != null)
            {
                Console.WriteLine($"  找到: {foundBook}");
            }

            Console.WriteLine("\n使用LINQ查询（演示延迟执行）:");
            var modernBooks = bookCollection.Where(book => book.PublicationYear >= 2023);
            Console.WriteLine("  查询创建完成（延迟执行）");
            
            Console.WriteLine("  开始遍历:");
            foreach (var book in modernBooks)
            {
                Console.WriteLine($"    {book}");
            }
        }

        /// <summary>
        /// 演示TemperatureMonitor类的使用
        /// </summary>
        public static void DemonstrateTemperatureMonitor()
        {
            Console.WriteLine("\n=== 温度监控器演示 ===");
            
            // 创建温度监控器
            var monitor = new TemperatureMonitor();

            // 添加一些温度记录
            var now = DateTime.Now;
            monitor.AddRecord(new TemperatureRecord(23.5, now.AddMinutes(-30), "实验室A", "TEMP001"));
            monitor.AddRecord(new TemperatureRecord(25.1, now.AddMinutes(-20), "实验室A", "TEMP001"));
            monitor.AddRecord(new TemperatureRecord(18.9, now.AddMinutes(-10), "实验室B", "TEMP002"));
            monitor.AddRecord(new TemperatureRecord(45.2, now.AddMinutes(-5), "仓库", "TEMP003")); // 异常高温
            monitor.AddRecord(new TemperatureRecord(22.8, now, "实验室A", "TEMP001"));

            Console.WriteLine("所有温度记录:");
            foreach (var record in monitor)
            {
                Console.WriteLine($"  {record}");
            }

            Console.WriteLine($"\n平均温度: {monitor.GetAverageTemperature():F1}°C");

            Console.WriteLine("\n异常温度记录（>35°C 或 <0°C）:");
            foreach (var record in monitor.GetAbnormalTemperatures())
            {
                Console.WriteLine($"  {record}");
            }

            Console.WriteLine("\n最近15分钟的记录:");
            var recentRecords = monitor.GetRecordsInRange(now.AddMinutes(-15), now);
            foreach (var record in recentRecords)
            {
                Console.WriteLine($"  {record}");
            }

            Console.WriteLine("\n演示迭代器的延迟执行:");
            var iterator = monitor.GetEnumerator();
            Console.WriteLine("  枚举器已创建（延迟执行开始）");
            
            int count = 0;
            while (iterator.MoveNext())
            {
                Console.WriteLine($"    处理记录 {++count}: {iterator.Current}");
                if (count >= 3) // 只处理前3个记录
                    break;
            }
            Console.WriteLine("  提前退出迭代（延迟执行的体现）");
        }
    }
}
