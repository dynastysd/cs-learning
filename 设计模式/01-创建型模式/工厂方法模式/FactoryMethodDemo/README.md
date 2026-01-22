# 工厂方法模式演示项目

## 项目概述

本项目是工厂方法模式的完整C#演示实现，旨在通过实际的代码示例帮助开发者深入理解工厂方法模式的设计思想、实现细节和应用场景。

## 项目特色

### 🎯 理论与实践结合
- 详细的理论文档说明模式的核心概念
- 多个实际的C#代码示例展示不同应用场景
- 从基础概念到高级特性的完整学习路径

### 🔧 真实世界场景
- 支付系统场景演示
- 日志系统场景演示
- 数据访问层场景演示
- 错误处理和性能优化示例

### 📚 完整的学习体验
- 交互式演示程序
- 详细的代码注释
- 多种使用场景对比
- 性能测试和优化建议

## 项目结构

```
FactoryMethodDemo/
├── README.md                           # 项目说明文档
├── FactoryMethodDemo.sln               # Visual Studio 解决方案文件
├── FactoryMethodDemo/                  # 主项目目录
│   ├── FactoryMethodDemo.csproj        # 项目文件
│   ├── Program.cs                      # 主程序入口
│   ├── Interfaces/                     # 接口定义
│   │   ├── IProduct.cs                 # 产品接口
│   │   └── ICreator.cs                 # 创建者接口
│   ├── Models/                         # 具体产品类
│   │   ├── ConcreteProductA.cs         # 具体产品A实现
│   │   └── ConcreteProductB.cs         # 具体产品B实现
│   └── Examples/                       # 具体创建者类
│       ├── ConcreteCreatorA.cs         # 具体创建者A实现
│       └── ConcreteCreatorB.cs         # 具体创建者B实现
```

## 快速开始

### 环境要求
- .NET 6.0 或更高版本
- Visual Studio 2022 或 Visual Studio Code
- C# 开发环境

### 运行项目

1. **克隆或下载项目**
   ```bash
   # 如果使用Git
   git clone <repository-url>
   cd FactoryMethodDemo
   ```

2. **编译项目**
   ```bash
   # 使用命令行
   dotnet build
   
   # 或在Visual Studio中打开解决方案文件
   ```

3. **运行演示程序**
   ```bash
   # 使用命令行
   dotnet run
   
   # 或在Visual Studio中按F5运行
   ```

### 交互式演示

运行程序后，您将看到以下菜单：

```
请选择演示场景:
1. 基础工厂方法模式演示
2. 进阶特性演示  
3. 真实世界场景演示
4. 错误处理演示
5. 性能对比演示
6. 运行所有演示
0. 退出程序
```

## 代码示例

### 基础用法

```csharp
// 创建具体创建者
var creatorA = new ConcreteCreatorA("基础创建者A");
var creatorB = new ConcreteCreatorB("基础创建者B");

// 使用工厂方法创建产品
IProduct productA = creatorA.FactoryMethod();
IProduct productB = creatorB.FactoryMethod();

// 使用抽象接口（解耦效果）
ICreator creator = creatorA; // 可以动态切换
IProduct product = creator.FactoryMethod();
```

### 进阶特性

```csharp
// 批量创建
var creator = new ConcreteCreatorA("批量创建者");
var products = creator.CreateMultipleProducts(5);

// 配置管理
creator.UpdateDefaultConfig("Environment", "Production");
creator.UpdateDefaultConfig("MaxConnections", 200);

// 特殊配置创建
var specialConfig = new Dictionary<string, object>
{
    { "CustomSetting", "Advanced" },
    { "DebugMode", true }
};
var specialProduct = creatorB.CreateWithSpecialConfig(specialConfig);
```

### 真实世界场景

```csharp
// 支付系统场景
var paymentCreators = new Dictionary<string, ICreator>
{
    { "CreditCard", new ConcreteCreatorA("信用卡支付") },
    { "Alipay", new ConcreteCreatorB("支付宝支付") },
    { "WeChat", new ConcreteCreatorB("微信支付") }
};

decimal amount = 299.99m;
foreach (var creator in paymentCreators)
{
    var payment = creator.Value.FactoryMethod();
    // 处理支付逻辑...
}
```

## 核心概念

### 参与者

1. **抽象产品 (IProduct)**
   - 定义产品的公共接口
   - 所有具体产品必须实现此接口

2. **具体产品 (ConcreteProductA/B)**
   - 实现抽象产品接口
   - 提供具体的产品实现

3. **抽象创建者 (ICreator)**
   - 定义创建产品的抽象方法
   - 包含使用产品的业务逻辑

4. **具体创建者 (ConcreteCreatorA/B)**
   - 实现抽象创建者接口
   - 负责创建具体产品实例

### 关键特性

- **解耦**: 客户端只依赖抽象接口，不依赖具体实现
- **扩展性**: 新增产品类型只需添加对应的创建者和产品类
- **灵活性**: 可以动态决定创建哪种类型的产品
- **单一职责**: 产品创建逻辑与业务逻辑分离

## 学习路径

### 初学者
1. 阅读理论文档 `工厂方法模式.md`
2. 运行基础演示 (菜单选项1)
3. 理解接口和抽象类的设计
4. 观察解耦效果

### 进阶学习者
1. 尝试进阶特性演示 (菜单选项2)
2. 学习配置管理和批量创建
3. 分析性能对比结果
4. 理解错误处理机制

### 实战应用
1. 研究真实世界场景演示 (菜单选项3)
2. 在自己的项目中应用工厂方法模式
3. 根据实际需求扩展和定制
4. 与其他设计模式组合使用

## 常见问题

### Q: 工厂方法模式与简单工厂模式有什么区别？
A: 简单工厂模式使用一个工厂类来创建所有产品，而工厂方法模式使用抽象工厂类和具体工厂类层次结构。工厂方法模式更灵活，遵循开闭原则。

### Q: 什么时候应该使用工厂方法模式？
A: 当需要创建对象但不想直接实例化具体类，当产品类型可能扩展，当需要解耦创建逻辑与业务逻辑时。

### Q: 工厂方法模式的性能如何？
A: 工厂方法模式会增加一定的抽象层次开销，但在大多数应用场景中这种开销可以忽略不计。性能对比演示显示了具体的测试结果。

## 扩展学习

### 相关模式
- **抽象工厂模式**: 创建产品族
- **模板方法模式**: 算法框架复用
- **策略模式**: 行为切换
- **单例模式**: 唯一实例控制

### 实际应用
- **依赖注入容器**: 自动创建和管理对象生命周期
- **插件系统**: 动态加载和创建插件
- **配置驱动**: 根据配置创建不同的实现
- **测试框架**: 创建mock对象和测试替身

## 贡献指南

欢迎为本项目贡献代码和建议！

### 贡献方式
- 提交Bug报告
- 提出新功能建议
- 改进文档和注释
- 添加新的演示场景
- 优化性能和代码质量

### 代码规范
- 遵循C#编码规范
- 添加详细的XML文档注释
- 确保向后兼容性
- 提供相应的测试用例

## 许可证

本项目采用 MIT 许可证，详情请查看 LICENSE 文件。

## 联系方式

- 项目作者: 设计模式教材团队
- 创建日期: 2025年12月23日
- 最后更新: 2025年12月23日

---

**开始您的工厂方法模式学习之旅吧！** 🚀
