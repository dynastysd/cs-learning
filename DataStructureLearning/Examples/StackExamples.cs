using System;
using System.Text;

namespace DataStructureLearning.Examples
{
    /// <summary>
    /// 栈的应用示例
    /// 
    /// 【示例1：浏览器前进后退功能】
    /// 浏览器的前进和后退功能就是栈的典型应用
    /// 
    /// 【示例2：括号匹配】
    /// 检查表达式中的括号是否正确配对
    /// 
    /// 【示例3：表达式求值】
    /// 使用栈来计算后缀表达式
    /// </summary>
    public class StackExamples
    {
        /// <summary>
        /// 示例1：使用栈模拟浏览器的前进和后退功能
        /// 
        /// 【原理】
        /// - 后退栈：保存用户访问过的页面URL
        /// - 前进栈：保存用户后退后可以前进的页面
        /// - 当访问新页面时，清空前进栈
        /// </summary>
        public static void BrowserNavigationExample()
        {
            Console.WriteLine("=== 示例1：浏览器前进后退功能 ===");
            
            // 初始化两个栈
            var backStack = new DataStructures.Stack<string>();
            var forwardStack = new DataStructures.Stack<string>();
            
            // 当前页面
            string currentPage = "首页";
            
            // 访问新页面
            void VisitPage(string url)
            {
                if (!string.IsNullOrEmpty(currentPage))
                {
                    // 当前页面压入后退栈
                    backStack.Push(currentPage);
                }
                currentPage = url;
                // 访问新页面后，前进栈清空
                forwardStack.Clear();
                
                Console.WriteLine($"访问页面: {currentPage}");
            }
            
            // 后退功能
            void GoBack()
            {
                if (backStack.IsEmpty())
                {
                    Console.WriteLine("无法后退，没有页面了");
                    return;
                }
                
                // 当前页面压入前进栈
                forwardStack.Push(currentPage);
                // 后退栈顶弹出作为当前页面
                currentPage = backStack.Pop();
                Console.WriteLine($"后退到: {currentPage}");
            }
            
            // 前进功能
            void GoForward()
            {
                if (forwardStack.IsEmpty())
                {
                    Console.WriteLine("无法前进，没有页面了");
                    return;
                }
                
                // 当前页面压入后退栈
                backStack.Push(currentPage);
                // 前进栈顶弹出作为当前页面
                currentPage = forwardStack.Pop();
                Console.WriteLine($"前进到: {currentPage}");
            }
            
            // 模拟用户操作
            VisitPage("百度");
            VisitPage("淘宝");
            VisitPage("京东");
            Console.WriteLine($"\n当前页面: {currentPage}");
            Console.WriteLine($"后退栈内容: {backStack}");
            Console.WriteLine($"前进栈内容: {forwardStack}");
            
            Console.WriteLine("\n执行后退操作:");
            GoBack();
            GoBack();
            Console.WriteLine($"当前页面: {currentPage}");
            
            Console.WriteLine("\n执行前进操作:");
            GoForward();
            Console.WriteLine($"当前页面: {currentPage}");
            
            Console.WriteLine("\n访问新页面:");
            VisitPage("微博");
            Console.WriteLine($"当前页面: {currentPage}");
            Console.WriteLine($"前进栈内容: {forwardStack}");
        }

        /// <summary>
        /// 示例2：使用栈检查括号是否匹配
        /// 
        /// 【算法原理】
        /// 1. 遍历字符串中的每个字符
        /// 2. 遇到左括号( [ { 时，将其压入栈中
        /// 3. 遇到右括号) ] } 时，检查栈顶是否是对应的左括号
        ///     - 如果栈为空，说明右括号多了
        ///     - 如果栈顶不匹配，说明括号类型错误
        /// 4. 遍历结束后，如果栈不为空，说明左括号多了
        /// </summary>
        public static void BracketMatchingExample()
        {
            Console.WriteLine("\n=== 示例2：括号匹配检查 ===");
            
            string[] testExpressions = new string[]
            {
                "(1 + 2) * (3 + 4)",                          // 正确
                "[(1 + 2) * (3 + 4)]",                        // 正确
                "{[(1 + 2) * (3 + 4)]}",                      // 正确
                "([)]",                                       // 错误
                "(((())))",                                   // 正确
                "(((abc))}",                                  // 错误
                "{[()()]}",                                   // 正确
                "{[(])}",                                     // 错误
            };
            
            foreach (var expression in testExpressions)
            {
                bool isValid = CheckBracketMatching(expression);
                Console.WriteLine($"表达式: {expression}");
                Console.WriteLine($"结果: {(isValid ? "✓ 匹配正确" : "✗ 匹配错误")}");
                Console.WriteLine();
            }
        }
        
