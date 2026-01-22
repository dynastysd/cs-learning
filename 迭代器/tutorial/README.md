# C# 迭代器完整教程

## 概述

本教程将深入讲解C#中的迭代器概念，帮助您理解如何让自定义类支持foreach循环遍历。通过详细的代码示例和概念说明，您将掌握：

- 迭代器的基本概念
- IEnumerable和IEnumerator接口
- yield关键字的使用
- 如何实现自定义集合的迭代
- 迭代器的最佳实践

## 文件结构

```
tutorial/
├── README.md                    # 本文档 - 教程概述
├── IteratorConcepts.md          # 迭代器概念详细说明
├── SimpleIterator.cs            # 简单迭代器实现示例
├── CustomCollection.cs          # 自定义集合类示例
├── YieldIterator.cs             # yield关键字使用示例
├── Program.cs                   # 完整演示程序
└── IteratorTutorial.csproj      # 项目文件
```

## 快速开始

1. 确保您已安装.NET SDK
2. 编译并运行项目：
   ```bash
   dotnet build
   dotnet run
   ```

## 学习路径

1. **阅读概念** - 首先查看 [IteratorConcepts.md](IteratorConcepts.md) 了解基本概念
2. **基础示例** - 学习 [SimpleIterator.cs](SimpleIterator.cs) 中的简单实现
3. **实际应用** - 探索 [CustomCollection.cs](CustomCollection.cs) 中的自定义集合
4. **高级特性** - 研究 [YieldIterator.cs](YieldIterator.cs) 中的yield使用
5. **完整演示** - 运行 [Program.cs](Program.cs) 查看所有功能

## 核心概念预览

### 什么是迭代器？

迭代器是一种模式，它提供了一种方法来顺序访问集合中的元素，而无需暴露集合的内部表示。在C#中，迭代器是通过以下方式实现的：

- **IEnumerable接口** - 使集合可以枚举
- **IEnumerator接口** - 执行实际枚举的接口
- **yield关键字** - 简化迭代器创建的关键字

### 为什么需要迭代器？

1. **统一访问方式** - 通过foreach循环统一访问不同类型的集合
2. **延迟执行** - 可以实现按需生成元素，节省内存
3. **流式处理** - 支持大型数据集的高效处理
4. **组合性** - 易于组合和链式操作

## 常见用例

- 遍历自定义数据结构
- 实现懒加载集合
- 创建无限序列
- 数据流处理
- 自定义枚举逻辑

## 注意事项

- 迭代器状态是每次遍历时独立创建的
- 在迭代过程中修改集合可能导致异常
- yield return会暂停方法执行，等待下一次调用
- 迭代器是延迟执行的，直到真正需要元素时才会执行

开始您的迭代器学习之旅吧！
