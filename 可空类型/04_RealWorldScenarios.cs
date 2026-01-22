using System;
using System.Collections.Generic;
using System.IO;

namespace NullableTypesTutorial
{
    /// <summary>
    /// 可空类型实际应用场景示例
    /// 本文件演示了可空类型在实际项目中的应用场景和最佳实践
    /// </summary>
    class RealWorldScenariosExamples
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 可空类型实际应用场景示例 ===\n");

            // 1. 数据库字段映射
            Console.WriteLine("1. 数据库字段映射:");
            DatabaseFieldMapping();
            
            // 2. API响应处理
            Console.WriteLine("\n2. API响应处理:");
            APIResponseHandling();
            
            // 3. 配置管理
            Console.WriteLine("\n3. 配置管理:");
            ConfigurationManagement();
            
            // 4. 表单验证
            Console.WriteLine("\n4. 表单验证:");
            FormValidation();
            
            // 5. 文件操作
            Console.WriteLine("\n5. 文件操作:");
            FileOperations();
            
            // 6. 计算和统计
            Console.WriteLine("\n6. 计算和统计:");
            CalculationsAndStatistics();
            
            // 7. 可选参数处理
            Console.WriteLine("\n7. 可选参数处理:");
            OptionalParameters();
            
            // 8. 缓存策略
            Console.WriteLine("\n8. 缓存策略:");
            CachingStrategy();

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 演示数据库字段映射中的可空类型使用
        /// </summary>
        static void DatabaseFieldMapping()
        {
            // 模拟从数据库读取的用户信息
            var user = new DatabaseUser
            {
                Id = 1,
                Name = "张三",
                Email = "zhangsan@example.com",
                Age = null,  // 用户可能没有填写年龄
                PhoneNumber = null,  // 可能没有手机号
                CreatedAt = DateTime.Now
            };

            // 安全地访问可空字段
            string displayName = user.Name ?? "未知用户";
            int displayAge = user.Age ?? 0;
            string displayPhone = user.PhoneNumber ?? "未提供手机号";
            
            Console.WriteLine($"用户信息: {displayName}, 年龄: {displayAge}, 手机: {displayPhone}");
            
            // 数据库查询示例
            var nullableUser = GetNullableUserFromDatabase(1);
            if (nullableUser.HasValue)
            {
                var foundUser = nullableUser.Value;
                Console.WriteLine($"找到用户: {foundUser.Name}");
            }
            else
            {
                Console.WriteLine("用户不存在");
            }
        }

        /// <summary>
        /// 演示API响应处理中的可空类型使用
        /// </summary>
        static void APIResponseHandling()
        {
            // 模拟API响应
            var apiResponse = new APIResponse
            {
                StatusCode = 200,
                Message = "Success",
                Data = new UserData
                {
                    UserId = 1001,
                    Username = "user123",
                    ProfilePictureUrl = null,  // 用户可能没有上传头像
                    LastLoginDate = DateTime.Now.AddDays(-1)
                }
            };

            // 安全处理API响应
            if (apiResponse.StatusCode == 200 && apiResponse.Data != null)
            {
                var user = apiResponse.Data;
                string avatarUrl = user.ProfilePictureUrl ?? "/images/default-avatar.png";
                Console.WriteLine($"用户头像: {avatarUrl}");
                
                // 处理可能为null的登录时间
                if (user.LastLoginDate.HasValue)
                {
                    TimeSpan timeSinceLogin = DateTime.Now - user.LastLoginDate.Value;
                    Console.WriteLine($"最后登录: {timeSinceLogin.Days}天前");
                }
                else
                {
                    Console.WriteLine("从未登录");
                }
            }

            // 错误处理示例
            var errorResponse = new APIResponse
            {
                StatusCode = 404,
                Message = "User not found",
                Data = null
            };

            Console.WriteLine($"API状态: {errorResponse.StatusCode}");
            Console.WriteLine($"响应消息: {errorResponse.Message}");
            Console.WriteLine($"数据: {errorResponse.Data?.ToString() ?? "无数据"}");
        }