        /// <summary>
        /// 检查括号是否匹配
        /// </summary>
        private static bool CheckBracketMatching(string expression)
        {
            var stack = new DataStructures.Stack<char>();
            
            // 左括号到右括号的映射
            var matchingPairs = new Dictionary<char, char>
            {
                { '(', ')' },
                { '[', ']' },
                { '{', '}' }
            };
            
            foreach (char c in expression)
            {
                // 遇到左括号，压入栈中
                if (matchingPairs.ContainsKey(c))
                {
                    stack.Push(c);
                }
                // 遇到右括号，检查匹配
                else if (matchingPairs.ContainsValue(c))
                {
                    // 栈为空，没有对应的左括号
                    if (stack.IsEmpty())
                    {
                        return false;
                    }
                    
                    // 弹出左括号，检查是否匹配
                    char leftBracket = stack.Pop();
                    if (matchingPairs[leftBracket] != c)
                    {
                        return false;
                    }
                }
            }
            
            // 栈不为空，说明有未匹配的左括号
            return stack.IsEmpty();
        }

        /// <summary>
        /// 示例3：使用栈计算后缀表达式（逆波兰表示法）
        /// 
        /// 【为什么用后缀表达式？】
        /// 后缀表达式不需要括号，也不需要考虑运算符优先级
        /// 例如：中缀表达式 (3 + 4) * 5 -> 后缀表达式 3 4 + 5 *
        /// 
        /// 【算法原理】
        /// 1. 从左到右扫描表达式
        /// 2. 遇到数字，压入栈中
        /// 3. 遇到运算符，弹出两个数字进行计算，将结果压回栈中
        /// 4. 最终栈中只剩下一个数字，即为结果
        /// </summary>
        public static void PostfixExpressionExample()
        {
            Console.WriteLine("=== 示例3：后缀表达式求值 ===");
            
            // 后缀表达式示例
            string[] expressions = new string[]
            {
                "5 3 +",              // 5 + 3 = 8
                "6 2 / 3 +",          // (6 / 2) + 3 = 6
                "4 13 5 / +",         // 4 + (13 / 5) = 6
                "5 1 2 + 4 * + 3 -",  // 5 + ((1 + 2) * 4) - 3 = 14
            };
            
            foreach (var expression in expressions)
            {
                try
                {
                    int result = EvaluatePostfix(expression);
                    Console.WriteLine($"后缀表达式: {expression}");
                    Console.WriteLine($"计算结果: {result}");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"表达式 {expression} 计算错误: {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// 计算后缀表达式的值
        /// </summary>
        private static int EvaluatePostfix(string expression)
        {
            var stack = new DataStructures.Stack<int>();
            string[] tokens = expression.Split(' ');
            
            foreach (string token in tokens)
            {
                // 如果是数字，压入栈中
                if (int.TryParse(token, out int number))
                {
                    stack.Push(number);
                }
                // 如果是运算符，弹出两个数字进行计算
                else
                {
                    if (stack.Size() < 2)
                    {
                        throw new InvalidOperationException($"表达式无效: {expression}");
                    }
                    
                    // 弹出第二个操作数（因为是后缀表达式，顺序很重要）
                    int operand2 = stack.Pop();
                    int operand1 = stack.Pop();
                    
                    int result = 0;
                    switch (token)
                    {
                        case "+": result = operand1 + operand2; break;
                        case "-": result = operand1 - operand2; break;
                        case "*": result = operand1 * operand2; break;
                        case "/": result = operand1 / operand2; break;
                        default: throw new InvalidOperationException($"未知运算符: {token}");
                    }
                    
                    stack.Push(result);
                }
            }
            
            if (stack.Size() != 1)
            {
                throw new InvalidOperationException($"表达式无效: {expression}");
            }
            
            return stack.Pop();
        }
    }
}
