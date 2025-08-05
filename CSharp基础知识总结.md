# C# 基础知识总结 - 8 月 4 日作业

## 1. 多态(重写)案例总结

### 什么是多态？

多态是面向对象编程的三大特性之一，允许不同类的对象对同一消息做出不同的响应。在 C#中，多态主要通过方法重写(Override)和接口实现来实现。

### 多态案例：员工管理系统

```csharp
// 基类：员工
public abstract class Employee
{
    public string Name { get; set; }
    public int Id { get; set; }

    // 虚方法：计算工资
    public virtual decimal CalculateSalary()
    {
        return 0;
    }

    // 抽象方法：获取员工类型
    public abstract string GetEmployeeType();

    // 虚方法：工作描述
    public virtual void Work()
    {
        Console.WriteLine($"{Name} 正在工作...");
    }
}

// 派生类：全职员工
public class FullTimeEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }

    public override string GetEmployeeType()
    {
        return "全职员工";
    }

    public override void Work()
    {
        Console.WriteLine($"{Name} 作为全职员工正在全天工作...");
    }
}

// 派生类：兼职员工
public class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int WorkHours { get; set; }

    public override decimal CalculateSalary()
    {
        return HourlyRate * WorkHours;
    }

    public override string GetEmployeeType()
    {
        return "兼职员工";
    }

    public override void Work()
    {
        Console.WriteLine($"{Name} 作为兼职员工工作{WorkHours}小时...");
    }
}

// 派生类：合同工
public class ContractEmployee : Employee
{
    public decimal ProjectFee { get; set; }

    public override decimal CalculateSalary()
    {
        return ProjectFee;
    }

    public override string GetEmployeeType()
    {
        return "合同工";
    }

    public override void Work()
    {
        Console.WriteLine($"{Name} 作为合同工正在完成项目...");
    }
}

// 使用多态的示例
public class PayrollSystem
{
    public void ProcessPayroll(List<Employee> employees)
    {
        foreach (Employee emp in employees)
        {
            // 多态调用：根据实际对象类型调用相应的方法
            Console.WriteLine($"员工: {emp.Name}");
            Console.WriteLine($"类型: {emp.GetEmployeeType()}");
            Console.WriteLine($"工资: {emp.CalculateSalary():C}");
            emp.Work();
            Console.WriteLine("---");
        }
    }
}
```

### 多态的优势：

1. **代码复用**：基类定义通用行为，派生类实现特定行为
2. **扩展性**：添加新的员工类型无需修改现有代码
3. **维护性**：统一的接口，降低代码耦合度

## 2. 设计原则总结

### 里氏替换原则 (Liskov Substitution Principle, LSP)

#### 定义：

子类对象必须能够替换其基类对象，而不会改变程序的正确性。

#### 核心要点：

1. **行为兼容**：子类不能改变基类方法的预期行为
2. **契约保持**：子类必须遵守基类建立的契约
3. **异常处理**：子类不能抛出基类方法未声明的异常

#### 正确示例：

```csharp
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }

    public virtual int GetArea()
    {
        return Width * Height;
    }
}

public class Square : Rectangle
{
    private int _side;

    public override int Width
    {
        get => _side;
        set => _side = value;
    }

    public override int Height
    {
        get => _side;
        set => _side = value;
    }
}
```

#### 违反 LSP 的错误示例：

```csharp
// 错误：正方形改变了矩形的行为契约
public class BadSquare : Rectangle
{
    public override int Width
    {
        get => base.Width;
        set
        {
            base.Width = value;
            base.Height = value; // 违反了LSP，改变了预期行为
        }
    }
}
```

### 依赖倒置原则 (Dependency Inversion Principle, DIP)

#### 定义：

1. 高层模块不应该依赖低层模块，两者都应该依赖抽象
2. 抽象不应该依赖细节，细节应该依赖抽象

#### 示例：

```csharp
// 抽象接口
public interface IDataRepository
{
    void Save(object data);
    object Load(int id);
}

// 低层模块：具体实现
public class SqlServerRepository : IDataRepository
{
    public void Save(object data)
    {
        // SQL Server 具体实现
        Console.WriteLine("保存到 SQL Server");
    }

    public object Load(int id)
    {
        // SQL Server 具体实现
        return new object();
    }
}

public class MySqlRepository : IDataRepository
{
    public void Save(object data)
    {
        // MySQL 具体实现
        Console.WriteLine("保存到 MySQL");
    }

    public object Load(int id)
    {
        // MySQL 具体实现
        return new object();
    }
}

// 高层模块：依赖抽象而非具体实现
public class EmployeeService
{
    private readonly IDataRepository _repository;

    // 依赖注入
    public EmployeeService(IDataRepository repository)
    {
        _repository = repository;
    }

    public void SaveEmployee(Employee employee)
    {
        // 业务逻辑
        _repository.Save(employee);
    }
}
```