        /// <summary>
        /// 演示配置管理中的可空类型使用
        /// </summary>
        static void ConfigurationManagement()
        {
            var config = new AppConfiguration
            {
                DatabaseConnectionString = "Server=localhost;Database=mydb;",
                MaxRetries = null,  // 使用默认值
                TimeoutSeconds = 30,
                EnableLogging = true,
                LogFilePath = null  // 使用默认路径
            };

            // 应用配置，提供合理的默认值
            string dbConnection = config.DatabaseConnectionString 
                ?? "Server=localhost;Database=default;Integrated Security=true;";
            
            int maxRetries = config.MaxRetries ?? 3;
            int timeout = config.TimeoutSeconds ?? 60;
            bool enableLogging = config.EnableLogging ?? false;
            string logPath = config.LogFilePath ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), 
                "app.log");

            Console.WriteLine($"数据库连接: {dbConnection}");
            Console.WriteLine($"最大重试次数: {maxRetries}");
            Console.WriteLine($"超时时间: {timeout}秒");
            Console.WriteLine($"启用日志: {enableLogging}");
            Console.WriteLine($"日志文件路径: {logPath}");
        }

        /// <summary>
        /// 演示表单验证中的可空类型使用
        /// </summary>
        static void FormValidation()
        {
            var formData = new RegistrationForm
            {
                Username = "john_doe",
                Email = "john@example.com",
                Age = 25,  // 年龄可选
                PhoneNumber = null,  // 电话可选
                Website = "invalid-url"  // 无效的URL
            };

            // 验证表单数据
            var validationResult = ValidateRegistrationForm(formData);
            
            foreach (var error in validationResult.Errors)
            {
                Console.WriteLine($"错误: {error}");
            }

            if (validationResult.IsValid)
            {
                Console.WriteLine("表单验证通过");
            }
        }

        /// <summary>
        /// 演示文件操作中的可空类型使用
        /// </summary>
        static void FileOperations()
        {
            string[] filePaths = {
                @"C:\temp\file1.txt",
                @"C:\temp\nonexistent.txt",
                null  // 模拟null路径
            };

            foreach (var filePath in filePaths)
            {
                // 安全处理文件路径
                string safePath = filePath ?? "默认文件路径.txt";
                
                // 检查文件是否存在
                if (File.Exists(safePath))
                {
                    var fileInfo = new FileInfo(safePath);
                    long? fileSize = fileInfo.Length;  // 文件大小可能为null（虽然实际不会）
                    
                    Console.WriteLine($"文件: {safePath}, 大小: {fileSize ?? 0} 字节");
                }
                else
                {
                    Console.WriteLine($"文件不存在: {safePath}");
                }
            }
        }

        /// <summary>
        /// 演示计算和统计中的可空类型使用
        /// </summary>
        static void CalculationsAndStatistics()
        {
            // 销售数据，可能包含null值
            var salesData = new List<SaleRecord>
            {
                new SaleRecord { ProductId = 1, Quantity = 10, UnitPrice = 29.99 },
                new SaleRecord { ProductId = 2, Quantity = null, UnitPrice = 15.50 },  // 数量未知
                new SaleRecord { ProductId = 3, Quantity = 5, UnitPrice = null },     // 单价未知
                new SaleRecord { ProductId = 4, Quantity = 0, UnitPrice = 99.99 }
            };

            // 安全计算总销售额
            double? totalSales = 0;
            foreach (var sale in salesData)
            {
                double? lineTotal = sale.Quantity * sale.UnitPrice;
                totalSales += lineTotal;
            }

            Console.WriteLine($"总销售额: {totalSales ?? 0:C}");
            
            // 计算平均值
            var validQuantities = new List<int?>();
            foreach (var sale in salesData)
            {
                if (sale.Quantity.HasValue)
                {
                    validQuantities.Add(sale.Quantity.Value);
                }
            }

            double averageQuantity = validQuantities.Count > 0 
                ? validQuantities.Average(q => (double)q.Value) 
                : 0;
            
            Console.WriteLine($"平均销量: {averageQuantity:F2}");
        }

        /// <summary>
        /// 演示可选参数处理
        /// </summary>
        static void OptionalParameters()
        {
            // 用户搜索参数
            var searchParams = new UserSearchParams
            {
                Name = "张",
                MinAge = 18,
                MaxAge = null,  // 没有上限
                Department = null,  // 不限制部门
                IsActive = true
            };

            // 构建搜索查询
            string query = BuildSearchQuery(searchParams);
            Console.WriteLine($"生成的查询: {query}");
        }

        /// <summary>
        /// 演示缓存策略中的可空类型使用
        /// </summary>
        static void CachingStrategy()
        {
            var cacheManager = new CacheManager();
            
            // 模拟缓存操作
            string cacheKey1 = "user_123";
            string cacheKey2 = "user_456";
            
            // 尝试从缓存获取用户数据
            var cachedUser1 = cacheManager.Get<UserProfile>(cacheKey1);
            var cachedUser2 = cacheManager.Get<UserProfile>(cacheKey2);
            
            // 如果缓存中没有，则从数据库加载
            var user1 = cachedUser1 ?? LoadUserFromDatabase(cacheKey1);
            var user2 = cachedUser2 ?? LoadUserFromDatabase(cacheKey2);
            
            Console.WriteLine($"用户1: {user1?.Name ?? "未知"}");
            Console.WriteLine($"用户2: {user2?.Name ?? "未知"}");
        }

        #region 数据模型和辅助方法

        /// <summary>
        /// 模拟数据库用户
        /// </summary>
        public class DatabaseUser
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public int? Age { get; set; }
            public string PhoneNumber { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        /// <summary>
        /// 模拟API响应
        /// </summary>
        public class APIResponse
        {
            public int StatusCode { get; set; }
            public string Message { get; set; }
            public UserData Data { get; set; }
        }

        /// <summary>
        /// 用户数据
        /// </summary>
        public class UserData
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string ProfilePictureUrl { get; set; }
            public DateTime? LastLoginDate { get; set; }
        }

        /// <summary>
        /// 应用配置
        /// </summary>
        public class AppConfiguration
        {
            public string DatabaseConnectionString { get; set; }
            public int? MaxRetries { get; set; }
            public int? TimeoutSeconds { get; set; }
            public bool? EnableLogging { get; set; }
            public string LogFilePath { get; set; }
        }

        /// <summary>
        /// 注册表单
        /// </summary>
        public class RegistrationForm
        {
            public string Username { get; set; }
            public string Email { get; set; }
            public int? Age { get; set; }
            public string PhoneNumber { get; set; }
            public string Website { get; set; }
        }

        /// <summary>
        /// 验证结果
        /// </summary>
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public List<string> Errors { get; set; } = new List<string>();
        }

        /// <summary>
        /// 销售记录
        /// </summary>
        public class SaleRecord
        {
            public int ProductId { get; set; }
            public int? Quantity { get; set; }
            public double? UnitPrice { get; set; }
        }

        /// <summary>
        /// 用户搜索参数
        /// </summary>
        public class UserSearchParams
        {
            public string Name { get; set; }
            public int? MinAge { get; set; }
            public int? MaxAge { get; set; }
            public string Department { get; set; }
            public bool? IsActive { get; set; }
        }

        /// <summary>
        /// 用户资料
        /// </summary>
        public class UserProfile
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public DateTime? LastLogin { get; set; }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 模拟从数据库获取可空用户
        /// </summary>
        static DatabaseUser? GetNullableUserFromDatabase(int userId)
        {
            // 模拟用户不存在的情况
            if (userId > 100)
                return null;
                
            return new DatabaseUser
            {
                Id = userId,
                Name = $"用户{userId}",
                Email = $"user{userId}@example.com"
            };
        }

        /// <summary>
        /// 验证注册表单
        /// </summary>
        static ValidationResult ValidateRegistrationForm(RegistrationForm form)
        {
            var result = new ValidationResult();
            
            // 验证用户名
            if (string.IsNullOrWhiteSpace(form.Username))
            {
                result.Errors.Add("用户名不能为空");
            }
            
            // 验证邮箱
            if (string.IsNullOrWhiteSpace(form.Email) || !form.Email.Contains("@"))
            {
                result.Errors.Add("邮箱格式不正确");
            }
            
            // 验证年龄（可选字段）
            if (form.Age.HasValue && (form.Age.Value < 13 || form.Age.Value > 120))
            {
                result.Errors.Add("年龄必须在13-120之间");
            }
            
            // 验证网站URL（可选字段）
            if (!string.IsNullOrWhiteSpace(form.Website) && !Uri.TryCreate(form.Website, UriKind.Absolute, out _))
            {
                result.Errors.Add("网站URL格式不正确");
            }
            
            result.IsValid = result.Errors.Count == 0;
            return result;
        }

        /// <summary>
        /// 构建搜索查询
        /// </summary>
        static string BuildSearchQuery(UserSearchParams searchParams)
        {
            var conditions = new List<string>();
            
            if (!string.IsNullOrWhiteSpace(searchParams.Name))
            {
                conditions.Add($"姓名包含 '{searchParams.Name}'");
            }
            
            if (searchParams.MinAge.HasValue)
            {
                conditions.Add($"年龄 >= {searchParams.MinAge.Value}");
            }
            
            if (searchParams.MaxAge.HasValue)
            {
                conditions.Add($"年龄 <= {searchParams.MaxAge.Value}");
            }
            
            if (!string.IsNullOrWhiteSpace(searchParams.Department))
            {
                conditions.Add($"部门 = '{searchParams.Department}'");
            }
            
            if (searchParams.IsActive.HasValue)
            {
                conditions.Add($"状态 = {(searchParams.IsActive.Value ? "激活" : "未激活")}");
            }
            
            return conditions.Count > 0 
                ? "SELECT * FROM Users WHERE " + string.Join(" AND ", conditions)
                : "SELECT * FROM Users";  // 如果没有条件，返回所有用户
        }

        /// <summary>
        /// 缓存管理器
        /// </summary>
        public class CacheManager
        {
            private readonly Dictionary<string, object> _cache = new Dictionary<string, object>();
            
            public T? Get<T>(string key) where T : class
            {
                if (_cache.TryGetValue(key, out var value))
                {
                    return value as T;
                }
                return null;
            }
            
            public void Set<T>(string key, T value) where T : class
            {
                _cache[key] = value;
            }
        }

        /// <summary>
        /// 模拟从数据库加载用户
        /// </summary>
        static UserProfile LoadUserFromDatabase(string userId)
        {
            // 模拟数据库查询
            Console.WriteLine($"从数据库加载用户: {userId}");
            
            return new UserProfile
            {
                Name = $"用户{userId}",
                Email = $"{userId}@example.com",
                LastLogin = DateTime.Now.AddHours(-2)
            };
        }

        #endregion
    }
}
