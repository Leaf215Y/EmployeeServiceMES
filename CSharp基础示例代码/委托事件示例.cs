using System;
using System.Collections.Generic;

namespace CSharpBasicsExamples.DelegateEvent
{
    /// <summary>
    /// 委托和事件演示
    /// 展示委托的定义、使用以及与事件的区别
    /// </summary>

    #region 委托定义

    // 1. 声明委托类型
    public delegate void NotificationHandler(string message);
    public delegate int CalculationDelegate(int x, int y);
    public delegate bool ValidationDelegate<T>(T item);

    #endregion

    #region 事件发布者

    /// <summary>
    /// 订单处理系统 - 事件发布者
    /// </summary>
    public class OrderProcessor
    {
        // 事件声明 - 基于委托
        public event NotificationHandler OrderCreated;
        public event NotificationHandler OrderCompleted;
        public event NotificationHandler OrderCancelled;

        // 泛型事件
        public event EventHandler<OrderEventArgs> OrderStatusChanged;

        public void ProcessOrder(string orderId)
        {
            Console.WriteLine($"开始处理订单: {orderId}");

            // 触发订单创建事件
            OnOrderCreated($"订单 {orderId} 已创建");

            // 模拟处理过程
            System.Threading.Thread.Sleep(100);

            // 触发状态变更事件
            OnOrderStatusChanged(new OrderEventArgs(orderId, "Processing", DateTime.Now));

            // 触发订单完成事件
            OnOrderCompleted($"订单 {orderId} 处理完成");
        }

        // 事件触发方法 - 保护性调用
        protected virtual void OnOrderCreated(string message)
        {
            OrderCreated?.Invoke(message);
        }

        protected virtual void OnOrderCompleted(string message)
        {
            OrderCompleted?.Invoke(message);
        }

        protected virtual void OnOrderCancelled(string message)
        {
            OrderCancelled?.Invoke(message);
        }

        protected virtual void OnOrderStatusChanged(OrderEventArgs e)
        {
            OrderStatusChanged?.Invoke(this, e);
        }
    }

    /// <summary>
    /// 订单事件参数
    /// </summary>
    public class OrderEventArgs : EventArgs
    {
        public string OrderId { get; }
        public string Status { get; }
        public DateTime Timestamp { get; }

        public OrderEventArgs(string orderId, string status, DateTime timestamp)
        {
            OrderId = orderId;
            Status = status;
            Timestamp = timestamp;
        }
    }

    #endregion

    #region 事件订阅者

    /// <summary>
    /// 邮件服务 - 事件订阅者
    /// </summary>
    public class EmailService
    {
        public void SendOrderNotification(string message)
        {
            Console.WriteLine($"[邮件服务] 发送邮件: {message}");
        }