#### DIP 的优势：

1. **降低耦合**：高层模块不依赖具体实现
2. **提高灵活性**：可以轻松切换不同的实现
3. **便于测试**：可以使用模拟对象进行单元测试

## 3. AOP (面向切面编程) 总结

### 什么是 AOP？

AOP 是一种编程范式，用于将横切关注点（如日志、安全、事务等）从业务逻辑中分离出来。

### AOP 核心概念：

1. **切面(Aspect)**：横切关注点的模块化
2. **连接点(Join Point)**：程序执行过程中的特定点
3. **切入点(Pointcut)**：连接点的集合
4. **通知(Advice)**：在切入点执行的代码
5. **织入(Weaving)**：将切面应用到目标对象的过程

### C#中的 AOP 实现方式：

#### 1. 使用 Interceptor 模式

```csharp
public interface IInterceptor
{
    void Intercept(IInvocation invocation);
}

public class LoggingInterceptor : IInterceptor
{
    public void Intercept(IInvocation invocation)
    {
        Console.WriteLine($"调用方法: {invocation.Method.Name}");
        Console.WriteLine($"参数: {string.Join(", ", invocation.Arguments)}");

        var stopwatch = Stopwatch.StartNew();

        try
        {
            invocation.Proceed(); // 执行原方法
            Console.WriteLine($"方法执行成功，耗时: {stopwatch.ElapsedMilliseconds}ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"方法执行异常: {ex.Message}");
            throw;
        }
        finally
        {
            stopwatch.Stop();
        }
    }
}
```

#### 2. 使用 Attribute 和 PostSharp

```csharp
[Serializable]
public class LogAttribute : OnMethodBoundaryAspect
{
    public override void OnEntry(MethodExecutionArgs args)
    {
        Console.WriteLine($"进入方法: {args.Method.Name}");
    }

    public override void OnExit(MethodExecutionArgs args)
    {
        Console.WriteLine($"退出方法: {args.Method.Name}");
    }

    public override void OnException(MethodExecutionArgs args)
    {
        Console.WriteLine($"方法异常: {args.Exception.Message}");
    }
}

// 使用
public class EmployeeService
{
    [Log]
    public void CreateEmployee(Employee employee)
    {
        // 业务逻辑
    }
}
```

### AOP 的应用场景：

1. **日志记录**：方法调用日志、性能监控
2. **安全控制**：权限验证、身份认证
3. **事务管理**：数据库事务的开始、提交、回滚
4. **缓存管理**：自动缓存方法结果
5. **异常处理**：统一异常处理和记录

### AOP 的优势：

1. **关注点分离**：业务逻辑与横切关注点分离
2. **代码复用**：横切逻辑可以在多个地方重用
3. **维护性**：修改横切逻辑不影响业务代码
4. **可读性**：业务代码更加清晰

## 4. 值类型与引用类型

### 值类型 (Value Types)

#### 定义：

值类型直接存储数据值，分配在栈上或作为其他类型的一部分内联存储。

#### 特点：

1. **存储位置**：通常在栈上
2. **赋值行为**：复制整个值
3. **比较方式**：比较实际值
4. **默认值**：有明确的默认值

#### 常见值类型：

```csharp
// 基本值类型
int number = 42;
double price = 99.99;
bool isActive = true;
char letter = 'A';
DateTime now = DateTime.Now;

// 结构体
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

// 枚举
public enum Status
{
    Active,
    Inactive,
    Pending
}
```

### 引用类型 (Reference Types)

#### 定义：

引用类型存储对象的引用（地址），对象本身存储在托管堆上。

#### 特点：

1. **存储位置**：对象在堆上，引用在栈上
2. **赋值行为**：复制引用，不复制对象
3. **比较方式**：默认比较引用（地址）
4. **默认值**：null

#### 常见引用类型：

```csharp
// 类
public class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
}

// 字符串（特殊的引用类型）
string message = "Hello World";

// 数组
int[] numbers = new int[10];

// 接口
public interface IRepository { }

// 委托
public delegate void EventHandler();
```

### 值类型与引用类型的区别

| 特性     | 值类型                      | 引用类型             |
| -------- | --------------------------- | -------------------- |
| 存储位置 | 栈或内联                    | 堆                   |
| 赋值行为 | 复制值                      | 复制引用             |
| 性能     | 访问快，无 GC 压力          | 访问稍慢，有 GC 压力 |
| 默认值   | 有具体默认值                | null                 |
| 继承     | 不能继承类                  | 可以继承             |
| null 值  | 不能为 null（除非可空类型） | 可以为 null          |

### 示例对比：

```csharp
// 值类型示例
int a = 10;
int b = a;  // 复制值
a = 20;     // b仍然是10

// 引用类型示例
Employee emp1 = new Employee { Name = "张三" };
Employee emp2 = emp1;  // 复制引用
emp1.Name = "李四";    // emp2.Name也变成"李四"
```

### 装箱 (Boxing)

#### 定义：

将值类型转换为引用类型的过程。

#### 过程：

1. 在托管堆上分配内存
2. 将值类型的值复制到堆上
3. 返回对象引用

```csharp
int value = 42;
object boxed = value;  // 装箱：int -> object
```

### 拆箱 (Unboxing)

#### 定义：

将装箱的值类型从引用类型中提取出来的过程。

#### 过程：

1. 检查对象类型
2. 从堆上复制值到栈上

```csharp
object boxed = 42;
int unboxed = (int)boxed;  // 拆箱：object -> int
```

### 装箱拆箱的性能影响：

```csharp
// 性能较差的代码
ArrayList list = new ArrayList();
for (int i = 0; i < 1000; i++)
{
    list.Add(i);  // 每次都装箱
}

// 性能较好的代码
List<int> list = new List<int>();
for (int i = 0; i < 1000; i++)
{
    list.Add(i);  // 无装箱
}
```

### 避免装箱拆箱的方法：

1. 使用泛型集合
2. 使用泛型方法
3. 避免将值类型赋值给 object
4. 使用具体类型而非 object 参数

## 5. 数据结构：链表与数组

### 数组 (Array)

#### 定义：

数组是一种线性数据结构，元素在内存中连续存储，通过索引访问。

#### 特点：

1. **内存连续**：元素在内存中连续存放
2. **随机访问**：通过索引可以 O(1)时间访问任意元素
3. **固定大小**：创建后大小不能改变
4. **类型统一**：所有元素必须是同一类型

#### C#中的数组：

```csharp
// 一维数组
int[] numbers = new int[5];  // 创建长度为5的数组
int[] values = {1, 2, 3, 4, 5};  // 初始化数组

// 二维数组
int[,] matrix = new int[3, 4];  // 3行4列的矩阵
int[,] grid = {{1, 2}, {3, 4}, {5, 6}};

// 交错数组
int[][] jaggedArray = new int[3][];
jaggedArray[0] = new int[4];
jaggedArray[1] = new int[2];
jaggedArray[2] = new int[3];
```

#### 数组的优缺点：

**优点：**

- 随机访问速度快 O(1)
- 内存使用效率高
- 缓存友好（局部性原理）

**缺点：**

- 大小固定，不能动态调整
- 插入和删除操作复杂 O(n)
- 内存分配可能失败（大数组）

### 链表 (Linked List)

#### 定义：

链表是一种线性数据结构，元素（节点）通过指针连接，不要求内存连续。

#### 链表节点结构：

```csharp
public class ListNode<T>
{
    public T Data { get; set; }
    public ListNode<T> Next { get; set; }

    public ListNode(T data)
    {
        Data = data;
        Next = null;
    }
}
```

#### 单向链表实现：

```csharp
public class LinkedList<T>
{
    private ListNode<T> head;
    private int count;

    public int Count => count;

    // 在头部添加节点
    public void AddFirst(T data)
    {
        var newNode = new ListNode<T>(data);
        newNode.Next = head;
        head = newNode;
        count++;
    }

    // 在尾部添加节点
    public void AddLast(T data)
    {
        var newNode = new ListNode<T>(data);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            var current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = newNode;
        }
        count++;
    }

    // 删除指定值的节点
    public bool Remove(T data)
    {
        if (head == null) return false;

        // 如果要删除的是头节点
        if (head.Data.Equals(data))
        {
            head = head.Next;
            count--;
            return true;
        }

        var current = head;
        while (current.Next != null)
        {
            if (current.Next.Data.Equals(data))
            {
                current.Next = current.Next.Next;
                count--;
                return true;
            }
            current = current.Next;
        }

        return false;
    }

    // 查找节点
    public bool Contains(T data)
    {
        var current = head;
        while (current != null)
        {
            if (current.Data.Equals(data))
                return true;
            current = current.Next;
        }
        return false;
    }

    // 遍历链表
    public void Display()
    {
        var current = head;
        while (current != null)
        {
            Console.Write($"{current.Data} -> ");
            current = current.Next;
        }
        Console.WriteLine("null");
    }
}
```