        public void HandleOrderStatusChange(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"[邮件服务] 订单状态变更通知: {e.OrderId} -> {e.Status} at {e.Timestamp}");
        }
    }

    /// <summary>
    /// 日志服务 - 事件订阅者
    /// </summary>
    public class LoggingService
    {
        public void LogOrderEvent(string message)
        {
            Console.WriteLine($"[日志服务] 记录日志: {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        public void LogOrderStatusChange(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"[日志服务] 状态变更日志: {e.OrderId} 状态从未知变更为 {e.Status}");
        }
    }

    /// <summary>
    /// 库存服务 - 事件订阅者
    /// </summary>
    public class InventoryService
    {
        public void UpdateInventory(string message)
        {
            Console.WriteLine($"[库存服务] 更新库存: {message}");
        }
    }

    #endregion

    #region 委托使用示例

    /// <summary>
    /// 计算器 - 委托使用示例
    /// </summary>
    public class Calculator
    {
        // 使用委托实现策略模式
        public static int ExecuteOperation(int x, int y, CalculationDelegate operation)
        {
            return operation(x, y);
        }

        // 各种计算方法
        public static int Add(int x, int y) => x + y;
        public static int Subtract(int x, int y) => x - y;
        public static int Multiply(int x, int y) => x * y;
        public static int Divide(int x, int y) => y != 0 ? x / y : 0;
    }

    /// <summary>
    /// 数据验证器 - 泛型委托示例
    /// </summary>
    public class DataValidator
    {
        public static List<T> FilterData<T>(List<T> data, ValidationDelegate<T> validator)
        {
            var result = new List<T>();
            foreach (var item in data)
            {
                if (validator(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
    }

    #endregion

    #region 多播委托示例

    /// <summary>
    /// 多播委托演示
    /// </summary>
    public class MulticastDelegateDemo
    {
        public static void DemonstrateMulticast()
        {
            Console.WriteLine("=== 多播委托演示 ===\n");

            // 创建多个方法
            NotificationHandler handler1 = msg => Console.WriteLine($"处理器1: {msg}");
            NotificationHandler handler2 = msg => Console.WriteLine($"处理器2: {msg}");
            NotificationHandler handler3 = msg => Console.WriteLine($"处理器3: {msg}");

            // 组合委托 (多播)
            NotificationHandler multiHandler = handler1;
            multiHandler += handler2;  // 添加处理器
            multiHandler += handler3;  // 添加处理器

            Console.WriteLine("调用多播委托:");
            multiHandler("这是一条测试消息");

            Console.WriteLine("\n移除一个处理器:");
            multiHandler -= handler2;  // 移除处理器
            multiHandler("移除处理器2后的消息");

            Console.WriteLine();
        }
    }

    #endregion

    #region 主演示程序

    /// <summary>
    /// 委托和事件演示程序
    /// </summary>
    public class DelegateEventDemo
    {
        public static void RunDemo()
        {
            Console.WriteLine("=== 委托和事件演示 ===\n");

            // 1. 多播委托演示
            MulticastDelegateDemo.DemonstrateMulticast();

            // 2. 委托作为参数演示
            DemonstrateDelegate();

            // 3. 事件演示
            DemonstrateEvent();

            // 4. 委托与事件的区别
            DemonstrateDifference();
        }

        private static void DemonstrateDelegate()
        {
            Console.WriteLine("=== 委托作为参数演示 ===\n");

            // 使用委托实现不同的计算策略
            int x = 10, y = 5;

            var result1 = Calculator.ExecuteOperation(x, y, Calculator.Add);
            var result2 = Calculator.ExecuteOperation(x, y, Calculator.Multiply);
            var result3 = Calculator.ExecuteOperation(x, y, (a, b) => a * a + b * b); // Lambda表达式

            Console.WriteLine($"加法结果: {result1}");
            Console.WriteLine($"乘法结果: {result2}");
            Console.WriteLine($"平方和结果: {result3}");

            // 泛型委托示例
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var evenNumbers = DataValidator.FilterData(numbers, n => n % 2 == 0);
            var largeNumbers = DataValidator.FilterData(numbers, n => n > 5);

            Console.WriteLine($"偶数: [{string.Join(", ", evenNumbers)}]");
            Console.WriteLine($"大于5的数: [{string.Join(", ", largeNumbers)}]");
            Console.WriteLine();
        }

        private static void DemonstrateEvent()
        {
            Console.WriteLine("=== 事件演示 ===\n");

            // 创建事件发布者
            var orderProcessor = new OrderProcessor();

            // 创建事件订阅者
            var emailService = new EmailService();
            var loggingService = new LoggingService();
            var inventoryService = new InventoryService();

            // 订阅事件
            orderProcessor.OrderCreated += emailService.SendOrderNotification;
            orderProcessor.OrderCreated += loggingService.LogOrderEvent;
            orderProcessor.OrderCreated += inventoryService.UpdateInventory;

            orderProcessor.OrderCompleted += emailService.SendOrderNotification;
            orderProcessor.OrderCompleted += loggingService.LogOrderEvent;

            orderProcessor.OrderStatusChanged += emailService.HandleOrderStatusChange;
            orderProcessor.OrderStatusChanged += loggingService.LogOrderStatusChange;

            // 处理订单，触发事件
            orderProcessor.ProcessOrder("ORD-001");
            Console.WriteLine();
        }

        private static void DemonstrateDifference()
        {
            Console.WriteLine("=== 委托与事件的区别演示 ===\n");

            var orderProcessor = new OrderProcessor();
            var emailService = new EmailService();

            // 事件只能在类内部触发，外部只能订阅/取消订阅
            orderProcessor.OrderCreated += emailService.SendOrderNotification;

            // 以下代码会编译错误，因为事件不能直接赋值或调用
            // orderProcessor.OrderCreated = emailService.SendOrderNotification;  // 错误！
            // orderProcessor.OrderCreated("直接调用");  // 错误！

            Console.WriteLine("事件的特点:");
            Console.WriteLine("1. 只能使用 += 和 -= 操作符");
            Console.WriteLine("2. 不能直接赋值 (=)");
            Console.WriteLine("3. 不能在类外部直接调用");
            Console.WriteLine("4. 提供了更好的封装性");
            Console.WriteLine();

            Console.WriteLine("委托的特点:");
            Console.WriteLine("1. 可以直接赋值、调用");
            Console.WriteLine("2. 支持所有操作符 (=, +=, -=)");
            Console.WriteLine("3. 更灵活但封装性较差");
            Console.WriteLine();
        }
    }

    #endregion
}