#### 双向链表：

```csharp
public class DoublyListNode<T>
{
    public T Data { get; set; }
    public DoublyListNode<T> Next { get; set; }
    public DoublyListNode<T> Previous { get; set; }

    public DoublyListNode(T data)
    {
        Data = data;
        Next = null;
        Previous = null;
    }
}

public class DoublyLinkedList<T>
{
    private DoublyListNode<T> head;
    private DoublyListNode<T> tail;
    private int count;

    public int Count => count;

    public void AddFirst(T data)
    {
        var newNode = new DoublyListNode<T>(data);

        if (head == null)
        {
            head = tail = newNode;
        }
        else
        {
            newNode.Next = head;
            head.Previous = newNode;
            head = newNode;
        }
        count++;
    }

    public void AddLast(T data)
    {
        var newNode = new DoublyListNode<T>(data);

        if (tail == null)
        {
            head = tail = newNode;
        }
        else
        {
            tail.Next = newNode;
            newNode.Previous = tail;
            tail = newNode;
        }
        count++;
    }
}
```

#### 链表的优缺点：

**优点：**

- 动态大小，可以根据需要增长或缩小
- 插入和删除操作高效 O(1)（如果有节点引用）
- 内存使用灵活

**缺点：**

- 不支持随机访问，查找需要 O(n)时间
- 额外的内存开销（存储指针）
- 缓存不友好（内存不连续）

### 数组 vs 链表对比

| 特性      | 数组 | 链表           |
| --------- | ---- | -------------- |
| 内存布局  | 连续 | 不连续         |
| 访问时间  | O(1) | O(n)           |
| 插入/删除 | O(n) | O(1)           |
| 内存开销  | 低   | 高（额外指针） |
| 缓存性能  | 好   | 差             |
| 大小      | 固定 | 动态           |

### 使用场景：

**数组适用于：**

- 需要频繁随机访问元素
- 数据大小相对固定
- 对内存使用效率要求高
- 需要良好的缓存性能

**链表适用于：**

- 频繁插入和删除操作
- 数据大小变化很大
- 不需要随机访问
- 内存分配灵活性要求高

## 6. 可变集合原理 (List<T> 和 ArrayList)

### ArrayList

#### 定义：

ArrayList 是.NET Framework 早期提供的动态数组实现，存储 object 类型的元素。

#### 内部实现原理：

```csharp
public class SimpleArrayList
{
    private object[] _items;
    private int _size;
    private const int DefaultCapacity = 4;

    public SimpleArrayList()
    {
        _items = new object[DefaultCapacity];
        _size = 0;
    }

    public int Count => _size;
    public int Capacity => _items.Length;

    public object this[int index]
    {
        get
        {
            if (index >= _size)
                throw new ArgumentOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (index >= _size)
                throw new ArgumentOutOfRangeException();
            _items[index] = value;
        }
    }

    public void Add(object item)
    {
        if (_size == _items.Length)
        {
            EnsureCapacity(_size + 1);
        }
        _items[_size++] = item;
    }

    private void EnsureCapacity(int min)
    {
        if (_items.Length < min)
        {
            int newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
            if (newCapacity < min) newCapacity = min;

            object[] newItems = new object[newCapacity];
            Array.Copy(_items, 0, newItems, 0, _size);
            _items = newItems;
        }
    }

    public void RemoveAt(int index)
    {
        if (index >= _size)
            throw new ArgumentOutOfRangeException();

        _size--;
        if (index < _size)
        {
            Array.Copy(_items, index + 1, _items, index, _size - index);
        }
        _items[_size] = null; // 避免内存泄漏
    }
}
```

#### ArrayList 的问题：

1. **装箱拆箱**：存储值类型时发生装箱
2. **类型安全**：编译时无法检查类型
3. **性能损失**：频繁的装箱拆箱影响性能

### List<T>

#### 定义：

List<T>是泛型版本的动态数组，解决了 ArrayList 的类型安全和性能问题。

#### 内部实现原理：

```csharp
public class SimpleList<T>
{
    private T[] _items;
    private int _size;
    private const int DefaultCapacity = 4;

    public SimpleList()
    {
        _items = new T[DefaultCapacity];
        _size = 0;
    }

    public SimpleList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException();
        _items = new T[capacity];
        _size = 0;
    }

    public int Count => _size;
    public int Capacity => _items.Length;

    public T this[int index]
    {
        get
        {
            if (index >= _size)
                throw new ArgumentOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (index >= _size)
                throw new ArgumentOutOfRangeException();
            _items[index] = value;
        }
    }

    public void Add(T item)
    {
        if (_size == _items.Length)
        {
            EnsureCapacity(_size + 1);
        }
        _items[_size++] = item;
    }

    public void AddRange(IEnumerable<T> collection)
    {
        foreach (T item in collection)
        {
            Add(item);
        }
    }

    private void EnsureCapacity(int min)
    {
        if (_items.Length < min)
        {
            int newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
            if (newCapacity < min) newCapacity = min;

            T[] newItems = new T[newCapacity];
            Array.Copy(_items, 0, newItems, 0, _size);
            _items = newItems;
        }
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    public void RemoveAt(int index)
    {
        if (index >= _size)
            throw new ArgumentOutOfRangeException();

        _size--;
        if (index < _size)
        {
            Array.Copy(_items, index + 1, _items, index, _size - index);
        }
        _items[_size] = default(T); // 清理引用
    }

    public int IndexOf(T item)
    {
        return Array.IndexOf(_items, item, 0, _size);
    }

    public bool Contains(T item)
    {
        return IndexOf(item) >= 0;
    }

    public void Clear()
    {
        if (_size > 0)
        {
            Array.Clear(_items, 0, _size);
            _size = 0;
        }
    }

    public T[] ToArray()
    {
        T[] array = new T[_size];
        Array.Copy(_items, 0, array, 0, _size);
        return array;
    }
}
```

### 容量增长策略

#### 动态扩容机制：

1. **初始容量**：默认为 4
2. **扩容时机**：当元素数量等于容量时
3. **扩容策略**：容量翻倍（capacity \* 2）
4. **内存复制**：将旧数组元素复制到新数组

```csharp
// 容量增长示例
var list = new List<int>(); // 容量: 0
list.Add(1); // 容量: 4
list.Add(2); // 容量: 4
list.Add(3); // 容量: 4
list.Add(4); // 容量: 4
list.Add(5); // 容量: 8 (扩容)
```

### 性能分析

#### 时间复杂度：

- **访问元素**：O(1)
- **添加元素**：平均 O(1)，最坏 O(n)（扩容时）
- **插入元素**：O(n)
- **删除元素**：O(n)
- **查找元素**：O(n)

#### 空间复杂度：

- **存储空间**：O(n)
- **额外空间**：可能有未使用的容量空间

### List<T> vs ArrayList 对比

| 特性      | List<T>    | ArrayList  |
| --------- | ---------- | ---------- |
| 类型安全  | 编译时检查 | 运行时检查 |
| 性能      | 无装箱拆箱 | 有装箱拆箱 |
| 泛型支持  | 是         | 否         |
| 内存使用  | 高效       | 较低效     |
| .NET 版本 | 2.0+       | 1.0+       |

### 最佳实践：

1. **预设容量**：如果知道大概元素数量，预设容量避免频繁扩容

```csharp
var list = new List<int>(1000); // 预设容量
```

2. **使用泛型**：优先使用 List<T>而不是 ArrayList

```csharp
List<string> names = new List<string>(); // 推荐
ArrayList list = new ArrayList(); // 不推荐
```

3. **批量操作**：使用 AddRange 而不是多次 Add

```csharp
list.AddRange(collection); // 推荐
// foreach (var item in collection) list.Add(item); // 不推荐
```

4. **及时清理**：不需要时调用 Clear()释放内存

```csharp
list.Clear(); // 清理元素
list.TrimExcess(); // 释放多余容量
```

## 总结

这些 C#基础知识点是面向对象编程和.NET 开发的核心概念：

1. **多态**提供了代码的灵活性和扩展性
2. **设计原则**指导我们写出高质量、可维护的代码
3. **AOP**帮助我们分离关注点，提高代码的模块化
4. **值类型与引用类型**的理解对性能优化至关重要
5. **数据结构**的选择直接影响程序的性能
6. **集合类**的内部原理帮助我们更好地使用和优化代码

掌握这些概念将为你的 C#开发之路打下坚实的基础。
